package agent

import (
	"bytes"
	"context"
	"errors"
	"io/fs"
	"log"
	"os"
	"path/filepath"
	"sort"
	"strings"
	"sync"
	"time"
)

// Agent watches the configured folders and uploads stable, correctly named recordings.
type Agent struct {
	Store     *Store
	Client    *Client
	Log       *log.Logger
	TempDir   string           // Where ZIPs and staged PDFs are written before upload.
	StableFor time.Duration    // How long a file's size and modification time must stay unchanged.
	Interval  time.Duration    // Time between scans.
	Now       func() time.Time // Replaceable in tests.

	mu           sync.Mutex
	observed     map[string]observation
	skipped      []Skipped
	skippedTotal int
	lastScan     time.Time
	problems     map[string]string // Folder -> error from the latest scan.
	wake         chan struct{}
}

type observation struct {
	size         int64
	modTime      time.Time
	since        time.Time
	today        bool // Saved on the day the agent first saw this version.
	checked      bool // For older files: whether the database was consulted.
	recorded     bool
	edanFileName string // Cached parsed filename for older Edan .dat files.
	edanSHA      string // Cached SHA-256 for older Edan .dat files.
	skipReason   string // Cached permanent skip reason for older Edan .dat files.
}

// Skipped is a recording-like file the agent will not upload, with the reason.
type Skipped struct {
	Path           string `json:"path"`
	FileName       string `json:"fileName"`
	Reason         string `json:"reason"`
	CanForceUpload bool   `json:"canForceUpload,omitempty"`
}

// ScanState summarizes the latest scan for the web UI.
type ScanState struct {
	LastScan     *time.Time        `json:"lastScan"`
	Problems     map[string]string `json:"problems"`
	Skipped      []Skipped         `json:"skipped"`
	SkippedTotal int               `json:"skippedTotal"`
}

// Messages for files that are skipped or cannot be sent. They are fixed so the UI can translate them.
const (
	reasonName      = "The name must be patientName-yyyyMMdd-HHmmss-age岁-gender or patientName-yyyyMMdd-HHmmss-gender-age岁, ending in .xml, .dat, or .pdf and using 男 or 女."
	reasonEmpty     = "The file is empty."
	reasonPDFSize   = "PDF exceeds 200 MB."
	reasonXMLSize   = "Expanded ZIP exceeds the size limit."
	reasonNotPDF     = "The file is not a PDF."
	reasonOld        = "The file was saved before today; only files saved today are uploaded."
	messageMissing   = "The file was moved or deleted before it was uploaded."
	folderMissing    = "The folder does not exist or cannot be read by the agent's account."
	maxSkippedShown  = 200
	edanDatWatchDays = 7
)

var (
	errAlreadyUploaded         = errors.New("The file has already been uploaded.")
	errForceUploadOutsideWatch = errors.New("The file is not in a configured watch folder.")
	errForceUploadNotFound     = errors.New("The file does not exist or cannot be read.")
	errForceUploadUnsupported  = errors.New("The file type is not supported for upload.")
)

func New(store *Store, client *Client, logger *log.Logger, tempDir string) *Agent {
	return &Agent{Store: store, Client: client, Log: logger, TempDir: tempDir, StableFor: 10 * time.Second,
		Interval: 5 * time.Second, Now: time.Now, observed: map[string]observation{}, wake: make(chan struct{}, 1)}
}

// Wake runs a scan and upload pass soon, for example after settings change.
func (a *Agent) Wake() {
	select {
	case a.wake <- struct{}{}:
	default:
	}
}

// Run scans and uploads until ctx is canceled.
func (a *Agent) Run(ctx context.Context) error {
	if err := os.MkdirAll(a.TempDir, 0o700); err != nil {
		return err
	}
	if err := a.Store.RecoverInterrupted(ctx, a.Now()); err != nil {
		return err
	}
	ticker := time.NewTicker(a.Interval)
	defer ticker.Stop()
	for {
		a.Pass(ctx)
		select {
		case <-ctx.Done():
			return nil
		case <-ticker.C:
		case <-a.wake:
		}
	}
}

// Pass runs one scan followed by the uploads that are due.
func (a *Agent) Pass(ctx context.Context) {
	settings, err := a.Store.Settings(ctx)
	if err != nil {
		a.Log.Printf("read settings: %v", err)
		return
	}
	a.Scan(ctx, settings)
	if settings.Ready() {
		a.UploadDue(ctx, settings)
	}
}

