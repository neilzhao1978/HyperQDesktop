package agent

import (
	"bytes"
	"encoding/binary"
	"errors"
	"fmt"
	"io"
	"math"
	"regexp"
	"sort"
	"strconv"
	"strings"
	"time"
	"unicode/utf16"

	"golang.org/x/text/encoding/simplifiedchinese"
)

const cctSheetName = "经脉图"

var ole2Magic = []byte{0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1}

// Fixed error messages so the UI can translate them cleanly.
var (
	errNotXLS          = errors.New("The file is not a valid XLS file.")
	errXLSSize         = errors.New("CCT file exceeds 200 MB.")
	errMissingCCTSheet = errors.New("The XLS file does not contain the 经脉图 sheet.")
	errMissingCCTInfo  = errors.New("Could not parse patient name, gender, age, and exam time from the 经脉图 sheet.")
	errCCTNameConflict = errors.New("A different file with the target CCT filename already exists.")
)

// CCTInfo holds the patient metadata extracted from the 经脉图 sheet of a CCT .xls file.
type CCTInfo struct {
	PatientName string
	Gender      string // 男 or 女
	Age         int
	ExamTime    time.Time
	FileName    string // <patientName>-<yyyyMMdd>-<HHmmss>-<age>岁-<gender>-CCT.xls
}

type xlsCell struct {
	row   int
	col   int
	isNum bool
	num   float64
	text  string
}

var (
	ageInTextPattern  = regexp.MustCompile(`(\d{1,3})\s*岁`)
	birthDatePattern  = regexp.MustCompile(`(\d{4})[-/.年](\d{1,2})[-/.月](\d{1,2})`)
	cctTextTimeFormat = []string{
		"2006/1/2 15:04:05",
		"2006/1/2 15:04",
		"2006-1-2 15:04:05",
		"2006-1-2 15:04",
		"2006.1.2 15:04:05",
		"2006.1.2 15:04",
		"2006年1月2日 15:04:05",
		"2006年1月2日 15:04",
		"20060102 15:04:05",
		"20060102 15:04",
	}
)

// ParseCCTFile reads the 经脉图 sheet of an Excel .xls (BIFF8 OLE2) file and returns its patient info and target filename.
func ParseCCTFile(path string) (CCTInfo, error) {
	file, err := openSharedRead(path)
	if err != nil {
		return CCTInfo{}, err
	}
	defer file.Close()
	info, err := file.Stat()
	if err != nil {
		return CCTInfo{}, err
	}
	if info.Size() == 0 {
		return CCTInfo{}, errors.New(reasonEmpty)
	}
	if info.Size() > maxUploadBytes {
		return CCTInfo{}, errXLSSize
	}
	data, err := io.ReadAll(io.LimitReader(file, maxUploadBytes+1))
	if err != nil {
		return CCTInfo{}, err
	}
	if int64(len(data)) > maxUploadBytes {
		return CCTInfo{}, errXLSSize
	}
	return ParseCCTBytes(data)
}

// ParseCCTBytes parses BIFF8 .xls bytes, reading only the 经脉图 sheet.
func ParseCCTBytes(data []byte) (CCTInfo, error) {
	wb, err := extractOLE2Workbook(data)
	if err != nil {
		return CCTInfo{}, err
	}
	cells, date1904, err := readBIFF8Sheet(wb, cctSheetName)
	if err != nil {
		return CCTInfo{}, err
	}
	return extractCCTInfo(cells, date1904)
}

func hasOLE2Header(head []byte) bool {
	return len(head) >= len(ole2Magic) && bytes.Equal(head[:len(ole2Magic)], ole2Magic)
}

