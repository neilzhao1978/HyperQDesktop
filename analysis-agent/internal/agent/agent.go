package agent

import (
	"context"
	"crypto/sha256"
	"encoding/hex"
	"errors"
	"fmt"
	"io"
	"io/fs"
	"log"
	"os"
	"path/filepath"
	"strings"
	"sync"
	"time"

	"github.com/neilzhao1978/HyperQDesktop/analysis-agent/internal/license"
)

const (
	defaultScanInterval  = 5 * time.Second
	defaultStableAfter   = 10 * time.Second
	defaultXMLWaitForDat = 10 * time.Second
	maxXMLBytes          = 512 * 1024 * 1024
	maxLockRetries       = 8
)

type SkippedFile struct {
	Path   string `json:"path"`
	Name   string `json:"name"`
	Reason string `json:"reason"`
}

type ScanState struct {
	LastScanAt string        `json:"lastScanAt"`
	Folders    []string      `json:"folders"`
	Skipped    []SkippedFile `json:"skipped"`
	Errors     []string      `json:"errors"`
}

type Config struct {
	Store         *Store
	BspConfigPath string
	UserSID       string
	License       *license.Store // nil = license.ForUser(UserSID)
	SkipLicense   bool
	Runner        CLIRunner
	Logger          *log.Logger
	ScanInterval    time.Duration
	StableAfter     time.Duration
	XMLWaitForDat   time.Duration
	Now             func() time.Time
	NotifyStampPath string
	NotifyFunc      func(title, message string) bool
}

type observedFile struct {
	size      int64
	modTime   time.Time
	firstSeen time.Time
	stableAt  time.Time
}

// Agent reads BspUniform1.exe.config and invokes Stress/Rest Analysis + Report CLIs automatically.
type Agent struct {
	store         *Store
	bspConfigPath string
	userSID       string
	license       *license.Store
	skipLicense   bool
	runner        CLIRunner
	log             *log.Logger
	scanInterval    time.Duration
	stableAfter     time.Duration
	xmlWaitForDat   time.Duration
	now             func() time.Time
	notifyStampPath string
	notifyFunc      func(title, message string) bool

	mu               sync.RWMutex
	scan             ScanState
	observed         map[string]observedFile
	baselinedFolders map[string]bool
	baselineFiles    map[string]BaselineFile

	wake chan struct{}
}

func New(cfg Config) (*Agent, error) {
	if cfg.Store == nil {
		return nil, errors.New("store is required")
	}
	if err := cfg.Store.RecoverInterrupted(); err != nil {
		return nil, fmt.Errorf("recover interrupted analyses: %w", err)
	}
	baselinedFolders, baselineFiles, err := cfg.Store.LoadBaseline()
	if err != nil {
		return nil, fmt.Errorf("load folder baseline: %w", err)
	}
	logger := cfg.Logger
	if logger == nil {
		logger = log.New(io.Discard, "", 0)
	}
	scanInterval := cfg.ScanInterval
	if scanInterval <= 0 {
		scanInterval = defaultScanInterval
	}
	stableAfter := cfg.StableAfter
	if stableAfter <= 0 {
		stableAfter = defaultStableAfter
	}
	xmlWaitForDat := cfg.XMLWaitForDat
	if xmlWaitForDat <= 0 {
		if cfg.StableAfter > 0 {
			xmlWaitForDat = cfg.StableAfter
		} else {
			xmlWaitForDat = defaultXMLWaitForDat
		}
	}
	nowFn := cfg.Now
	if nowFn == nil {
		nowFn = time.Now
	}
	lic := cfg.License
	if lic == nil {
		lic = license.ForUser(cfg.UserSID)
	}
	runner := cfg.Runner
	if runner == nil {
		runner = DefaultCLIRunner{}
	}
	stampPath := cfg.NotifyStampPath
	if stampPath == "" {
		stampPath = defaultNotifyStampPath()
	}
	notifyFn := cfg.NotifyFunc
	if notifyFn == nil {
		notifyFn = sendDesktopNotification
	}
	ag := &Agent{
		store:            cfg.Store,
		bspConfigPath:    cfg.BspConfigPath,
		userSID:          strings.TrimSpace(cfg.UserSID),
		license:          lic,
		skipLicense:      cfg.SkipLicense,
		runner:           runner,
		log:              logger,
		scanInterval:     scanInterval,
		stableAfter:      stableAfter,
		xmlWaitForDat:    xmlWaitForDat,
		now:              nowFn,
		notifyStampPath:  stampPath,
		notifyFunc:       notifyFn,
		observed:         make(map[string]observedFile),
		baselinedFolders: baselinedFolders,
		baselineFiles:    baselineFiles,
		wake:             make(chan struct{}, 1),
	}
	ag.baselineConfiguredFolders(ag.BspConfig())
	return ag, nil
}

