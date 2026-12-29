package agent

import (
	"bytes"
	"crypto/aes"
	"encoding/binary"
	"encoding/hex"
	"encoding/xml"
	"errors"
	"io"
	"os"
	"path/filepath"
	"strconv"
	"strings"

	"golang.org/x/text/encoding/simplifiedchinese"
)

const (
	edanDatHeaderSize       = 8
	edanDatAESBlock         = 16
	edanDatMaxMetaRecordLen = 4096
)

var edanDatAESKey, _ = hex.DecodeString("883d5ed619385efa9e4d068f952b409a977910f3cf81aa64844351001d342f7a")

type TestKind string

const (
	KindStress TestKind = "Stress"
	KindRest   TestKind = "Rest"
)

type ClassifyOutcome int

const (
	ClassifyNotRecording ClassifyOutcome = iota
	ClassifyReady
	ClassifyWaitingCompanion
	ClassifyReadError
)

// ClassifyXML probes the XML header (stopping before waveform data) to tell whether file is a Stress
// or Rest ECG recording, matching HyperQBatch's RecordingScanner.TryClassify.
func ClassifyXML(xmlPath string) (ClassifyOutcome, TestKind, string) {
	outcome, kind, _, reason := ClassifyXMLWithCompanion(xmlPath)
	return outcome, kind, reason
}

// ClassifyXMLWithCompanion classifies xmlPath and, when the format uses a separate waveform file
// (.dat for Edan native SE-1515, .ful for Schiller), also returns the resolved companion path and
// verifies that the companion exists, is non-empty, and can be opened for shared reading.
func ClassifyXMLWithCompanion(xmlPath string) (ClassifyOutcome, TestKind, string, string) {
	f, err := openSharedRead(xmlPath)
	if err != nil {
		return ClassifyReadError, "", "", "Cannot open XML file: " + err.Error()
	}
	defer f.Close()

	// Read at most the first 256 KB — headers sit right at the top before <sequenceSet>/<eventdata>.
	head := make([]byte, 256*1024)
	n, readErr := io.ReadFull(f, head)
	if n == 0 {
		if readErr != nil && !errors.Is(readErr, io.EOF) && !errors.Is(readErr, io.ErrUnexpectedEOF) {
			return ClassifyReadError, "", "", "Cannot read XML file: " + readErr.Error()
		}
		return ClassifyNotRecording, "", "", ""
	}
	head = head[:n]

	dec := xml.NewDecoder(bytes.NewReader(head))
	dec.Strict = false
	dec.CharsetReader = func(charset string, input io.Reader) (io.Reader, error) {
		c := strings.ToLower(strings.TrimSpace(charset))
		switch c {
		case "gb2312", "gbk", "gb18030", "cp936":
			return simplifiedchinese.GB18030.NewDecoder().Reader(input), nil
		default:
			return input, nil
		}
	}

	first := true
	isRecording := false
	isSchiller := false
	schillerRef := ""
	kind := KindRest

	for {
		tok, err := dec.Token()
		if err != nil {
			break
		}
		se, ok := tok.(xml.StartElement)
		if !ok {
			continue
		}
		name := se.Name.Local
		if first {
			first = false
			if strings.EqualFold(name, "AnnotatedECG") {
				isRecording = true
			} else if name == "root" {
				// Edan SE-1515 native .xml + .dat pair.
				datPath := findSiblingExt(xmlPath, ".dat")
				if datPath == "" {
					return ClassifyWaitingCompanion, "", "", "Waiting for companion .dat file"
				}
				kind = KindRest
				for {
					t2, e2 := dec.Token()
					if e2 != nil {
						break
					}
					if s2, ok2 := t2.(xml.StartElement); ok2 && s2.Name.Local == "DataMode" {
						var mode string
						_ = dec.DecodeElement(&mode, &s2)
						if strings.EqualFold(strings.TrimSpace(mode), "STRESS") {
							kind = KindStress
						}
						break
					}
				}
				if ok, reason := companionReadable(datPath, ".dat"); !ok {
					return ClassifyWaitingCompanion, kind, datPath, reason
				}
				return ClassifyReady, kind, datPath, ""
			}
		}

		if strings.EqualFold(name, "PATDATA") || strings.EqualFold(name, "examdescript") || strings.EqualFold(name, "rectype") {
			isRecording = true
			isSchiller = true
		}
		if strings.EqualFold(name, "exerciseTime") {
			for _, attr := range se.Attr {
				if strings.EqualFold(attr.Name.Local, "value") {
					parts := strings.Fields(attr.Value)
					if len(parts) > 1 {
						if onset, perr := strconv.Atoi(parts[0]); perr == nil && onset > 0 {
							kind = KindStress
							return ClassifyReady, kind, "", ""
						}
					}
				}
			}
		} else if strings.EqualFold(name, "rectype") {
			var recType string
			_ = dec.DecodeElement(&recType, &se)
			if strings.EqualFold(strings.TrimSpace(recType), "EXERCISE_ECG") {
				kind = KindStress
			}
		} else if strings.EqualFold(name, "externalreferences") || strings.EqualFold(name, "external_reference") {
			var ref string
			_ = dec.DecodeElement(&ref, &se)
			ref = strings.TrimSpace(ref)
			if schillerRef == "" && strings.HasSuffix(strings.ToLower(ref), ".ful") {
				schillerRef = ref
			}
		} else if strings.EqualFold(name, "sequenceSet") {
			break
		}
	}

	if !isRecording {
		return ClassifyNotRecording, "", "", ""
	}
	if isSchiller {
		fulPath := resolveSchillerFul(xmlPath, schillerRef)
		if fulPath == "" {
			return ClassifyWaitingCompanion, kind, "", "Waiting for companion .ful file"
		}
		if ok, reason := companionReadable(fulPath, ".ful"); !ok {
			return ClassifyWaitingCompanion, kind, fulPath, reason
		}
		return ClassifyReady, kind, fulPath, ""
	}
	return ClassifyReady, kind, "", ""
}

