package agent

import (
	"bytes"
	"context"
	"encoding/json"
	"net/http"
	"net/http/httptest"
	"os"
	"path/filepath"
	"testing"
	"time"

	"github.com/neilzhao1978/HyperQDesktop/analysis-agent/internal/license"
)

type fakeCLIRunner struct {
	noLicense    bool
	analysisRuns int
	reportRuns   int
}

func (f *fakeCLIRunner) RunAnalysis(_ context.Context, _ BspConfig, _ TestKind, _ string, bspPath, _ string, _ bool) (string, error) {
	f.analysisRuns++
	if f.noLicense {
		return "", ErrNoLicense
	}
	if err := os.WriteFile(bspPath, []byte("<HyperQTest/>"), 0o644); err != nil {
		return "", err
	}
	return "HyperQ 正常范围", nil
}

func (f *fakeCLIRunner) RunReport(_ context.Context, _ BspConfig, _ TestKind, _ string, xlsxPath, pdfPath, _ string) error {
	f.reportRuns++
	if err := os.MkdirAll(filepath.Dir(pdfPath), 0o755); err != nil {
		return err
	}
	if err := os.WriteFile(xlsxPath, []byte("xlsx"), 0o644); err != nil {
		return err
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
		!fileExists(filepath.Join(reportDir, "patient1-S.xlsx")) ||
		!fileExists(filepath.Join(reportDir, "patient1-S.pdf")) {
		t.Fatal("expected _bsp, -S.xlsx, and -S.pdf to be generated")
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
	if !st.Ready || st.Config.StressDataPath != watchDir || st.License.Stress.Remaining != 5 {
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
