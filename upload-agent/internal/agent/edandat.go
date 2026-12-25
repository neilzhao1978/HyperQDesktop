package agent

import (
	"bytes"
	"crypto/aes"
	"encoding/binary"
	"encoding/hex"
	"errors"
	"fmt"
	"io"
	"strconv"
	"strings"
	"time"
)

const (
	edanDatHeaderSize       = 8
	edanDatAESBlock         = 16
	edanDatMaxMetaRecordLen = 4096
)

var (
	edanDatAESKey, _ = hex.DecodeString("883d5ed619385efa9e4d068f952b409a977910f3cf81aa64844351001d342f7a")

	errNotEdanDat          = errors.New("The file is not a valid Edan .dat recording.")
	errEdanDatSize         = errors.New("Edan .dat file exceeds the size limit.")
	errMissingEdanDatInfo  = errors.New("Could not parse patient name, gender, age, and exam time from the Edan .dat file.")
	errEdanDatNameConflict = errors.New("A different file with the target Edan .dat filename already exists in Raw ECG File.")
	errEdanNeedsRawFolder  = errors.New("Set the Raw ECG File folder to copy renamed Edan .dat files into.")
)

// EdanDatInfo holds the patient metadata extracted from an encrypted Edan SE-1515 .dat file.
type EdanDatInfo struct {
	PatientName string
	Gender      string // 男 or 女
	Age         int
	ExamTime    time.Time
	FileName    string // <patientName>-<yyyyMMdd>-<HHmmss>-<age>岁-<gender>.dat
}

// ParseEdanDatFile reads metadata directly from an Edan .dat file without decoding waveforms.
func ParseEdanDatFile(path string) (EdanDatInfo, error) {
	file, err := openSharedRead(path)
	if err != nil {
		return EdanDatInfo{}, err
	}
	defer file.Close()
	info, err := file.Stat()
	if err != nil {
		return EdanDatInfo{}, err
	}
	if info.Size() == 0 {
		return EdanDatInfo{}, errors.New(reasonEmpty)
	}
	if info.Size() > maxExpandedBytes {
		return EdanDatInfo{}, errEdanDatSize
	}
	return parseEdanDatReader(file, info.Size())
}

// ParseEdanDatBytes parses Edan .dat metadata from in-memory bytes (used in tests).
func ParseEdanDatBytes(data []byte) (EdanDatInfo, error) {
	if len(data) == 0 {
		return EdanDatInfo{}, errors.New(reasonEmpty)
	}
	if int64(len(data)) > maxExpandedBytes {
		return EdanDatInfo{}, errEdanDatSize
	}
	return parseEdanDatReader(bytes.NewReader(data), int64(len(data)))
}

func parseEdanDatReader(r io.ReadSeeker, totalSize int64) (EdanDatInfo, error) {
	block, err := aes.NewCipher(edanDatAESKey)
	if err != nil {
		return EdanDatInfo{}, err
	}

	var (
		patientName  string
		sex          string
		birthDate    string
		ageText      string
		ageUnit      string
		examDateTime string
	)

	var header [edanDatHeaderSize]byte
	var pos int64
	index := 0
	for pos < totalSize {
		if totalSize-pos < edanDatHeaderSize {
			return EdanDatInfo{}, errNotEdanDat
		}
		if _, err := io.ReadFull(r, header[:]); err != nil {
			return EdanDatInfo{}, err
		}
		pos += edanDatHeaderSize
		group := binary.LittleEndian.Uint16(header[0:2])
		element := binary.LittleEndian.Uint16(header[2:4])
		length := int64(binary.LittleEndian.Uint32(header[4:8]))
		if length < 0 || length > totalSize-pos {
			return EdanDatInfo{}, errNotEdanDat
		}

		wanted := index < 2 || (length <= edanDatMaxMetaRecordLen && isEdanDatMetaTag(group, element))
		if wanted {
			payload := make([]byte, length)
			if _, err := io.ReadFull(r, payload); err != nil {
				return EdanDatInfo{}, err
			}
			pos += length
			if index == 0 {
				if group != 0x003B || element != 0x2001 || (string(payload) != "EDAN:125" && string(payload) != "EDAN:128") {
					return EdanDatInfo{}, errNotEdanDat
				}
			} else if index == 1 {
				if group != 0x003B || element != 0x2003 || string(payload) != "KEP:101" {
					return EdanDatInfo{}, errNotEdanDat
				}
			} else {
				plain, err := decryptEdanDatPayload(block, payload)
				if err != nil {
					return EdanDatInfo{}, errNotEdanDat
				}
				val := strings.TrimSpace(string(plain))
				if val != "" {
					switch (uint32(group) << 16) | uint32(element) {
					case 0x00080020:
						if examDateTime == "" {
							examDateTime = val
						}
					case 0x00100010:
						if patientName == "" {
							patientName = val
						}
					case 0x00100030:
						if birthDate == "" {
							birthDate = val
						}
					case 0x00100040:
						if sex == "" {
							sex = val
						}
					case 0x00101010:
						if ageText == "" {
							ageText = val
						}
					case 0x003B0073:
						if ageUnit == "" {
							ageUnit = val
						}
					}
				}
			}
		} else {
			if _, err := r.Seek(length, io.SeekCurrent); err != nil {
				return EdanDatInfo{}, err
			}
			pos += length
		}
		index++
	}
	if index < 2 {
		return EdanDatInfo{}, errNotEdanDat
	}

	name := strings.TrimSpace(patientName)
	gender := normalizeEdanGender(sex)
	examTime, ok := parseEdanExamTime(examDateTime)
	if !ok {
		return EdanDatInfo{}, errMissingEdanDatInfo
	}
	age, ok := resolveEdanAge(ageText, ageUnit, birthDate, examTime)
	if name == "" || gender == "" || !ok {
		return EdanDatInfo{}, errMissingEdanDatInfo
	}
	fileName := fmt.Sprintf("%s-%s-%s-%d岁-%s.dat",
		name, examTime.Format("20060102"), examTime.Format("150405"), age, gender)
	if _, err := ParseFileName(fileName); err != nil {
		return EdanDatInfo{}, errMissingEdanDatInfo
	}
	return EdanDatInfo{
		PatientName: name,
		Gender:      gender,
		Age:         age,
		ExamTime:    examTime,
		FileName:    fileName,
	}, nil
}

