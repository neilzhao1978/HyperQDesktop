package agent

import (
	"bytes"
	"database/sql"
	"encoding/binary"
	"errors"
	"math"
	"os"
	"path/filepath"
	"testing"
	"time"
	"unicode/utf16"
)

// buildTestBIFF8XLS constructs a valid OLE2 Compound Document containing a BIFF8 Workbook stream
// with the given sheets and cells.
type testSheet struct {
	name  string
	cells []xlsCell
}

func buildTestBIFF8XLS(t *testing.T, sheets []testSheet) []byte {
	t.Helper()
	var wb bytes.Buffer
	writeRec := func(buf *bytes.Buffer, rtype uint16, payload []byte) {
		var hdr [4]byte
		binary.LittleEndian.PutUint16(hdr[0:2], rtype)
		binary.LittleEndian.PutUint16(hdr[2:4], uint16(len(payload)))
		buf.Write(hdr[:])
		buf.Write(payload)
	}
	encodeUTF16 := func(s string) []byte {
		u := utf16.Encode([]rune(s))
		out := make([]byte, len(u)*2)
		for i, c := range u {
			binary.LittleEndian.PutUint16(out[i*2:i*2+2], c)
		}
		return out
	}

	// Collect SST strings.
	var sst []string
	sstIndex := map[string]uint32{}
	addStr := func(s string) uint32 {
		if idx, ok := sstIndex[s]; ok {
			return idx
		}
		idx := uint32(len(sst))
		sst = append(sst, s)
		sstIndex[s] = idx
		return idx
	}
	for _, sh := range sheets {
		for _, c := range sh.cells {
			if !c.isNum {
				addStr(c.text)
			}
		}
	}

	// Build each sheet stream first so we know their sizes.
	sheetStreams := make([][]byte, len(sheets))
	for i, sh := range sheets {
		var sb bytes.Buffer
		var bof [16]byte
		binary.LittleEndian.PutUint16(bof[0:2], 0x0600)
		binary.LittleEndian.PutUint16(bof[2:4], 0x0010) // worksheet
		writeRec(&sb, 0x0809, bof[:])
		for _, c := range sh.cells {
			if c.isNum {
				var p [14]byte
				binary.LittleEndian.PutUint16(p[0:2], uint16(c.row))
				binary.LittleEndian.PutUint16(p[2:4], uint16(c.col))
				binary.LittleEndian.PutUint64(p[6:14], math.Float64bits(c.num))
				writeRec(&sb, 0x0203, p[:])
			} else {
				var p [10]byte
				binary.LittleEndian.PutUint16(p[0:2], uint16(c.row))
				binary.LittleEndian.PutUint16(p[2:4], uint16(c.col))
				binary.LittleEndian.PutUint32(p[6:10], sstIndex[c.text])
				writeRec(&sb, 0x00FD, p[:])
			}
		}
		writeRec(&sb, 0x000A, nil) // EOF
		sheetStreams[i] = sb.Bytes()
	}

	// Build SST payload.
	var sstBuf bytes.Buffer
	var sstHdr [8]byte
	binary.LittleEndian.PutUint32(sstHdr[0:4], uint32(len(sst)))
	binary.LittleEndian.PutUint32(sstHdr[4:8], uint32(len(sst)))
	sstBuf.Write(sstHdr[:])
	for _, s := range sst {
		u := utf16.Encode([]rune(s))
		var sh [3]byte
		binary.LittleEndian.PutUint16(sh[0:2], uint16(len(u)))
		sh[2] = 0x01 // UTF-16LE
		sstBuf.Write(sh[:])
		sstBuf.Write(encodeUTF16(s))
	}

	// Build globals with placeholder BOUNDSHEET offsets, then patch offsets.
	var bof [16]byte
	binary.LittleEndian.PutUint16(bof[0:2], 0x0600)
	binary.LittleEndian.PutUint16(bof[2:4], 0x0005) // workbook globals
	writeRec(&wb, 0x0809, bof[:])
	var cp [2]byte
	binary.LittleEndian.PutUint16(cp[:], 1200)
	writeRec(&wb, 0x0042, cp[:])

	bofOffsets := make([]int, len(sheets))
	for i, sh := range sheets {
		u := utf16.Encode([]rune(sh.name))
		p := make([]byte, 8+len(u)*2)
		p[6] = byte(len(u))
		p[7] = 0x01 // UTF-16LE
		copy(p[8:], encodeUTF16(sh.name))
		bofOffsets[i] = wb.Len() + 4 // offset of the 4-byte BOF field inside BOUNDSHEET payload
		writeRec(&wb, 0x0085, p)
	}
	writeRec(&wb, 0x00FC, sstBuf.Bytes())
	writeRec(&wb, 0x000A, nil) // Globals EOF

	wbBytes := wb.Bytes()
	for i, stream := range sheetStreams {
		pos := len(wbBytes)
		binary.LittleEndian.PutUint32(wbBytes[bofOffsets[i]:bofOffsets[i]+4], uint32(pos))
		wbBytes = append(wbBytes, stream...)
	}
	// Pad Workbook to >= 4096 bytes so it uses regular FAT sectors (avoiding mini-stream).
	if len(wbBytes) < 4096 {
		wbBytes = append(wbBytes, make([]byte, 4096-len(wbBytes))...)
	}

	// Wrap wbBytes in a minimal OLE2 Compound File (sector size = 512).
	const secSize = 512
	wbSectors := (len(wbBytes) + secSize - 1) / secSize
	// Layout: sector 0 = FAT, sector 1 = Directory, sectors 2..(2+wbSectors-1) = Workbook.
	totalSectors := 2 + wbSectors
	out := make([]byte, (1+totalSectors)*secSize)

	// Header (512 bytes)
	copy(out[0:8], ole2Magic)
	binary.LittleEndian.PutUint16(out[24:26], 0x003E) // minor version
	binary.LittleEndian.PutUint16(out[26:28], 0x0003) // major version 3
	binary.LittleEndian.PutUint16(out[28:30], 0xFFFE) // little-endian
	binary.LittleEndian.PutUint16(out[30:32], 9)      // sector shift (512)
	binary.LittleEndian.PutUint16(out[32:34], 6)      // mini sector shift (64)
	binary.LittleEndian.PutUint32(out[44:48], 1)      // num FAT sectors
	binary.LittleEndian.PutUint32(out[48:52], 1)      // first dir sector = 1
	binary.LittleEndian.PutUint32(out[56:60], 4096)   // mini cutoff
	binary.LittleEndian.PutUint32(out[60:64], 0xFFFFFFFE)
	binary.LittleEndian.PutUint32(out[68:72], 0xFFFFFFFE)
	for i := 0; i < 109; i++ {
		val := uint32(0xFFFFFFFF)
		if i == 0 {
			val = 0 // FAT is at sector 0
		}
		binary.LittleEndian.PutUint32(out[76+i*4:80+i*4], val)
	}

	// Sector 0: FAT
	fatOff := secSize
	for i := 0; i < secSize/4; i++ {
		binary.LittleEndian.PutUint32(out[fatOff+i*4:fatOff+(i+1)*4], 0xFFFFFFFF)
	}
	binary.LittleEndian.PutUint32(out[fatOff+0*4:fatOff+1*4], 0xFFFFFFFD) // FAT sector
	binary.LittleEndian.PutUint32(out[fatOff+1*4:fatOff+2*4], 0xFFFFFFFE) // Dir EOC
	for i := 0; i < wbSectors; i++ {
		next := uint32(2 + i + 1)
		if i == wbSectors-1 {
			next = 0xFFFFFFFE
		}
		binary.LittleEndian.PutUint32(out[fatOff+(2+i)*4:fatOff+(3+i)*4], next)
	}

	// Sector 1: Directory (Root Entry + Workbook)
	dirOff := 2 * secSize
	writeDirEntry := func(idx int, name string, entryType byte, startSec uint32, size uint32, child int32) {
		e := out[dirOff+idx*128 : dirOff+(idx+1)*128]
		u := utf16.Encode([]rune(name))
		for i, c := range u {
			binary.LittleEndian.PutUint16(e[i*2:i*2+2], c)
		}
		binary.LittleEndian.PutUint16(e[64:66], uint16((len(u)+1)*2))
		e[66] = entryType
		binary.LittleEndian.PutUint32(e[68:72], 0xFFFFFFFF)
		binary.LittleEndian.PutUint32(e[72:76], 0xFFFFFFFF)
		binary.LittleEndian.PutUint32(e[76:80], uint32(child))
		binary.LittleEndian.PutUint32(e[116:120], startSec)
		binary.LittleEndian.PutUint32(e[120:124], size)
	}
	writeDirEntry(0, "Root Entry", 5, 0xFFFFFFFE, 0, 1)
	writeDirEntry(1, "Workbook", 2, 2, uint32(len(wbBytes)), -1)

	// Sectors 2..: Workbook bytes
	copy(out[3*secSize:], wbBytes)
	return out
}

