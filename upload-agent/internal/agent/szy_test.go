package agent

import (
	"bytes"
	"compress/zlib"
	"database/sql"
	"errors"
	"fmt"
	"os"
	"path/filepath"
	"testing"
	"time"
)

// buildTestSZYPDF constructs a valid two-page PDF with FlateDecode streams, ToUnicode CMaps,
// and an ActualText span (mirroring Chromium/Skia PDFs like 2.pdf) so page 1 has the target
// patient metadata and page 2 has different metadata that must be ignored.
func buildTestSZYPDF(t *testing.T) []byte {
	t.Helper()
	deflate := func(s string) []byte {
		var buf bytes.Buffer
		w := zlib.NewWriter(&buf)
		w.Write([]byte(s))
		w.Close()
		return buf.Bytes()
	}

	// ToUnicode CMap for F1 (Chinese labels & values) and F2 (ASCII digits/punctuation).
	cmapF1 := `/CIDInit /ProcSet findresource begin
12 dict begin
begincmap
1 begincodespacerange
<00> <FF>
endcodespacerange
12 beginbfchar
<01> <59D3>
<02> <540D>
<03> <5510>
<04> <52A1>
<05> <79C0>
<06> <6027>
<07> <522B>
<08> <2F25>
<09> <5E74>
<0A> <9F84>
<0B> <68C0>
<0C> <6D4B>
<0D> <65F6>
<0E> <95F4>
endbfchar
endcmap
end
end`
	cmapF2 := `/CIDInit /ProcSet findresource begin
12 dict begin
begincmap
1 begincodespacerange
<00> <FF>
endcodespacerange
2 beginbfrange
<10> <19> <0030>
endbfrange
3 beginbfchar
<20> <002D>
<21> <0020>
<22> <003A>
endbfchar
endcmap
end
end`

	// Page 1 content: 姓名 唐务秀, 性别 女 (via ActualText overriding Kangxi radical 0x2F25), 年龄 70, 检测时间 2026-12-07 20:21:12
	page1Content := `BT
/F1 16 Tf
1 0 0 -1 76 426 Tm
<01> Tj
48 0 Td <02> Tj
ET
BT
/F1 16 Tf
1 0 0 -1 172 426 Tm
<030405> Tj
ET
BT
/F1 16 Tf
1 0 0 -1 76 477 Tm
<06> Tj
48 0 Td <07> Tj
ET
BT
/Span<</ActualText <FEFF5973> >> BDC
/F1 16 Tf
1 0 0 -1 172 477 Tm
<08> Tj
EMC
ET
BT
/F1 16 Tf
1 0 0 -1 76 529 Tm
<09> Tj
48 0 Td <0A> Tj
ET
BT
/F2 16 Tf
1 0 0 -1 172 529 Tm
<1710> Tj
ET
BT
/F1 16 Tf
1 0 0 -1 76 580 Tm
<0B0C0D0E> Tj
ET
BT
/F2 16 Tf
1 0 0 -1 172 580 Tm
[<12101216201112201017211210221211221112>] TJ
ET`

	// Page 2 content: different patient (must not be read)
	page2Content := `BT
/F2 16 Tf
1 0 0 -1 76 426 Tm
(Page 2 ignored) Tj
ET`

	c1 := deflate(page1Content)
	c2 := deflate(page2Content)
	u1 := deflate(cmapF1)
	u2 := deflate(cmapF2)

	var out bytes.Buffer
	out.WriteString("%PDF-1.4\n")
	offsets := make([]int, 10) // objects 1..9
	writeObj := func(num int, body string, stream []byte) {
		offsets[num] = out.Len()
		fmt.Fprintf(&out, "%d 0 obj\n%s", num, body)
		if stream != nil {
			out.WriteString("\nstream\n")
			out.Write(stream)
			out.WriteString("\nendstream")
		}
		out.WriteString("\nendobj\n")
	}

	writeObj(1, `<</Type /Catalog /Pages 2 0 R>>`, nil)
	writeObj(2, `<</Type /Pages /Count 2 /Kids [3 0 R 9 0 R]>>`, nil)
	writeObj(3, `<</Type /Page /Parent 2 0 R /Resources <</Font <</F1 5 0 R /F2 6 0 R>>>> /Contents 4 0 R>>`, nil)
	writeObj(4, fmt.Sprintf(`<</Filter /FlateDecode /Length %d>>`, len(c1)), c1)
	writeObj(5, `<</Type /Font /Subtype /Type3 /ToUnicode 7 0 R>>`, nil)
	writeObj(6, `<</Type /Font /Subtype /Type0 /ToUnicode 8 0 R>>`, nil)
	writeObj(7, fmt.Sprintf(`<</Filter /FlateDecode /Length %d>>`, len(u1)), u1)
	writeObj(8, fmt.Sprintf(`<</Filter /FlateDecode /Length %d>>`, len(u2)), u2)
	writeObj(9, fmt.Sprintf(`<</Type /Page /Parent 2 0 R /Resources <</Font <</F2 6 0 R>>>> /Contents 10 0 R>>`), nil)
	// Add obj 10 for page 2 content
	offsets = append(offsets, out.Len())
	fmt.Fprintf(&out, "10 0 obj\n<</Filter /FlateDecode /Length %d>>\nstream\n", len(c2))
	out.Write(c2)
	out.WriteString("\nendstream\nendobj\n")

	xrefOff := out.Len()
	fmt.Fprintf(&out, "xref\n0 %d\n", len(offsets))
	out.WriteString("0000000000 65535 f \n")
	for i := 1; i < len(offsets); i++ {
		fmt.Fprintf(&out, "%010d 00000 n \n", offsets[i])
	}
	fmt.Fprintf(&out, "trailer\n<</Size %d /Root 1 0 R>>\nstartxref\n%d\n%%%%EOF\n", len(offsets), xrefOff)
	return out.Bytes()
}