// Scan records files whose name is valid and whose size has stopped changing.
func (a *Agent) Scan(ctx context.Context, settings Settings) {
	now := a.Now()
	a.pruneOldCopiedEdan(ctx, now)
	present := map[string]bool{}
	problems := map[string]string{}
	var skipped []Skipped
	if edanRoot := settings.EdanDatFolder(); edanRoot != "" {
		if info, err := os.Stat(edanRoot); err != nil || !info.IsDir() {
			problems[edanRoot] = folderMissing
		} else if settings.Folder1 == "" {
			problems[edanRoot] = errEdanNeedsRawFolder.Error()
		} else if info1, err := os.Stat(settings.Folder1); err != nil || !info1.IsDir() {
			problems[settings.Folder1] = folderMissing
		} else {
			filepath.WalkDir(edanRoot, func(path string, entry fs.DirEntry, err error) error {
				if ctx.Err() != nil {
					return ctx.Err()
				}
				if err != nil {
					return nil
				}
				if entry.IsDir() {
					if path != edanRoot {
						if !settings.Folder5IncludeSubfolders || !edanDateDirInWindow(edanRoot, path, now) {
							return filepath.SkipDir
						}
					}
					return nil
				}
				if !entry.Type().IsRegular() || strings.ToLower(filepath.Ext(path)) != ".dat" {
					return nil
				}
				present[path] = true
				if reason, canForce := a.considerEdanDat(ctx, path, entry, edanRoot, settings.Folder1, now); reason != "" {
					skipped = append(skipped, Skipped{Path: path, FileName: entry.Name(), Reason: reason, CanForceUpload: canForce})
				}
				return nil
			})
		}
	}
	for _, root := range settings.Folders() {
		if info, err := os.Stat(root); err != nil || !info.IsDir() {
			problems[root] = folderMissing
			continue
		}
		filepath.WalkDir(root, func(path string, entry fs.DirEntry, err error) error {
			if ctx.Err() != nil {
				return ctx.Err()
			}
			if err != nil {
				return nil // Unreadable subfolders are skipped; the next scan tries again.
			}
			if entry.IsDir() {
				if path != root && !settings.IncludeSubfolders {
					return filepath.SkipDir
				}
				return nil
			}
			extension := strings.ToLower(filepath.Ext(path))
			if !entry.Type().IsRegular() || !settings.AcceptsStandardExt(extension) {
				return nil
			}
			present[path] = true
			if reason := a.consider(ctx, path, entry, now); reason != "" {
				skipped = append(skipped, Skipped{Path: path, FileName: entry.Name(), Reason: reason, CanForceUpload: reason == reasonOld})
			}
			return nil
		})
	}
	if cctRoot := settings.CCTFolder(); cctRoot != "" {
		if info, err := os.Stat(cctRoot); err != nil || !info.IsDir() {
			problems[cctRoot] = folderMissing
		} else {
			filepath.WalkDir(cctRoot, func(path string, entry fs.DirEntry, err error) error {
				if ctx.Err() != nil {
					return ctx.Err()
				}
				if err != nil {
					return nil
				}
				if entry.IsDir() {
					if path != cctRoot && !settings.IncludeSubfolders {
						return filepath.SkipDir
					}
					return nil
				}
				if !entry.Type().IsRegular() || strings.ToLower(filepath.Ext(path)) != ".xls" {
					return nil
				}
				if strings.HasPrefix(entry.Name(), "~$") {
					return nil
				}
				present[path] = true
				if reason := a.considerCCT(ctx, path, entry, now, present); reason != "" {
					skipped = append(skipped, Skipped{Path: path, FileName: entry.Name(), Reason: reason, CanForceUpload: reason == reasonOld})
				}
				return nil
			})
		}
	}
	if szyRoot := settings.SZYFolder(); szyRoot != "" {
		if info, err := os.Stat(szyRoot); err != nil || !info.IsDir() {
			problems[szyRoot] = folderMissing
		} else {
			filepath.WalkDir(szyRoot, func(path string, entry fs.DirEntry, err error) error {
				if ctx.Err() != nil {
					return ctx.Err()
				}
				if err != nil {
					return nil
				}
				if entry.IsDir() {
					if path != szyRoot && !settings.IncludeSubfolders {
						return filepath.SkipDir
					}
					return nil
				}
				if !entry.Type().IsRegular() || strings.ToLower(filepath.Ext(path)) != ".pdf" {
					return nil
				}
				present[path] = true
				if reason := a.considerSZY(ctx, path, entry, now, present); reason != "" {
					skipped = append(skipped, Skipped{Path: path, FileName: entry.Name(), Reason: reason, CanForceUpload: reason == reasonOld})
				}
				return nil
			})
		}
	}
	sort.Slice(skipped, func(i, j int) bool { return skipped[i].Path < skipped[j].Path })
	total := len(skipped)
	if len(skipped) > maxSkippedShown {
		skipped = skipped[:maxSkippedShown]
	}
	a.mu.Lock()
	for path := range a.observed {
		if !present[path] {
			delete(a.observed, path)
		}
	}
	a.skipped, a.skippedTotal, a.problems, a.lastScan = skipped, total, problems, now
	a.mu.Unlock()
}

// consider handles one candidate file and returns a reason when it will never be uploaded as it is.
func (a *Agent) consider(ctx context.Context, path string, entry fs.DirEntry, now time.Time) string {
	recording, err := ParseFileName(entry.Name())
	if err != nil {
		return reasonName
	}
	info, err := entry.Info()
	if err != nil {
		return ""
	}
	switch {
	case info.Size() == 0:
		return reasonEmpty
	case recording.Kind == KindPDF && info.Size() > maxUploadBytes:
		return reasonPDFSize
	case (recording.Kind == KindXML || recording.Kind == KindDAT) && info.Size() > maxExpandedBytes:
		return reasonXMLSize
	}
	a.mu.Lock()
	current, known := a.observed[path]
	changed := !known || current.size != info.Size() || !current.modTime.Equal(info.ModTime())
	if changed {
		// New or still changing: wait until it stays the same for StableFor. Whether it was saved today
		// is decided now, so a file saved just before midnight still qualifies once it settles.
		current = observation{size: info.Size(), modTime: info.ModTime(), since: now, today: sameDay(savedTime(info), now)}
		a.observed[path] = current
	}
	a.mu.Unlock()
	if current.recorded {
		return ""
	}
	if !current.today {
		return a.older(ctx, path, info, current, now)
	}
	if changed || now.Sub(current.since) < a.StableFor {
		return ""
	}
	seen, err := a.Store.Seen(ctx, path, info.Size(), info.ModTime(), now)
	if err != nil {
		a.Log.Printf("check %s: %v", path, err)
		return ""
	}
	if !seen {
		sha, head, err := hashFile(path)
		if err != nil {
			return "" // Usually still locked by the program writing it.
		}
		if recording.Kind == KindPDF && !bytes.HasPrefix(head, []byte("%PDF-")) {
			return reasonNotPDF
		}
		if err := a.Store.Record(ctx, recording.Kind, entry.Name(), sha, path, info.Size(), info.ModTime(), now); err != nil {
			a.Log.Printf("record %s: %v", path, err)
			return ""
		}
		a.Log.Printf("found %s (%d bytes)", path, info.Size())
	}
	a.mu.Lock()
	current.recorded = true
	a.observed[path] = current
	a.mu.Unlock()
	return ""
}