// BspConfig reloads BspUniform1.exe.config from disk so changes saved in BspUniform take effect immediately.
func (a *Agent) BspConfig() BspConfig {
	return LoadBspConfig(a.bspConfigPath)
}

func (a *Agent) ScanState() ScanState {
	a.mu.RLock()
	defer a.mu.RUnlock()
	cp := a.scan
	cp.Folders = append([]string(nil), a.scan.Folders...)
	cp.Skipped = append([]SkippedFile(nil), a.scan.Skipped...)
	cp.Errors = append([]string(nil), a.scan.Errors...)
	return cp
}

func (a *Agent) LicenseStatus() (rest, stress license.Status) {
	return a.license.GetStatus(license.Rest), a.license.GetStatus(license.Stress)
}

func (a *Agent) SkipLicense() bool { return a.skipLicense }

func (a *Agent) DBPath() string { return a.store.Path() }

func (a *Agent) Counts() (map[string]int, error) { return a.store.Counts() }

func (a *Agent) Recent(limit int) ([]AnalysisRecord, error) { return a.store.Recent(limit) }

func (a *Agent) Retry(id int64) (bool, error) {
	ok, err := a.store.Retry(id)
	if ok {
		a.TriggerScan()
	}
	return ok, err
}

func (a *Agent) TriggerScan() {
	select {
	case a.wake <- struct{}{}:
	default:
	}
}

func (a *Agent) Run(ctx context.Context) {
	ticker := time.NewTicker(a.scanInterval)
	defer ticker.Stop()
	a.Step(ctx)
	for {
		select {
		case <-ctx.Done():
			return
		case <-ticker.C:
			a.Step(ctx)
		case <-a.wake:
			a.Step(ctx)
		}
	}
}

func (a *Agent) Step(ctx context.Context) {
	cfg := a.BspConfig()
	a.checkLowLicense(cfg)
	// Automatically wake no_license items if the user topped up the desktop license.
	if a.skipLicense || a.license.HasAvailableTests(license.Stress) {
		_ = a.store.RetryNoLicense(KindStress)
	}
	if a.skipLicense || a.license.HasAvailableTests(license.Rest) {
		_ = a.store.RetryNoLicense(KindRest)
	}

	a.ScanOnce(ctx, cfg)
	for ctx.Err() == nil {
		rec, err := a.store.NextDue(a.now())
		if err != nil {
			a.log.Printf("next due error: %v", err)
			return
		}
		if rec == nil {
			break
		}
		a.processRecord(ctx, cfg, rec)
	}
	a.checkLowLicense(cfg)
}

func (a *Agent) checkLowLicense(cfg BspConfig) {
	if a.skipLicense || cfg.LicenseLowThreshold <= 0 {
		return
	}
	now := a.now()
	if alreadyNotifiedToday(a.notifyStampPath, now) {
		return
	}
	rest, stress := a.LicenseStatus()
	msg := buildLowLicenseMessage(rest, stress, cfg.LicenseLowThreshold)
	if msg == "" {
		return
	}
	if a.notifyFunc("HyperQ 授权余量提醒", msg) {
		_ = markNotifiedToday(a.notifyStampPath, now)
		a.log.Printf("low-license desktop notification sent: %s", msg)
	}
}

type folderTarget struct {
	path        string
	allowStress bool
	allowRest   bool
}