func extractOLE2Workbook(data []byte) ([]byte, error) {
	if len(data) < 512 || !hasOLE2Header(data) {
		return nil, errNotXLS
	}
	sectorShift := binary.LittleEndian.Uint16(data[30:32])
	miniSectorShift := binary.LittleEndian.Uint16(data[32:34])
	if sectorShift < 9 || sectorShift > 12 || miniSectorShift < 4 || miniSectorShift >= sectorShift {
		return nil, errNotXLS
	}
	sectorSize := 1 << sectorShift
	miniSectorSize := 1 << miniSectorShift
	numFAT := int(binary.LittleEndian.Uint32(data[44:48]))
	firstDir := int32(binary.LittleEndian.Uint32(data[48:52]))
	miniCutoff := binary.LittleEndian.Uint32(data[56:60])
	firstMiniFAT := int32(binary.LittleEndian.Uint32(data[60:64]))
	numMiniFAT := int(binary.LittleEndian.Uint32(data[64:68]))
	firstDIFAT := int32(binary.LittleEndian.Uint32(data[68:72]))
	numDIFAT := int(binary.LittleEndian.Uint32(data[72:76]))

	sectorSlice := func(sec int32) ([]byte, bool) {
		if sec < 0 {
			return nil, false
		}
		off := int(sec+1) * sectorSize
		if off < 0 || off+sectorSize > len(data) {
			return nil, false
		}
		return data[off : off+sectorSize], true
	}

	// Build DIFAT sector list.
	difat := make([]int32, 0, 109+numDIFAT*(sectorSize/4))
	for i := 0; i < 109; i++ {
		difat = append(difat, int32(binary.LittleEndian.Uint32(data[76+i*4:80+i*4])))
	}
	curDIFAT := firstDIFAT
	seenDIFAT := map[int32]bool{}
	for i := 0; i < numDIFAT && curDIFAT >= 0; i++ {
		if seenDIFAT[curDIFAT] {
			break
		}
		seenDIFAT[curDIFAT] = true
		sec, ok := sectorSlice(curDIFAT)
		if !ok {
			break
		}
		entries := sectorSize / 4
		for j := 0; j < entries-1; j++ {
			difat = append(difat, int32(binary.LittleEndian.Uint32(sec[j*4:(j+1)*4])))
		}
		curDIFAT = int32(binary.LittleEndian.Uint32(sec[(entries-1)*4 : entries*4]))
	}

	// Build FAT.
	if numFAT > len(difat) {
		numFAT = len(difat)
	}
	fat := make([]int32, 0, numFAT*(sectorSize/4))
	for i := 0; i < numFAT; i++ {
		sec, ok := sectorSlice(difat[i])
		if !ok {
			continue
		}
		for j := 0; j < sectorSize; j += 4 {
			fat = append(fat, int32(binary.LittleEndian.Uint32(sec[j:j+4])))
		}
	}

	readChain := func(start int32, maxSize int) []byte {
		var out bytes.Buffer
		seen := map[int32]bool{}
		for s := start; s >= 0 && int(s) < len(fat) && !seen[s]; s = fat[s] {
			seen[s] = true
			sec, ok := sectorSlice(s)
			if !ok {
				break
			}
			out.Write(sec)
			if maxSize > 0 && out.Len() >= maxSize {
				break
			}
		}
		b := out.Bytes()
		if maxSize > 0 && len(b) > maxSize {
			return b[:maxSize]
		}
		return b
	}

	dirBytes := readChain(firstDir, 0)
	if len(dirBytes) < 128 {
		return nil, errNotXLS
	}

	var rootStart int32 = -2
	var rootSize uint32
	var wbStart int32 = -2
	var wbSize uint32
	foundWB := false

	for off := 0; off+128 <= len(dirBytes); off += 128 {
		entry := dirBytes[off : off+128]
		nameLen := int(binary.LittleEndian.Uint16(entry[64:66]))
		if nameLen < 2 || nameLen > 64 {
			continue
		}
		name := decodeUTF16LE(entry[:nameLen-2])
		entryType := entry[66]
		startSec := int32(binary.LittleEndian.Uint32(entry[116:120]))
		size := binary.LittleEndian.Uint32(entry[120:124])
		if entryType == 5 { // Root Entry
			rootStart = startSec
			rootSize = size
		} else if entryType == 2 && (strings.EqualFold(name, "Workbook") || strings.EqualFold(name, "Book")) {
			wbStart = startSec
			wbSize = size
			foundWB = true
		}
	}
	if !foundWB || wbSize == 0 {
		return nil, errNotXLS
	}
	if wbSize < miniCutoff && firstMiniFAT >= 0 && numMiniFAT > 0 && rootStart >= 0 {
		miniStream := readChain(rootStart, int(rootSize))
		miniFATBytes := readChain(firstMiniFAT, numMiniFAT*sectorSize)
		miniFAT := make([]int32, len(miniFATBytes)/4)
		for i := range miniFAT {
			miniFAT[i] = int32(binary.LittleEndian.Uint32(miniFATBytes[i*4 : (i+1)*4]))
		}
		var out bytes.Buffer
		seen := map[int32]bool{}
		for s := wbStart; s >= 0 && int(s) < len(miniFAT) && !seen[s]; s = miniFAT[s] {
			seen[s] = true
			start := int(s) * miniSectorSize
			end := start + miniSectorSize
			if start < 0 || end > len(miniStream) {
				break
			}
			out.Write(miniStream[start:end])
			if out.Len() >= int(wbSize) {
				break
			}
		}
		b := out.Bytes()
		if len(b) > int(wbSize) {
			b = b[:wbSize]
		}
		return b, nil
	}
	return readChain(wbStart, int(wbSize)), nil
}

