package agent

import (
	"bytes"
	"compress/zlib"
	"encoding/binary"
	"encoding/hex"
	"errors"
	"fmt"
	"io"
	"regexp"
	"strconv"
	"strings"
	"time"
	"unicode/utf16"

	"golang.org/x/text/unicode/norm"
)

// Fixed error messages so the UI can translate them cleanly.
var (
	errSZYSize         = errors.New("SZY file exceeds 200 MB.")
	errMissingSZYInfo  = errors.New("Could not parse patient name, gender, age, and exam time from the first page of the PDF.")
	errSZYNameConflict = errors.New("A different file with the target SZY filename already exists.")
)

// SZYInfo holds the patient metadata extracted from the first page of an SZY PDF report.
type SZYInfo struct {
	PatientName string
	Gender      string // 男 or 女
	Age         int
	ExamTime    time.Time
	FileName    string // <patientName>-<yyyyMMdd>-<HHmmss>-<age>岁-<gender>-SZY.pdf
}

var (
	szyAgePattern      = regexp.MustCompile(`(\d{1,3})\s*岁?`)
	szyDateTimePattern = regexp.MustCompile(`(\d{4})[-/.年](\d{1,2})[-/.月](\d{1,2})[日T\s]+(\d{1,2}):(\d{1,2})(?::(\d{1,2}))?`)
)

// ParseSZYFile reads the first page of a PDF file (using random access so large embedded images
// on later pages are never decompressed) and extracts the patient metadata and target filename.
func ParseSZYFile(path string) (SZYInfo, error) {
	file, err := openSharedRead(path)
	if err != nil {
		return SZYInfo{}, err
	}
	defer file.Close()
	info, err := file.Stat()
	if err != nil {
		return SZYInfo{}, err
	}
	if info.Size() == 0 {
		return SZYInfo{}, errors.New(reasonEmpty)
	}
	if info.Size() > maxUploadBytes {
		return SZYInfo{}, errSZYSize
	}
	var head [5]byte
	if _, err := io.ReadFull(file, head[:]); err != nil || string(head[:]) != "%PDF-" {
		return SZYInfo{}, errors.New(reasonNotPDF)
	}
	lines, err := extractPDFFirstPageLines(file, info.Size())
	if err != nil {
		return SZYInfo{}, err
	}
	return parseSZYLines(lines)
}

// ParseSZYBytes parses SZY metadata from in-memory PDF bytes (used in tests).
func ParseSZYBytes(data []byte) (SZYInfo, error) {
	if len(data) == 0 {
		return SZYInfo{}, errors.New(reasonEmpty)
	}
	if int64(len(data)) > maxUploadBytes {
		return SZYInfo{}, errSZYSize
	}
	if !bytes.HasPrefix(data, []byte("%PDF-")) {
		return SZYInfo{}, errors.New(reasonNotPDF)
	}
	lines, err := extractPDFFirstPageLines(bytes.NewReader(data), int64(len(data)))
	if err != nil {
		return SZYInfo{}, err
	}
	return parseSZYLines(lines)
}

func parseSZYLines(rawLines []string) (SZYInfo, error) {
	var lines []string
	for _, raw := range rawLines {
		cleaned := strings.TrimSpace(norm.NFKC.String(raw))
		if cleaned != "" {
			lines = append(lines, cleaned)
		}
	}
	var name, gender string
	age := -1
	var examTime time.Time

	findValue := func(i int, remainder string) string {
		remainder = strings.TrimSpace(strings.TrimLeft(remainder, ":："))
		if remainder != "" {
			return remainder
		}
		if i+1 < len(lines) {
			return strings.TrimSpace(lines[i+1])
		}
		return ""
	}

	for i, line := range lines {
		key, remainder, ok := matchSZYLabel(line)
		if !ok {
			continue
		}
		val := findValue(i, remainder)
		switch key {
		case "姓名":
			if name == "" && val != "" {
				name = strings.TrimSpace(val)
			}
		case "性别":
			if gender == "" {
				switch {
				case strings.Contains(val, "男"):
					gender = "男"
				case strings.Contains(val, "女"):
					gender = "女"
				}
			}
		case "年龄":
			if age < 0 {
				if m := szyAgePattern.FindStringSubmatch(val); m != nil {
					if v, err := strconv.Atoi(m[1]); err == nil && v >= 0 && v <= 130 {
						age = v
					}
				}
			}
		case "检测时间":
			if examTime.IsZero() {
				if t, ok := parseSZYExamTime(val); ok {
					examTime = t
				}
			}
		}
	}

	if name == "" || gender == "" || age < 0 || examTime.IsZero() {
		return SZYInfo{}, errMissingSZYInfo
	}
	fileName := fmt.Sprintf("%s-%s-%s-%d岁-%s-SZY.pdf",
		name, examTime.Format("20060102"), examTime.Format("150405"), age, gender)
	if _, err := ParseSZYFileName(fileName); err != nil {
		return SZYInfo{}, errMissingSZYInfo
	}
	return SZYInfo{
		PatientName: name,
		Gender:      gender,
		Age:         age,
		ExamTime:    examTime,
		FileName:    fileName,
	}, nil
}