func (a *Agent) ScanOnce(ctx context.Context, cfg BspConfig) {
	now := a.now()
	state := ScanState{
		LastScanAt: now.Format(time.RFC3339),
	}
	if !cfg.ConfigFound {
		if cfg.ConfigError != "" {
			state.Errors = append(state.Errors, cfg.ConfigError)
		}
		a.setScanState(state)
		return
	}
	if !cfg.StressToolsReady {
		state.Errors = append(state.Errors, fmt.Sprintf("Stress CLI tools not found in: %s", cfg.StressToolDir))
	}
	if !cfg.RestToolsReady {
		state.Errors = append(state.Errors, fmt.Sprintf("Rest CLI tools not found in: %s", cfg.RestToolDir))
	}

	targets := resolveTargets(cfg)

	for _, t := range targets {
		state.Folders = append(state.Folders, t.path)
	}
	if len(targets) == 0 {
		state.Errors = append(state.Errors, "No data folder configured in BspUniform1.exe.config (FilePath).")
		a.setScanState(state)
		return
	}

	seen := make(map[string]struct{})
	for _, target := range targets {
		if ctx.Err() != nil {
			return
		}
		info, err := os.Stat(target.path)
		if err != nil || !info.IsDir() {
			state.Errors = append(state.Errors, fmt.Sprintf("Watch folder unavailable: %s", target.path))
			continue
		}
		justBaselined, err := a.ensureFolderBaselined(ctx, target.path, cfg.ReportOutputDir)
		if err != nil {
			if !errors.Is(err, context.Canceled) {
				state.Errors = append(state.Errors, fmt.Sprintf("Cannot scan %s: %v", target.path, err))
			}
			continue
		}
		if justBaselined {
			continue
		}
		a.walkFolder(ctx, target, cfg, now, seen, &state)
	}

	a.mu.Lock()
	for k := range a.observed {
		if _, ok := seen[k]; !ok {
			delete(a.observed, k)
		}
	}
	a.scan = state
	a.mu.Unlock()
}

func (a *Agent) setScanState(state ScanState) {
	a.mu.Lock()
	a.scan = state
	a.mu.Unlock()
}

func resolveTargets(cfg BspConfig) []folderTarget {
	var targets []folderTarget
	if cfg.StressDataPath != "" && strings.EqualFold(cfg.StressDataPath, cfg.RestDataPath) {
		targets = append(targets, folderTarget{path: cfg.StressDataPath, allowStress: true, allowRest: true})
	} else {
		if cfg.StressDataPath != "" {
			targets = append(targets, folderTarget{path: cfg.StressDataPath, allowStress: true})
		}
		if cfg.RestDataPath != "" {
			targets = append(targets, folderTarget{path: cfg.RestDataPath, allowRest: true})
		}
	}
	return targets
}

func (a *Agent) baselineConfiguredFolders(cfg BspConfig) {
	if !cfg.ConfigFound {
		return
	}
	for _, target := range resolveTargets(cfg) {
		info, err := os.Stat(target.path)
		if err != nil || !info.IsDir() {
			continue
		}
		if _, err := a.ensureFolderBaselined(context.Background(), target.path, cfg.ReportOutputDir); err != nil {
			a.log.Printf("baseline %s: %v", target.path, err)
		}
	}
}

func (a *Agent) ensureFolderBaselined(ctx context.Context, folderPath, reportOutputDir string) (bool, error) {
	canonFolder := canonicalPath(folderPath)
	a.mu.RLock()
	already := a.baselinedFolders[canonFolder]
	a.mu.RUnlock()
	if already {
		return false, nil
	}

	var files []BaselineFile
	walkErr := filepath.WalkDir(folderPath, func(path string, d fs.DirEntry, err error) error {
		if ctx.Err() != nil {
			return ctx.Err()
		}
		if err != nil {
			if path == folderPath {
				return err
			}
			return nil
		}
		if d.IsDir() {
			if path != folderPath && reportOutputDir != "" && strings.EqualFold(filepath.Clean(path), reportOutputDir) {
				return filepath.SkipDir
			}
			return nil
		}
		name := d.Name()
		ext := strings.ToLower(filepath.Ext(name))
		if ext != ".xml" && ext != ".dat" {
			return nil
		}
		if ext == ".xml" && strings.HasSuffix(strings.ToLower(name), "_vis.xml") {
			return nil
		}
		info, err := d.Info()
		if err != nil {
			return nil
		}
		files = append(files, BaselineFile{
			Path:      canonicalPath(path),
			Size:      info.Size(),
			ModTimeNS: info.ModTime().UnixNano(),
		})
		return nil
	})
	if walkErr != nil {
		return false, walkErr
	}

	if err := a.store.SaveFolderBaseline(folderPath, files); err != nil {
		return false, err
	}

	a.mu.Lock()
	a.baselinedFolders[canonFolder] = true
	for _, f := range files {
		a.baselineFiles[f.Path] = f
	}
	a.mu.Unlock()

	a.log.Printf("baselined %d existing recording file(s) in %s (only new files will be analyzed)", len(files), folderPath)
	return true, nil
}

