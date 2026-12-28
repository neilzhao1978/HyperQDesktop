//go:build windows

package agent

import (
	"bytes"
	"os"
	"path/filepath"
	"syscall"
	"testing"
	"time"
)

func TestCCTUploadSucceedsWhileFileOpenedInExcel(t *testing.T) {
	h := newHarness(t)
	cctFolder := filepath.Join(t.TempDir(), "cct")
	if err := os.MkdirAll(cctFolder, 0o755); err != nil {
		t.Fatal(err)
	}
	settings, err := h.agent.Store.Settings(t.Context())
	if err != nil {
		t.Fatal(err)
	}
	settings.Folder3 = cctFolder
	if err := h.agent.Store.SaveSettings(t.Context(), settings, h.clock); err != nil {
		t.Fatal(err)
	}

	xlsBytes := buildTestBIFF8XLS(t, []testSheet{
		{
			name: "经脉图",
			cells: []xlsCell{
				{row: 4, col: 0, text: "被测人: "},
				{row: 4, col: 2, text: "杨柳芳"},
				{row: 4, col: 4, text: "出生日期:"},
				{row: 4, col: 5, text: "1993-05-01 33岁"},
				{row: 5, col: 0, text: "性别: "},
				{row: 5, col: 2, text: "女"},
				{row: 8, col: 4, text: "检测时间:"},
				{row: 8, col: 5, text: "2026/12/8 11:01:05"},
			},
		},
	})

	originalPath := filepath.Join(cctFolder, "1.xls")
	if err := os.WriteFile(originalPath, xlsBytes, 0o644); err != nil {
		t.Fatal(err)
	}
	if err := os.Chtimes(originalPath, h.clock, h.clock); err != nil {
		t.Fatal(err)
	}

	// Excel also creates a ~$ owner lock file beside the workbook; it must be ignored.
	lockPath := filepath.Join(cctFolder, "~$1.xls")
	if err := os.WriteFile(lockPath, []byte("excel-lock"), 0o644); err != nil {
		t.Fatal(err)
	}
	if err := os.Chtimes(lockPath, h.clock, h.clock); err != nil {
		t.Fatal(err)
	}

	// Simulate Excel holding the .xls file open: GENERIC_READ|GENERIC_WRITE with FILE_SHARE_READ only
	// (no FILE_SHARE_WRITE, no FILE_SHARE_DELETE — so os.Rename fails with ERROR_SHARING_VIOLATION).
	pathp, err := syscall.UTF16PtrFromString(fixWinLongPath(originalPath))
	if err != nil {
		t.Fatal(err)
	}
	handle, err := syscall.CreateFile(
		pathp,
		syscall.GENERIC_READ|syscall.GENERIC_WRITE,
		syscall.FILE_SHARE_READ,
		nil,
		syscall.OPEN_EXISTING,
		syscall.FILE_ATTRIBUTE_NORMAL,
		0,
	)
	if err != nil {
		t.Fatalf("CreateFile simulating Excel lock: %v", err)
	}
	defer syscall.CloseHandle(handle)

	h.agent.Pass(t.Context())
	h.clock = h.clock.Add(10 * time.Second)
	h.agent.Pass(t.Context())

	wantName := "杨柳芳-20261208-110105-33岁-女-CCT.xls"
	reqs := h.service.received()
	if len(reqs) != 1 {
		t.Fatalf("expected 1 CCT upload while file is open in Excel, got %d", len(reqs))
	}
	req := reqs[0]
	if req.path != "/api/cct" || req.fileName != wantName || !bytes.Equal(req.file, xlsBytes) {
		t.Fatalf("unexpected CCT request: path=%q name=%q len=%d", req.path, req.fileName, len(req.file))
	}

	// Original file remains at its path since Excel prevented rename, and ~$ lock file is not reported in Skipped.
	if _, err := os.Stat(originalPath); err != nil {
		t.Fatalf("original file should still exist: %v", err)
	}
	if len(h.agent.State().Skipped) != 0 {
		t.Fatalf("unexpected skipped files: %+v", h.agent.State().Skipped)
	}

	// Temp directory should have no leftover cct-*.xls or upload-*.xls files.
	entries, err := os.ReadDir(h.agent.TempDir)
	if err != nil {
		t.Fatal(err)
	}
	if len(entries) != 0 {
		t.Fatalf("expected empty temp dir after upload, found %d entries", len(entries))
	}

	// Subsequent pass must not re-upload.
	h.clock = h.clock.Add(15 * time.Second)
	h.agent.Pass(t.Context())
	if len(h.service.received()) != 1 {
		t.Fatalf("CCT file uploaded more than once: %d", len(h.service.received()))
	}
}