// matchSZYLabel matches labels with optional internal spaces (e.g. "姓 名", "性   别", "年 龄", "检测时间").
func matchSZYLabel(line string) (label, remainder string, ok bool) {
	// Strip spaces while mapping compact byte offsets back to original line offsets.
	type pos struct{ r rune; end int }
	var compact []pos
	for idx, r := range line {
		if r == ' ' || r == '\t' || r == '\u00a0' || r == '\u3000' {
			continue
		}
		compact = append(compact, pos{r: r, end: idx + len(string(r))})
	}
	var sb strings.Builder
	for _, p := range compact {
		sb.WriteRune(p.r)
	}
	s := sb.String()
	candidates := []struct {
		prefix string
		key    string
	}{
		{"姓名", "姓名"},
		{"性别", "性别"},
		{"年龄", "年龄"},
		{"检测时间", "检测时间"},
		{"检测日期", "检测时间"},
		{"检查时间", "检测时间"},
	}
	for _, c := range candidates {
		if strings.HasPrefix(s, c.prefix) {
			runes := len([]rune(c.prefix))
			endOffset := compact[runes-1].end
			return c.key, line[endOffset:], true
		}
	}
	return "", "", false
}

func parseSZYExamTime(text string) (time.Time, bool) {
	m := szyDateTimePattern.FindStringSubmatch(strings.TrimSpace(text))
	if m == nil {
		return time.Time{}, false
	}
	year, _ := strconv.Atoi(m[1])
	month, _ := strconv.Atoi(m[2])
	day, _ := strconv.Atoi(m[3])
	hour, _ := strconv.Atoi(m[4])
	minute, _ := strconv.Atoi(m[5])
	second := 0
	if m[6] != "" {
		second, _ = strconv.Atoi(m[6])
	}
	t := time.Date(year, time.Month(month), day, hour, minute, second, 0, time.Local)
	if t.Year() != year || int(t.Month()) != month || t.Day() != day ||
		t.Hour() != hour || t.Minute() != minute || t.Second() != second {
		return time.Time{}, false
	}
	return t, true
}

// --- Minimal Pure-Go PDF First-Page Text Extractor ---

type pdfXrefEntry struct {
	compressed bool
	offset     int64 // byte offset for uncompressed, or ObjStm object number for compressed
	index      int   // index inside ObjStm for compressed
}

type pdfDoc struct {
	r       io.ReaderAt
	size    int64
	xref    map[int]pdfXrefEntry
	trailer map[string]pdfVal
	objStm  map[int]map[int][]byte
}

type pdfValKind int

const (
	pdfKindNull pdfValKind = iota
	pdfKindNumber
	pdfKindName
	pdfKindString
	pdfKindArray
	pdfKindDict
	pdfKindRef
	pdfKindOperator
)

type pdfVal struct {
	kind   pdfValKind
	num    float64
	intVal int
	str    string
	raw    []byte
	arr    []pdfVal
	dict   map[string]pdfVal
	refObj int
	refGen int
}

type pdfIndirectObj struct {
	val    pdfVal
	stream []byte // decompressed stream bytes if stream object
}

func extractPDFFirstPageLines(r io.ReaderAt, size int64) ([]string, error) {
	doc := &pdfDoc{
		r:      r,
		size:   size,
		xref:   map[int]pdfXrefEntry{},
		objStm: map[int]map[int][]byte{},
	}
	if err := doc.loadXref(); err != nil {
		return nil, err
	}
	rootRef, ok := doc.trailer["Root"]
	if !ok {
		return nil, errMissingSZYInfo
	}
	catalog, err := doc.resolve(rootRef)
	if err != nil || catalog.val.kind != pdfKindDict {
		return nil, errMissingSZYInfo
	}
	pagesRef, ok := catalog.val.dict["Pages"]
	if !ok {
		return nil, errMissingSZYInfo
	}
	pageDict, inheritedResources, err := doc.firstPage(pagesRef, nil, 0)
	if err != nil {
		return nil, err
	}
	contentBytes, err := doc.pageContents(pageDict)
	if err != nil || len(contentBytes) == 0 {
		return nil, errMissingSZYInfo
	}
	resDict := inheritedResources
	if resVal, ok := pageDict["Resources"]; ok {
		if resolved, err := doc.resolve(resVal); err == nil && resolved.val.kind == pdfKindDict {
			resDict = resolved.val.dict
		}
	}
	fonts := doc.loadFonts(resDict)
	return extractTextLinesFromContent(contentBytes, fonts), nil
}

func (d *pdfDoc) readRange(offset int64, length int) ([]byte, error) {
	if offset < 0 || offset >= d.size || length <= 0 {
		return nil, io.EOF
	}
	if offset+int64(length) > d.size {
		length = int(d.size - offset)
	}
	buf := make([]byte, length)
	n, err := d.r.ReadAt(buf, offset)
	if err != nil && !errors.Is(err, io.EOF) {
		return nil, err
	}
	return buf[:n], nil
}

func (d *pdfDoc) loadXref() error {
	tailSize := int64(65536)
	if tailSize > d.size {
		tailSize = d.size
	}
	tail, err := d.readRange(d.size-tailSize, int(tailSize))
	if err != nil {
		return err
	}
	idx := bytes.LastIndex(tail, []byte("startxref"))
	if idx < 0 {
		return errors.New(reasonNotPDF)
	}
	after := bytes.TrimSpace(tail[idx+len("startxref"):])
	fields := bytes.Fields(after)
	if len(fields) == 0 {
		return errors.New(reasonNotPDF)
	}
	startXref, err := strconv.ParseInt(string(fields[0]), 10, 64)
	if err != nil || startXref < 0 || startXref >= d.size {
		return errors.New(reasonNotPDF)
	}
	visited := map[int64]bool{}
	return d.parseXrefAt(startXref, visited)
}