func (a *Agent) isBaselined(path string, size int64, modTime time.Time) bool {
	canon := canonicalPath(path)
	a.mu.RLock()
	bf, ok := a.baselineFiles[canon]
	a.mu.RUnlock()
	return ok && bf.Size == size && bf.ModTimeNS == modTime.UnixNano()
}

func (a *Agent) walkFolder(ctx context.Context, target folderTarget, cfg BspConfig, now time.Time, seen map[string]struct{}, state *ScanState) {
	walkErr := filepath.WalkDir(target.path, func(path string, d fs.DirEntry, err error) error {
		if ctx.Err() != nil {
			return ctx.Err()
		}
		if err != nil {
			if path == target.path {
				return err
			}
			return nil
		}
		if d.IsDir() {
			if path != target.path && cfg.ReportOutputDir != "" && strings.EqualFold(filepath.Clean(path), cfg.ReportOutputDir) {
				return filepath.SkipDir
			}
			return nil
		}
		name := d.Name()
		ext := strings.ToLower(filepath.Ext(name))
		if ext != ".xml" && ext != ".dat" {
			return nil
		}
		lower := strings.ToLower(name)
		if ext == ".xml" {
			if strings.HasSuffix(lower, "_vis.xml") {
				return nil
			}
			if strings.HasPrefix(lower, "new_") && fileExists(filepath.Join(filepath.Dir(path), name[4:])) {
				return nil
			}
			// DAT file first: if a same-name .dat recording exists (arrived earlier or within the 10s wait),
			// cancel/ignore the XML file and let the .dat file be analyzed instead.
			if datPath, ok := hasPriorityDat(path); ok {
				if a.wasObserved(path) {
					a.log.Printf("cancelling pending XML %s in favor of %s", path, datPath)
				}
				return nil
			}
		}

		info, err := d.Info()
		if err != nil {
			return nil
		}
		// Skip raw recording files that already existed on disk before the agent began watching this folder.
		if a.isBaselined(path, info.Size(), info.ModTime()) {
			return nil
		}
		// If a related <name>_bsp file already exists, this recording was already analyzed.
		if fileExists(expectedBspPath(path)) {
			return nil
		}
		if info.Size() <= 0 {
			addSkipped(state, path, name, "Empty file")
			return nil
		}
		if info.Size() > maxXMLBytes {
			addSkipped(state, path, name, "File exceeds 512 MB limit")
			return nil
		}

		seen[path] = struct{}{}
		if !a.isReadyToQueue(path, ext, info.Size(), info.ModTime(), now) {
			return nil
		}

		outcome, kind, companionPath, reason := ClassifyRecording(path)
		switch outcome {
		case ClassifyNotRecording:
			return nil
		case ClassifyWaitingCompanion, ClassifyReadError:
			addSkipped(state, path, name, reason)
			return nil
		}
		if companionPath != "" {
			compInfo, cerr := os.Stat(companionPath)
			if cerr != nil {
				addSkipped(state, path, name, "Waiting for companion file")
				return nil
			}
			seen[companionPath] = struct{}{}
			if !a.isStable(companionPath, compInfo.Size(), compInfo.ModTime(), now) {
				return nil
			}
		}
		if kind == KindStress && !target.allowStress {
			return nil
		}
		if kind == KindRest && !target.allowRest {
			return nil
		}

		// Re-check in case <name>_bsp or a same-name .dat arrived while classifying.
		if fileExists(expectedBspPath(path)) {
			return nil
		}
		if ext == ".xml" {
			if datPath, ok := hasPriorityDat(path); ok {
				a.log.Printf("cancelling pending XML %s in favor of %s", path, datPath)
				return nil
			}
		}

		hash, err := hashFile(path)
		if err != nil {
			addSkipped(state, path, name, "Cannot read file: "+err.Error())
			return nil
		}
		inserted, err := a.store.Register(name, path, hash, info.Size(), kind)
		if err != nil {
			a.log.Printf("register %s: %v", path, err)
			return nil
		}
		if inserted {
			a.log.Printf("queued %s (%s, %d bytes)", path, kind, info.Size())
		}
		return nil
	})
	if walkErr != nil && !errors.Is(walkErr, context.Canceled) {
		state.Errors = append(state.Errors, fmt.Sprintf("Cannot scan %s: %v", target.path, walkErr))
	}
}

func (a *Agent) wasObserved(path string) bool {
	a.mu.RLock()
	_, ok := a.observed[path]
	a.mu.RUnlock()
	return ok
}

