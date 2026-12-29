package agent

import (
	"bytes"
	"context"
	"crypto/aes"
	"encoding/binary"
	"encoding/json"
	"errors"
	"net/http"
	"net/http/httptest"
	"os"
	"path/filepath"
	"testing"
	"time"

	"github.com/neilzhao1978/HyperQDesktop/analysis-agent/internal/license"
)

type fakeCLIRunner struct {
	noLicense     bool
	analysisErr   error
	reportErr     error
	analysisRuns  int
	reportRuns    int
	analyzedPaths []string
}

func (f *fakeCLIRunner) RunAnalysis(_ context.Context, _ BspConfig, _ TestKind, sourcePath string, bspPath, _ string, _ bool) (string, error) {
	f.analysisRuns++
	f.analyzedPaths = append(f.analyzedPaths, sourcePath)
	if f.noLicense {
		return "", ErrNoLicense
	}
	if f.analysisErr != nil {
		return "", f.analysisErr
	}
	if err := os.WriteFile(bspPath, []byte("<HyperQTest/>"), 0o644); err != nil {
		return "", err
	}
	return "HyperQ 正常范围", nil
}

func (f *fakeCLIRunner) RunReport(_ context.Context, cfg BspConfig, _ TestKind, _ string, xlsxPath, pdfPath, _ string) error {
	f.reportRuns++
	if f.reportErr != nil {
		return f.reportErr
	}
	if err := os.MkdirAll(filepath.Dir(pdfPath), 0o755); err != nil {
		return err
	}
	if cfg.SaveExcel && xlsxPath != "" {
		if err := os.WriteFile(xlsxPath, []byte("xlsx"), 0o644); err != nil {
			return err
		}
	}
	return os.WriteFile(pdfPath, []byte("%PDF-1.4"), 0o644)
}

func writeTestSuiteLayout(t *testing.T) (cfgPath, watchDir, reportDir string) {
	t.Helper()
	root := t.TempDir()
	systemDir := filepath.Join(root, "System")
	stressBin := filepath.Join(root, "Analyzer Stress", "bin")
	restBin := filepath.Join(root, "Analyzer Rest", "bin")
	watchDir = filepath.Join(root, "testData")
	reportDir = filepath.Join(root, "pdfOut")

	for _, d := range []string{systemDir, stressBin, restBin, watchDir, reportDir} {
		if err := os.MkdirAll(d, 0o755); err != nil {
			t.Fatalf("mkdir %s: %v", d, err)
		}
	}
	for _, f := range []string{
		filepath.Join(stressBin, "HyperQAnalysisCli.exe"),
		filepath.Join(stressBin, "HyperQReportCli.exe"),
		filepath.Join(restBin, "HyperQAnalysisRestCli.exe"),
		filepath.Join(restBin, "HyperQReportRestCli.exe"),
	} {
		if err := os.WriteFile(f, []byte("exe"), 0o644); err != nil {
			t.Fatalf("write %s: %v", f, err)
		}
	}

	cfgPath = filepath.Join(systemDir, "BspUniform1.exe.config")
	xml := `<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <appSettings>
    <add key="HyperQPath" value="..\Analyzer Stress\bin\HyperQAnalysis.exe" />
    <add key="HyperQRestPath" value="..\Analyzer Rest\bin\HyperQAnalysisRest.exe" />
    <add key="FilePath" value="` + watchDir + `" />
    <add key="StressDataPath" value="" />
    <add key="RestDataPath" value="" />
    <add key="PdfFilesPath" value="` + reportDir + `" />
    <add key="NewUI" value="false" />
  </appSettings>
</configuration>`
	if err := os.WriteFile(cfgPath, []byte(xml), 0o644); err != nil {
		t.Fatalf("write config: %v", err)
	}
	return cfgPath, watchDir, reportDir
}