func (d *pdfDoc) parseXrefAt(offset int64, visited map[int64]bool) error {
	if visited[offset] || len(visited) > 32 {
		return nil
	}
	visited[offset] = true
	// Read a generous chunk from offset; xref tables are small relative to image-heavy PDFs.
	chunkLen := 512 * 1024
	if d.size-offset < int64(chunkLen) {
		chunkLen = int(d.size - offset)
	}
	buf, err := d.readRange(offset, chunkLen)
	if err != nil {
		return err
	}
	trimmed := bytes.TrimLeft(buf, " \t\r\n")
	if bytes.HasPrefix(trimmed, []byte("xref")) {
		return d.parseClassicXref(offset, visited)
	}
	return d.parseXrefStream(offset, visited)
}

func (d *pdfDoc) parseClassicXref(offset int64, visited map[int64]bool) error {
	// Read up to 4 MB from offset to cover large classic xref tables + trailer.
	maxRead := int64(4 << 20)
	if d.size-offset < maxRead {
		maxRead = d.size - offset
	}
	buf, err := d.readRange(offset, int(maxRead))
	if err != nil {
		return err
	}
	p := newPDFParser(buf)
	if !p.consumeKeyword("xref") {
		return errors.New(reasonNotPDF)
	}
	for {
		p.skipWS()
		if p.hasPrefix("trailer") {
			break
		}
		first, ok1 := p.readInt()
		count, ok2 := p.readInt()
		if !ok1 || !ok2 || count < 0 || count > 1000000 {
			return errors.New(reasonNotPDF)
		}
		for i := 0; i < count; i++ {
			entryOff, okA := p.readInt64()
			_, okB := p.readInt()
			flag := p.readWord()
			if !okA || !okB {
				return errors.New(reasonNotPDF)
			}
			objNum := first + i
			if flag == "n" {
				if _, exists := d.xref[objNum]; !exists {
					d.xref[objNum] = pdfXrefEntry{offset: entryOff}
				}
			}
		}
	}
	if !p.consumeKeyword("trailer") {
		return errors.New(reasonNotPDF)
	}
	tr, ok := p.readValue()
	if !ok || tr.kind != pdfKindDict {
		return errors.New(reasonNotPDF)
	}
	if d.trailer == nil {
		d.trailer = tr.dict
	}
	if prev, ok := tr.dict["Prev"]; ok && prev.kind == pdfKindNumber {
		if err := d.parseXrefAt(int64(prev.num), visited); err != nil {
			return err
		}
	}
	return nil
}

func (d *pdfDoc) parseXrefStream(offset int64, visited map[int64]bool) error {
	obj, err := d.readObjectAt(offset)
	if err != nil || obj.val.kind != pdfKindDict {
		return errors.New(reasonNotPDF)
	}
	dict := obj.val.dict
	if d.trailer == nil {
		d.trailer = dict
	}
	wVal, ok := dict["W"]
	if !ok || wVal.kind != pdfKindArray || len(wVal.arr) != 3 {
		return errors.New(reasonNotPDF)
	}
	w0, w1, w2 := wVal.arr[0].intVal, wVal.arr[1].intVal, wVal.arr[2].intVal
	rowLen := w0 + w1 + w2
	if rowLen <= 0 || w0 < 0 || w1 < 0 || w2 < 0 {
		return errors.New(reasonNotPDF)
	}
	var pairs [][2]int
	if idxVal, ok := dict["Index"]; ok && idxVal.kind == pdfKindArray && len(idxVal.arr)%2 == 0 {
		for i := 0; i < len(idxVal.arr); i += 2 {
			pairs = append(pairs, [2]int{idxVal.arr[i].intVal, idxVal.arr[i+1].intVal})
		}
	} else if szVal, ok := dict["Size"]; ok && szVal.kind == pdfKindNumber {
		pairs = append(pairs, [2]int{0, szVal.intVal})
	}
	stream := obj.stream
	pos := 0
	readField := func(w int) int64 {
		var v int64
		for i := 0; i < w && pos < len(stream); i++ {
			v = (v << 8) | int64(stream[pos])
			pos++
		}
		return v
	}
	for _, pair := range pairs {
		start, count := pair[0], pair[1]
		for i := 0; i < count && pos+rowLen <= len(stream); i++ {
			typ := int64(1)
			if w0 > 0 {
				typ = readField(w0)
			}
			f2 := readField(w1)
			f3 := readField(w2)
			objNum := start + i
			if _, exists := d.xref[objNum]; exists {
				continue
			}
			switch typ {
			case 1:
				d.xref[objNum] = pdfXrefEntry{offset: f2}
			case 2:
				d.xref[objNum] = pdfXrefEntry{compressed: true, offset: f2, index: int(f3)}
			}
		}
	}
	if prev, ok := dict["Prev"]; ok && prev.kind == pdfKindNumber {
		if err := d.parseXrefAt(int64(prev.num), visited); err != nil {
			return err
		}
	}
	return nil
}

func (d *pdfDoc) resolve(v pdfVal) (pdfIndirectObj, error) {
	if v.kind != pdfKindRef {
		return pdfIndirectObj{val: v}, nil
	}
	return d.readObject(v.refObj)
}

func (d *pdfDoc) readObject(objNum int) (pdfIndirectObj, error) {
	entry, ok := d.xref[objNum]
	if !ok {
		return pdfIndirectObj{}, fmt.Errorf("object %d not found in xref", objNum)
	}
	if entry.compressed {
		return d.readCompressedObject(int(entry.offset), objNum)
	}
	return d.readObjectAt(entry.offset)
}

