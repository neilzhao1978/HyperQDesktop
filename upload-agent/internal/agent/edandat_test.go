package agent

import (
	"archive/zip"
	"bytes"
	"context"
	"crypto/aes"
	"encoding/binary"
	"io"
	"log"
	"net/http"
	"net/http/httptest"
	"os"
	"path/filepath"
	"testing"
	"time"
)

func buildTestEdanDat(t *testing.T, versionMarker string, fields [][3]any) []byte {
	t.Helper()
	block, err := aes.NewCipher(edanDatAESKey)
	if err != nil {
		t.Fatal(err)
	}
	var out bytes.Buffer
	writeRaw := func(group, element uint16, payload []byte) {
		var hdr [8]byte
		binary.LittleEndian.PutUint16(hdr[0:2], group)
		binary.LittleEndian.PutUint16(hdr[2:4], element)
		binary.LittleEndian.PutUint32(hdr[4:8], uint32(len(payload)))
		out.Write(hdr[:])
		out.Write(payload)
	}
	writeRaw(0x003B, 0x2001, []byte(versionMarker))
	writeRaw(0x003B, 0x2003, []byte("KEP:101"))
	for _, f := range fields {
		group := uint16(f[0].(int))
		element := uint16(f[1].(int))
		raw := []byte(f[2].(string))
		paddedLen := ((4 + len(raw) + 15) / 16) * 16
		plain := make([]byte, paddedLen)
		binary.LittleEndian.PutUint32(plain[0:4], uint32(len(raw)))
		copy(plain[4:], raw)
		enc := make([]byte, paddedLen)
		for off := 0; off < paddedLen; off += 16 {
			block.Encrypt(enc[off:off+16], plain[off:off+16])
		}
		writeRaw(group, element, enc)
	}
	return out.Bytes()
}

func TestParseEdanDatBytes(t *testing.T) {
	dat := buildTestEdanDat(t, "EDAN:128", [][3]any{
		{0x0010, 0x0010, "郭四姣"},
		{0x0010, 0x0040, "F"},
		{0x0010, 0x1010, "51"},
		{0x003B, 0x0073, "Y"},
		{0x0008, 0x0020, "20260930115403"},
		{0x003B, 0x0012, "AUTO"},
	})
	info, err := ParseEdanDatBytes(dat)
	if err != nil {
		t.Fatalf("ParseEdanDatBytes failed: %v", err)
	}
	if info.FileName != "郭四姣-20260930-115403-51岁-女.dat" {
		t.Fatalf("unexpected filename: %s", info.FileName)
	}
	if info.PatientName != "郭四姣" || info.Gender != "女" || info.Age != 51 {
		t.Fatalf("unexpected info: %+v", info)
	}
}

func TestParseEdanDatBytesBirthDateFallback(t *testing.T) {
	dat := buildTestEdanDat(t, "EDAN:125", [][3]any{
		{0x0010, 0x0010, "张三"},
		{0x0010, 0x0040, "M"},
		{0x0010, 0x0030, "19800510"},
		{0x0008, 0x0020, "2026-09-30 11:54:03"},
	})
	info, err := ParseEdanDatBytes(dat)
	if err != nil {
		t.Fatalf("ParseEdanDatBytes failed: %v", err)
	}
	if info.FileName != "张三-20260930-115403-46岁-男.dat" {
		t.Fatalf("unexpected filename: %s", info.FileName)
	}
}

func TestParseEdanDatBytesRejectsInvalidMarker(t *testing.T) {
	if _, err := ParseEdanDatBytes([]byte("not an edan dat file at all!!!!")); err == nil {
		t.Fatal("expected error for invalid .dat")
	}
}

