//go:build windows

package agent

import (
	"syscall"
	"unsafe"

	"golang.org/x/sys/windows"
)

var (
	modKernel32                     = windows.NewLazySystemDLL("kernel32.dll")
	procWTSGetActiveConsoleSession  = modKernel32.NewProc("WTSGetActiveConsoleSessionId")
	modWtsapi32                     = windows.NewLazySystemDLL("wtsapi32.dll")
	procWTSSendMessageW             = modWtsapi32.NewProc("WTSSendMessageW")
)

const (
	wtsCurrentServerHandle = 0
	invalidSessionID       = 0xFFFFFFFF
	mbOK                   = 0x00000000
	mbIconWarning          = 0x00000030
)

// sendDesktopNotification displays a non-blocking Windows warning popup in the active interactive
// desktop session (works even when running as LocalSystem in Session 0). Returns true if delivered.
func sendDesktopNotification(title, message string) bool {
	r0, _, _ := procWTSGetActiveConsoleSession.Call()
	sessionID := uint32(r0)
	if sessionID == invalidSessionID {
		return false
	}
	titleUTF16, err := syscall.UTF16FromString(title)
	if err != nil {
		return false
	}
	msgUTF16, err := syscall.UTF16FromString(message)
	if err != nil {
		return false
	}
	titleBytes := uint32((len(titleUTF16) - 1) * 2)
	msgBytes := uint32((len(msgUTF16) - 1) * 2)
	var response uint32
	ok, _, _ := procWTSSendMessageW.Call(
		uintptr(wtsCurrentServerHandle),
		uintptr(sessionID),
		uintptr(unsafe.Pointer(&titleUTF16[0])),
		uintptr(titleBytes),
		uintptr(unsafe.Pointer(&msgUTF16[0])),
		uintptr(msgBytes),
		uintptr(mbOK|mbIconWarning),
		0, // timeout = 0 (no auto-dismiss)
		uintptr(unsafe.Pointer(&response)),
		0, // bWait = FALSE (do not block the service)
	)
	return ok != 0
}