func (d *pdfDoc) readCompressedObject(stmNum, targetObjNum int) (pdfIndirectObj, error) {
	objects, loaded := d.objStm[stmNum]
	if !loaded {
		stmObj, err := d.readObject(stmNum)
		if err != nil || stmObj.val.kind != pdfKindDict {
			return pdfIndirectObj{}, errors.New(reasonNotPDF)
		}
		nVal := stmObj.val.dict["N"]
		firstVal := stmObj.val.dict["First"]
		n, first := nVal.intVal, firstVal.intVal
		if n <= 0 || first < 0 || first > len(stmObj.stream) {
			return pdfIndirectObj{}, errors.New(reasonNotPDF)
		}
		hdr := newPDFParser(stmObj.stream[:first])
		type entry struct{ num, off int }
		list := make([]entry, 0, n)
		for i := 0; i < n; i++ {
			num, ok1 := hdr.readInt()
			off, ok2 := hdr.readInt()
			if !ok1 || !ok2 {
				break
			}
			list = append(list, entry{num: num, off: off})
		}
		body := stmObj.stream[first:]
		objects = map[int][]byte{}
		for i, e := range list {
			start := e.off
			end := len(body)
			if i+1 < len(list) && list[i+1].off <= len(body) {
				end = list[i+1].off
			}
			if start >= 0 && start <= end && end <= len(body) {
				objects[e.num] = body[start:end]
			}
		}
		d.objStm[stmNum] = objects
	}
	raw, ok := objects[targetObjNum]
	if !ok {
		return pdfIndirectObj{}, fmt.Errorf("compressed object %d not in stream %d", targetObjNum, stmNum)
	}
	p := newPDFParser(raw)
	val, ok := p.readValue()
	if !ok {
		return pdfIndirectObj{}, errors.New(reasonNotPDF)
	}
	return pdfIndirectObj{val: val}, nil
}

func (d *pdfDoc) readObjectAt(offset int64) (pdfIndirectObj, error) {
	// Read header portion first (64 KB covers any PDF dictionary / Font object header).
	hdrLen := 65536
	if d.size-offset < int64(hdrLen) {
		hdrLen = int(d.size - offset)
	}
	buf, err := d.readRange(offset, hdrLen)
	if err != nil {
		return pdfIndirectObj{}, err
	}
	p := newPDFParser(buf)
	if _, ok := p.readInt(); !ok {
		return pdfIndirectObj{}, errors.New(reasonNotPDF)
	}
	if _, ok := p.readInt(); !ok {
		return pdfIndirectObj{}, errors.New(reasonNotPDF)
	}
	if !p.consumeKeyword("obj") {
		return pdfIndirectObj{}, errors.New(reasonNotPDF)
	}
	val, ok := p.readValue()
	if !ok {
		return pdfIndirectObj{}, errors.New(reasonNotPDF)
	}
	p.skipWS()
	if !p.hasPrefix("stream") {
		return pdfIndirectObj{val: val}, nil
	}
	p.pos += len("stream")
	if p.pos < len(p.data) && p.data[p.pos] == '\r' {
		p.pos++
	}
	if p.pos < len(p.data) && p.data[p.pos] == '\n' {
		p.pos++
	}
	streamStart := offset + int64(p.pos)
	streamLen := -1
	if val.kind == pdfKindDict {
		if lv, ok := val.dict["Length"]; ok {
			if lv.kind == pdfKindNumber {
				streamLen = lv.intVal
			} else if lv.kind == pdfKindRef {
				if resolved, err := d.readObject(lv.refObj); err == nil && resolved.val.kind == pdfKindNumber {
					streamLen = resolved.val.intVal
				}
			}
		}
	}
	var rawStream []byte
	if streamLen >= 0 && streamLen <= 32<<20 {
		rawStream, err = d.readRange(streamStart, streamLen)
		if err != nil {
			return pdfIndirectObj{}, err
		}
	} else {
		// Fallback: scan up to 4 MB for endstream.
		chunk, err := d.readRange(streamStart, 4<<20)
		if err != nil {
			return pdfIndirectObj{}, err
		}
		endIdx := bytes.Index(chunk, []byte("endstream"))
		if endIdx < 0 {
			return pdfIndirectObj{}, errors.New(reasonNotPDF)
		}
		rawStream = bytes.TrimRight(chunk[:endIdx], "\r\n")
	}
	decoded, err := decodePDFStream(rawStream, val.dict)
	if err != nil {
		return pdfIndirectObj{}, err
	}
	return pdfIndirectObj{val: val, stream: decoded}, nil
}

func decodePDFStream(raw []byte, dict map[string]pdfVal) ([]byte, error) {
	if dict == nil {
		return raw, nil
	}
	filter, hasFilter := dict["Filter"]
	if !hasFilter {
		return raw, nil
	}
	var filters []string
	switch filter.kind {
	case pdfKindName:
		filters = []string{filter.str}
	case pdfKindArray:
		for _, item := range filter.arr {
			if item.kind == pdfKindName {
				filters = append(filters, item.str)
			}
		}
	}
	data := raw
	for _, f := range filters {
		if f == "FlateDecode" || f == "Fl" {
			zr, err := zlib.NewReader(bytes.NewReader(data))
			if err != nil {
				return nil, err
			}
			out, err := io.ReadAll(io.LimitReader(zr, 32<<20))
			zr.Close()
			if err != nil && !errors.Is(err, io.ErrUnexpectedEOF) {
				return nil, err
			}
			data = out
			if dp, ok := dict["DecodeParms"]; ok && dp.kind == pdfKindDict {
				data = applyPNGPredictor(data, dp.dict)
			}
		}
	}
	return data, nil
}