func TestParseCCTBytesReadsOnlyJingMaiTuSheet(t *testing.T) {
	// Numeric Excel serial date: 46360.68046296296 -> 2026-12-04 16:19:52
	xlsNumeric := buildTestBIFF8XLS(t, []testSheet{
		{
			name: "虚实图",
			cells: []xlsCell{
				{row: 4, col: 0, text: "被测人: "},
				{row: 4, col: 2, text: "错误姓名"},
				{row: 5, col: 0, text: "性别: "},
				{row: 5, col: 2, text: "女"},
			},
		},
		{
			name: "经脉图",
			cells: []xlsCell{
				{row: 4, col: 0, text: "被测人: "},
				{row: 4, col: 2, text: "郑海中"},
				{row: 4, col: 4, text: "出生日期:"},
				{row: 4, col: 5, text: "1968-11-13 59岁"},
				{row: 5, col: 0, text: "性别: "},
				{row: 5, col: 2, text: "男"},
				{row: 8, col: 4, text: "检测时间:"},
				{row: 8, col: 5, isNum: true, num: 46360.68046296296},
			},
		},
	})
	info, err := ParseCCTBytes(xlsNumeric)
	if err != nil {
		t.Fatalf("ParseCCTBytes numeric: %v", err)
	}
	if info.FileName != "郑海中-20261204-161952-59岁-男-CCT.xls" {
		t.Fatalf("got %q, want %q", info.FileName, "郑海中-20261204-161952-59岁-男-CCT.xls")
	}

	// Text exam time matching user example: 杨柳芳-20261208-110105-33岁-女-CCT.xls
	xlsText := buildTestBIFF8XLS(t, []testSheet{
		{
			name: "经脉图",
			cells: []xlsCell{
				{row: 4, col: 0, text: "被测人："},
				{row: 4, col: 2, text: "杨柳芳"},
				{row: 4, col: 4, text: "出生日期："},
				{row: 4, col: 5, text: "1993-05-01 33岁"},
				{row: 5, col: 0, text: "性别："},
				{row: 5, col: 2, text: "女"},
				{row: 8, col: 4, text: "检测时间："},
				{row: 8, col: 5, text: "2026/12/8 11:01:05"},
			},
		},
	})
	info2, err := ParseCCTBytes(xlsText)
	if err != nil {
		t.Fatalf("ParseCCTBytes text: %v", err)
	}
	if info2.FileName != "杨柳芳-20261208-110105-33岁-女-CCT.xls" {
		t.Fatalf("got %q, want %q", info2.FileName, "杨柳芳-20261208-110105-33岁-女-CCT.xls")
	}

	// Missing 经脉图 sheet
	missingSheet := buildTestBIFF8XLS(t, []testSheet{{name: "Sheet1", cells: []xlsCell{{row: 0, col: 0, text: "hello"}}}})
	if _, err := ParseCCTBytes(missingSheet); !errors.Is(err, errMissingCCTSheet) {
		t.Fatalf("missing sheet: got %v, want %v", err, errMissingCCTSheet)
	}

	// Invalid non-XLS bytes
	if _, err := ParseCCTBytes([]byte("not an excel file")); !errors.Is(err, errNotXLS) {
		t.Fatalf("invalid bytes: got %v, want %v", err, errNotXLS)
	}
}