func TestAgentCopiesRenamesAndUploadsEdanDat(t *testing.T) {
	dir := t.TempDir()
	rawDir := filepath.Join(dir, "raw")
	edanDir := filepath.Join(dir, "edan")
	if err := os.MkdirAll(rawDir, 0o755); err != nil {
		t.Fatal(err)
	}
	if err := os.MkdirAll(edanDir, 0o755); err != nil {
		t.Fatal(err)
	}

	datBytes := buildTestEdanDat(t, "EDAN:125", [][3]any{
		{0x0010, 0x0010, "李四"},
		{0x0010, 0x0040, "M"},
		{0x0010, 0x1010, "45"},
		{0x0008, 0x0020, "20261225101530"},
		{0x003B, 0x0012, "STRESS"},
	})
	srcPath := filepath.Join(edanDir, "raw_001.dat")
	if err := os.WriteFile(srcPath, datBytes, 0o644); err != nil {
		t.Fatal(err)
	}

	var uploadedZipName string
	var uploadedInnerName string
	var uploadedInnerBytes []byte
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path != "/api/jobs" {
			t.Errorf("unexpected path %s", r.URL.Path)
		}
		if err := r.ParseMultipartForm(10 << 20); err != nil {
			t.Fatal(err)
		}
		file, header, err := r.FormFile("file")
		if err != nil {
			t.Fatal(err)
		}
		defer file.Close()
		uploadedZipName = header.Filename
		zipBytes, _ := io.ReadAll(file)
		zr, err := zip.NewReader(bytes.NewReader(zipBytes), int64(len(zipBytes)))
		if err != nil {
			t.Fatal(err)
		}
		if len(zr.File) != 1 {
			t.Fatalf("expected 1 entry in zip, got %d", len(zr.File))
		}
		uploadedInnerName = zr.File[0].Name
		rc, _ := zr.File[0].Open()
		uploadedInnerBytes, _ = io.ReadAll(rc)
		rc.Close()
		w.Header().Set("Content-Type", "application/json")
		w.WriteHeader(http.StatusAccepted)
		w.Write([]byte(`{"job":{"id":"job-1","examId":"exam-1","status":"QUEUED"}}`))
	}))
	defer server.Close()

	store, err := OpenStore(filepath.Join(dir, "agent.db"))
	if err != nil {
		t.Fatal(err)
	}
	defer store.Close()

	now := time.Now()
	settings := Settings{
		ServerURL: server.URL,
		OrgID:     "5d0f6c1e-8f4b-4a57-b1c3-0e2b9f4d7a21",
		OrgName:   "Test Clinic",
		Token:     "test-token-12345678",
		Folder1:   rawDir,
		Folder5:   edanDir,
	}
	if err := store.SaveSettings(context.Background(), settings, now); err != nil {
		t.Fatal(err)
	}

	tmpDir := filepath.Join(dir, "tmp")
	if err := os.MkdirAll(tmpDir, 0o755); err != nil {
		t.Fatal(err)
	}
	ag := New(store, NewClient("1.0.0"), log.New(io.Discard, "", 0), tmpDir)
	ag.StableFor = 10 * time.Second
	ag.Now = func() time.Time { return now }

	// Pass 1: observes raw_001.dat in edanDir.
	ag.Pass(context.Background())
	expectedName := "李四-20261225-101530-45岁-男.dat"
	copiedPath := filepath.Join(rawDir, expectedName)
	if _, err := os.Stat(copiedPath); !os.IsNotExist(err) {
		t.Fatalf("file should not be copied before StableFor elapses")
	}

	// Pass 2: after StableFor, raw_001.dat is copied+renamed into rawDir and observed there.
	now = now.Add(15 * time.Second)
	ag.Pass(context.Background())
	if _, err := os.Stat(copiedPath); err != nil {
		t.Fatalf("expected copied .dat in rawDir: %v", err)
	}
	// Original source file must still exist in edanDir.
	if _, err := os.Stat(srcPath); err != nil {
		t.Fatalf("original .dat should remain in edanDir: %v", err)
	}

	// Pass 3: after another StableFor, the copied .dat in rawDir is zipped and uploaded.
	// It stays in rawDir for 7 days so it remains available for inspection or re-upload.
	now = now.Add(15 * time.Second)
	ag.Pass(context.Background())
	if uploadedZipName != "李四-20261225-101530-45岁-男.zip" {
		t.Fatalf("unexpected uploaded zip name: %q", uploadedZipName)
	}
	if uploadedInnerName != expectedName {
		t.Fatalf("unexpected inner zip name: %q", uploadedInnerName)
	}
	if !bytes.Equal(uploadedInnerBytes, datBytes) {
		t.Fatalf("uploaded .dat bytes did not match original")
	}
	if _, err := os.Stat(copiedPath); err != nil {
		t.Fatalf("copied .dat in rawDir should be kept within 7 days after upload: %v", err)
	}
	if _, err := os.Stat(srcPath); err != nil {
		t.Fatalf("original .dat should remain in edanDir after upload: %v", err)
	}

	// Day 6: still within the 7-day window (today + previous 6 days), so the copy must remain.
	now = now.AddDate(0, 0, 6)
	ag.Pass(context.Background())
	if _, err := os.Stat(copiedPath); err != nil {
		t.Fatalf("copied .dat in rawDir should still be kept on day 6: %v", err)
	}

	// Day 7+: copied .dat in rawDir is kept permanently (no automatic 7-day deletion), original stays in edanDir.
	now = now.AddDate(0, 0, 1)
	ag.Pass(context.Background())
	if _, err := os.Stat(copiedPath); err != nil {
		t.Fatalf("copied .dat in rawDir should be kept even after 7 days, got err=%v", err)
	}
	if _, err := os.Stat(srcPath); err != nil {
		t.Fatalf("original .dat should still remain in edanDir: %v", err)
	}

	// Simulate an agent restart: a fresh Agent with the same store must not re-copy or re-upload the already uploaded file.
	restarted := New(store, NewClient("1.0.0"), log.New(io.Discard, "", 0), tmpDir)
	restarted.StableFor = 10 * time.Second
	restarted.Now = func() time.Time { return now }
	restarted.Pass(context.Background())
	now = now.Add(15 * time.Second)
	restarted.Pass(context.Background())
	if _, err := os.Stat(copiedPath); err != nil {
		t.Fatalf("copied .dat should still exist after restart, got err=%v", err)
	}
}

