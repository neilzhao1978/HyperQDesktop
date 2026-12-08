//go:build !windows

package agent

func sendDesktopNotification(title, message string) bool {
	return false
}