type biffRecord struct {
	rtype   uint16
	payload []byte
}

func iterBIFFRecords(wb []byte, start int, fn func(rec biffRecord) bool) {
	pos := start
	for pos+4 <= len(wb) {
		rtype := binary.LittleEndian.Uint16(wb[pos : pos+2])
		rlen := int(binary.LittleEndian.Uint16(wb[pos+2 : pos+4]))
		pos += 4
		if pos+rlen > len(wb) {
			break
		}
		payload := wb[pos : pos+rlen]
		pos += rlen
		if !fn(biffRecord{rtype: rtype, payload: payload}) {
			break
		}
		if rtype == 0x000A { // EOF
			break
		}
	}
}

func readBIFF8Sheet(wb []byte, targetSheet string) ([]xlsCell, bool, error) {
	var sstChunks [][]byte
	inSST := false
	date1904 := false
	codepage := uint16(1200)
	targetBOF := -1

	iterBIFFRecords(wb, 0, func(rec biffRecord) bool {
		if rec.rtype == 0x00FC { // SST
			sstChunks = [][]byte{rec.payload}
			inSST = true
			return true
		}
		if rec.rtype == 0x003C && inSST { // CONTINUE
			sstChunks = append(sstChunks, rec.payload)
			return true
		}
		inSST = false
		switch rec.rtype {
		case 0x0022: // DATE1904
			if len(rec.payload) >= 2 && binary.LittleEndian.Uint16(rec.payload[0:2]) != 0 {
				date1904 = true
			}
		case 0x0042: // CODEPAGE
			if len(rec.payload) >= 2 {
				codepage = binary.LittleEndian.Uint16(rec.payload[0:2])
			}
		case 0x0085: // BOUNDSHEET
			if len(rec.payload) >= 8 {
				bof := int(binary.LittleEndian.Uint32(rec.payload[0:4]))
				cch := int(rec.payload[6])
				flags := rec.payload[7]
				name := decodeBIFFString(rec.payload[8:], cch, flags&1 != 0, codepage)
				if strings.TrimSpace(name) == targetSheet && targetBOF < 0 {
					targetBOF = bof
				}
			}
		}
		return true
	})

	if targetBOF < 0 || targetBOF >= len(wb) {
		return nil, false, errMissingCCTSheet
	}

	sst, err := parseSST(sstChunks, codepage)
	if err != nil {
		return nil, false, err
	}

	var cells []xlsCell
	var pendingFormula *xlsCell
	const maxHeaderRow = 50

	iterBIFFRecords(wb, targetBOF, func(rec biffRecord) bool {
		if rec.rtype == 0x0207 && pendingFormula != nil { // STRING (cached formula string result)
			if len(rec.payload) >= 3 {
				cch := int(binary.LittleEndian.Uint16(rec.payload[0:2]))
				flags := rec.payload[2]
				off := 3
				if flags&0x08 != 0 {
					off += 2
				}
				if flags&0x04 != 0 {
					off += 4
				}
				if off <= len(rec.payload) {
					pendingFormula.text = decodeBIFFString(rec.payload[off:], cch, flags&1 != 0, codepage)
					cells = append(cells, *pendingFormula)
				}
			}
			pendingFormula = nil
			return true
		}
		pendingFormula = nil

		switch rec.rtype {
		case 0x00FD: // LABELSST
			if len(rec.payload) >= 10 {
				row := int(binary.LittleEndian.Uint16(rec.payload[0:2]))
				col := int(binary.LittleEndian.Uint16(rec.payload[2:4]))
				idx := int(binary.LittleEndian.Uint32(rec.payload[6:10]))
				if row <= maxHeaderRow && idx >= 0 && idx < len(sst) {
					cells = append(cells, xlsCell{row: row, col: col, text: sst[idx]})
				}
			}
		case 0x0204, 0x00D6: // LABEL, RSTRING
			if len(rec.payload) >= 9 {
				row := int(binary.LittleEndian.Uint16(rec.payload[0:2]))
				col := int(binary.LittleEndian.Uint16(rec.payload[2:4]))
				cch := int(binary.LittleEndian.Uint16(rec.payload[6:8]))
				flags := rec.payload[8]
				if row <= maxHeaderRow {
					text := decodeBIFFString(rec.payload[9:], cch, flags&1 != 0, codepage)
					cells = append(cells, xlsCell{row: row, col: col, text: text})
				}
			}
		case 0x0203: // NUMBER
			if len(rec.payload) >= 14 {
				row := int(binary.LittleEndian.Uint16(rec.payload[0:2]))
				col := int(binary.LittleEndian.Uint16(rec.payload[2:4]))
				if row <= maxHeaderRow {
					val := math.Float64frombits(binary.LittleEndian.Uint64(rec.payload[6:14]))
					cells = append(cells, xlsCell{row: row, col: col, isNum: true, num: val})
				}
			}
		case 0x027E: // RK
			if len(rec.payload) >= 10 {
				row := int(binary.LittleEndian.Uint16(rec.payload[0:2]))
				col := int(binary.LittleEndian.Uint16(rec.payload[2:4]))
				if row <= maxHeaderRow {
					rk := binary.LittleEndian.Uint32(rec.payload[6:10])
					cells = append(cells, xlsCell{row: row, col: col, isNum: true, num: decodeRK(rk)})
				}
			}
		case 0x00BD: // MULRK
			if len(rec.payload) >= 12 {
				row := int(binary.LittleEndian.Uint16(rec.payload[0:2]))
				colFirst := int(binary.LittleEndian.Uint16(rec.payload[2:4]))
				if row <= maxHeaderRow {
					count := (len(rec.payload) - 6) / 6
					for i := 0; i < count; i++ {
						rk := binary.LittleEndian.Uint32(rec.payload[4+i*6+2 : 4+i*6+6])
						cells = append(cells, xlsCell{row: row, col: colFirst + i, isNum: true, num: decodeRK(rk)})
					}
				}
			}
		case 0x0006: // FORMULA
			if len(rec.payload) >= 14 {
				row := int(binary.LittleEndian.Uint16(rec.payload[0:2]))
				col := int(binary.LittleEndian.Uint16(rec.payload[2:4]))
				if row <= maxHeaderRow {
					if rec.payload[12] == 0xFF && rec.payload[13] == 0xFF {
						if rec.payload[6] == 0x00 { // String result follows in STRING record
							pendingFormula = &xlsCell{row: row, col: col}
						}
					} else {
						val := math.Float64frombits(binary.LittleEndian.Uint64(rec.payload[6:14]))
						cells = append(cells, xlsCell{row: row, col: col, isNum: true, num: val})
					}
				}
			}
		}
		return true
	})

	return cells, date1904, nil
}

