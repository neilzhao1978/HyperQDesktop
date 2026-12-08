//go:build !windows

package agent

import (
	"io/fs"
	"time"
)

func savedTime(info fs.FileInfo) time.Time { return info.ModTime() }