func TestLoadBspConfigAndClassify(t *testing.T) {
	cfgPath, watchDir, reportDir := writeTestSuiteLayout(t)
	cfg := LoadBspConfig(cfgPath)
	if !cfg.ConfigFound || !cfg.Ready() {
		t.Fatalf("expected config ready, got %+v", cfg)
	}
	if cfg.StressDataPath != watchDir || cfg.RestDataPath != watchDir || cfg.ReportOutputDir != reportDir {
		t.Fatalf("unexpected resolved folders: %+v", cfg)
	}

	restXML := filepath.Join(watchDir, "rest.xml")
	_ = os.WriteFile(restXML, []byte(`<?xml version="1.0"?><AnnotatedECG><component><series><exerciseTime value="0 0"/></series></component></AnnotatedECG>`), 0o644)
	out, kind, _ := ClassifyXML(restXML)
	if out != ClassifyReady || kind != KindRest {
		t.Fatalf("expected Rest, got %v %v", out, kind)
	}

	stressXML := filepath.Join(watchDir, "stress.xml")
	_ = os.WriteFile(stressXML, []byte(`<?xml version="1.0"?><AnnotatedECG><component><series><exerciseTime value="180 600"/></series></component></AnnotatedECG>`), 0o644)
	out, kind, _ = ClassifyXML(stressXML)
	if out != ClassifyReady || kind != KindStress {
		t.Fatalf("expected Stress, got %v %v", out, kind)
	}
}