type sstReader struct {
	chunks [][]byte
	ci     int
	off    int
}

func (r *sstReader) readBytes(n int) ([]byte, error) {
	out := make([]byte, 0, n)
	for len(out) < n {
		for r.ci < len(r.chunks) && r.off >= len(r.chunks[r.ci]) {
			r.ci++
			r.off = 0
		}
		if r.ci >= len(r.chunks) {
			return nil, errNotXLS
		}
		rem := len(r.chunks[r.ci]) - r.off
		take := min(n-len(out), rem)
		out = append(out, r.chunks[r.ci][r.off:r.off+take]...)
		r.off += take
	}
	return out, nil
}

func (r *sstReader) skip(n int) error {
	for n > 0 {
		for r.ci < len(r.chunks) && r.off >= len(r.chunks[r.ci]) {
			r.ci++
			r.off = 0
		}
		if r.ci >= len(r.chunks) {
			return errNotXLS
		}
		rem := len(r.chunks[r.ci]) - r.off
		take := min(n, rem)
		r.off += take
		n -= take
	}
	return nil
}

func parseSST(chunks [][]byte, codepage uint16) ([]string, error) {
	if len(chunks) == 0 {
		return nil, nil
	}
	r := &sstReader{chunks: chunks}
	header, err := r.readBytes(8)
	if err != nil {
		return nil, err
	}
	unique := int(binary.LittleEndian.Uint32(header[4:8]))
	if unique < 0 || unique > 1_000_000 {
		return nil, errNotXLS
	}
	result := make([]string, 0, unique)
	for i := 0; i < unique; i++ {
		prefix, err := r.readBytes(3)
		if err != nil {
			return nil, err
		}
		cch := int(binary.LittleEndian.Uint16(prefix[0:2]))
		flags := prefix[2]
		isUTF16 := flags&0x01 != 0
		hasExt := flags&0x04 != 0
		hasRT := flags&0x08 != 0
		var rtRuns int
		if hasRT {
			b, err := r.readBytes(2)
			if err != nil {
				return nil, err
			}
			rtRuns = int(binary.LittleEndian.Uint16(b))
		}
		var extLen int
		if hasExt {
			b, err := r.readBytes(4)
			if err != nil {
				return nil, err
			}
			extLen = int(binary.LittleEndian.Uint32(b))
		}
		var sb strings.Builder
		remChars := cch
		for remChars > 0 {
			if r.off >= len(r.chunks[r.ci]) {
				r.ci++
				r.off = 0
				if r.ci >= len(r.chunks) || len(r.chunks[r.ci]) == 0 {
					return nil, errNotXLS
				}
				contFlag := r.chunks[r.ci][0]
				r.off = 1
				isUTF16 = contFlag&0x01 != 0
			}
			bpc := 1
			if isUTF16 {
				bpc = 2
			}
			availChars := (len(r.chunks[r.ci]) - r.off) / bpc
			if availChars <= 0 {
				return nil, errNotXLS
			}
			take := min(remChars, availChars)
			raw := r.chunks[r.ci][r.off : r.off+take*bpc]
			r.off += take * bpc
			sb.WriteString(decodeBIFFString(raw, take, isUTF16, codepage))
			remChars -= take
		}
		if rtRuns > 0 {
			if err := r.skip(rtRuns * 4); err != nil {
				return nil, err
			}
		}
		if extLen > 0 {
			if err := r.skip(extLen); err != nil {
				return nil, err
			}
		}
		result = append(result, sb.String())
	}
	return result, nil
}