func TestParseSZYBytesExtractsFirstPageMetadata(t *testing.T) {
	pdf := buildTestSZYPDF(t)
	info, err := ParseSZYBytes(pdf)
	if err != nil {
		t.Fatalf("ParseSZYBytes: %v", err)
	}
	want := "唐务秀-20261207-202112-70岁-女-SZY.pdf"
	if info.FileName != want {
		t.Fatalf("got %q, want %q", info.FileName, want)
	}
	if info.PatientName != "唐务秀" || info.Gender != "女" || info.Age != 70 {
		t.Fatalf("unexpected info: %+v", info)
	}

	if _, err := ParseSZYBytes([]byte("not a pdf")); err == nil || err.Error() != reasonNotPDF {
		t.Fatalf("invalid bytes: got %v, want %q", err, reasonNotPDF)
	}
}

func TestParseSZYSampleFileIfProvided(t *testing.T) {
	sample := os.Getenv("SZY_SAMPLE_PDF")
	if sample == "" {
		t.Skip("SZY_SAMPLE_PDF not set")
	}
	info, err := ParseSZYFile(sample)
	if err != nil {
		t.Fatalf("ParseSZYFile(%q): %v", sample, err)
	}
	t.Logf("Parsed real SZY sample: name=%q gender=%q age=%d time=%s fileName=%q",
		info.PatientName, info.Gender, info.Age, info.ExamTime.Format("2006-01-02 15:04:05"), info.FileName)
	want := "唐务秀-20261207-202112-70岁-女-SZY.pdf"
	if info.FileName != want {
		t.Fatalf("got %q, want %q", info.FileName, want)
	}
}