func applyPNGPredictor(data []byte, parms map[string]pdfVal) []byte {
	pred := parms["Predictor"].intVal
	if pred < 10 || pred > 15 {
		return data
	}
	cols := parms["Columns"].intVal
	if cols <= 0 {
		cols = 1
	}
	colors := parms["Colors"].intVal
	if colors <= 0 {
		colors = 1
	}
	bpc := parms["BitsPerComponent"].intVal
	if bpc <= 0 {
		bpc = 8
	}
	bpp := (colors*bpc + 7) / 8
	rowBytes := (cols*colors*bpc + 7) / 8
	stride := rowBytes + 1
	if stride <= 1 || len(data) < stride {
		return data
	}
	rows := len(data) / stride
	out := make([]byte, 0, rows*rowBytes)
	prev := make([]byte, rowBytes)
	cur := make([]byte, rowBytes)
	for r := 0; r < rows; r++ {
		filterType := data[r*stride]
		src := data[r*stride+1 : (r+1)*stride]
		for i := 0; i < rowBytes; i++ {
			var left, up, upLeft byte
			if i >= bpp {
				left = cur[i-bpp]
				upLeft = prev[i-bpp]
			}
			up = prev[i]
			switch filterType {
			case 0:
				cur[i] = src[i]
			case 1:
				cur[i] = src[i] + left
			case 2:
				cur[i] = src[i] + up
			case 3:
				cur[i] = src[i] + byte((int(left)+int(up))/2)
			case 4:
				cur[i] = src[i] + paethPredictor(left, up, upLeft)
			default:
				cur[i] = src[i]
			}
		}
		out = append(out, cur...)
		copy(prev, cur)
	}
	return out
}

func paethPredictor(a, b, c byte) byte {
	p := int(a) + int(b) - int(c)
	pa := p - int(a)
	if pa < 0 {
		pa = -pa
	}
	pb := p - int(b)
	if pb < 0 {
		pb = -pb
	}
	pc := p - int(c)
	if pc < 0 {
		pc = -pc
	}
	if pa <= pb && pa <= pc {
		return a
	}
	if pb <= pc {
		return b
	}
	return c
}

func (d *pdfDoc) firstPage(node pdfVal, inheritedRes map[string]pdfVal, depth int) (map[string]pdfVal, map[string]pdfVal, error) {
	if depth > 32 {
		return nil, nil, errMissingSZYInfo
	}
	obj, err := d.resolve(node)
	if err != nil || obj.val.kind != pdfKindDict {
		return nil, nil, errMissingSZYInfo
	}
	dict := obj.val.dict
	res := inheritedRes
	if rv, ok := dict["Resources"]; ok {
		if ro, err := d.resolve(rv); err == nil && ro.val.kind == pdfKindDict {
			res = ro.val.dict
		}
	}
	if t, ok := dict["Type"]; ok && t.kind == pdfKindName && t.str == "Page" {
		return dict, res, nil
	}
	kidsVal, ok := dict["Kids"]
	if !ok {
		return nil, nil, errMissingSZYInfo
	}
	kidsObj, err := d.resolve(kidsVal)
	if err != nil || kidsObj.val.kind != pdfKindArray || len(kidsObj.val.arr) == 0 {
		return nil, nil, errMissingSZYInfo
	}
	return d.firstPage(kidsObj.val.arr[0], res, depth+1)
}

func (d *pdfDoc) pageContents(pageDict map[string]pdfVal) ([]byte, error) {
	cv, ok := pageDict["Contents"]
	if !ok {
		return nil, errMissingSZYInfo
	}
	co, err := d.resolve(cv)
	if err != nil {
		return nil, err
	}
	if co.val.kind == pdfKindArray {
		var out bytes.Buffer
		for _, item := range co.val.arr {
			part, err := d.resolve(item)
			if err != nil {
				return nil, err
			}
			out.Write(part.stream)
			out.WriteByte('\n')
		}
		return out.Bytes(), nil
	}
	return co.stream, nil
}

type pdfFontCMap struct {
	byCode  map[string]string // raw code bytes (as string key) -> UTF-8 string
	codeLen []int             // distinct byte lengths in descending order
}

func (c *pdfFontCMap) decode(raw []byte) string {
	if c == nil || len(c.byCode) == 0 {
		return decodePDFLiteralFallback(raw)
	}
	var sb strings.Builder
	for i := 0; i < len(raw); {
		matched := false
		for _, l := range c.codeLen {
			if i+l <= len(raw) {
				if mapped, ok := c.byCode[string(raw[i:i+l])]; ok {
					sb.WriteString(mapped)
					i += l
					matched = true
					break
				}
			}
		}
		if !matched {
			b := raw[i]
			if b >= 0x20 && b <= 0x7E {
				sb.WriteByte(b)
			}
			i++
		}
	}
	return sb.String()
}

func (d *pdfDoc) loadFonts(resDict map[string]pdfVal) map[string]*pdfFontCMap {
	fonts := map[string]*pdfFontCMap{}
	if resDict == nil {
		return fonts
	}
	fv, ok := resDict["Font"]
	if !ok {
		return fonts
	}
	fo, err := d.resolve(fv)
	if err != nil || fo.val.kind != pdfKindDict {
		return fonts
	}
	for fontName, fontRef := range fo.val.dict {
		fontObj, err := d.resolve(fontRef)
		if err != nil || fontObj.val.kind != pdfKindDict {
			continue
		}
		tuRef, ok := fontObj.val.dict["ToUnicode"]
		if !ok {
			continue
		}
		tuObj, err := d.resolve(tuRef)
		if err != nil || len(tuObj.stream) == 0 {
			continue
		}
		fonts[fontName] = parseToUnicodeCMap(tuObj.stream)
	}
	return fonts
}