// considerCCT handles one .xls candidate in the CCT folder: waits until stable, parses 经脉图, renames on disk, and records it.
func (a *Agent) considerCCT(ctx context.Context, path string, entry fs.DirEntry, now time.Time, present map[string]bool) string {
	info, err := entry.Info()
	if err != nil {
		return ""
	}
	switch {
	case info.Size() == 0:
		return reasonEmpty
	case info.Size() > maxUploadBytes:
		return errXLSSize.Error()
	}
	a.mu.Lock()
	current, known := a.observed[path]
	changed := !known || current.size != info.Size() || !current.modTime.Equal(info.ModTime())
	if changed {
		current = observation{size: info.Size(), modTime: info.ModTime(), since: now, today: sameDay(savedTime(info), now)}
		a.observed[path] = current
	}
	a.mu.Unlock()
	if current.recorded {
		return ""
	}
	if !current.today {
		return a.older(ctx, path, info, current, now)
	}
	if changed || now.Sub(current.since) < a.StableFor {
		return ""
	}
	seen, err := a.Store.Seen(ctx, path, info.Size(), info.ModTime(), now)
	if err != nil {
		a.Log.Printf("check %s: %v", path, err)
		return ""
	}
	if seen {
		a.mu.Lock()
		current.recorded = true
		a.observed[path] = current
		a.mu.Unlock()
		return ""
	}
	// Copy to a temp file before hashing/parsing so the original Excel file is only read once
	// and can be processed even while open in Excel.
	tmpPath, sha, head, copiedSize, err := copyToTemp(path, a.TempDir, "cct-*.xls", maxUploadBytes)
	if err != nil {
		return "" // Usually still locked by the program writing it.
	}
	defer os.Remove(tmpPath)
	if copiedSize == 0 {
		return reasonEmpty
	}
	if copiedSize > maxUploadBytes {
		return errXLSSize.Error()
	}
	if !hasOLE2Header(head) {
		return errNotXLS.Error()
	}
	cct, err := ParseCCTFile(tmpPath)
	if err != nil {
		if errors.Is(err, errNotXLS) || errors.Is(err, errXLSSize) ||
			errors.Is(err, errMissingCCTSheet) || errors.Is(err, errMissingCCTInfo) {
			return err.Error()
		}
		return "" // Retry on next scan if temporarily unreadable.
	}
	finalPath, finalName, finalInfo := path, entry.Name(), info
	targetPath := filepath.Join(filepath.Dir(path), cct.FileName)
	if finalName != cct.FileName {
		if !strings.EqualFold(finalName, cct.FileName) {
			if _, statErr := os.Stat(targetPath); statErr == nil {
				existingSHA, _, hashErr := hashFile(targetPath)
				if hashErr != nil {
					return ""
				}
				if existingSHA != sha {
					return errCCTNameConflict.Error()
				}
			}
		}
		if err := os.Rename(path, targetPath); err != nil {
			// If the user has the Excel file open, Windows prevents renaming it.
			// Still record and upload using the parsed CCT filename from the original path.
			a.Log.Printf("rename %s -> %s: %v (uploading without renaming)", path, targetPath, err)
			finalName = cct.FileName
		} else {
			if renamedInfo, err := os.Stat(targetPath); err == nil {
				finalInfo = renamedInfo
			}
			finalPath = targetPath
			finalName = cct.FileName
			present[finalPath] = true
			a.Log.Printf("renamed CCT file %s -> %s", path, finalPath)
		}
	}
	if err := a.Store.Record(ctx, KindCCT, finalName, sha, finalPath, finalInfo.Size(), finalInfo.ModTime(), now); err != nil {
		a.Log.Printf("record %s: %v", finalPath, err)
		return ""
	}
	a.Log.Printf("found %s (%d bytes)", finalPath, finalInfo.Size())
	a.mu.Lock()
	if finalPath != path {
		delete(a.observed, path)
	}
	a.observed[finalPath] = observation{size: finalInfo.Size(), modTime: finalInfo.ModTime(), since: current.since, today: true, recorded: true}
	a.mu.Unlock()
	return ""
}

// considerSZY handles one .pdf candidate in the SZY folder: waits until stable, parses page 1 text, renames on disk, and records it.
func (a *Agent) considerSZY(ctx context.Context, path string, entry fs.DirEntry, now time.Time, present map[string]bool) string {
	info, err := entry.Info()
	if err != nil {
		return ""
	}
	switch {
	case info.Size() == 0:
		return reasonEmpty
	case info.Size() > maxUploadBytes:
		return errSZYSize.Error()
	}
	a.mu.Lock()
	current, known := a.observed[path]
	changed := !known || current.size != info.Size() || !current.modTime.Equal(info.ModTime())
	if changed {
		current = observation{size: info.Size(), modTime: info.ModTime(), since: now, today: sameDay(savedTime(info), now)}
		a.observed[path] = current
	}
	a.mu.Unlock()
	if current.recorded {
		return ""
	}
	if !current.today {
		return a.older(ctx, path, info, current, now)
	}
	if changed || now.Sub(current.since) < a.StableFor {
		return ""
	}
	seen, err := a.Store.Seen(ctx, path, info.Size(), info.ModTime(), now)
	if err != nil {
		a.Log.Printf("check %s: %v", path, err)
		return ""
	}
	if seen {
		a.mu.Lock()
		current.recorded = true
		a.observed[path] = current
		a.mu.Unlock()
		return ""
	}
	sha, head, err := hashFile(path)
	if err != nil {
		return "" // Usually still locked by the program writing it.
	}
	if !bytes.HasPrefix(head, []byte("%PDF-")) {
		return reasonNotPDF
	}
	szy, err := ParseSZYFile(path)
	if err != nil {
		if errors.Is(err, errSZYSize) || errors.Is(err, errMissingSZYInfo) || err.Error() == reasonNotPDF || err.Error() == reasonEmpty {
			return err.Error()
		}
		return "" // Retry on next scan if temporarily unreadable.
	}
	finalPath, finalName, finalInfo := path, entry.Name(), info
	targetPath := filepath.Join(filepath.Dir(path), szy.FileName)
	if finalName != szy.FileName {
		if !strings.EqualFold(finalName, szy.FileName) {
			if _, statErr := os.Stat(targetPath); statErr == nil {
				existingSHA, _, hashErr := hashFile(targetPath)
				if hashErr != nil {
					return ""
				}
				if existingSHA != sha {
					return errSZYNameConflict.Error()
				}
			}
		}
		if err := os.Rename(path, targetPath); err != nil {
			a.Log.Printf("rename %s -> %s: %v", path, targetPath, err)
			return ""
		}
		if renamedInfo, err := os.Stat(targetPath); err == nil {
			finalInfo = renamedInfo
		}
		finalPath = targetPath
		finalName = szy.FileName
		present[finalPath] = true
		a.Log.Printf("renamed SZY file %s -> %s", path, finalPath)
	}
	if err := a.Store.Record(ctx, KindSZY, finalName, sha, finalPath, finalInfo.Size(), finalInfo.ModTime(), now); err != nil {
		a.Log.Printf("record %s: %v", finalPath, err)
		return ""
	}
	a.Log.Printf("found %s (%d bytes)", finalPath, finalInfo.Size())
	a.mu.Lock()
	if finalPath != path {
		delete(a.observed, path)
	}
	a.observed[finalPath] = observation{size: finalInfo.Size(), modTime: finalInfo.ModTime(), since: current.since, today: true, recorded: true}
	a.mu.Unlock()
	return ""
}