func (a *Agent) isReadyToQueue(path, ext string, size int64, modTime, now time.Time) bool {
	a.mu.Lock()
	defer a.mu.Unlock()
	obs, ok := a.observed[path]
	if !ok {
		a.observed[path] = observedFile{
			size:      size,
			modTime:   modTime,
			firstSeen: now,
			stableAt:  now,
		}
		if ext == ".xml" && a.xmlWaitForDat > 0 {
			return false
		}
		return a.stableAfter == 0
	}
	if obs.size != size || !obs.modTime.Equal(modTime) {
		obs.size = size
		obs.modTime = modTime
		obs.stableAt = now
		a.observed[path] = obs
		if ext == ".xml" && now.Sub(obs.firstSeen) < a.xmlWaitForDat {
			return false
		}
		return a.stableAfter == 0
	}
	if now.Sub(obs.stableAt) < a.stableAfter {
		return false
	}
	if ext == ".xml" && now.Sub(obs.firstSeen) < a.xmlWaitForDat {
		return false
	}
	return true
}

func (a *Agent) isStable(path string, size int64, modTime, now time.Time) bool {
	a.mu.Lock()
	defer a.mu.Unlock()
	obs, ok := a.observed[path]
	if !ok || obs.size != size || !obs.modTime.Equal(modTime) {
		a.observed[path] = observedFile{
			size:      size,
			modTime:   modTime,
			firstSeen: now,
			stableAt:  now,
		}
		return a.stableAfter == 0
	}
	return now.Sub(obs.stableAt) >= a.stableAfter
}

func (a *Agent) processRecord(ctx context.Context, cfg BspConfig, rec *AnalysisRecord) {
	if !fileExists(rec.SourcePath) {
		_ = a.store.MarkFailed(rec.ID, StateFailed, rec.TestType, rec.BspPath, "Recording file not found: "+rec.SourcePath)
		return
	}
	if strings.EqualFold(filepath.Ext(rec.SourcePath), ".xml") {
		if datPath, ok := hasPriorityDat(rec.SourcePath); ok {
			a.log.Printf("cancelling queued XML %s in favor of %s", rec.SourcePath, datPath)
			_ = a.store.Delete(rec.ID)
			a.TriggerScan()
			return
		}
	}
	outcome, kind, companionPath, reason := ClassifyRecording(rec.SourcePath)
	if outcome == ClassifyWaitingCompanion || outcome == ClassifyReadError {
		if rec.Attempts < maxLockRetries {
			delay := lockRetryDelay(rec.Attempts)
			a.log.Printf("waiting on %s (attempt %d/%d, retry in %s): %s", rec.SourcePath, rec.Attempts, maxLockRetries, delay, reason)
			_ = a.store.MarkWaiting(rec.ID, reason, a.now().Add(delay))
			return
		}
		_ = a.store.MarkFailed(rec.ID, StateFailed, rec.TestType, rec.BspPath, reason)
		return
	}
	if outcome != ClassifyReady {
		_ = a.store.MarkFailed(rec.ID, StateFailed, rec.TestType, rec.BspPath, "Not a valid ECG recording file.")
		return
	}

	resolvedSID := a.userSID
	if s := license.ResolveTargetSID(a.userSID); s != "" {
		resolvedSID = s
	}

	bspPath, xlsxPath, pdfPath := expectedOutputs(rec.SourcePath, kind, cfg.ReportOutputDir, cfg.SaveExcel)
	summary := rec.Summary

	start := time.Now()
	if !fileExists(bspPath) {
		resSummary, err := a.runner.RunAnalysis(ctx, cfg, kind, rec.SourcePath, bspPath, resolvedSID, a.skipLicense)
		if err != nil {
			if ctx.Err() != nil {
				return
			}
			if errors.Is(err, ErrNoLicense) {
				msg := fmt.Sprintf("No license tests remaining for %s", kind)
				a.log.Printf("%s (%s)", msg, rec.SourcePath)
				_ = a.store.MarkFailed(rec.ID, StateNoLicense, string(kind), "", msg)
				return
			}
			if rec.Attempts < maxLockRetries && isTransientFileConflict(err, rec.SourcePath, companionPath) {
				delay := lockRetryDelay(rec.Attempts)
				a.log.Printf("analysis hit file-in-use conflict for %s (attempt %d/%d, retry in %s): %v",
					rec.SourcePath, rec.Attempts, maxLockRetries, delay, err)
				_ = a.store.MarkWaiting(rec.ID, "File temporarily in use, retrying: "+err.Error(), a.now().Add(delay))
				return
			}
			a.log.Printf("analysis failed for %s: %v", rec.SourcePath, err)
			_ = a.store.MarkFailed(rec.ID, StateFailed, string(kind), "", err.Error())
			return
		}
		summary = resSummary
	}

	_ = a.store.SetState(rec.ID, StateReporting, bspPath, summary)

	needReport := !fileExists(pdfPath) || (cfg.SaveExcel && !fileExists(xlsxPath))
	if needReport {
		if err := a.runner.RunReport(ctx, cfg, kind, bspPath, xlsxPath, pdfPath, resolvedSID); err != nil {
			if ctx.Err() != nil {
				return
			}
			if rec.Attempts < maxLockRetries && isTransientFileConflict(err, rec.SourcePath, bspPath, xlsxPath, pdfPath) {
				delay := lockRetryDelay(rec.Attempts)
				a.log.Printf("report hit file-in-use conflict for %s (attempt %d/%d, retry in %s): %v",
					bspPath, rec.Attempts, maxLockRetries, delay, err)
				_ = a.store.MarkWaiting(rec.ID, "File temporarily in use, retrying: "+err.Error(), a.now().Add(delay))
				return
			}
			a.log.Printf("report failed for %s: %v", bspPath, err)
			_ = a.store.MarkFailed(rec.ID, StateFailed, string(kind), bspPath, err.Error())
			return
		}
	}

	elapsed := time.Since(start).Round(10 * time.Millisecond)
	a.log.Printf("completed %s (%s) in %s -> bsp=%s, pdf=%s", rec.FileName, kind, elapsed, bspPath, pdfPath)
	_ = a.store.MarkSucceeded(rec.ID, string(kind), bspPath, xlsxPath, pdfPath, summary)
}

