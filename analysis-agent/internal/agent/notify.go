package agent

import (
	"fmt"
	"os"
	"path/filepath"
	"strings"
	"time"

	"github.com/neilzhao1978/HyperQDesktop/analysis-agent/internal/license"
)

const (
	DefaultLicenseLowThreshold = 20
	MaxLicenseLowThreshold     = 9999
)

// defaultNotifyStampPath matches BspUniform1\LowLicenseNotifier.StampFilePath so the desktop launcher
// and the background service coordinate and never pop twice on the same day.
func defaultNotifyStampPath() string {
	programData := os.Getenv("ProgramData")
	if programData == "" {
		programData = `C:\ProgramData`
	}
	return filepath.Join(programData, "BSP", "HyperQ", "license_notify_date.txt")
}

// buildLowLicenseMessage returns a reminder text if either Stress or Rest has a finite counter below threshold.
func buildLowLicenseMessage(rest, stress license.Status, threshold int) string {
	if threshold <= 0 {
		return ""
	}
	var parts []string
	if stress.Licensed && !stress.Unlimited && stress.Remaining < threshold {
		parts = append(parts, fmt.Sprintf("运动分析剩余 %d 次", stress.Remaining))
	}
	if rest.Licensed && !rest.Unlimited && rest.Remaining < threshold {
		parts = append(parts, fmt.Sprintf("静息分析剩余 %d 次", rest.Remaining))
	}
	if len(parts) == 0 {
		return ""
	}
	return fmt.Sprintf("%s（低于提醒阈值 %d 次），请及时联系补充授权。", strings.Join(parts, "，"), threshold)
}

func alreadyNotifiedToday(stampPath string, now time.Time) bool {
	raw, err := os.ReadFile(stampPath)
	if err != nil {
		return false
	}
	return strings.TrimSpace(string(raw)) == now.In(time.Local).Format("2006-01-02")
}

func markNotifiedToday(stampPath string, now time.Time) error {
	if err := os.MkdirAll(filepath.Dir(stampPath), 0o755); err != nil {
		return err
	}
	today := now.In(time.Local).Format("2006-01-02")
	return os.WriteFile(stampPath, []byte(today), 0o644)
}