func resolveSchillerFul(xmlPath, namedRef string) string {
	if sibling := findSiblingExt(xmlPath, ".ful"); sibling != "" {
		return sibling
	}
	if namedRef != "" && !filepath.IsAbs(namedRef) && !strings.Contains(namedRef, ":") {
		baseDir := filepath.Clean(filepath.Dir(xmlPath))
		candidate := filepath.Clean(filepath.Join(baseDir, filepath.FromSlash(strings.ReplaceAll(namedRef, `\`, "/"))))
		if rel, err := filepath.Rel(baseDir, candidate); err == nil && rel != ".." && !strings.HasPrefix(rel, ".."+string(filepath.Separator)) {
			if fileExists(candidate) {
				return candidate
			}
		}
	}
	return ""
}

func findSiblingExt(xmlPath, targetExt string) string {
	dir := filepath.Dir(xmlPath)
	stem := strings.TrimSuffix(filepath.Base(xmlPath), filepath.Ext(xmlPath))
	entries, err := os.ReadDir(dir)
	if err != nil {
		return ""
	}
	want := strings.ToLower(stem + targetExt)
	for _, e := range entries {
		if !e.IsDir() && strings.ToLower(e.Name()) == want {
			return filepath.Join(dir, e.Name())
		}
	}
	return ""
}

// ClassifyRecording classifies either an Edan .dat file or an ECG .xml file.
func ClassifyRecording(path string) (ClassifyOutcome, TestKind, string, string) {
	if strings.EqualFold(filepath.Ext(path), ".dat") {
		out, kind, reason := ClassifyDat(path)
		return out, kind, "", reason
	}
	return ClassifyXMLWithCompanion(path)
}

// ClassifyDat checks whether datPath is a valid encrypted Edan SE-1515 .dat recording
// and classifies it as Stress or Rest from tag (003B,0012).
func ClassifyDat(datPath string) (ClassifyOutcome, TestKind, string) {
	f, err := openSharedRead(datPath)
	if err != nil {
		return ClassifyReadError, "", "Cannot open .dat file: " + err.Error()
	}
	defer f.Close()

	info, err := f.Stat()
	if err != nil {
		return ClassifyReadError, "", "Cannot stat .dat file: " + err.Error()
	}
	totalSize := info.Size()
	if totalSize == 0 {
		return ClassifyReadError, "", "Edan .dat file is empty or still being written"
	}

	block, err := aes.NewCipher(edanDatAESKey)
	if err != nil {
		return ClassifyReadError, "", "Cannot initialize .dat cipher: " + err.Error()
	}

	var header [edanDatHeaderSize]byte
	var pos int64
	index := 0
	kind := KindRest

	for pos < totalSize {
		if totalSize-pos < edanDatHeaderSize {
			if index < 2 {
				return ClassifyNotRecording, "", ""
			}
			return ClassifyReadError, "", "Edan .dat file is still being written"
		}
		if _, err := io.ReadFull(f, header[:]); err != nil {
			return ClassifyReadError, "", "Cannot read .dat file: " + err.Error()
		}
		pos += edanDatHeaderSize
		group := binary.LittleEndian.Uint16(header[0:2])
		element := binary.LittleEndian.Uint16(header[2:4])
		length := int64(binary.LittleEndian.Uint32(header[4:8]))
		if length < 0 || length > totalSize-pos {
			if index < 2 {
				return ClassifyNotRecording, "", ""
			}
			return ClassifyReadError, "", "Edan .dat file is still being written"
		}

		if index < 2 {
			payload := make([]byte, length)
			if _, err := io.ReadFull(f, payload); err != nil {
				return ClassifyReadError, "", "Cannot read .dat file: " + err.Error()
			}
			pos += length
			if index == 0 {
				if group != 0x003B || element != 0x2001 || (string(payload) != "EDAN:125" && string(payload) != "EDAN:128") {
					return ClassifyNotRecording, "", ""
				}
			} else {
				if group != 0x003B || element != 0x2003 || string(payload) != "KEP:101" {
					return ClassifyNotRecording, "", ""
				}
			}
		} else if group == 0x003B && element == 0x0012 && length <= edanDatMaxMetaRecordLen {
			payload := make([]byte, length)
			if _, err := io.ReadFull(f, payload); err != nil {
				return ClassifyReadError, "", "Cannot read .dat file: " + err.Error()
			}
			pos += length
			plain, ok := decryptEdanDatPayload(block, payload)
			if !ok {
				return ClassifyReadError, "", "Edan .dat file is still being written"
			}
			if strings.EqualFold(strings.TrimSpace(string(plain)), "STRESS") {
				kind = KindStress
			}
		} else {
			if _, err := f.Seek(length, io.SeekCurrent); err != nil {
				return ClassifyReadError, "", "Cannot seek .dat file: " + err.Error()
			}
			pos += length
		}
		index++
	}

	if index < 2 {
		return ClassifyNotRecording, "", ""
	}
	return ClassifyReady, kind, ""
}

func decryptEdanDatPayload(block interface{ Decrypt(dst, src []byte) }, payload []byte) ([]byte, bool) {
	if len(payload) == 0 || len(payload)%edanDatAESBlock != 0 {
		return nil, false
	}
	plain := make([]byte, len(payload))
	for off := 0; off < len(payload); off += edanDatAESBlock {
		block.Decrypt(plain[off:off+edanDatAESBlock], payload[off:off+edanDatAESBlock])
	}
	size := int(binary.LittleEndian.Uint32(plain[0:4]))
	padLen := len(plain) - 4 - size
	if size < 0 || padLen < 0 || padLen >= edanDatAESBlock {
		return nil, false
	}
	for _, b := range plain[4+size:] {
		if b != 0 {
			return nil, false
		}
	}
	return plain[4 : 4+size], true
}

// hasPriorityDat reports whether a same-stem .dat file exists beside xmlPath that should
// take priority over xmlPath (either a valid Edan .dat or a .dat currently being written).
func hasPriorityDat(xmlPath string) (string, bool) {
	datPath := findSiblingExt(xmlPath, ".dat")
	if datPath == "" {
		return "", false
	}
	info, err := os.Stat(datPath)
	if err != nil || !info.Mode().IsRegular() {
		return "", false
	}
	if info.Size() == 0 {
		return datPath, true
	}
	out, _, _ := ClassifyDat(datPath)
	if out == ClassifyNotRecording {
		return "", false
	}
	return datPath, true
}

func companionReadable(path, ext string) (bool, string) {
	info, err := os.Stat(path)
	if err != nil || !info.Mode().IsRegular() {
		return false, "Waiting for companion " + ext + " file"
	}
	if info.Size() <= 0 {
		return false, "Companion " + ext + " file is empty or still being written"
	}
	cf, err := openSharedRead(path)
	if err != nil {
		return false, "Companion " + ext + " file is still in use"
	}
	_ = cf.Close()
	return true, ""
}