func TestEndToEndPipelineAndReadOnlyWeb(t *testing.T) {
	cfgPath, watchDir, reportDir := writeTestSuiteLayout(t)
	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	runner := &fakeCLIRunner{noLicense: true}
	restCount, stressCount := 0, 0
	now := time.Now()
	ag, err := New(Config{
		Store:           store,
		BspConfigPath:   cfgPath,
		License:         license.NewMemory(&restCount, &stressCount),
		Runner:          runner,
		StableAfter:     time.Second,
		Now:             func() time.Time { return now },
		NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
		NotifyFunc:      func(string, string) bool { return false },
	})
	if err != nil {
		t.Fatalf("new agent: %v", err)
	}

	stressXML := filepath.Join(watchDir, "patient1.xml")
	_ = os.WriteFile(stressXML, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="120 480"/></AnnotatedECG>`), 0o644)

	// First scan sees the file; second scan (after 2s) queues and attempts it -> no_license.
	ag.Step(context.Background())
	now = now.Add(2 * time.Second)
	ag.Step(context.Background())

	items, _ := ag.Recent(10)
	if len(items) != 1 || items[0].State != StateNoLicense {
		t.Fatalf("expected 1 no_license item, got %+v", items)
	}

	// Replenish license and run Step -> auto-requeues and generates _bsp + .xlsx + .pdf!
	runner.noLicense = false
	restNew, stressNew := 3, 5
	ag.license = license.NewMemory(&restNew, &stressNew)
	ag.Step(context.Background())

	items, _ = ag.Recent(10)
	if len(items) != 1 || items[0].State != StateSucceeded {
		t.Fatalf("expected succeeded item, got %+v", items)
	}
	if !fileExists(filepath.Join(watchDir, "patient1_bsp")) ||
		!fileExists(filepath.Join(reportDir, "patient1-S.pdf")) {
		t.Fatal("expected _bsp and -S.pdf to be generated")
	}
	if fileExists(filepath.Join(reportDir, "patient1-S.xlsx")) {
		t.Fatal("expected -S.xlsx NOT to be generated when AutoAnalysisSaveExcel is false/unset")
	}
	if items[0].XlsxPath != "" {
		t.Fatalf("expected empty XlsxPath when SaveExcel is false, got %q", items[0].XlsxPath)
	}

	// Read-only Web UI checks.
	web := &Web{Agent: ag, Version: "1.0.0", LoopbackOnly: true}
	h := web.Handler()

	// Non-loopback host rejected.
	req := httptest.NewRequest(http.MethodGet, "http://evil.example/api/status", nil)
	req.Host = "evil.example"
	rec := httptest.NewRecorder()
	h.ServeHTTP(rec, req)
	if rec.Code != http.StatusForbidden {
		t.Fatalf("expected 403 for non-loopback host, got %d", rec.Code)
	}

	// PUT /api/settings is NOT allowed (read-only configuration).
	req = httptest.NewRequest(http.MethodPut, "http://127.0.0.1:9002/api/settings", bytes.NewBufferString(`{}`))
	req.Header.Set("Content-Type", "application/json")
	rec = httptest.NewRecorder()
	h.ServeHTTP(rec, req)
	if rec.Code == http.StatusOK {
		t.Fatalf("expected PUT /api/settings to be rejected on read-only page, got 200")
	}

	// GET /api/status returns live BspConfig and shared license status.
	req = httptest.NewRequest(http.MethodGet, "http://127.0.0.1:9002/api/status", nil)
	rec = httptest.NewRecorder()
	h.ServeHTTP(rec, req)
	if rec.Code != http.StatusOK {
		t.Fatalf("expected 200 status, got %d", rec.Code)
	}
	var st statusView
	if err := json.Unmarshal(rec.Body.Bytes(), &st); err != nil {
		t.Fatalf("decode status: %v", err)
	}
	if !st.Ready || st.Config.StressDataPath != watchDir || st.License.Stress.Remaining != 5 || st.DBPath != store.Path() {
		t.Fatalf("unexpected status view: %+v", st)
	}
}

func TestLowLicenseDailyNotification(t *testing.T) {
	cfgPath, _, _ := writeTestSuiteLayout(t)
	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	day := time.Date(2026, 12, 7, 10, 0, 0, 0, time.Local)
	popups := 0
	restCount, stressCount := 15, 25
	ag, err := New(Config{
		Store:           store,
		BspConfigPath:   cfgPath,
		License:         license.NewMemory(&restCount, &stressCount),
		Runner:          &fakeCLIRunner{},
		Now:             func() time.Time { return day },
		NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
		NotifyFunc: func(_, _ string) bool {
			popups++
			return true
		},
	})
	if err != nil {
		t.Fatalf("new agent: %v", err)
	}

	ag.Step(context.Background())
	ag.Step(context.Background())
	if popups != 1 {
		t.Fatalf("expected 1 popup on day 1, got %d", popups)
	}

	day = day.Add(24 * time.Hour)
	ag.Step(context.Background())
	if popups != 2 {
		t.Fatalf("expected 2nd popup on day 2, got %d", popups)
	}
}

func TestSkipAlreadyAnalyzedWhenBspExists(t *testing.T) {
	cfgPath, watchDir, _ := writeTestSuiteLayout(t)
	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	runner := &fakeCLIRunner{}
	restCount, stressCount := 10, 10
	now := time.Now()
	ag, err := New(Config{
		Store:           store,
		BspConfigPath:   cfgPath,
		License:         license.NewMemory(&restCount, &stressCount),
		Runner:          runner,
		StableAfter:     time.Second,
		Now:             func() time.Time { return now },
		NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
		NotifyFunc:      func(string, string) bool { return false },
	})
	if err != nil {
		t.Fatalf("new agent: %v", err)
	}

	// New XML arrives together with its related _bsp file (no .xlsx or .pdf present).
	rawXML := filepath.Join(watchDir, "刘运科-20261016-085021-78岁-男.xml")
	bspFile := filepath.Join(watchDir, "刘运科-20261016-085021-78岁-男_bsp")
	if err := os.WriteFile(rawXML, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="120 480"/></AnnotatedECG>`), 0o644); err != nil {
		t.Fatalf("write xml: %v", err)
	}
	if err := os.WriteFile(bspFile, []byte(`<HyperQTest/>`), 0o644); err != nil {
		t.Fatalf("write bsp: %v", err)
	}

	ag.Step(context.Background())
	now = now.Add(2 * time.Second)
	ag.Step(context.Background())

	if runner.analysisRuns != 0 || runner.reportRuns != 0 {
		t.Fatalf("expected 0 runs when _bsp already exists, got analysis=%d report=%d", runner.analysisRuns, runner.reportRuns)
	}
	items, _ := ag.Recent(10)
	if len(items) != 0 {
		t.Fatalf("expected no queued analyses when _bsp already exists, got %+v", items)
	}
}