// considerEdanDat handles one raw Edan .dat candidate in the Edan DAT folder:
// files from the current day wait until stable, parse patient/exam metadata, and are copied into targetDir
// (Raw ECG File) renamed as <patientName>-<yyyyMMdd>-<HHmmss>-<age>岁-<gender>.dat.
// Files from earlier days within the watched window are not auto-uploaded; if not already recorded,
// they are reported under skipped with CanForceUpload=true so the user can trigger an upload manually.
func (a *Agent) considerEdanDat(ctx context.Context, path string, entry fs.DirEntry, edanRoot, targetDir string, now time.Time) (string, bool) {
	info, err := entry.Info()
	if err != nil {
		return "", false
	}
	switch {
	case info.Size() == 0:
		return reasonEmpty, false
	case info.Size() > maxExpandedBytes:
		return errEdanDatSize.Error(), false
	}
	a.mu.Lock()
	current, known := a.observed[path]
	changed := !known || current.size != info.Size() || !current.modTime.Equal(info.ModTime())
	if changed {
		current = observation{
			size:    info.Size(),
			modTime: info.ModTime(),
			since:   now,
			today:   isEdanDatCurrentDay(edanRoot, path, info, now),
		}
		a.observed[path] = current
	}
	a.mu.Unlock()
	if current.recorded {
		return "", false
	}
	if !current.today {
		if !current.checked {
			sha, _, err := hashFile(path)
			if err != nil {
				return "", false // Usually still locked by the program writing it.
			}
			edan, err := ParseEdanDatFile(path)
			if err != nil {
				if errors.Is(err, errNotEdanDat) || errors.Is(err, errEdanDatSize) ||
					errors.Is(err, errMissingEdanDatInfo) || err.Error() == reasonEmpty {
					current.checked = true
					current.skipReason = err.Error()
					a.mu.Lock()
					a.observed[path] = current
					a.mu.Unlock()
					return current.skipReason, false
				}
				return "", false // Retry on next scan if temporarily unreadable.
			}
			current.checked = true
			current.edanFileName = edan.FileName
			current.edanSHA = sha
			a.mu.Lock()
			a.observed[path] = current
			a.mu.Unlock()
		}
		if current.skipReason != "" {
			return current.skipReason, false
		}
		_, exists, err := a.Store.UploadStatus(ctx, current.edanFileName, current.edanSHA)
		if err != nil {
			a.Log.Printf("check Edan upload %s: %v", current.edanFileName, err)
			return "", false
		}
		if exists {
			a.mu.Lock()
			current.recorded = true
			a.observed[path] = current
			a.mu.Unlock()
			return "", false
		}
		return reasonOld, true
	}
	if changed || now.Sub(current.since) < a.StableFor {
		return "", false
	}
	sha, _, err := hashFile(path)
	if err != nil {
		return "", false // Usually still locked by the program writing it.
	}
	edan, err := ParseEdanDatFile(path)
	if err != nil {
		if errors.Is(err, errNotEdanDat) || errors.Is(err, errEdanDatSize) ||
			errors.Is(err, errMissingEdanDatInfo) || err.Error() == reasonEmpty {
			return err.Error(), false
		}
		return "", false // Retry on next scan if temporarily unreadable.
	}
	status, exists, err := a.Store.UploadStatus(ctx, edan.FileName, sha)
	if err != nil {
		a.Log.Printf("check Edan upload %s: %v", edan.FileName, err)
		return "", false
	}
	if exists && status == StatusUploaded {
		a.mu.Lock()
		current.recorded = true
		a.observed[path] = current
		a.mu.Unlock()
		return "", false
	}
	targetPath := filepath.Join(targetDir, edan.FileName)
	if !strings.EqualFold(filepath.Clean(path), filepath.Clean(targetPath)) {
		if _, statErr := os.Stat(targetPath); statErr == nil {
			existingSHA, _, hashErr := hashFile(targetPath)
			if hashErr != nil {
				return "", false
			}
			if existingSHA != sha {
				return errEdanDatNameConflict.Error(), false
			}
		} else {
			if err := copyFileAtomic(path, targetPath, sha); err != nil {
				if errors.Is(err, errChanged) {
					return "", false
				}
				a.Log.Printf("copy Edan .dat %s -> %s: %v", path, targetPath, err)
				return "", false
			}
			if err := a.Store.MarkCopiedEdan(ctx, targetPath, sha); err != nil {
				a.Log.Printf("mark copied Edan .dat %s: %v", targetPath, err)
			}
			a.Log.Printf("copied Edan .dat file %s -> %s", path, targetPath)
		}
	}
	a.mu.Lock()
	current.recorded = true
	a.observed[path] = current
	a.mu.Unlock()
	return "", false
}