func decodeBIFFString(raw []byte, cch int, isUTF16 bool, codepage uint16) string {
	if isUTF16 {
		n := min(cch*2, len(raw))
		return decodeUTF16LE(raw[:n])
	}
	n := min(cch, len(raw))
	b := raw[:n]
	if codepage == 936 {
		if decoded, err := simplifiedchinese.GBK.NewDecoder().Bytes(b); err == nil {
			return string(decoded)
		}
	}
	runes := make([]rune, len(b))
	for i, ch := range b {
		runes[i] = rune(ch)
	}
	return string(runes)
}

func decodeUTF16LE(b []byte) string {
	n := len(b) / 2
	u := make([]uint16, n)
	for i := 0; i < n; i++ {
		u[i] = binary.LittleEndian.Uint16(b[i*2 : i*2+2])
	}
	return string(utf16.Decode(u))
}

func decodeRK(rk uint32) float64 {
	var val float64
	if rk&0x02 != 0 {
		val = float64(int32(rk) >> 2)
	} else {
		bits := uint64(rk&0xFFFFFFFC) << 32
		val = math.Float64frombits(bits)
	}
	if rk&0x01 != 0 {
		val /= 100
	}
	return val
}

func excelSerialToTime(serial float64, date1904 bool) (time.Time, bool) {
	if math.IsNaN(serial) || math.IsInf(serial, 0) || serial < 1 || serial > 2958465 {
		return time.Time{}, false
	}
	days := int(math.Floor(serial))
	secs := int(math.Round((serial - float64(days)) * 86400))
	var epoch time.Time
	if date1904 {
		epoch = time.Date(1904, 1, 1, 0, 0, 0, 0, time.UTC)
	} else {
		// Excel 1900 leap-year bug: serial 60 is the non-existent 1900-02-29.
		if days < 60 {
			epoch = time.Date(1899, 12, 31, 0, 0, 0, 0, time.UTC)
		} else {
			epoch = time.Date(1899, 12, 30, 0, 0, 0, 0, time.UTC)
		}
	}
	return epoch.AddDate(0, 0, days).Add(time.Duration(secs) * time.Second), true
}

func normalizeLabel(text string) string {
	text = strings.TrimSpace(text)
	text = strings.TrimRight(text, ":：")
	return strings.TrimSpace(text)
}