func TestOnlyAnalyzeNewFilesNotPreexisting(t *testing.T) {
	cfgPath, watchDir, reportDir := writeTestSuiteLayout(t)
	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	// Pre-existing raw XML on disk before the agent starts (no _bsp).
	existingXML := filepath.Join(watchDir, "preexisting.xml")
	if err := os.WriteFile(existingXML, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="120 480"/></AnnotatedECG>`), 0o644); err != nil {
		t.Fatalf("write preexisting xml: %v", err)
	}

	runner := &fakeCLIRunner{}
	restCount, stressCount := 10, 10
	now := time.Now()
	newAgent := func() *Agent {
		t.Helper()
		ag, err := New(Config{
			Store:           store,
			BspConfigPath:   cfgPath,
			License:         license.NewMemory(&restCount, &stressCount),
			Runner:          runner,
			StableAfter:     time.Second,
			Now:             func() time.Time { return now },
			NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
			NotifyFunc:      func(string, string) bool { return false },
		})
		if err != nil {
			t.Fatalf("new agent: %v", err)
		}
		return ag
	}

	ag := newAgent()

	// Scanning twice should NOT analyze preexisting.xml.
	ag.Step(context.Background())
	now = now.Add(2 * time.Second)
	ag.Step(context.Background())

	if runner.analysisRuns != 0 {
		t.Fatalf("expected preexisting file to be skipped, got analysisRuns=%d", runner.analysisRuns)
	}

	// A new XML arrives in the folder -> should be analyzed.
	newXML := filepath.Join(watchDir, "new_recording.xml")
	if err := os.WriteFile(newXML, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="120 480"/></AnnotatedECG>`), 0o644); err != nil {
		t.Fatalf("write new xml: %v", err)
	}
	ag.Step(context.Background())
	now = now.Add(2 * time.Second)
	ag.Step(context.Background())

	if runner.analysisRuns != 1 || runner.reportRuns != 1 {
		t.Fatalf("expected 1 analysis+report run for new file, got analysis=%d report=%d", runner.analysisRuns, runner.reportRuns)
	}
	if !fileExists(filepath.Join(watchDir, "new_recording_bsp")) ||
		!fileExists(filepath.Join(reportDir, "new_recording-S.pdf")) {
		t.Fatal("expected outputs for new_recording.xml")
	}

	// Simulate service restart: a file arrives while stopped; preexisting.xml must still be skipped,
	// while the new file that arrived during downtime must be analyzed.
	downtimeXML := filepath.Join(watchDir, "arrived_while_stopped.xml")
	if err := os.WriteFile(downtimeXML, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="0 0"/></AnnotatedECG>`), 0o644); err != nil {
		t.Fatalf("write downtime xml: %v", err)
	}

	ag2 := newAgent()
	ag2.Step(context.Background())
	now = now.Add(2 * time.Second)
	ag2.Step(context.Background())

	if runner.analysisRuns != 2 || runner.reportRuns != 2 {
		t.Fatalf("expected 2 total runs after restart, got analysis=%d report=%d", runner.analysisRuns, runner.reportRuns)
	}
	if fileExists(filepath.Join(watchDir, "preexisting_bsp")) {
		t.Fatal("preexisting.xml should never have been analyzed")
	}
	if !fileExists(filepath.Join(watchDir, "arrived_while_stopped_bsp")) {
		t.Fatal("expected arrived_while_stopped_bsp to be generated")
	}
}

func TestTransientFileLockRetriesAndCompanionStability(t *testing.T) {
	cfgPath, watchDir, reportDir := writeTestSuiteLayout(t)
	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	runner := &fakeCLIRunner{
		analysisErr: errors.New("analysis CLI failed (exit status 2): The process cannot access the file because it is being used by another process."),
	}
	restCount, stressCount := 10, 10
	now := time.Now()
	ag, err := New(Config{
		Store:           store,
		BspConfigPath:   cfgPath,
		License:         license.NewMemory(&restCount, &stressCount),
		Runner:          runner,
		StableAfter:     2 * time.Second,
		Now:             func() time.Time { return now },
		NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
		NotifyFunc:      func(string, string) bool { return false },
	})
	if err != nil {
		t.Fatalf("new agent: %v", err)
	}

	// 1. Edan companion .xml + .dat: XML settles first, .dat is still growing.
	edanXML := filepath.Join(watchDir, "edan_pair.xml")
	edanDAT := filepath.Join(watchDir, "edan_pair.dat")
	if err := os.WriteFile(edanXML, []byte(`<?xml version="1.0"?><root><DataMode>STRESS</DataMode></root>`), 0o644); err != nil {
		t.Fatalf("write edan xml: %v", err)
	}
	if err := os.WriteFile(edanDAT, []byte("part1"), 0o644); err != nil {
		t.Fatalf("write edan dat: %v", err)
	}

	// T=0: both seen.
	ag.Step(context.Background())
	// T=2.5s: XML is stable, but .dat grew -> must NOT run analysis yet!
	now = now.Add(2500 * time.Millisecond)
	if err := os.WriteFile(edanDAT, []byte("part1-part2-complete"), 0o644); err != nil {
		t.Fatalf("append edan dat: %v", err)
	}
	ag.Step(context.Background())
	if runner.analysisRuns != 0 {
		t.Fatalf("expected 0 analysis runs while companion .dat is still changing, got %d", runner.analysisRuns)
	}

	// T=5s: both .xml and .dat are stable -> RunAnalysis runs, hits sharing violation -> StateWaiting (NOT StateFailed!).
	now = now.Add(2500 * time.Millisecond)
	ag.Step(context.Background())
	if runner.analysisRuns != 1 {
		t.Fatalf("expected 1 analysis attempt, got %d", runner.analysisRuns)
	}
	items, _ := ag.Recent(10)
	if len(items) != 1 || items[0].State != StateWaiting {
		t.Fatalf("expected record in waiting state on file lock, got %+v", items)
	}

	// Lock clears; after backoff (10s), automatic retry succeeds and produces _bsp + reports!
	runner.analysisErr = nil
	now = now.Add(11 * time.Second)
	ag.Step(context.Background())

	items, _ = ag.Recent(10)
	if len(items) != 1 || items[0].State != StateSucceeded {
		t.Fatalf("expected record to succeed after lock retry, got %+v", items)
	}
	if !fileExists(filepath.Join(watchDir, "edan_pair_bsp")) ||
		!fileExists(filepath.Join(reportDir, "edan_pair-S.pdf")) {
		t.Fatal("expected edan_pair outputs after lock retry")
	}
}

func TestSaveExcelOptionControlledByBspConfig(t *testing.T) {
	cfgPath, watchDir, reportDir := writeTestSuiteLayout(t)
	// Enable AutoAnalysisSaveExcel="true" in BspUniform1.exe.config.
	raw, err := os.ReadFile(cfgPath)
	if err != nil {
		t.Fatalf("read config: %v", err)
	}
	updated := bytes.Replace(raw, []byte(`</appSettings>`), []byte(`    <add key="AutoAnalysisSaveExcel" value="true" />`+"\n  </appSettings>"), 1)
	if err := os.WriteFile(cfgPath, updated, 0o644); err != nil {
		t.Fatalf("write config: %v", err)
	}

	cfg := LoadBspConfig(cfgPath)
	if !cfg.SaveExcel {
		t.Fatal("expected SaveExcel=true when AutoAnalysisSaveExcel=true")
	}

	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	runner := &fakeCLIRunner{}
	restCount, stressCount := 10, 10
	now := time.Now()
	ag, err := New(Config{
		Store:           store,
		BspConfigPath:   cfgPath,
		License:         license.NewMemory(&restCount, &stressCount),
		Runner:          runner,
		StableAfter:     time.Second,
		Now:             func() time.Time { return now },
		NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
		NotifyFunc:      func(string, string) bool { return false },
	})
	if err != nil {
		t.Fatalf("new agent: %v", err)
	}

	restXML := filepath.Join(watchDir, "with_excel.xml")
	if err := os.WriteFile(restXML, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="0 0"/></AnnotatedECG>`), 0o644); err != nil {
		t.Fatalf("write xml: %v", err)
	}
	ag.Step(context.Background())
	now = now.Add(2 * time.Second)
	ag.Step(context.Background())

	items, _ := ag.Recent(10)
	if len(items) != 1 || items[0].State != StateSucceeded {
		t.Fatalf("expected succeeded item, got %+v", items)
	}
	wantXlsx := filepath.Join(reportDir, "with_excel-R.xlsx")
	if !fileExists(wantXlsx) || !fileExists(filepath.Join(reportDir, "with_excel-R.pdf")) {
		t.Fatal("expected both -R.xlsx and -R.pdf when AutoAnalysisSaveExcel=true")
	}
	if items[0].XlsxPath != wantXlsx {
		t.Fatalf("expected XlsxPath=%q, got %q", wantXlsx, items[0].XlsxPath)
	}
}