func TestAgentKeepsCopiedEdanDatOnFailedUploadAndKeepsDirectDat(t *testing.T) {
	dir := t.TempDir()
	rawDir := filepath.Join(dir, "raw")
	edanDir := filepath.Join(dir, "edan")
	if err := os.MkdirAll(rawDir, 0o755); err != nil {
		t.Fatal(err)
	}
	if err := os.MkdirAll(edanDir, 0o755); err != nil {
		t.Fatal(err)
	}

	copiedBytes := buildTestEdanDat(t, "EDAN:125", [][3]any{
		{0x0010, 0x0010, "赵六"},
		{0x0010, 0x0040, "M"},
		{0x0010, 0x1010, "52"},
		{0x0008, 0x0020, "20261225120000"},
	})
	srcPath := filepath.Join(edanDir, "raw_002.dat")
	if err := os.WriteFile(srcPath, copiedBytes, 0o644); err != nil {
		t.Fatal(err)
	}

	directBytes := buildTestEdanDat(t, "EDAN:125", [][3]any{
		{0x0010, 0x0010, "孙七"},
		{0x0010, 0x0040, "F"},
		{0x0010, 0x1010, "33"},
		{0x0008, 0x0020, "20261225120500"},
	})
	directPath := filepath.Join(rawDir, "孙七-20261225-120500-33岁-女.dat")
	if err := os.WriteFile(directPath, directBytes, 0o644); err != nil {
		t.Fatal(err)
	}

	succeed := false
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		w.Header().Set("Content-Type", "application/json")
		if !succeed {
			w.WriteHeader(http.StatusInternalServerError)
			w.Write([]byte(`{"message":"temporary failure"}`))
			return
		}
		w.WriteHeader(http.StatusAccepted)
		w.Write([]byte(`{"job":{"id":"job-2","examId":"exam-2","status":"QUEUED"}}`))
	}))
	defer server.Close()

	store, err := OpenStore(filepath.Join(dir, "agent.db"))
	if err != nil {
		t.Fatal(err)
	}
	defer store.Close()

	now := time.Now()
	settings := Settings{
		ServerURL: server.URL,
		OrgID:     "5d0f6c1e-8f4b-4a57-b1c3-0e2b9f4d7a21",
		OrgName:   "Test Clinic",
		Token:     "test-token-12345678",
		Folder1:   rawDir,
		Folder5:   edanDir,
	}
	if err := store.SaveSettings(context.Background(), settings, now); err != nil {
		t.Fatal(err)
	}

	tmpDir := filepath.Join(dir, "tmp")
	if err := os.MkdirAll(tmpDir, 0o755); err != nil {
		t.Fatal(err)
	}
	ag := New(store, NewClient("1.0.0"), log.New(io.Discard, "", 0), tmpDir)
	ag.StableFor = 10 * time.Second
	ag.Now = func() time.Time { return now }

	copiedPath := filepath.Join(rawDir, "赵六-20261225-120000-52岁-男.dat")

	// Observe, copy, and attempt upload while server returns 500.
	ag.Pass(context.Background())
	now = now.Add(15 * time.Second)
	ag.Pass(context.Background())
	now = now.Add(15 * time.Second)
	ag.Pass(context.Background())

	// Even after 7 days, an un-uploaded (RETRY) copied .dat must NOT be deleted.
	now = now.AddDate(0, 0, 7)
	ag.Scan(context.Background(), settings)
	if _, err := os.Stat(copiedPath); err != nil {
		t.Fatalf("copied .dat must remain in rawDir when upload has not succeeded: %v", err)
	}
	if _, err := os.Stat(directPath); err != nil {
		t.Fatalf("direct .dat must remain in rawDir: %v", err)
	}

	// Simulate restart and let retry succeed; on the next scan (already >= 7 days old), the uploaded copy is still kept.
	succeed = true
	now = now.Add(time.Hour)
	restarted := New(store, NewClient("1.0.0"), log.New(io.Discard, "", 0), tmpDir)
	restarted.StableFor = 10 * time.Second
	restarted.Now = func() time.Time { return now }
	restarted.Pass(context.Background()) // retry succeeds here
	restarted.Pass(context.Background()) // next scan keeps the >= 7-day-old uploaded copy

	if _, err := os.Stat(copiedPath); err != nil {
		t.Fatalf("copied .dat older than 7 days should be kept after upload succeeds, got err=%v", err)
	}
	if _, err := os.Stat(directPath); err != nil {
		t.Fatalf("direct .dat placed in rawDir must not be deleted even after 7 days: %v", err)
	}
	if _, err := os.Stat(srcPath); err != nil {
		t.Fatalf("original .dat in edanDir must not be deleted: %v", err)
	}
}