// older handles a file saved before today. It is skipped, unless this version was recorded on the day it
// was saved: then it is not reported, and it is still uploaded if that has not happened yet.
func (a *Agent) older(ctx context.Context, path string, info fs.FileInfo, current observation, now time.Time) string {
	if !current.checked {
		seen, err := a.Store.Seen(ctx, path, info.Size(), info.ModTime(), now)
		if err != nil {
			a.Log.Printf("check %s: %v", path, err)
			return ""
		}
		current.checked, current.recorded = true, seen
		a.mu.Lock()
		a.observed[path] = current
		a.mu.Unlock()
	}
	if current.recorded {
		return ""
	}
	return reasonOld
}

// sameDay compares calendar dates in the computer's time zone.
func sameDay(first, second time.Time) bool {
	y1, m1, d1 := first.Local().Date()
	y2, m2, d2 := second.Local().Date()
	return y1 == y2 && m1 == m2 && d1 == d2
}

func localDate(t time.Time) time.Time {
	lt := t.Local()
	y, m, d := lt.Date()
	return time.Date(y, m, d, 0, 0, 0, 0, lt.Location())
}

// withinRecentDays reports whether saved falls on today or within the previous (days-1) calendar days.
func withinRecentDays(saved, now time.Time, days int) bool {
	if days <= 1 {
		return sameDay(saved, now)
	}
	today := localDate(now)
	windowStart := today.AddDate(0, 0, -(days - 1))
	savedDay := localDate(saved)
	return !savedDay.Before(windowStart) && !savedDay.After(today)
}

// edanDateDirDate extracts the YYYY\MM\DD calendar date from a subfolder under root, if it matches.
func edanDateDirDate(root, dirPath string) (time.Time, bool) {
	rel, err := filepath.Rel(root, dirPath)
	if err != nil || rel == "." || strings.HasPrefix(rel, "..") {
		return time.Time{}, false
	}
	parts := strings.Split(rel, string(filepath.Separator))
	if len(parts) < 3 {
		return time.Time{}, false
	}
	year, ok := parseDigits(parts[0], 4, 4, 1900, 9999)
	if !ok {
		return time.Time{}, false
	}
	month, ok := parseDigits(parts[1], 1, 2, 1, 12)
	if !ok {
		return time.Time{}, false
	}
	day, ok := parseDigits(parts[2], 1, 2, 1, 31)
	if !ok {
		return time.Time{}, false
	}
	dirDate := time.Date(year, time.Month(month), day, 0, 0, 0, 0, time.Local)
	if dirDate.Year() != year || int(dirDate.Month()) != month || dirDate.Day() != day {
		return time.Time{}, false
	}
	return dirDate, true
}

// isEdanDatCurrentDay reports whether a raw Edan .dat file belongs to today.
// Files saved before today, or located inside an earlier YYYY\MM\DD subfolder, return false.
func isEdanDatCurrentDay(edanRoot, path string, info fs.FileInfo, now time.Time) bool {
	if !sameDay(savedTime(info), now) {
		return false
	}
	if dirDate, ok := edanDateDirDate(edanRoot, filepath.Dir(path)); ok {
		return sameDay(dirDate, now)
	}
	return true
}

// edanDateDirInWindow prunes YYYY / YYYY\MM / YYYY\MM\DD subfolders outside [today-6d, today].
// Non-date subfolders are not pruned so flat or custom subfolder layouts continue to work.
func edanDateDirInWindow(root, dirPath string, now time.Time) bool {
	rel, err := filepath.Rel(root, dirPath)
	if err != nil || rel == "." || strings.HasPrefix(rel, "..") {
		return true
	}
	parts := strings.Split(rel, string(filepath.Separator))
	year, ok := parseDigits(parts[0], 4, 4, 1900, 9999)
	if !ok {
		return true
	}
	today := localDate(now)
	loc := today.Location()
	windowStart := today.AddDate(0, 0, -(edanDatWatchDays - 1))
	if len(parts) == 1 {
		rangeStart := time.Date(year, time.January, 1, 0, 0, 0, 0, loc)
		rangeEnd := time.Date(year, time.December, 31, 0, 0, 0, 0, loc)
		return !rangeEnd.Before(windowStart) && !rangeStart.After(today)
	}
	month, ok := parseDigits(parts[1], 1, 2, 1, 12)
	if !ok {
		return true
	}
	if len(parts) == 2 {
		rangeStart := time.Date(year, time.Month(month), 1, 0, 0, 0, 0, loc)
		rangeEnd := time.Date(year, time.Month(month)+1, 0, 0, 0, 0, 0, loc)
		return !rangeEnd.Before(windowStart) && !rangeStart.After(today)
	}
	day, ok := parseDigits(parts[2], 1, 2, 1, 31)
	if !ok {
		return true
	}
	dirDate := time.Date(year, time.Month(month), day, 0, 0, 0, 0, loc)
	if dirDate.Year() != year || int(dirDate.Month()) != month || dirDate.Day() != day {
		return true
	}
	return !dirDate.Before(windowStart) && !dirDate.After(today)
}

func parseDigits(s string, minLen, maxLen, minVal, maxVal int) (int, bool) {
	if len(s) < minLen || len(s) > maxLen {
		return 0, false
	}
	value := 0
	for i := 0; i < len(s); i++ {
		if s[i] < '0' || s[i] > '9' {
			return 0, false
		}
		value = value*10 + int(s[i]-'0')
	}
	if value < minVal || value > maxVal {
		return 0, false
	}
	return value, true
}

// UploadDue sends every upload whose next attempt time has passed.
func (a *Agent) UploadDue(ctx context.Context, settings Settings) {
	for ctx.Err() == nil {
		due, err := a.Store.Due(ctx, a.Now(), 20)
		if err != nil {
			a.Log.Printf("list due uploads: %v", err)
			return
		}
		if len(due) == 0 {
			return
		}
		for _, upload := range due {
			if ctx.Err() != nil {
				return
			}
			a.uploadOne(ctx, settings, upload)
		}
	}
}

