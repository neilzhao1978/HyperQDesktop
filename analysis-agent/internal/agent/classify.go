package agent

import (
	"bytes"
	"encoding/xml"
	"io"
	"os"
	"path/filepath"
	"strconv"
	"strings"

	"golang.org/x/text/encoding/simplifiedchinese"
)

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
)

// ClassifyXML probes the XML header (stopping before waveform data) to tell whether file is a Stress
// or Rest ECG recording, matching HyperQBatch's RecordingScanner.TryClassify.
func ClassifyXML(xmlPath string) (ClassifyOutcome, TestKind, string) {
	f, err := os.Open(xmlPath)
	if err != nil {
		return ClassifyNotRecording, "", ""
	}
	defer f.Close()

	// Read at most the first 256 KB — headers sit right at the top before <sequenceSet>/<eventdata>.
	head := make([]byte, 256*1024)
	n, _ := io.ReadFull(f, head)
	if n == 0 {
		return ClassifyNotRecording, "", ""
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
				if !hasSiblingExt(xmlPath, ".dat") {
					return ClassifyWaitingCompanion, "", "Waiting for companion .dat file"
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
				return ClassifyReady, kind, ""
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
							return ClassifyReady, kind, ""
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
		} else if strings.EqualFold(name, "sequenceSet") || strings.EqualFold(name, "eventdata") {
			break
		}
	}

	if !isRecording {
		return ClassifyNotRecording, "", ""
	}
	if isSchiller && !hasSiblingExt(xmlPath, ".ful") {
		return ClassifyWaitingCompanion, kind, "Waiting for companion .ful file"
	}
	return ClassifyReady, kind, ""
}

func hasSiblingExt(xmlPath, targetExt string) bool {
	dir := filepath.Dir(xmlPath)
	stem := strings.TrimSuffix(filepath.Base(xmlPath), filepath.Ext(xmlPath))
	entries, err := os.ReadDir(dir)
	if err != nil {
		return false
	}
	want := strings.ToLower(stem + targetExt)
	for _, e := range entries {
		if !e.IsDir() && strings.ToLower(e.Name()) == want {
			return true
		}
	}
	return false
}