func buildTestEdanDat(t *testing.T, mode string) []byte {
	t.Helper()
	block, err := aes.NewCipher(edanDatAESKey)
	if err != nil {
		t.Fatal(err)
	}
	var out bytes.Buffer
	writeRaw := func(group, element uint16, payload []byte) {
		var hdr [8]byte
		binary.LittleEndian.PutUint16(hdr[0:2], group)
		binary.LittleEndian.PutUint16(hdr[2:4], element)
		binary.LittleEndian.PutUint32(hdr[4:8], uint32(len(payload)))
		out.Write(hdr[:])
		out.Write(payload)
	}
	writeRaw(0x003B, 0x2001, []byte("EDAN:128"))
	writeRaw(0x003B, 0x2003, []byte("KEP:101"))
	if mode != "" {
		raw := []byte(mode)
		paddedLen := ((4 + len(raw) + 15) / 16) * 16
		plain := make([]byte, paddedLen)
		binary.LittleEndian.PutUint32(plain[0:4], uint32(len(raw)))
		copy(plain[4:], raw)
		enc := make([]byte, paddedLen)
		for off := 0; off < paddedLen; off += 16 {
			block.Encrypt(enc[off:off+16], plain[off:off+16])
		}
		writeRaw(0x003B, 0x0012, enc)
	}
	return out.Bytes()
}