func (a *Agent) uploadOne(ctx context.Context, settings Settings, upload Upload) {
	now := a.Now()
	if err := a.Store.StartAttempt(ctx, upload.ID, settings, now); err != nil {
		a.Log.Printf("start upload %d: %v", upload.ID, err)
		return
	}
	outcome := a.attempt(ctx, settings, upload, now)
	if ctx.Err() != nil {
		return // Shutting down: RecoverInterrupted makes it due again at the next start.
	}
	if err := a.Store.Finish(ctx, upload.ID, outcome, a.Now()); err != nil {
		a.Log.Printf("record upload %d: %v", upload.ID, err)
		return
	}
	if outcome.Status == StatusUploaded {
		a.Log.Printf("uploaded %s (exam %s)", upload.FileName, outcome.ExamID)
	} else if outcome.Status != StatusWaiting {
		a.Log.Printf("upload of %s: %s: %s", upload.FileName, outcome.Status, outcome.Message)
	}
}

// pruneOldCopiedEdan removes copied Edan .dat files from the watch folder once they have been
// uploaded and were generated at least edanDatWatchDays (7) calendar days ago.
func (a *Agent) pruneOldCopiedEdan(ctx context.Context, now time.Time) {
	entries, err := a.Store.ListCopiedEdan(ctx)
	if err != nil {
		a.Log.Printf("list copied Edan .dat files: %v", err)
		return
	}
	for _, entry := range entries {
		if ctx.Err() != nil {
			return
		}
		info, err := os.Stat(entry.Path)
		if err != nil {
			if errors.Is(err, fs.ErrNotExist) {
				_ = a.Store.DeleteCopiedEdan(ctx, entry.Path)
			}
			continue
		}
		if withinRecentDays(savedTime(info), now, edanDatWatchDays) {
			continue
		}
		status, exists, err := a.Store.UploadStatus(ctx, filepath.Base(entry.Path), entry.SHA256)
		if err != nil {
			a.Log.Printf("check copied Edan .dat upload status %s: %v", entry.Path, err)
			continue
		}
		if !exists || status != StatusUploaded {
			continue
		}
		currentSHA, _, err := hashFile(entry.Path)
		if err != nil {
			if errors.Is(err, fs.ErrNotExist) {
				_ = a.Store.DeleteCopiedEdan(ctx, entry.Path)
			} else {
				a.Log.Printf("verify copied Edan .dat before removal %s: %v", entry.Path, err)
			}
			continue
		}
		if currentSHA != entry.SHA256 {
			_ = a.Store.DeleteCopiedEdan(ctx, entry.Path)
			continue
		}
		if err := os.Remove(entry.Path); err != nil && !errors.Is(err, fs.ErrNotExist) {
			a.Log.Printf("remove old copied Edan .dat %s: %v", entry.Path, err)
			continue
		}
		if err := a.Store.DeleteCopiedEdan(ctx, entry.Path); err != nil {
			a.Log.Printf("clear copied Edan .dat record %s: %v", entry.Path, err)
		}
		a.Log.Printf("removed copied Edan .dat older than %d days: %s", edanDatWatchDays, entry.Path)
	}
}

func (a *Agent) attempt(ctx context.Context, settings Settings, upload Upload, now time.Time) Outcome {
	var file string
	var waveforms []string
	var err error
	switch upload.Kind {
	case KindXML:
		file, waveforms, err = packageXML(upload.Path, upload.SHA256, a.TempDir, a.StableFor, now)
	case KindDAT:
		file, err = packageDAT(upload.Path, upload.SHA256, a.TempDir, now)
	case KindCCT:
		file, err = stageFile(upload.Path, upload.SHA256, a.TempDir, "upload-*.xls")
	default:
		file, err = stagePDF(upload.Path, upload.SHA256, a.TempDir)
	}
	var wait waitError
	var reject rejectError
	switch {
	case errors.As(err, &wait):
		return Outcome{Status: StatusWaiting, Message: wait.message, NextAttemptAt: now.Add(30 * time.Second)}
	case errors.As(err, &reject):
		return Outcome{Status: StatusRejected, Message: reject.message}
	case errors.Is(err, errChanged):
		return Outcome{Status: StatusMissing, Message: err.Error()}
	case errors.Is(err, fs.ErrNotExist):
		return Outcome{Status: StatusMissing, Message: messageMissing}
	case err != nil:
		a.Log.Printf("prepare %s: %v", upload.Path, err)
		return Outcome{Status: StatusRetry, Message: "The file could not be read; it may still be in use.",
			NextAttemptAt: now.Add(retryDelay(upload.Attempts + 1))}
	}
	defer os.Remove(file)
	uploadName := upload.FileName
	if upload.Kind == KindXML || upload.Kind == KindDAT {
		uploadName = strings.TrimSuffix(upload.FileName, filepath.Ext(upload.FileName)) + ".zip"
	}
	response, err := a.Client.Upload(ctx, settings, upload.Kind, file, uploadName)
	if err != nil {
		if ctx.Err() == nil {
			a.Log.Printf("upload %s: %v", upload.FileName, err)
		}
		return Outcome{Status: StatusRetry, Message: errNoResponse.Error(), CountsAttempt: true,
			NextAttemptAt: now.Add(retryDelay(upload.Attempts + 1)), Waveforms: strings.Join(waveforms, ", ")}
	}
	outcome := classify(upload.Kind, response, upload.Attempts+1, now)
	if response.HTTPStatus >= 200 && response.HTTPStatus < 300 && outcome.Status != StatusUploaded {
		a.Log.Printf("upload %s: HTTP %d without confirmation (content-type=%q, body=%q)",
			upload.FileName, response.HTTPStatus, response.ContentType, response.BodySnippet)
	}
	outcome.Waveforms = strings.Join(waveforms, ", ")
	return outcome
}

// State returns the latest scan results.
func (a *Agent) State() ScanState {
	a.mu.Lock()
	defer a.mu.Unlock()
	state := ScanState{Problems: map[string]string{}, Skipped: append([]Skipped{}, a.skipped...), SkippedTotal: a.skippedTotal}
	for folder, problem := range a.problems {
		state.Problems[folder] = problem
	}
	if !a.lastScan.IsZero() {
		last := a.lastScan
		state.LastScan = &last
	}
	return state
}