func expectedBspPath(xmlPath string) string {
	dir := filepath.Dir(xmlPath)
	stem := strings.TrimSuffix(filepath.Base(xmlPath), filepath.Ext(xmlPath))
	return filepath.Join(dir, stem+"_bsp")
}

func expectedOutputs(xmlPath string, kind TestKind, reportOutputDir string, saveExcel bool) (bspPath, xlsxPath, pdfPath string) {
	dir := filepath.Dir(xmlPath)
	stem := strings.TrimSuffix(filepath.Base(xmlPath), filepath.Ext(xmlPath))
	bspPath = expectedBspPath(xmlPath)

	outDir := dir
	if reportOutputDir != "" {
		outDir = reportOutputDir
	}
	suffix := "-R"
	if kind == KindStress {
		suffix = "-S"
	}
	if saveExcel {
		xlsxPath = filepath.Join(outDir, stem+suffix+".xlsx")
	}
	pdfPath = filepath.Join(outDir, stem+suffix+".pdf")
	return bspPath, xlsxPath, pdfPath
}

func addSkipped(state *ScanState, path, name, reason string) {
	if len(state.Skipped) < 50 {
		state.Skipped = append(state.Skipped, SkippedFile{Path: path, Name: name, Reason: reason})
	}
}

func hashFile(path string) (string, error) {
	f, err := openSharedRead(path)
	if err != nil {
		return "", err
	}
	defer f.Close()
	h := sha256.New()
	if _, err := io.Copy(h, f); err != nil {
		return "", err
	}
	return hex.EncodeToString(h.Sum(nil)), nil
}

func lockRetryDelay(attempts int) time.Duration {
	delay := 10 * time.Second
	for i := 1; i < attempts && delay < 2*time.Minute; i++ {
		delay *= 2
	}
	if delay > 2*time.Minute {
		return 2 * time.Minute
	}
	return delay
}

func isTransientFileConflict(err error, paths ...string) bool {
	if err == nil {
		return false
	}
	if isPlatformSharingError(err) {
		return true
	}
	lower := strings.ToLower(err.Error())
	for _, marker := range []string{
		"being used by another process",
		"cannot access the file",
		"sharing violation",
		"lock violation",
		"process cannot access",
		"file is locked",
		"temporarily in use",
		"另一个程序正在使用",
		"进程无法访问",
	} {
		if strings.Contains(lower, marker) {
			return true
		}
	}
	for _, p := range paths {
		if p == "" || !fileExists(p) {
			continue
		}
		f, oerr := openSharedRead(p)
		if oerr != nil {
			return true
		}
		_ = f.Close()
	}
	return false
}
