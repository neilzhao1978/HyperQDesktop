//go:build !windows

package agent

import "os"

func openSharedRead(name string) (*os.File, error) {
	return os.Open(name)
}

func isPlatformSharingError(_ error) bool {
	return false
}