// ForceUpload manually queues a skipped file (such as an older Edan .dat or older recording)
// for immediate upload. The path must reside within one of the configured watch folders.
func (a *Agent) ForceUpload(ctx context.Context, rawPath string) error {
	targetPath := filepath.Clean(strings.TrimSpace(rawPath))
	if targetPath == "" || !filepath.IsAbs(targetPath) {
		return errForceUploadOutsideWatch
	}
	settings, err := a.Store.Settings(ctx)
	if err != nil {
		return err
	}
	now := a.Now()

	if edanRoot := settings.EdanDatFolder(); edanRoot != "" && pathWithinRoot(edanRoot, targetPath, settings.Folder5IncludeSubfolders) {
		return a.forceUploadEdanDat(ctx, targetPath, settings, now)
	}
	for _, root := range settings.Folders() {
		if pathWithinRoot(root, targetPath, settings.IncludeSubfolders) {
			return a.forceUploadStandard(ctx, targetPath, settings, now)
		}
	}
	if cctRoot := settings.CCTFolder(); cctRoot != "" && pathWithinRoot(cctRoot, targetPath, settings.IncludeSubfolders) {
		return a.forceUploadCCT(ctx, targetPath, now)
	}
	if szyRoot := settings.SZYFolder(); szyRoot != "" && pathWithinRoot(szyRoot, targetPath, settings.IncludeSubfolders) {
		return a.forceUploadSZY(ctx, targetPath, now)
	}
	return errForceUploadOutsideWatch
}

func (a *Agent) forceUploadEdanDat(ctx context.Context, path string, settings Settings, now time.Time) error {
	if strings.ToLower(filepath.Ext(path)) != ".dat" {
		return errForceUploadUnsupported
	}
	if settings.Folder1 == "" {
		return errEdanNeedsRawFolder
	}
	if info1, err := os.Stat(settings.Folder1); err != nil || !info1.IsDir() {
		return errors.New(folderMissing)
	}
	info, err := os.Stat(path)
	if err != nil || !info.Mode().IsRegular() {
		return errForceUploadNotFound
	}
	switch {
	case info.Size() == 0:
		return errors.New(reasonEmpty)
	case info.Size() > maxExpandedBytes:
		return errEdanDatSize
	}
	sha, _, err := hashFile(path)
	if err != nil {
		return errForceUploadNotFound
	}
	edan, err := ParseEdanDatFile(path)
	if err != nil {
		return err
	}
	status, exists, err := a.Store.UploadStatus(ctx, edan.FileName, sha)
	if err != nil {
		return err
	}
	if exists && status == StatusUploaded {
		return errAlreadyUploaded
	}
	destPath := filepath.Join(settings.Folder1, edan.FileName)
	if !strings.EqualFold(filepath.Clean(path), filepath.Clean(destPath)) {
		if _, statErr := os.Stat(destPath); statErr == nil {
			existingSHA, _, hashErr := hashFile(destPath)
			if hashErr != nil {
				return hashErr
			}
			if existingSHA != sha {
				return errEdanDatNameConflict
			}
		} else {
			if err := copyFileAtomic(path, destPath, sha); err != nil {
				return err
			}
			if err := a.Store.MarkCopiedEdan(ctx, destPath, sha); err != nil {
				a.Log.Printf("mark copied Edan .dat %s: %v", destPath, err)
			}
			a.Log.Printf("force-copied Edan .dat file %s -> %s", path, destPath)
		}
	}
	destInfo, err := os.Stat(destPath)
	if err != nil {
		return err
	}
	if err := a.Store.Record(ctx, KindDAT, edan.FileName, sha, destPath, destInfo.Size(), destInfo.ModTime(), now); err != nil {
		return err
	}
	a.Log.Printf("force-queued Edan .dat %s (%d bytes)", destPath, destInfo.Size())
	a.markForced(path, info, destPath, destInfo, now)
	a.Wake()
	return nil
}

func (a *Agent) forceUploadStandard(ctx context.Context, path string, settings Settings, now time.Time) error {
	ext := strings.ToLower(filepath.Ext(path))
	if !settings.AcceptsStandardExt(ext) {
		return errForceUploadUnsupported
	}
	recording, err := ParseFileName(filepath.Base(path))
	if err != nil {
		return errors.New(reasonName)
	}
	info, err := os.Stat(path)
	if err != nil || !info.Mode().IsRegular() {
		return errForceUploadNotFound
	}
	switch {
	case info.Size() == 0:
		return errors.New(reasonEmpty)
	case recording.Kind == KindPDF && info.Size() > maxUploadBytes:
		return errors.New(reasonPDFSize)
	case (recording.Kind == KindXML || recording.Kind == KindDAT) && info.Size() > maxExpandedBytes:
		return errors.New(reasonXMLSize)
	}
	sha, head, err := hashFile(path)
	if err != nil {
		return errForceUploadNotFound
	}
	if recording.Kind == KindPDF && !bytes.HasPrefix(head, []byte("%PDF-")) {
		return errors.New(reasonNotPDF)
	}
	status, exists, err := a.Store.UploadStatus(ctx, filepath.Base(path), sha)
	if err != nil {
		return err
	}
	if exists && status == StatusUploaded {
		return errAlreadyUploaded
	}
	if err := a.Store.Record(ctx, recording.Kind, filepath.Base(path), sha, path, info.Size(), info.ModTime(), now); err != nil {
		return err
	}
	a.Log.Printf("force-queued %s (%d bytes)", path, info.Size())
	a.markForced(path, info, path, info, now)
	a.Wake()
	return nil
}