func extractCCTInfo(cells []xlsCell, date1904 bool) (CCTInfo, error) {
	byRow := map[int][]xlsCell{}
	for _, cell := range cells {
		byRow[cell.row] = append(byRow[cell.row], cell)
	}
	rows := make([]int, 0, len(byRow))
	for r := range byRow {
		rows = append(rows, r)
		sort.Slice(byRow[r], func(i, j int) bool { return byRow[r][i].col < byRow[r][j].col })
	}
	sort.Ints(rows)

	var (
		patientName string
		gender      string
		age         = -1
		birthDate   time.Time
		hasBirth    bool
		examTime    time.Time
		hasExamTime bool
	)

	nextValue := func(rowCells []xlsCell, idx int) (xlsCell, bool) {
		for j := idx + 1; j < len(rowCells); j++ {
			c := rowCells[j]
			if c.isNum || strings.TrimSpace(c.text) != "" {
				return c, true
			}
		}
		return xlsCell{}, false
	}

	for _, r := range rows {
		rowCells := byRow[r]
		for i, c := range rowCells {
			if c.isNum {
				continue
			}
			label := normalizeLabel(c.text)
			switch label {
			case "被测人", "姓名":
				if patientName == "" {
					if val, ok := nextValue(rowCells, i); ok && !val.isNum {
						patientName = strings.TrimSpace(val.text)
					}
				}
			case "性别":
				if gender == "" {
					if val, ok := nextValue(rowCells, i); ok && !val.isNum {
						g := strings.TrimSpace(val.text)
						if g == "男" || g == "女" {
							gender = g
						}
					}
				}
			case "出生日期":
				if val, ok := nextValue(rowCells, i); ok {
					if !val.isNum {
						if m := ageInTextPattern.FindStringSubmatch(val.text); m != nil {
							if parsed, err := strconv.Atoi(m[1]); err == nil && parsed >= 0 && parsed <= 130 {
								age = parsed
							}
						}
						if bm := birthDatePattern.FindStringSubmatch(val.text); bm != nil {
							y, _ := strconv.Atoi(bm[1])
							mo, _ := strconv.Atoi(bm[2])
							d, _ := strconv.Atoi(bm[3])
							t := time.Date(y, time.Month(mo), d, 0, 0, 0, 0, time.UTC)
							if t.Year() == y && int(t.Month()) == mo && t.Day() == d {
								birthDate = t
								hasBirth = true
							}
						}
					} else if dt, ok := excelSerialToTime(val.num, date1904); ok {
						birthDate = dt
						hasBirth = true
					}
				}
			case "年龄":
				if age < 0 {
					if val, ok := nextValue(rowCells, i); ok {
						if val.isNum {
							parsed := int(math.Round(val.num))
							if parsed >= 0 && parsed <= 130 {
								age = parsed
							}
						} else {
							raw := strings.TrimSpace(strings.TrimSuffix(strings.TrimSpace(val.text), "岁"))
							if parsed, err := strconv.Atoi(raw); err == nil && parsed >= 0 && parsed <= 130 {
								age = parsed
							}
						}
					}
				}
			case "检测时间", "检测日期":
				if !hasExamTime {
					if val, ok := nextValue(rowCells, i); ok {
						if val.isNum {
							if dt, ok := excelSerialToTime(val.num, date1904); ok {
								examTime = dt
								hasExamTime = true
							}
						} else if dt, ok := parseCCTTextTime(val.text); ok {
							examTime = dt
							hasExamTime = true
						}
					}
				}
			}
		}
	}

	if age < 0 && hasBirth && hasExamTime {
		years := examTime.Year() - birthDate.Year()
		if examTime.Month() < birthDate.Month() || (examTime.Month() == birthDate.Month() && examTime.Day() < birthDate.Day()) {
			years--
		}
		if years >= 0 && years <= 130 {
			age = years
		}
	}

	if patientName == "" || (gender != "男" && gender != "女") || age < 0 || age > 130 || !hasExamTime {
		return CCTInfo{}, errMissingCCTInfo
	}
	fileName := fmt.Sprintf("%s-%s-%s-%d岁-%s-CCT.xls",
		patientName, examTime.Format("20060102"), examTime.Format("150405"), age, gender)
	if _, err := ParseCCTFileName(fileName); err != nil {
		return CCTInfo{}, errMissingCCTInfo
	}
	return CCTInfo{
		PatientName: patientName,
		Gender:      gender,
		Age:         age,
		ExamTime:    examTime,
		FileName:    fileName,
	}, nil
}

func parseCCTTextTime(text string) (time.Time, bool) {
	cleaned := strings.Join(strings.Fields(strings.TrimSpace(text)), " ")
	for _, layout := range cctTextTimeFormat {
		if dt, err := time.Parse(layout, cleaned); err == nil {
			return dt, true
		}
	}
	return time.Time{}, false
}
