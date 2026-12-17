package agent

import (
	"encoding/xml"
	"fmt"
	"io"
	"os"
	"path/filepath"
	"strconv"
	"strings"
)

// BspConfig is the read-only snapshot resolved from BspUniform1.exe.config.
type BspConfig struct {
	ConfigPath        string `json:"configPath"`
	ConfigFound       bool   `json:"configFound"`
	ConfigError       string `json:"configError,omitempty"`
	FilePath          string `json:"filePath"`
	StressDataPath    string `json:"stressDataPath"`
	StressDataExists  bool   `json:"stressDataExists"`
	RestDataPath      string `json:"restDataPath"`
	RestDataExists    bool   `json:"restDataExists"`
	ReportOutputDir     string `json:"reportOutputDir"`
	ReportOutputMode    string `json:"reportOutputMode"` // "configured" or "beside_bsp"
	SaveExcel           bool   `json:"saveExcel"`
	NewUI               bool   `json:"newUi"`
	StressToolDir     string `json:"stressToolDir"`
	StressAnalysisCli string `json:"stressAnalysisCli"`
	StressReportCli   string `json:"stressReportCli"`
	StressToolsReady  bool   `json:"stressToolsReady"`
	RestToolDir       string `json:"restToolDir"`
	RestAnalysisCli   string `json:"restAnalysisCli"`
	RestReportCli       string `json:"restReportCli"`
	RestToolsReady      bool   `json:"restToolsReady"`
	LicenseLowThreshold int    `json:"licenseLowThreshold"`
}

// Ready reports whether the configuration was loaded, at least one data folder is set, and both CLI pairs exist.
func (c BspConfig) Ready() bool {
	return c.ConfigFound &&
		(c.StressDataPath != "" || c.RestDataPath != "") &&
		c.StressToolsReady && c.RestToolsReady
}

type xmlConfiguration struct {
	AppSettings struct {
		Add []struct {
			Key   string `xml:"key,attr"`
			Value string `xml:"value,attr"`
		} `xml:"add"`
	} `xml:"appSettings"`
}

// DiscoverBspConfigPath finds BspUniform1.exe.config from an explicit hint or standard package/dev paths.
func DiscoverBspConfigPath(configured string) string {
	configured = strings.Trim(strings.TrimSpace(configured), `"`)
	if configured != "" {
		if info, err := os.Stat(configured); err == nil && info.IsDir() {
			for _, name := range []string{"BspUniform1.exe.config", "BspUniform1.exe.Config", "App.config"} {
				p := filepath.Join(configured, name)
				if fileExists(p) {
					return filepath.Clean(p)
				}
			}
		}
		return filepath.Clean(configured)
	}

	var roots []string
	if exe, err := os.Executable(); err == nil {
		roots = append(roots, filepath.Dir(exe))
	}
	if wd, err := os.Getwd(); err == nil {
		roots = append(roots, wd)
	}

	var candidates []string
	for _, r := range roots {
		candidates = append(candidates,
			filepath.Join(r, "..", "System", "BspUniform1.exe.config"),
			filepath.Join(r, "BspUniform1.exe.config"),
			filepath.Join(r, "..", "BspUniform1.exe.config"),
			filepath.Join(r, "..", "BspUniform1", "BspUniform1", "bin", "x64", "Release", "net48", "BspUniform1.exe.config"),
			filepath.Join(r, "..", "BspUniform1", "BspUniform1", "bin", "x64", "Debug", "net48", "BspUniform1.exe.config"),
		)
	}
	for _, c := range candidates {
		if fileExists(c) {
			if abs, err := filepath.Abs(c); err == nil {
				return abs
			}
			return filepath.Clean(c)
		}
	}
	if len(candidates) > 0 {
		if abs, err := filepath.Abs(candidates[0]); err == nil {
			return abs
		}
	}
	return "BspUniform1.exe.config"
}