func TestAgentAutoUploadDisabledStillCopiesAndRenamesEdanDat(t *testing.T) {
	dir := t.TempDir()
	rawDir := filepath.Join(dir, "raw")
	edanDir := filepath.Join(dir, "edan")
	now := time.Now()
	yesterday := localDate(now).AddDate(0, 0, -1)
	oldFolder := filepath.Join(edanDir, yesterday.Format("2006"), yesterday.Format("01"), yesterday.Format("02"))
	for _, d := range []string{rawDir, oldFolder} {
		if err := os.MkdirAll(d, 0o755); err != nil {
			t.Fatal(err)
		}
	}

	todayBytes := buildTestEdanDat(t, "EDAN:125", [][3]any{
		{0x0010, 0x0010, "吴十"},
		{0x0010, 0x0040, "F"},
		{0x0010, 0x1010, "39"},
		{0x0008, 0x0020, "20261230101500"},
	})
	srcPath := filepath.Join(edanDir, "today_001.dat")
	if err := os.WriteFile(srcPath, todayBytes, 0o644); err != nil {
		t.Fatal(err)
	}

	oldBytes := buildTestEdanDat(t, "EDAN:125", [][3]any{
		{0x0010, 0x0010, "郑十一"},
		{0x0010, 0x0040, "M"},
		{0x0010, 0x1010, "60"},
		{0x0008, 0x0020, "20261229090000"},
	})
	oldPath := filepath.Join(oldFolder, "old_001.dat")
	if err := os.WriteFile(oldPath, oldBytes, 0o644); err != nil {
		t.Fatal(err)
	}

	// Also place a PDF in rawDir to ensure standard folders are not scanned/queued when auto-upload is disabled.
	if err := os.WriteFile(filepath.Join(rawDir, "吴十-20261230-101500-39岁-女.pdf"), []byte("%PDF-1.7 test"), 0o644); err != nil {
		t.Fatal(err)
	}

	requests := 0
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		requests++
		w.WriteHeader(http.StatusAccepted)
	}))
	defer server.Close()

	store, err := OpenStore(filepath.Join(dir, "agent.db"))
	if err != nil {
		t.Fatal(err)
	}
	defer store.Close()

	settings := Settings{
		AutoUploadDisabled:       true,
		Folder1:                  rawDir,
		Folder5:                  edanDir,
		Folder5IncludeSubfolders: true,
	}
	if !settings.Ready() || settings.UploadReady() {
		t.Fatalf("expected Ready=true and UploadReady=false, got Ready=%v UploadReady=%v", settings.Ready(), settings.UploadReady())
	}
	if err := store.SaveSettings(context.Background(), settings, now); err != nil {
		t.Fatal(err)
	}

	tmpDir := filepath.Join(dir, "tmp")
	if err := os.MkdirAll(tmpDir, 0o755); err != nil {
		t.Fatal(err)
	}
	ag := New(store, NewClient("1.0.0"), log.New(io.Discard, "", 0), tmpDir)
	ag.StableFor = 10 * time.Second
	ag.Now = func() time.Time { return now }

	ag.Pass(context.Background())
	now = now.Add(15 * time.Second)
	ag.Pass(context.Background())
	now = now.Add(15 * time.Second)
	ag.Pass(context.Background())

	copiedPath := filepath.Join(rawDir, "吴十-20261230-101500-39岁-女.dat")
	if _, err := os.Stat(copiedPath); err != nil {
		t.Fatalf("expected Edan .dat to be copied and renamed into rawDir: %v", err)
	}
	if requests != 0 {
		t.Fatalf("expected 0 HTTP upload requests when auto-upload is disabled, got %d", requests)
	}
	recent, err := store.Recent(context.Background(), 20)
	if err != nil {
		t.Fatal(err)
	}
	if len(recent) != 0 {
		t.Fatalf("expected 0 queued uploads when auto-upload is disabled, got %+v", recent)
	}
	// Earlier-day Edan .dat appears in Skipped with CanForceUpload=false.
	state := ag.State()
	if len(state.Skipped) != 1 || state.Skipped[0].Path != oldPath || state.Skipped[0].CanForceUpload {
		t.Fatalf("unexpected skipped state when auto-upload disabled: %+v", state.Skipped)
	}
	if err := ag.ForceUpload(context.Background(), oldPath); err != errAutoUploadDisabled {
		t.Fatalf("ForceUpload when auto-upload disabled = %v, want %v", err, errAutoUploadDisabled)
	}
}

