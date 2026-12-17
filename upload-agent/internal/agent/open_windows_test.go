//go:build windows

package agent

import (
	"os"
	"path/filepath"
	"testing"
)

func TestOpenSharedReadAllowsConcurrentReadAndRename(t *testing.T) {
	dir := t.TempDir()
	src := filepath.Join(dir, "sample.xml")
	dst := filepath.Join(dir, "renamed.xml")
	if err := os.WriteFile(src, []byte("<AnnotatedECG/>"), 0o644); err != nil {
		t.Fatalf("write: %v", err)
	}

	f1, err := openSharedRead(src)
	if err != nil {
		t.Fatalf("first openSharedRead: %v", err)
	}
	defer f1.Close()

	f2, err := openSharedRead(src)
	if err != nil {
		t.Fatalf("second openSharedRead: %v", err)
	}
	defer f2.Close()

	// FILE_SHARE_DELETE permits atomic rename/replace while readers still have the file open.
	if err := os.Rename(src, dst); err != nil {
		t.Fatalf("rename while openSharedRead handles active failed: %v", err)
	}
}