func isEdanDatMetaTag(group, element uint16) bool {
	switch group {
	case 0x0008:
		return element == 0x0020
	case 0x0010:
		return element == 0x0010 || element == 0x0030 || element == 0x0040 || element == 0x1010
	case 0x003B:
		return element == 0x0073
	default:
		return false
	}
}

func decryptEdanDatPayload(block interface{ Decrypt(dst, src []byte) }, payload []byte) ([]byte, error) {
	if len(payload) == 0 || len(payload)%edanDatAESBlock != 0 {
		return nil, errNotEdanDat
	}
	plain := make([]byte, len(payload))
	for off := 0; off < len(payload); off += edanDatAESBlock {
		block.Decrypt(plain[off:off+edanDatAESBlock], payload[off:off+edanDatAESBlock])
	}
	size := int(binary.LittleEndian.Uint32(plain[0:4]))
	padLen := len(plain) - 4 - size
	if size < 0 || padLen < 0 || padLen >= edanDatAESBlock {
		return nil, errNotEdanDat
	}
	for _, b := range plain[4+size:] {
		if b != 0 {
			return nil, errNotEdanDat
		}
	}
	return plain[4 : 4+size], nil
}

func normalizeEdanGender(sex string) string {
	switch strings.ToUpper(strings.TrimSpace(sex)) {
	case "M", "MALE", "男":
		return "男"
	case "F", "FEMALE", "女":
		return "女"
	default:
		return ""
	}
}

func parseEdanExamTime(text string) (time.Time, bool) {
	text = strings.TrimSpace(text)
	for _, layout := range []string{"20060102150405", "2006-01-02 15:04:05"} {
		if t, err := time.ParseInLocation(layout, text, time.Local); err == nil {
			return t, true
		}
	}
	return time.Time{}, false
}

func resolveEdanAge(ageText, ageUnit, birthDate string, examTime time.Time) (int, bool) {
	unit := strings.ToUpper(strings.TrimSpace(ageUnit))
	if ageText != "" && (unit == "" || unit == "Y" || unit == "岁") {
		cleaned := strings.TrimSpace(strings.TrimRight(strings.TrimSpace(ageText), "Yy岁"))
		if v, err := strconv.Atoi(cleaned); err == nil && v >= 0 && v <= 130 {
			return v, true
		}
	}
	if birthDate != "" {
		cleaned := strings.TrimSpace(birthDate)
		for _, layout := range []string{"20060102", "2006-01-02", "2006/01/02", "20060102150405", "2006-01-02 15:04:05"} {
			if birth, err := time.ParseInLocation(layout, cleaned, time.Local); err == nil {
				years := examTime.Year() - birth.Year()
				if examTime.Month() < birth.Month() || (examTime.Month() == birth.Month() && examTime.Day() < birth.Day()) {
					years--
				}
				if years >= 0 && years <= 130 {
					return years, true
				}
			}
		}
	}
	return 0, false
}