func TestAgentEdanDatSubfolderSetting(t *testing.T) {
	dir := t.TempDir()
	rawDir := filepath.Join(dir, "raw")
	edanDir := filepath.Join(dir, "edan")
	nestedDir := filepath.Join(edanDir, "2026", "12")
	if err := os.MkdirAll(rawDir, 0o755); err != nil {
		t.Fatal(err)
	}
	if err := os.MkdirAll(nestedDir, 0o755); err != nil {
		t.Fatal(err)
	}

	datBytes := buildTestEdanDat(t, "EDAN:125", [][3]any{
		{0x0010, 0x0010, "王五"},
		{0x0010, 0x0040, "F"},
		{0x0010, 0x1010, "38"},
		{0x0008, 0x0020, "20261225112233"},
		{0x003B, 0x0012, "REST"},
	})
	nestedPath := filepath.Join(nestedDir, "nested_001.dat")
	if err := os.WriteFile(nestedPath, datBytes, 0o644); err != nil {
		t.Fatal(err)
	}

	store, err := OpenStore(filepath.Join(dir, "agent.db"))
	if err != nil {
		t.Fatal(err)
	}
	defer store.Close()

	// Fresh store defaults Folder5IncludeSubfolders to true.
	initial, err := store.Settings(context.Background())
	if err != nil {
		t.Fatal(err)
	}
	if !initial.Folder5IncludeSubfolders {
		t.Fatalf("expected Folder5IncludeSubfolders to default to true")
	}

	tmpDir := filepath.Join(dir, "tmp")
	if err := os.MkdirAll(tmpDir, 0o755); err != nil {
		t.Fatal(err)
	}
	now := time.Now()
	ag := New(store, NewClient("1.0.0"), log.New(io.Discard, "", 0), tmpDir)
	ag.StableFor = 10 * time.Second
	ag.Now = func() time.Time { return now }

	// When Folder5IncludeSubfolders is false (even if global IncludeSubfolders is true), nested .dat is ignored.
	disabled := Settings{
		ServerURL:                "http://127.0.0.1:8080",
		OrgID:                    "5d0f6c1e-8f4b-4a57-b1c3-0e2b9f4d7a21",
		Token:                    "test-token-12345678",
		Folder1:                  rawDir,
		Folder5:                  edanDir,
		Folder5IncludeSubfolders: false,
		IncludeSubfolders:        true,
	}
	ag.Scan(context.Background(), disabled)
	now = now.Add(15 * time.Second)
	ag.Scan(context.Background(), disabled)
	expectedPath := filepath.Join(rawDir, "王五-20261225-112233-38岁-女.dat")
	if _, err := os.Stat(expectedPath); !os.IsNotExist(err) {
		t.Fatalf("nested .dat should not be copied when Folder5IncludeSubfolders is false")
	}

	// When Folder5IncludeSubfolders is true (even if global IncludeSubfolders is false), nested .dat is copied.
	enabled := disabled
	enabled.Folder5IncludeSubfolders = true
	enabled.IncludeSubfolders = false
	if err := store.SaveSettings(context.Background(), enabled, now); err != nil {
		t.Fatal(err)
	}
	reloaded, err := store.Settings(context.Background())
	if err != nil || !reloaded.Folder5IncludeSubfolders || reloaded.IncludeSubfolders {
		t.Fatalf("unexpected reloaded settings: %+v, err=%v", reloaded, err)
	}
	ag.Scan(context.Background(), reloaded)
	now = now.Add(15 * time.Second)
	ag.Scan(context.Background(), reloaded)
	if _, err := os.Stat(expectedPath); err != nil {
		t.Fatalf("expected nested .dat to be copied into rawDir when Folder5IncludeSubfolders is true: %v", err)
	}
}