func TestDatFirst_XmlWaits10sAndSwitchesToDat(t *testing.T) {
	cfgPath, watchDir, reportDir := writeTestSuiteLayout(t)
	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	runner := &fakeCLIRunner{}
	restCount, stressCount := 10, 10
	now := time.Now()
	ag, err := New(Config{
		Store:           store,
		BspConfigPath:   cfgPath,
		License:         license.NewMemory(&restCount, &stressCount),
		Runner:          runner,
		StableAfter:     2 * time.Second,
		XMLWaitForDat:   10 * time.Second,
		Now:             func() time.Time { return now },
		NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
		NotifyFunc:      func(string, string) bool { return false },
	})
	if err != nil {
		t.Fatalf("new agent: %v", err)
	}

	// T=0: un-analyzed XML arrives.
	xmlPath := filepath.Join(watchDir, "patient_a.xml")
	if err := os.WriteFile(xmlPath, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="120 480"/></AnnotatedECG>`), 0o644); err != nil {
		t.Fatalf("write xml: %v", err)
	}
	ag.Step(context.Background())

	// T=5s: past StableAfter (2s), but still within 10s XML wait -> must NOT analyze XML yet.
	now = now.Add(5 * time.Second)
	ag.Step(context.Background())
	if runner.analysisRuns != 0 {
		t.Fatalf("expected 0 analysis runs during 10s XML wait, got %d", runner.analysisRuns)
	}

	// T=6s: same-name .dat arrives within the 10s window -> XML must be cancelled, switch to .dat.
	now = now.Add(time.Second)
	datPath := filepath.Join(watchDir, "patient_a.dat")
	if err := os.WriteFile(datPath, buildTestEdanDat(t, "STRESS"), 0o644); err != nil {
		t.Fatalf("write dat: %v", err)
	}
	ag.Step(context.Background())
	if runner.analysisRuns != 0 {
		t.Fatalf("expected .dat to wait for StableAfter before running, got %d", runner.analysisRuns)
	}

	// T=9s: .dat is now stable (>2s), analyze .dat (and never analyze XML).
	now = now.Add(3 * time.Second)
	ag.Step(context.Background())

	// T=15s: even after 10s XML window has long passed, XML must not be analyzed.
	now = now.Add(6 * time.Second)
	ag.Step(context.Background())

	if runner.analysisRuns != 1 || len(runner.analyzedPaths) != 1 || runner.analyzedPaths[0] != datPath {
		t.Fatalf("expected only .dat to be analyzed (%q), got runs=%d paths=%v", datPath, runner.analysisRuns, runner.analyzedPaths)
	}
	if !fileExists(filepath.Join(watchDir, "patient_a_bsp")) || !fileExists(filepath.Join(reportDir, "patient_a-S.pdf")) {
		t.Fatal("expected patient_a_bsp and patient_a-S.pdf to be generated from .dat")
	}
}

func TestDatFirst_XmlAloneAnalyzedAfter10s(t *testing.T) {
	cfgPath, watchDir, reportDir := writeTestSuiteLayout(t)
	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	runner := &fakeCLIRunner{}
	restCount, stressCount := 10, 10
	now := time.Now()
	ag, err := New(Config{
		Store:           store,
		BspConfigPath:   cfgPath,
		License:         license.NewMemory(&restCount, &stressCount),
		Runner:          runner,
		StableAfter:     2 * time.Second,
		XMLWaitForDat:   10 * time.Second,
		Now:             func() time.Time { return now },
		NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
		NotifyFunc:      func(string, string) bool { return false },
	})
	if err != nil {
		t.Fatalf("new agent: %v", err)
	}

	xmlPath := filepath.Join(watchDir, "patient_b.xml")
	if err := os.WriteFile(xmlPath, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="0 0"/></AnnotatedECG>`), 0o644); err != nil {
		t.Fatalf("write xml: %v", err)
	}
	ag.Step(context.Background())

	now = now.Add(9 * time.Second)
	ag.Step(context.Background())
	if runner.analysisRuns != 0 {
		t.Fatalf("expected 0 analysis runs at 9s, got %d", runner.analysisRuns)
	}

	now = now.Add(time.Second)
	ag.Step(context.Background())
	if runner.analysisRuns != 1 || len(runner.analyzedPaths) != 1 || runner.analyzedPaths[0] != xmlPath {
		t.Fatalf("expected XML to be analyzed at 10s, got runs=%d paths=%v", runner.analysisRuns, runner.analyzedPaths)
	}
	if !fileExists(filepath.Join(watchDir, "patient_b_bsp")) || !fileExists(filepath.Join(reportDir, "patient_b-R.pdf")) {
		t.Fatal("expected patient_b_bsp and patient_b-R.pdf to be generated from .xml")
	}
}