func parseToUnicodeCMap(data []byte) *pdfFontCMap {
	cmap := &pdfFontCMap{byCode: map[string]string{}}
	lens := map[int]bool{}
	p := newPDFParser(data)
	for {
		tok, ok := p.readContentToken()
		if !ok {
			break
		}
		if tok.kind != pdfKindOperator {
			continue
		}
		switch tok.str {
		case "beginbfchar":
			for {
				k, ok := p.readContentToken()
				if !ok || (k.kind == pdfKindOperator && k.str == "endbfchar") {
					break
				}
				v, ok := p.readContentToken()
				if !ok || (v.kind == pdfKindOperator && v.str == "endbfchar") {
					break
				}
				if k.kind == pdfKindString && v.kind == pdfKindString && len(k.raw) > 0 {
					cmap.byCode[string(k.raw)] = decodeUTF16BE(v.raw)
					lens[len(k.raw)] = true
				}
			}
		case "beginbfrange":
			for {
				startTok, ok := p.readContentToken()
				if !ok || (startTok.kind == pdfKindOperator && startTok.str == "endbfrange") {
					break
				}
				endTok, ok := p.readContentToken()
				if !ok || (endTok.kind == pdfKindOperator && endTok.str == "endbfrange") {
					break
				}
				dstTok, ok := p.readContentToken()
				if !ok || (dstTok.kind == pdfKindOperator && dstTok.str == "endbfrange") {
					break
				}
				if startTok.kind != pdfKindString || endTok.kind != pdfKindString || len(startTok.raw) == 0 || len(startTok.raw) != len(endTok.raw) {
					continue
				}
				n := len(startTok.raw)
				startCode := bytesToUint(startTok.raw)
				endCode := bytesToUint(endTok.raw)
				if endCode < startCode || endCode-startCode > 65535 {
					continue
				}
				lens[n] = true
				switch dstTok.kind {
				case pdfKindString:
					if len(dstTok.raw) < 2 {
						continue
					}
					base := make([]byte, len(dstTok.raw))
					copy(base, dstTok.raw)
					last := binary.BigEndian.Uint16(base[len(base)-2:])
					for code := startCode; code <= endCode; code++ {
						binary.BigEndian.PutUint16(base[len(base)-2:], last+uint16(code-startCode))
						cmap.byCode[string(uintToBytes(code, n))] = decodeUTF16BE(base)
					}
				case pdfKindArray:
					for idx, item := range dstTok.arr {
						code := startCode + uint64(idx)
						if code > endCode {
							break
						}
						if item.kind == pdfKindString {
							cmap.byCode[string(uintToBytes(code, n))] = decodeUTF16BE(item.raw)
						}
					}
				}
			}
		}
	}
	for l := 4; l >= 1; l-- {
		if lens[l] {
			cmap.codeLen = append(cmap.codeLen, l)
		}
	}
	return cmap
}

func bytesToUint(b []byte) uint64 {
	var v uint64
	for _, x := range b {
		v = (v << 8) | uint64(x)
	}
	return v
}

func uintToBytes(v uint64, n int) []byte {
	out := make([]byte, n)
	for i := n - 1; i >= 0; i-- {
		out[i] = byte(v)
		v >>= 8
	}
	return out
}

func decodeUTF16BE(b []byte) string {
	if len(b) >= 2 && b[0] == 0xFE && b[1] == 0xFF {
		b = b[2:]
	}
	if len(b) == 0 {
		return ""
	}
	if len(b)%2 == 1 {
		b = append([]byte{0}, b...)
	}
	u16 := make([]uint16, len(b)/2)
	for i := range u16 {
		u16[i] = binary.BigEndian.Uint16(b[i*2 : i*2+2])
	}
	return string(utf16.Decode(u16))
}

func decodePDFTextString(b []byte) string {
	if len(b) >= 2 && b[0] == 0xFE && b[1] == 0xFF {
		return decodeUTF16BE(b[2:])
	}
	return decodePDFLiteralFallback(b)
}

func decodePDFLiteralFallback(b []byte) string {
	var sb strings.Builder
	for _, c := range b {
		if c >= 0x20 && c <= 0x7E {
			sb.WriteByte(c)
		} else if c == '\t' || c == '\n' || c == '\r' {
			sb.WriteByte(' ')
		}
	}
	return sb.String()
}

type markedContentFrame struct {
	suppress bool
}