func TestEdanDateDirInWindow(t *testing.T) {
	root := filepath.Join(t.TempDir(), "data")
	// Test crossing a year boundary: now = 2026-01-03 => window is 2025-12-28 .. 2026-01-03.
	now := time.Date(2026, time.January, 3, 15, 30, 0, 0, time.Local)

	cases := []struct {
		rel  string
		want bool
	}{
		{"2024", false},
		{"2025", true},
		{"2026", true},
		{"2027", false},
		{filepath.Join("2025", "11"), false},
		{filepath.Join("2025", "12"), true},
		{filepath.Join("2026", "01"), true},
		{filepath.Join("2026", "02"), false},
		{filepath.Join("2025", "12", "27"), false},
		{filepath.Join("2025", "12", "28"), true},
		{filepath.Join("2025", "12", "31"), true},
		{filepath.Join("2026", "01", "01"), true},
		{filepath.Join("2026", "01", "03"), true},
		{filepath.Join("2026", "01", "04"), false},
		// Non-date folders are not pruned.
		{"clinic-a", true},
		{filepath.Join("2026", "misc"), true},
	}
	for _, tc := range cases {
		got := edanDateDirInWindow(root, filepath.Join(root, tc.rel), now)
		if got != tc.want {
			t.Errorf("edanDateDirInWindow(%q) = %v, want %v", tc.rel, got, tc.want)
		}
	}
}

func TestAgentEdanDatWatchesOnlyCurrentAndPreviousSixDays(t *testing.T) {
	dir := t.TempDir()
	rawDir := filepath.Join(dir, "raw")
	edanDir := filepath.Join(dir, "data")
	now := time.Now()
	today := localDate(now)
	sixDaysAgo := today.AddDate(0, 0, -6)
	sevenDaysAgo := today.AddDate(0, 0, -7)

	dateFolder := func(d time.Time) string {
		return filepath.Join(edanDir, d.Format("2006"), d.Format("01"), d.Format("02"))
	}
	for _, d := range []string{rawDir, dateFolder(today), dateFolder(sixDaysAgo), dateFolder(sevenDaysAgo)} {
		if err := os.MkdirAll(d, 0o755); err != nil {
			t.Fatal(err)
		}
	}

	writeDat := func(folder, name, patient, examStamp string) {
		data := buildTestEdanDat(t, "EDAN:125", [][3]any{
			{0x0010, 0x0010, patient},
			{0x0010, 0x0040, "M"},
			{0x0010, 0x1010, "40"},
			{0x0008, 0x0020, examStamp},
			{0x003B, 0x0012, "REST"},
		})
		if err := os.WriteFile(filepath.Join(folder, name), data, 0o644); err != nil {
			t.Fatal(err)
		}
	}

	writeDat(dateFolder(today), "a.dat", "今天患者", "20261225090000")
	writeDat(dateFolder(sixDaysAgo), "b.dat", "六天前患者", "20261219090000")
	writeDat(dateFolder(sevenDaysAgo), "c.dat", "七天前患者", "20261218090000")

	store, err := OpenStore(filepath.Join(dir, "agent.db"))
	if err != nil {
		t.Fatal(err)
	}
	defer store.Close()

	tmpDir := filepath.Join(dir, "tmp")
	if err := os.MkdirAll(tmpDir, 0o755); err != nil {
		t.Fatal(err)
	}
	ag := New(store, NewClient("1.0.0"), log.New(io.Discard, "", 0), tmpDir)
	ag.StableFor = 10 * time.Second
	ag.Now = func() time.Time { return now }

	settings := Settings{
		ServerURL:                "http://127.0.0.1:8080",
		OrgID:                    "5d0f6c1e-8f4b-4a57-b1c3-0e2b9f4d7a21",
		Token:                    "test-token-12345678",
		Folder1:                  rawDir,
		Folder5:                  edanDir,
		Folder5IncludeSubfolders: true,
		IncludeSubfolders:        false,
	}
	if err := store.SaveSettings(context.Background(), settings, now); err != nil {
		t.Fatal(err)
	}

	ag.Scan(context.Background(), settings)
	now = now.Add(15 * time.Second)
	ag.Scan(context.Background(), settings)

	if _, err := os.Stat(filepath.Join(rawDir, "今天患者-20261225-090000-40岁-男.dat")); err != nil {
		t.Fatalf("expected today's .dat to be auto-copied: %v", err)
	}
	sixDaysCopied := filepath.Join(rawDir, "六天前患者-20261219-090000-40岁-男.dat")
	if _, err := os.Stat(sixDaysCopied); !os.IsNotExist(err) {
		t.Fatalf("expected 6-days-ago .dat NOT to be auto-copied")
	}
	if _, err := os.Stat(filepath.Join(rawDir, "七天前患者-20261218-090000-40岁-男.dat")); !os.IsNotExist(err) {
		t.Fatalf("expected 7-days-ago .dat folder to be pruned and NOT copied")
	}

	// The 6-days-ago file must appear in Skipped with CanForceUpload=true; the 7-days-ago file is pruned.
	state := ag.State()
	sixDaysSrc := filepath.Join(dateFolder(sixDaysAgo), "b.dat")
	if len(state.Skipped) != 1 {
		t.Fatalf("expected 1 skipped file, got %+v", state.Skipped)
	}
	if state.Skipped[0].Path != sixDaysSrc || state.Skipped[0].Reason != reasonOld || !state.Skipped[0].CanForceUpload {
		t.Fatalf("unexpected skipped entry: %+v", state.Skipped[0])
	}

	// Force-uploading the 6-days-ago file copies it into rawDir, queues it, and removes it from Skipped.
	if err := ag.ForceUpload(context.Background(), sixDaysSrc); err != nil {
		t.Fatalf("ForceUpload failed: %v", err)
	}
	if _, err := os.Stat(sixDaysCopied); err != nil {
		t.Fatalf("expected force-uploaded .dat to be copied into rawDir: %v", err)
	}
	if got := len(ag.State().Skipped); got != 0 {
		t.Fatalf("expected 0 skipped files immediately after ForceUpload, got %+v", ag.State().Skipped)
	}
	status, exists, err := store.UploadStatus(context.Background(), "六天前患者-20261219-090000-40岁-男.dat", mustHash(t, sixDaysSrc))
	if err != nil || !exists || status != StatusPending {
		t.Fatalf("expected forced upload to be PENDING, got exists=%v status=%q err=%v", exists, status, err)
	}

	// Subsequent scans must not re-list the forced file in Skipped.
	ag.Scan(context.Background(), settings)
	if got := len(ag.State().Skipped); got != 0 {
		t.Fatalf("expected 0 skipped files on rescan after ForceUpload, got %+v", ag.State().Skipped)
	}
}