func TestSZYFolderWatchesRenamesAndUploadsToApiSzy(t *testing.T) {
	h := newHarness(t)
	szyFolder := filepath.Join(t.TempDir(), "szy")
	if err := os.MkdirAll(szyFolder, 0o755); err != nil {
		t.Fatal(err)
	}
	settings, err := h.agent.Store.Settings(t.Context())
	if err != nil {
		t.Fatal(err)
	}
	settings.Folder4 = szyFolder
	if err := h.agent.Store.SaveSettings(t.Context(), settings, h.clock); err != nil {
		t.Fatal(err)
	}

	pdfBytes := buildTestSZYPDF(t)
	originalPath := filepath.Join(szyFolder, "2.pdf")
	if err := os.WriteFile(originalPath, pdfBytes, 0o644); err != nil {
		t.Fatal(err)
	}
	if err := os.Chtimes(originalPath, h.clock, h.clock); err != nil {
		t.Fatal(err)
	}

	// First pass: file just appeared, must wait 10 seconds before renaming/uploading.
	h.agent.Pass(t.Context())
	if _, err := os.Stat(originalPath); err != nil {
		t.Fatalf("file was renamed before stability delay: %v", err)
	}
	if len(h.service.received()) != 0 {
		t.Fatalf("file was uploaded before stability delay")
	}

	// Advance 10 seconds and run pass: file should be renamed on disk and uploaded to /api/szy.
	h.clock = h.clock.Add(10 * time.Second)
	h.agent.Pass(t.Context())

	wantName := "唐务秀-20261207-202112-70岁-女-SZY.pdf"
	renamedPath := filepath.Join(szyFolder, wantName)
	if _, err := os.Stat(originalPath); !errors.Is(err, os.ErrNotExist) {
		t.Fatalf("original file still exists after rename: %v", err)
	}
	if _, err := os.Stat(renamedPath); err != nil {
		t.Fatalf("renamed SZY file missing: %v", err)
	}

	reqs := h.service.received()
	if len(reqs) != 1 {
		t.Fatalf("expected 1 upload request, got %d", len(reqs))
	}
	req := reqs[0]
	if req.path != "/api/szy" || req.orgID != testOrgID || req.fileName != wantName ||
		req.contentType != "application/pdf" || req.hasType || !bytes.Equal(req.file, pdfBytes) {
		t.Fatalf("unexpected SZY request: path=%q org=%q name=%q ct=%q hasType=%v len=%d",
			req.path, req.orgID, req.fileName, req.contentType, req.hasType, len(req.file))
	}

	// Subsequent pass must not re-upload or report skipped.
	h.clock = h.clock.Add(15 * time.Second)
	h.agent.Pass(t.Context())
	if len(h.service.received()) != 1 {
		t.Fatalf("SZY file uploaded more than once: %d", len(h.service.received()))
	}
	if len(h.agent.State().Skipped) != 0 {
		t.Fatalf("unexpected skipped files: %+v", h.agent.State().Skipped)
	}

	// Corrupt .pdf file in SZY folder is reported in Skipped.
	badPath := filepath.Join(szyFolder, "broken.pdf")
	if err := os.WriteFile(badPath, []byte("not-a-pdf-file"), 0o644); err != nil {
		t.Fatal(err)
	}
	if err := os.Chtimes(badPath, h.clock, h.clock); err != nil {
		t.Fatal(err)
	}
	h.agent.Pass(t.Context())
	h.clock = h.clock.Add(10 * time.Second)
	h.agent.Pass(t.Context())
	skipped := h.agent.State().Skipped
	if len(skipped) != 1 || skipped[0].FileName != "broken.pdf" || skipped[0].Reason != reasonNotPDF {
		t.Fatalf("unexpected skipped list: %+v", skipped)
	}
}

func TestStoreMigratesV2DatabaseToAllowSZY(t *testing.T) {
	dbPath := filepath.Join(t.TempDir(), "v2.db")
	raw, err := sql.Open("sqlite", dbPath)
	if err != nil {
		t.Fatal(err)
	}
	_, err = raw.Exec(`
		CREATE TABLE setting (key TEXT PRIMARY KEY, value TEXT NOT NULL);
		CREATE TABLE upload (
			id INTEGER PRIMARY KEY AUTOINCREMENT,
			kind TEXT NOT NULL CHECK (kind IN ('XML', 'PDF', 'CCT')),
			file_name TEXT NOT NULL,
			sha256 TEXT NOT NULL,
			path TEXT NOT NULL,
			size INTEGER NOT NULL,
			status TEXT NOT NULL,
			attempts INTEGER NOT NULL DEFAULT 0,
			http_status INTEGER,
			message TEXT,
			org_id TEXT,
			org_name TEXT,
			job_id TEXT,
			exam_id TEXT,
			pdf_id TEXT,
			server_status TEXT,
			waveforms TEXT,
			created_at INTEGER NOT NULL,
			next_attempt_at INTEGER NOT NULL,
			last_attempt_at INTEGER,
			uploaded_at INTEGER,
			UNIQUE (file_name, sha256)
		);
		CREATE TABLE seen_file (
			path TEXT PRIMARY KEY,
			size INTEGER NOT NULL,
			mod_time INTEGER NOT NULL,
			upload_id INTEGER NOT NULL REFERENCES upload(id)
		);
		PRAGMA user_version = 2;
	`)
	if err != nil {
		raw.Close()
		t.Fatal(err)
	}
	raw.Close()

	store, err := OpenStore(dbPath)
	if err != nil {
		t.Fatalf("OpenStore migration: %v", err)
	}
	defer store.Close()

	now := time.Now()
	if err := store.Record(t.Context(), KindSZY, "唐务秀-20261207-202112-70岁-女-SZY.pdf", "deadbeef", `D:\SZY\test.pdf`, 100, now, now); err != nil {
		t.Fatalf("Record SZY after v2 migration: %v", err)
	}
	recent, err := store.Recent(t.Context(), 5)
	if err != nil || len(recent) != 1 || recent[0].Kind != KindSZY {
		t.Fatalf("recent after migration: %+v, err=%v", recent, err)
	}
}