// LoadBspConfig reads BspUniform1.exe.config and resolves watch folders, report output folder, and Stress/Rest CLIs.
func LoadBspConfig(configuredPath string) BspConfig {
	cfgPath := DiscoverBspConfigPath(configuredPath)
	out := BspConfig{
		ConfigPath:          cfgPath,
		ReportOutputMode:    "beside_bsp",
		LicenseLowThreshold: DefaultLicenseLowThreshold,
	}
	raw, err := readAllShared(cfgPath)
	if err != nil {
		out.ConfigError = fmt.Sprintf("Cannot read BspUniform1.exe.config: %s", cfgPath)
		return out
	}
	var parsed xmlConfiguration
	if err := xml.Unmarshal(raw, &parsed); err != nil {
		out.ConfigError = fmt.Sprintf("Invalid BspUniform1.exe.config XML: %v", err)
		return out
	}
	out.ConfigFound = true

	kv := make(map[string]string, len(parsed.AppSettings.Add))
	for _, item := range parsed.AppSettings.Add {
		kv[strings.ToLower(strings.TrimSpace(item.Key))] = strings.TrimSpace(item.Value)
	}

	baseDir := filepath.Dir(cfgPath)
	resolve := func(val string) string {
		val = strings.Trim(strings.TrimSpace(val), `"`)
		if val == "" {
			return ""
		}
		if filepath.IsAbs(val) {
			return filepath.Clean(val)
		}
		return filepath.Clean(filepath.Join(baseDir, val))
	}

	out.NewUI = strings.EqualFold(kv["newui"], "true")
	out.FilePath = resolve(kv["filepath"])
	out.StressDataPath = resolve(kv["stressdatapath"])
	if out.StressDataPath == "" {
		out.StressDataPath = out.FilePath
	}
	out.RestDataPath = resolve(kv["restdatapath"])
	if out.RestDataPath == "" {
		out.RestDataPath = out.FilePath
	}
	if out.StressDataPath != "" {
		out.StressDataExists = dirExists(out.StressDataPath)
	}
	if out.RestDataPath != "" {
		out.RestDataExists = dirExists(out.RestDataPath)
	}

	if pdfDir := resolve(kv["pdffilespath"]); pdfDir != "" {
		out.ReportOutputDir = pdfDir
		out.ReportOutputMode = "configured"
	}
	out.SaveExcel = strings.EqualFold(kv["autoanalysissaveexcel"], "true")

	hyperQExe := resolve(kv["hyperqpath"])
	hyperQRestExe := resolve(kv["hyperqrestpath"])

	if rawThr, ok := kv["licenselowthreshold"]; ok && rawThr != "" {
		if n, perr := strconv.Atoi(rawThr); perr == nil {
			if n < 0 {
				n = 0
			} else if n > MaxLicenseLowThreshold {
				n = MaxLicenseLowThreshold
			}
			out.LicenseLowThreshold = n
		}
	}

	out.StressToolDir, out.StressAnalysisCli, out.StressReportCli, out.StressToolsReady =
		resolveTools(baseDir, out.NewUI, hyperQExe, true)
	out.RestToolDir, out.RestAnalysisCli, out.RestReportCli, out.RestToolsReady =
		resolveTools(baseDir, out.NewUI, hyperQRestExe, false)

	return out
}

func resolveTools(launcherDir string, newUI bool, configuredExe string, isStress bool) (dir, analysisCli, reportCli string, ready bool) {
	analysisName := "HyperQAnalysisRestCli.exe"
	reportName := "HyperQReportRestCli.exe"
	libFolder := "restlib"
	analyzerFolder := "Analyzer Rest"
	devRepo := "Rest"
	if isStress {
		analysisName = "HyperQAnalysisCli.exe"
		reportName = "HyperQReportCli.exe"
		libFolder = "stresslib"
		analyzerFolder = "Analyzer Stress"
		devRepo = "HyperQStress"
	}

	var candidates []string
	if newUI {
		candidates = append(candidates, filepath.Join(launcherDir, libFolder))
	}
	if configuredExe != "" {
		candidates = append(candidates, filepath.Dir(configuredExe))
	}
	candidates = append(candidates,
		filepath.Join(launcherDir, libFolder),
		filepath.Join(launcherDir, "..", analyzerFolder, "bin"),
		filepath.Join(launcherDir, "..", "..", analyzerFolder, "bin"),
		filepath.Join(launcherDir, "..", "..", "..", "..", "..", devRepo, "bin", "x64", "Release", "net48"),
		filepath.Join(launcherDir, "..", "..", "..", "..", "..", devRepo, "bin", "x64", "Debug", "net48"),
		filepath.Join(launcherDir, "..", "..", "..", "..", "..", "..", devRepo, "bin", "x64", "Release", "net48"),
		filepath.Join(launcherDir, "..", "..", "..", "..", "..", "..", devRepo, "bin", "x64", "Debug", "net48"),
	)

	for _, c := range candidates {
		clean := filepath.Clean(c)
		a := filepath.Join(clean, analysisName)
		r := filepath.Join(clean, reportName)
		if fileExists(a) && fileExists(r) {
			return clean, a, r, true
		}
	}
	// Report expected primary location even when missing so the UI shows a clear diagnostic path.
	primary := filepath.Join(launcherDir, "..", analyzerFolder, "bin")
	if newUI {
		primary = filepath.Join(launcherDir, libFolder)
	} else if configuredExe != "" {
		primary = filepath.Dir(configuredExe)
	}
	primary = filepath.Clean(primary)
	return primary, filepath.Join(primary, analysisName), filepath.Join(primary, reportName), false
}

func readAllShared(path string) ([]byte, error) {
	f, err := openSharedRead(path)
	if err != nil {
		return nil, err
	}
	defer f.Close()
	return io.ReadAll(f)
}

func fileExists(path string) bool {
	info, err := os.Stat(path)
	return err == nil && !info.IsDir()
}

func dirExists(path string) bool {
	info, err := os.Stat(path)
	return err == nil && info.IsDir()
}