func extractTextLinesFromContent(content []byte, fonts map[string]*pdfFontCMap) []string {
	p := newPDFParser(content)
	var operands []pdfVal
	var lines []string
	var cur strings.Builder
	var curFont *pdfFontCMap
	var mcStack []markedContentFrame
	inText := false

	suppressed := func() bool {
		for _, f := range mcStack {
			if f.suppress {
				return true
			}
		}
		return false
	}
	flush := func() {
		if s := strings.TrimSpace(cur.String()); s != "" {
			lines = append(lines, s)
		}
		cur.Reset()
	}

	for {
		tok, ok := p.readContentToken()
		if !ok {
			break
		}
		if tok.kind != pdfKindOperator {
			operands = append(operands, tok)
			continue
		}
		op := tok.str
		switch op {
		case "BT":
			flush()
			inText = true
		case "ET":
			flush()
			inText = false
		case "Tf":
			if len(operands) >= 2 && operands[len(operands)-2].kind == pdfKindName {
				curFont = fonts[operands[len(operands)-2].str]
			}
		case "Td", "TD":
			if inText && len(operands) >= 2 {
				dy := operands[len(operands)-1].num
				if dy > 2 || dy < -2 {
					flush()
				}
			}
		case "T*":
			if inText {
				flush()
			}
		case "Tm":
			if inText && len(operands) >= 6 && cur.Len() > 0 {
				flush()
			}
		case "BDC":
			frame := markedContentFrame{}
			if len(operands) >= 1 {
				props := operands[len(operands)-1]
				if props.kind == pdfKindDict {
					if actual, ok := props.dict["ActualText"]; ok && actual.kind == pdfKindString {
						if !suppressed() {
							cur.WriteString(decodePDFTextString(actual.raw))
						}
						frame.suppress = true
					}
				}
			}
			mcStack = append(mcStack, frame)
		case "BMC":
			mcStack = append(mcStack, markedContentFrame{})
		case "EMC":
			if len(mcStack) > 0 {
				mcStack = mcStack[:len(mcStack)-1]
			}
		case "Tj":
			if inText && !suppressed() && len(operands) >= 1 && operands[len(operands)-1].kind == pdfKindString {
				cur.WriteString(curFont.decode(operands[len(operands)-1].raw))
			}
		case "'", `"`:
			if inText {
				flush()
				if !suppressed() && len(operands) >= 1 && operands[len(operands)-1].kind == pdfKindString {
					cur.WriteString(curFont.decode(operands[len(operands)-1].raw))
				}
			}
		case "TJ":
			if inText && !suppressed() && len(operands) >= 1 && operands[len(operands)-1].kind == pdfKindArray {
				for _, elem := range operands[len(operands)-1].arr {
					if elem.kind == pdfKindString {
						cur.WriteString(curFont.decode(elem.raw))
					}
				}
			}
		}
		operands = operands[:0]
	}
	flush()
	return lines
}

// --- Lightweight PDF Lexer & Value Parser ---

type pdfParser struct {
	data []byte
	pos  int
}

func newPDFParser(data []byte) *pdfParser {
	return &pdfParser{data: data}
}

func isPDFSpace(b byte) bool {
	return b == 0 || b == '\t' || b == '\n' || b == '\f' || b == '\r' || b == ' '
}

func isPDFDelim(b byte) bool {
	switch b {
	case '(', ')', '<', '>', '[', ']', '{', '}', '/', '%':
		return true
	}
	return false
}

func (p *pdfParser) skipWS() {
	for p.pos < len(p.data) {
		b := p.data[p.pos]
		if isPDFSpace(b) {
			p.pos++
			continue
		}
		if b == '%' {
			for p.pos < len(p.data) && p.data[p.pos] != '\n' && p.data[p.pos] != '\r' {
				p.pos++
			}
			continue
		}
		break
	}
}

func (p *pdfParser) hasPrefix(s string) bool {
	p.skipWS()
	return p.pos+len(s) <= len(p.data) && string(p.data[p.pos:p.pos+len(s)]) == s
}

func (p *pdfParser) consumeKeyword(s string) bool {
	p.skipWS()
	if p.pos+len(s) > len(p.data) || string(p.data[p.pos:p.pos+len(s)]) != s {
		return false
	}
	end := p.pos + len(s)
	if end < len(p.data) && !isPDFSpace(p.data[end]) && !isPDFDelim(p.data[end]) {
		return false
	}
	p.pos = end
	return true
}

func (p *pdfParser) readWord() string {
	p.skipWS()
	start := p.pos
	for p.pos < len(p.data) && !isPDFSpace(p.data[p.pos]) && !isPDFDelim(p.data[p.pos]) {
		p.pos++
	}
	return string(p.data[start:p.pos])
}

func (p *pdfParser) readInt() (int, bool) {
	w := p.readWord()
	v, err := strconv.Atoi(w)
	return v, err == nil
}

func (p *pdfParser) readInt64() (int64, bool) {
	w := p.readWord()
	v, err := strconv.ParseInt(w, 10, 64)
	return v, err == nil
}

func (p *pdfParser) readValue() (pdfVal, bool) {
	p.skipWS()
	if p.pos >= len(p.data) {
		return pdfVal{}, false
	}
	b := p.data[p.pos]
	switch {
	case b == '<' && p.pos+1 < len(p.data) && p.data[p.pos+1] == '<':
		return p.readDict()
	case b == '<':
		return p.readHexString()
	case b == '(':
		return p.readLiteralString()
	case b == '[':
		return p.readArray(false)
	case b == '/':
		return p.readName(), true
	default:
		saved := p.pos
		w := p.readWord()
		if w == "" {
			p.pos++
			return pdfVal{}, false
		}
		if w == "null" || w == "true" || w == "false" {
			return pdfVal{kind: pdfKindNull, str: w}, true
		}
		if f, err := strconv.ParseFloat(w, 64); err == nil {
			iv, intErr := strconv.Atoi(w)
			// Check for indirect reference: N G R
			if intErr == nil {
				afterFirst := p.pos
				gen, okGen := p.readInt()
				if okGen && p.consumeKeyword("R") {
					return pdfVal{kind: pdfKindRef, refObj: iv, refGen: gen}, true
				}
				p.pos = afterFirst
			}
			return pdfVal{kind: pdfKindNumber, num: f, intVal: iv}, true
		}
		p.pos = saved
		return pdfVal{kind: pdfKindOperator, str: p.readWord()}, true
	}
}