func TestDatFirst_DatArrivesFirstIgnoresSameNameXml(t *testing.T) {
	cfgPath, watchDir, reportDir := writeTestSuiteLayout(t)
	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	runner := &fakeCLIRunner{}
	restCount, stressCount := 10, 10
	now := time.Now()
	ag, err := New(Config{
		Store:           store,
		BspConfigPath:   cfgPath,
		License:         license.NewMemory(&restCount, &stressCount),
		Runner:          runner,
		StableAfter:     2 * time.Second,
		XMLWaitForDat:   10 * time.Second,
		Now:             func() time.Time { return now },
		NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
		NotifyFunc:      func(string, string) bool { return false },
	})
	if err != nil {
		t.Fatalf("new agent: %v", err)
	}

	// T=0: .dat arrives first.
	datPath := filepath.Join(watchDir, "patient_c.dat")
	if err := os.WriteFile(datPath, buildTestEdanDat(t, "AUTO"), 0o644); err != nil {
		t.Fatalf("write dat: %v", err)
	}
	ag.Step(context.Background())

	// T=1s: same-name .xml arrives while .dat is still waiting to stabilize.
	now = now.Add(time.Second)
	xmlPath := filepath.Join(watchDir, "patient_c.xml")
	if err := os.WriteFile(xmlPath, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="0 0"/></AnnotatedECG>`), 0o644); err != nil {
		t.Fatalf("write xml: %v", err)
	}
	ag.Step(context.Background())

	// T=3s: .dat stabilizes and runs; .xml must be ignored.
	now = now.Add(2 * time.Second)
	ag.Step(context.Background())

	// T=20s: subsequent scans must still ignore .xml.
	now = now.Add(17 * time.Second)
	ag.Step(context.Background())

	if runner.analysisRuns != 1 || len(runner.analyzedPaths) != 1 || runner.analyzedPaths[0] != datPath {
		t.Fatalf("expected only .dat to be analyzed (%q), got runs=%d paths=%v", datPath, runner.analysisRuns, runner.analyzedPaths)
	}
	if !fileExists(filepath.Join(watchDir, "patient_c_bsp")) || !fileExists(filepath.Join(reportDir, "patient_c-R.pdf")) {
		t.Fatal("expected patient_c_bsp and patient_c-R.pdf to be generated from .dat")
	}
}

func TestDatFirst_DatArrivesWhileXmlQueuedCancelsXml(t *testing.T) {
	cfgPath, watchDir, _ := writeTestSuiteLayout(t)
	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	runner := &fakeCLIRunner{}
	restCount, stressCount := 10, 10
	now := time.Now()
	ag, err := New(Config{
		Store:           store,
		BspConfigPath:   cfgPath,
		License:         license.NewMemory(&restCount, &stressCount),
		Runner:          runner,
		StableAfter:     time.Second,
		XMLWaitForDat:   time.Second,
		Now:             func() time.Time { return now },
		NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
		NotifyFunc:      func(string, string) bool { return false },
	})
	if err != nil {
		t.Fatalf("new agent: %v", err)
	}

	// Manually pre-queue patient_d.xml as if it were waiting in the DB queue, then patient_d.dat arrives.
	xmlPath := filepath.Join(watchDir, "patient_d.xml")
	if err := os.WriteFile(xmlPath, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="0 0"/></AnnotatedECG>`), 0o644); err != nil {
		t.Fatalf("write xml: %v", err)
	}
	if _, err := store.Register("patient_d.xml", xmlPath, "deadbeef", 64, KindRest); err != nil {
		t.Fatalf("register xml: %v", err)
	}
	datPath := filepath.Join(watchDir, "patient_d.dat")
	if err := os.WriteFile(datPath, buildTestEdanDat(t, "AUTO"), 0o644); err != nil {
		t.Fatalf("write dat: %v", err)
	}

	ag.Step(context.Background())
	now = now.Add(2 * time.Second)
	ag.Step(context.Background())

	if runner.analysisRuns != 1 || len(runner.analyzedPaths) != 1 || runner.analyzedPaths[0] != datPath {
		t.Fatalf("expected queued XML to be cancelled and .dat analyzed, got runs=%d paths=%v", runner.analysisRuns, runner.analyzedPaths)
	}
	items, _ := ag.Recent(10)
	if len(items) != 1 || items[0].SourcePath != datPath || items[0].State != StateSucceeded {
		t.Fatalf("expected only succeeded .dat record in store, got %+v", items)
	}
}