func TestParseCCTSampleFileIfProvided(t *testing.T) {
	sample := os.Getenv("CCT_SAMPLE_XLS")
	if sample == "" {
		t.Skip("CCT_SAMPLE_XLS not set")
	}
	info, err := ParseCCTFile(sample)
	if err != nil {
		t.Fatalf("ParseCCTFile(%q): %v", sample, err)
	}
	t.Logf("Parsed real sample: name=%q gender=%q age=%d time=%s fileName=%q",
		info.PatientName, info.Gender, info.Age, info.ExamTime.Format("2006-01-02 15:04:05"), info.FileName)
	if info.FileName != "郑海中-20261204-161952-59岁-男-CCT.xls" {
		t.Fatalf("unexpected filename: %q", info.FileName)
	}
}

func TestCCTFolderWatchesRenamesAndUploadsToApiCct(t *testing.T) {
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

	// First pass: file just appeared, must wait 10 seconds before renaming/uploading.
	h.agent.Pass(t.Context())
	if _, err := os.Stat(originalPath); err != nil {
		t.Fatalf("file was renamed before stability delay: %v", err)
	}
	if len(h.service.received()) != 0 {
		t.Fatalf("file was uploaded before stability delay")
	}

	// Advance 10 seconds and run pass: file should be renamed on disk and uploaded to /api/cct.
	h.clock = h.clock.Add(10 * time.Second)
	h.agent.Pass(t.Context())

	wantName := "杨柳芳-20261208-110105-33岁-女-CCT.xls"
	renamedPath := filepath.Join(cctFolder, wantName)
	if _, err := os.Stat(originalPath); !errors.Is(err, os.ErrNotExist) {
		t.Fatalf("original file still exists after rename: %v", err)
	}
	if _, err := os.Stat(renamedPath); err != nil {
		t.Fatalf("renamed CCT file missing: %v", err)
	}

	reqs := h.service.received()
	if len(reqs) != 1 {
		t.Fatalf("expected 1 upload request, got %d", len(reqs))
	}
	req := reqs[0]
	if req.path != "/api/cct" || req.orgID != testOrgID || req.fileName != wantName ||
		req.contentType != "application/vnd.ms-excel" || req.hasType || !bytes.Equal(req.file, xlsBytes) {
		t.Fatalf("unexpected CCT request: path=%q org=%q name=%q ct=%q hasType=%v len=%d",
			req.path, req.orgID, req.fileName, req.contentType, req.hasType, len(req.file))
	}

	// Subsequent pass must not re-upload or report skipped.
	h.clock = h.clock.Add(15 * time.Second)
	h.agent.Pass(t.Context())
	if len(h.service.received()) != 1 {
		t.Fatalf("CCT file uploaded more than once: %d", len(h.service.received()))
	}
	if len(h.agent.State().Skipped) != 0 {
		t.Fatalf("unexpected skipped files: %+v", h.agent.State().Skipped)
	}

	// Corrupt .xls file in CCT folder is reported in Skipped.
	badPath := filepath.Join(cctFolder, "broken.xls")
	if err := os.WriteFile(badPath, []byte("not-an-xls-file"), 0o644); err != nil {
		t.Fatal(err)
	}
	if err := os.Chtimes(badPath, h.clock, h.clock); err != nil {
		t.Fatal(err)
	}
	h.agent.Pass(t.Context())
	h.clock = h.clock.Add(10 * time.Second)
	h.agent.Pass(t.Context())
	skipped := h.agent.State().Skipped
	if len(skipped) != 1 || skipped[0].FileName != "broken.xls" || skipped[0].Reason != errNotXLS.Error() {
		t.Fatalf("unexpected skipped list: %+v", skipped)
	}
}

func TestStoreMigratesV1DatabaseToAllowCCT(t *testing.T) {
	dbPath := filepath.Join(t.TempDir(), "legacy.db")
	raw, err := sql.Open("sqlite", dbPath)
	if err != nil {
		t.Fatal(err)
	}
	_, err = raw.Exec(`
		CREATE TABLE setting (key TEXT PRIMARY KEY, value TEXT NOT NULL);
		CREATE TABLE upload (
			id INTEGER PRIMARY KEY AUTOINCREMENT,
			kind TEXT NOT NULL CHECK (kind IN ('XML', 'PDF')),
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
		PRAGMA user_version = 1;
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
	if err := store.Record(t.Context(), KindCCT, "杨柳芳-20261208-110105-33岁-女-CCT.xls", "deadbeef", `D:\CCT\test.xls`, 100, now, now); err != nil {
		t.Fatalf("Record CCT after v1 migration: %v", err)
	}
	recent, err := store.Recent(t.Context(), 5)
	if err != nil || len(recent) != 1 || recent[0].Kind != KindCCT {
		t.Fatalf("recent after migration: %+v, err=%v", recent, err)
	}
}