func (p *pdfParser) readContentToken() (pdfVal, bool) {
	p.skipWS()
	if p.pos >= len(p.data) {
		return pdfVal{}, false
	}
	b := p.data[p.pos]
	switch {
	case b == '<' && p.pos+1 < len(p.data) && p.data[p.pos+1] == '<':
		return p.readDict()
	case b == '<':
		return p.readHexString()
	case b == '(':
		return p.readLiteralString()
	case b == '[':
		return p.readArray(true)
	case b == '/':
		return p.readName(), true
	case b == ']' || b == '>' || b == ')' || b == '{' || b == '}':
		p.pos++
		return pdfVal{kind: pdfKindOperator, str: string(b)}, true
	default:
		w := p.readWord()
		if w == "" {
			return pdfVal{}, false
		}
		if f, err := strconv.ParseFloat(w, 64); err == nil {
			iv, _ := strconv.Atoi(w)
			return pdfVal{kind: pdfKindNumber, num: f, intVal: iv}, true
		}
		return pdfVal{kind: pdfKindOperator, str: w}, true
	}
}

func (p *pdfParser) readName() pdfVal {
	p.pos++ // skip '/'
	var out bytes.Buffer
	for p.pos < len(p.data) && !isPDFSpace(p.data[p.pos]) && !isPDFDelim(p.data[p.pos]) {
		if p.data[p.pos] == '#' && p.pos+2 < len(p.data) {
			if v, err := strconv.ParseUint(string(p.data[p.pos+1:p.pos+3]), 16, 8); err == nil {
				out.WriteByte(byte(v))
				p.pos += 3
				continue
			}
		}
		out.WriteByte(p.data[p.pos])
		p.pos++
	}
	return pdfVal{kind: pdfKindName, str: out.String()}
}

func (p *pdfParser) readHexString() (pdfVal, bool) {
	p.pos++ // skip '<'
	var digits []byte
	for p.pos < len(p.data) && p.data[p.pos] != '>' {
		b := p.data[p.pos]
		if !isPDFSpace(b) {
			digits = append(digits, b)
		}
		p.pos++
	}
	if p.pos < len(p.data) && p.data[p.pos] == '>' {
		p.pos++
	}
	if len(digits)%2 == 1 {
		digits = append(digits, '0')
	}
	raw := make([]byte, len(digits)/2)
	if _, err := hex.Decode(raw, digits); err != nil {
		return pdfVal{kind: pdfKindString}, true
	}
	return pdfVal{kind: pdfKindString, raw: raw}, true
}

func (p *pdfParser) readLiteralString() (pdfVal, bool) {
	p.pos++ // skip '('
	depth := 1
	var out bytes.Buffer
	for p.pos < len(p.data) && depth > 0 {
		b := p.data[p.pos]
		p.pos++
		switch b {
		case '(':
			depth++
			out.WriteByte(b)
		case ')':
			depth--
			if depth > 0 {
				out.WriteByte(b)
			}
		case '\\':
			if p.pos >= len(p.data) {
				break
			}
			esc := p.data[p.pos]
			p.pos++
			switch esc {
			case 'n':
				out.WriteByte('\n')
			case 'r':
				out.WriteByte('\r')
			case 't':
				out.WriteByte('\t')
			case 'b':
				out.WriteByte('\b')
			case 'f':
				out.WriteByte('\f')
			case '(', ')', '\\':
				out.WriteByte(esc)
			case '\r':
				if p.pos < len(p.data) && p.data[p.pos] == '\n' {
					p.pos++
				}
			case '\n':
				// line continuation
			default:
				if esc >= '0' && esc <= '7' {
					val := int(esc - '0')
					for i := 0; i < 2 && p.pos < len(p.data) && p.data[p.pos] >= '0' && p.data[p.pos] <= '7'; i++ {
						val = val*8 + int(p.data[p.pos]-'0')
						p.pos++
					}
					out.WriteByte(byte(val))
				} else {
					out.WriteByte(esc)
				}
			}
		default:
			out.WriteByte(b)
		}
	}
	return pdfVal{kind: pdfKindString, raw: out.Bytes()}, true
}

func (p *pdfParser) readArray(contentMode bool) (pdfVal, bool) {
	p.pos++ // skip '['
	var arr []pdfVal
	for {
		p.skipWS()
		if p.pos >= len(p.data) {
			break
		}
		if p.data[p.pos] == ']' {
			p.pos++
			break
		}
		var v pdfVal
		var ok bool
		if contentMode {
			v, ok = p.readContentToken()
		} else {
			v, ok = p.readValue()
		}
		if !ok {
			break
		}
		arr = append(arr, v)
	}
	return pdfVal{kind: pdfKindArray, arr: arr}, true
}

func (p *pdfParser) readDict() (pdfVal, bool) {
	p.pos += 2 // skip '<<'
	dict := map[string]pdfVal{}
	for {
		p.skipWS()
		if p.pos >= len(p.data) {
			break
		}
		if p.pos+1 < len(p.data) && p.data[p.pos] == '>' && p.data[p.pos+1] == '>' {
			p.pos += 2
			break
		}
		if p.data[p.pos] != '/' {
			p.pos++
			continue
		}
		key := p.readName().str
		val, ok := p.readValue()
		if !ok {
			break
		}
		dict[key] = val
	}
	return pdfVal{kind: pdfKindDict, dict: dict}, true
}