func mustHash(t *testing.T, path string) string {
	t.Helper()
	sha, _, err := hashFile(path)
	if err != nil {
		t.Fatal(err)
	}
	return sha
}

func TestEdanDatFolderExcludesXMLAndEmptyExcludesDAT(t *testing.T) {
	dir := t.TempDir()
	rawDir := filepath.Join(dir, "raw")
	edanDir := filepath.Join(dir, "edan")
	if err := os.MkdirAll(rawDir, 0o755); err != nil {
		t.Fatal(err)
	}
	if err := os.MkdirAll(edanDir, 0o755); err != nil {
		t.Fatal(err)
	}

	datBytes := buildTestEdanDat(t, "EDAN:125", [][3]any{
		{0x0010, 0x0010, "周九"},
		{0x0010, 0x0040, "M"},
		{0x0010, 0x1010, "48"},
		{0x0008, 0x0020, "20261228100000"},
	})
	datPath := filepath.Join(rawDir, "周九-20261228-100000-48岁-男.dat")
	xmlPath := filepath.Join(rawDir, "周九-20261228-100000-48岁-男.xml")
	pdfPath := filepath.Join(rawDir, "周九-20261228-100000-48岁-男.pdf")
	if err := os.WriteFile(datPath, datBytes, 0o644); err != nil {
		t.Fatal(err)
	}
	if err := os.WriteFile(xmlPath, []byte("<restingecg/>"), 0o644); err != nil {
		t.Fatal(err)
	}
	if err := os.WriteFile(pdfPath, []byte("%PDF-1.7 report"), 0o644); err != nil {
		t.Fatal(err)
	}

	var uploaded []string
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if err := r.ParseMultipartForm(10 << 20); err != nil {
			t.Fatal(err)
		}
		file, header, err := r.FormFile("file")
		if err != nil {
			t.Fatal(err)
		}
		file.Close()
		uploaded = append(uploaded, r.URL.Path+":"+header.Filename)
		w.Header().Set("Content-Type", "application/json")
		w.WriteHeader(http.StatusAccepted)
		if r.URL.Path == "/api/pdfs" {
			w.Write([]byte(`{"pdf":{"id":"pdf-1","examId":"exam-1","status":"STORED"}}`))
		} else {
			w.Write([]byte(`{"job":{"id":"job-1","examId":"exam-1","status":"QUEUED"}}`))
		}
	}))
	defer server.Close()

	// Case 1: Folder5 (Raw Edan DAT) is configured -> upload .dat (and .pdf), ignore .xml.
	store1, err := OpenStore(filepath.Join(dir, "agent1.db"))
	if err != nil {
		t.Fatal(err)
	}
	defer store1.Close()

	now := time.Now()
	settingsWithDat := Settings{
		ServerURL: server.URL,
		OrgID:     "5d0f6c1e-8f4b-4a57-b1c3-0e2b9f4d7a21",
		Token:     "test-token-12345678",
		Folder1:   rawDir,
		Folder5:   edanDir,
	}
	if err := store1.SaveSettings(context.Background(), settingsWithDat, now); err != nil {
		t.Fatal(err)
	}
	tmp1 := filepath.Join(dir, "tmp1")
	if err := os.MkdirAll(tmp1, 0o755); err != nil {
		t.Fatal(err)
	}
	ag1 := New(store1, NewClient("1.0.0"), log.New(io.Discard, "", 0), tmp1)
	ag1.StableFor = 10 * time.Second
	ag1.Now = func() time.Time { return now }

	ag1.Pass(context.Background())
	now = now.Add(15 * time.Second)
	ag1.Pass(context.Background())

	recent1, err := store1.Recent(context.Background(), 20)
	if err != nil {
		t.Fatal(err)
	}
	if len(recent1) != 2 {
		t.Fatalf("with Folder5 set: expected 2 uploads (.dat + .pdf), got %d: %+v", len(recent1), recent1)
	}
	for _, u := range recent1 {
		if u.Kind == KindXML {
			t.Fatalf("with Folder5 set: .xml must be ignored, got %+v", u)
		}
	}
	if len(ag1.State().Skipped) != 0 {
		t.Fatalf("with Folder5 set: ignored .xml must not appear in Skipped, got %+v", ag1.State().Skipped)
	}
	if err := ag1.ForceUpload(context.Background(), xmlPath); err != errForceUploadUnsupported {
		t.Fatalf("with Folder5 set: ForceUpload(.xml) = %v, want %v", err, errForceUploadUnsupported)
	}

	// Case 2: Folder5 (Raw Edan DAT) is empty -> upload .xml (and .pdf), ignore .dat.
	store2, err := OpenStore(filepath.Join(dir, "agent2.db"))
	if err != nil {
		t.Fatal(err)
	}
	defer store2.Close()

	settingsWithoutDat := Settings{
		ServerURL: server.URL,
		OrgID:     "5d0f6c1e-8f4b-4a57-b1c3-0e2b9f4d7a21",
		Token:     "test-token-12345678",
		Folder1:   rawDir,
		Folder5:   "",
	}
	if err := store2.SaveSettings(context.Background(), settingsWithoutDat, now); err != nil {
		t.Fatal(err)
	}
	tmp2 := filepath.Join(dir, "tmp2")
	if err := os.MkdirAll(tmp2, 0o755); err != nil {
		t.Fatal(err)
	}
	ag2 := New(store2, NewClient("1.0.0"), log.New(io.Discard, "", 0), tmp2)
	ag2.StableFor = 10 * time.Second
	ag2.Now = func() time.Time { return now }

	ag2.Pass(context.Background())
	now = now.Add(15 * time.Second)
	ag2.Pass(context.Background())

	recent2, err := store2.Recent(context.Background(), 20)
	if err != nil {
		t.Fatal(err)
	}
	if len(recent2) != 2 {
		t.Fatalf("with Folder5 empty: expected 2 uploads (.xml + .pdf), got %d: %+v", len(recent2), recent2)
	}
	for _, u := range recent2 {
		if u.Kind == KindDAT {
			t.Fatalf("with Folder5 empty: .dat must be ignored, got %+v", u)
		}
	}
	if len(ag2.State().Skipped) != 0 {
		t.Fatalf("with Folder5 empty: ignored .dat must not appear in Skipped, got %+v", ag2.State().Skipped)
	}
	if err := ag2.ForceUpload(context.Background(), datPath); err != errForceUploadUnsupported {
		t.Fatalf("with Folder5 empty: ForceUpload(.dat) = %v, want %v", err, errForceUploadUnsupported)
	}
}