func (a *Agent) forceUploadCCT(ctx context.Context, path string, now time.Time) error {
	if strings.ToLower(filepath.Ext(path)) != ".xls" {
		return errForceUploadUnsupported
	}
	info, err := os.Stat(path)
	if err != nil || !info.Mode().IsRegular() {
		return errForceUploadNotFound
	}
	switch {
	case info.Size() == 0:
		return errors.New(reasonEmpty)
	case info.Size() > maxUploadBytes:
		return errXLSSize
	}
	tmpPath, sha, head, copiedSize, err := copyToTemp(path, a.TempDir, "cct-*.xls", maxUploadBytes)
	if err != nil {
		return errForceUploadNotFound
	}
	defer os.Remove(tmpPath)
	if copiedSize == 0 {
		return errors.New(reasonEmpty)
	}
	if copiedSize > maxUploadBytes {
		return errXLSSize
	}
	if !hasOLE2Header(head) {
		return errNotXLS
	}
	cct, err := ParseCCTFile(tmpPath)
	if err != nil {
		return err
	}
	status, exists, err := a.Store.UploadStatus(ctx, cct.FileName, sha)
	if err != nil {
		return err
	}
	if exists && status == StatusUploaded {
		return errAlreadyUploaded
	}
	finalPath, finalName, finalInfo := path, filepath.Base(path), info
	targetPath := filepath.Join(filepath.Dir(path), cct.FileName)
	if finalName != cct.FileName {
		if !strings.EqualFold(finalName, cct.FileName) {
			if _, statErr := os.Stat(targetPath); statErr == nil {
				existingSHA, _, hashErr := hashFile(targetPath)
				if hashErr != nil {
					return hashErr
				}
				if existingSHA != sha {
					return errCCTNameConflict
				}
			}
		}
		if err := os.Rename(path, targetPath); err != nil {
			a.Log.Printf("rename %s -> %s: %v (uploading without renaming)", path, targetPath, err)
			finalName = cct.FileName
		} else {
			if renamedInfo, err := os.Stat(targetPath); err == nil {
				finalInfo = renamedInfo
			}
			finalPath = targetPath
			finalName = cct.FileName
			a.Log.Printf("renamed CCT file %s -> %s", path, finalPath)
		}
	}
	if err := a.Store.Record(ctx, KindCCT, finalName, sha, finalPath, finalInfo.Size(), finalInfo.ModTime(), now); err != nil {
		return err
	}
	a.Log.Printf("force-queued CCT %s (%d bytes)", finalPath, finalInfo.Size())
	a.markForced(path, info, finalPath, finalInfo, now)
	a.Wake()
	return nil
}

func (a *Agent) forceUploadSZY(ctx context.Context, path string, now time.Time) error {
	if strings.ToLower(filepath.Ext(path)) != ".pdf" {
		return errForceUploadUnsupported
	}
	info, err := os.Stat(path)
	if err != nil || !info.Mode().IsRegular() {
		return errForceUploadNotFound
	}
	switch {
	case info.Size() == 0:
		return errors.New(reasonEmpty)
	case info.Size() > maxUploadBytes:
		return errSZYSize
	}
	sha, head, err := hashFile(path)
	if err != nil {
		return errForceUploadNotFound
	}
	if !bytes.HasPrefix(head, []byte("%PDF-")) {
		return errors.New(reasonNotPDF)
	}
	szy, err := ParseSZYFile(path)
	if err != nil {
		return err
	}
	status, exists, err := a.Store.UploadStatus(ctx, szy.FileName, sha)
	if err != nil {
		return err
	}
	if exists && status == StatusUploaded {
		return errAlreadyUploaded
	}
	finalPath, finalName, finalInfo := path, filepath.Base(path), info
	targetPath := filepath.Join(filepath.Dir(path), szy.FileName)
	if finalName != szy.FileName {
		if !strings.EqualFold(finalName, szy.FileName) {
			if _, statErr := os.Stat(targetPath); statErr == nil {
				existingSHA, _, hashErr := hashFile(targetPath)
				if hashErr != nil {
					return hashErr
				}
				if existingSHA != sha {
					return errSZYNameConflict
				}
			}
		}
		if err := os.Rename(path, targetPath); err != nil {
			return err
		}
		if renamedInfo, err := os.Stat(targetPath); err == nil {
			finalInfo = renamedInfo
		}
		finalPath = targetPath
		finalName = szy.FileName
		a.Log.Printf("renamed SZY file %s -> %s", path, finalPath)
	}
	if err := a.Store.Record(ctx, KindSZY, finalName, sha, finalPath, finalInfo.Size(), finalInfo.ModTime(), now); err != nil {
		return err
	}
	a.Log.Printf("force-queued SZY %s (%d bytes)", finalPath, finalInfo.Size())
	a.markForced(path, info, finalPath, finalInfo, now)
	a.Wake()
	return nil
}

func (a *Agent) markForced(origPath string, origInfo fs.FileInfo, finalPath string, finalInfo fs.FileInfo, now time.Time) {
	a.mu.Lock()
	defer a.mu.Unlock()
	a.observed[origPath] = observation{size: origInfo.Size(), modTime: origInfo.ModTime(), since: now, checked: true, recorded: true}
	if finalPath != origPath {
		a.observed[finalPath] = observation{size: finalInfo.Size(), modTime: finalInfo.ModTime(), since: now, today: true, checked: true, recorded: true}
	}
	filtered := a.skipped[:0]
	removed := 0
	for _, item := range a.skipped {
		if strings.EqualFold(filepath.Clean(item.Path), filepath.Clean(origPath)) {
			removed++
			continue
		}
		filtered = append(filtered, item)
	}
	a.skipped = filtered
	if a.skippedTotal >= removed {
		a.skippedTotal -= removed
	}
}

func pathWithinRoot(root, target string, includeSubfolders bool) bool {
	if root == "" || target == "" {
		return false
	}
	cleanRoot := filepath.Clean(root)
	cleanTarget := filepath.Clean(target)
	rel, err := filepath.Rel(cleanRoot, cleanTarget)
	if err != nil || rel == "." || rel == ".." || strings.HasPrefix(rel, ".."+string(filepath.Separator)) {
		return false
	}
	if !includeSubfolders && strings.ContainsRune(rel, filepath.Separator) {
		return false
	}
	return true
}
