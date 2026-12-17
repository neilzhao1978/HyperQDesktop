package agent

import (
	"bytes"
	"context"
	"errors"
	"fmt"
	"os"
	"os/exec"
	"path/filepath"
	"regexp"
	"strings"
	"time"
)

const (
	analysisTimeout = 20 * time.Minute
	reportTimeout   = 10 * time.Minute
	exitLicenseCode = 3
)

var ErrNoLicense = errors.New("no license tests remaining")

var okResultPattern = regexp.MustCompile(`(?m)^OK\s*\([^)]*\):\s*.+?\s+\[([^\]]*)\]\s*$`)

// CLIRunner executes the Stress and Rest analysis & report CLIs.
type CLIRunner interface {
	RunAnalysis(ctx context.Context, cfg BspConfig, kind TestKind, xmlPath, bspPath, userSID string, skipLicense bool) (summary string, err error)
	RunReport(ctx context.Context, cfg BspConfig, kind TestKind, bspPath, xlsxPath, pdfPath, userSID string) error
}

// DefaultCLIRunner invokes HyperQAnalysis(Rest)Cli.exe and HyperQReport(Rest)Cli.exe.
type DefaultCLIRunner struct{}

func (DefaultCLIRunner) RunAnalysis(ctx context.Context, cfg BspConfig, kind TestKind, xmlPath, bspPath, userSID string, skipLicense bool) (string, error) {
	toolDir := cfg.RestToolDir
	cliExe := cfg.RestAnalysisCli
	engineVar := "HYPERQRESTCLI_ENGINE_DIR"
	if kind == KindStress {
		toolDir = cfg.StressToolDir
		cliExe = cfg.StressAnalysisCli
		engineVar = "HYPERQCLI_ENGINE_DIR"
	}
	if !fileExists(cliExe) {
		return "", fmt.Errorf("analysis CLI not found: %s", cliExe)
	}

	engineSlotDir := filepath.Join(toolDir, "log", "engine", "agent1")
	_ = os.MkdirAll(engineSlotDir, 0o755)

	var args []string
	if skipLicense {
		args = append(args, "-hqlab")
	}
	args = append(args, xmlPath)

	runCtx, cancel := context.WithTimeout(ctx, analysisTimeout)
	defer cancel()

	cmd := exec.CommandContext(runCtx, cliExe, args...)
	cmd.Dir = toolDir
	env := append(os.Environ(), engineVar+"="+engineSlotDir)
	if strings.TrimSpace(userSID) != "" {
		env = append(env, "HYPERQ_LICENSE_USER_SID="+strings.TrimSpace(userSID))
	}
	cmd.Env = env

	var out bytes.Buffer
	cmd.Stdout = &out
	cmd.Stderr = &out
	err := cmd.Run()
	output := out.String()

	if err != nil {
		var exitErr *exec.ExitError
		if errors.As(err, &exitErr) && exitErr.ExitCode() == exitLicenseCode {
			return "", ErrNoLicense
		}
		return "", fmt.Errorf("analysis CLI failed (%v): %s", err, lastNonEmptyLine(output))
	}
	if !fileExists(bspPath) {
		return "", fmt.Errorf("analysis CLI exited 0 without creating %s (%s)", filepath.Base(bspPath), lastNonEmptyLine(output))
	}
	if m := okResultPattern.FindStringSubmatch(strings.ReplaceAll(output, "\r\n", "\n")); len(m) == 2 {
		return strings.TrimSpace(m[1]), nil
	}
	return "", nil
}

func (DefaultCLIRunner) RunReport(ctx context.Context, cfg BspConfig, kind TestKind, bspPath, xlsxPath, pdfPath, userSID string) error {
	toolDir := cfg.RestToolDir
	cliExe := cfg.RestReportCli
	if kind == KindStress {
		toolDir = cfg.StressToolDir
		cliExe = cfg.StressReportCli
	}
	if !fileExists(cliExe) {
		return fmt.Errorf("report CLI not found: %s", cliExe)
	}

	reportWorkDir := filepath.Join(toolDir, "log", "engine", "report1")
	if err := os.MkdirAll(reportWorkDir, 0o755); err != nil {
		return fmt.Errorf("create report working dir: %w", err)
	}

	var args []string
	if !cfg.SaveExcel {
		args = append(args, "-no-excel")
	} else if fileExists(pdfPath) && !fileExists(xlsxPath) {
		args = append(args, "-force")
	}
	if cfg.ReportOutputDir != "" {
		if err := os.MkdirAll(cfg.ReportOutputDir, 0o755); err != nil {
			return fmt.Errorf("create report output dir: %w", err)
		}
		args = append(args, "-out", cfg.ReportOutputDir)
	}
	args = append(args, bspPath)

	runCtx, cancel := context.WithTimeout(ctx, reportTimeout)
	defer cancel()

	cmd := exec.CommandContext(runCtx, cliExe, args...)
	cmd.Dir = reportWorkDir
	if strings.TrimSpace(userSID) != "" {
		cmd.Env = append(os.Environ(), "HYPERQ_LICENSE_USER_SID="+strings.TrimSpace(userSID))
	}

	var out bytes.Buffer
	cmd.Stdout = &out
	cmd.Stderr = &out
	err := cmd.Run()
	output := out.String()

	if err != nil {
		return fmt.Errorf("report CLI failed (%v): %s", err, lastNonEmptyLine(output))
	}
	if !fileExists(pdfPath) || (cfg.SaveExcel && !fileExists(xlsxPath)) {
		return fmt.Errorf("report output missing (%s)", lastNonEmptyLine(output))
	}
	return nil
}

func lastNonEmptyLine(s string) string {
	lines := strings.Split(strings.ReplaceAll(s, "\r\n", "\n"), "\n")
	for i := len(lines) - 1; i >= 0; i-- {
		line := strings.TrimSpace(lines[i])
		if line != "" {
			if len(line) > 300 {
				return line[:300]
			}
			return line
		}
	}
	return "no output"
}
