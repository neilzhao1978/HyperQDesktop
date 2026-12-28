package agent

import (
	"archive/zip"
	"crypto/sha256"
	"encoding/hex"
	"encoding/xml"
	"errors"
	"io"
	"os"
	"path"
	"path/filepath"
	"strings"
	"time"

	"golang.org/x/text/encoding/htmlindex"
)

// Service limits: 200 MB per uploaded ZIP or PDF, 512 MB expanded per recording.
const (
	maxUploadBytes   = 200 << 20
	maxExpandedBytes = 512 << 20
)

// waitError means the file cannot be packaged yet, for example while a waveform is still copying.
type waitError struct{ message string }

func (e waitError) Error() string { return e.message }

// rejectError means the service would refuse the file, so it is not sent until someone retries it.
type rejectError struct{ message string }

func (e rejectError) Error() string { return e.message }

// errChanged means the file's content no longer matches the version that was recorded.
var errChanged = errors.New("The file changed before it was uploaded; the new version is uploaded separately.")

// hashFile returns the SHA-256 of a file and its first bytes.
func hashFile(name string) (string, []byte, error) {
	file, err := openSharedRead(name)
	if err != nil {
		return "", nil, err
	}
	defer file.Close()
	hash := sha256.New()
	head := make([]byte, 8)
	n, err := io.ReadFull(file, head)
	if err != nil && !errors.Is(err, io.ErrUnexpectedEOF) && !errors.Is(err, io.EOF) {
		return "", nil, err
	}
	hash.Write(head[:n])
	if _, err := io.Copy(hash, file); err != nil {
		return "", nil, err
	}
	return hex.EncodeToString(hash.Sum(nil)), head[:n], nil
}

// waveformReferences mirrors the service's RecordingInspector: an element whose trimmed text ends in .ful,
// or any external_reference element, names a file resolved relative to the XML.
func waveformReferences(input io.Reader) ([]string, error) {
	decoder := xml.NewDecoder(input)
	decoder.CharsetReader = func(label string, input io.Reader) (io.Reader, error) {
		encoding, err := htmlindex.Get(label) // GB2312, GBK, and GB18030 exports are common.
		if err != nil {
			return nil, err
		}
		return encoding.NewDecoder().Reader(input), nil
	}
	var content strings.Builder
	var references []string
	for {
		token, err := decoder.Token()
		if errors.Is(err, io.EOF) {
			return references, nil
		}
		if err != nil {
			return references, err
		}
		switch token := token.(type) {
		case xml.StartElement:
			content.Reset()
		case xml.CharData:
			if remaining := 4096 - content.Len(); remaining > 0 {
				content.Write(token[:min(len(token), remaining)])
			}
		case xml.EndElement:
			value := strings.TrimSpace(content.String())
			if strings.HasSuffix(strings.ToLower(value), ".ful") || strings.EqualFold(token.Name.Local, "external_reference") {
				references = append(references, value)
			}
			content.Reset()
		}
	}
}

type zipEntry struct {
	name string // Slash-separated path inside the ZIP.
	path string
	size int64
}

// packageXML writes the XML and the waveform files it references to a temporary ZIP in tempDir.
// The XML is placed at the ZIP root, so references resolve exactly as they do beside the original file.
func packageXML(xmlPath, wantSHA, tempDir string, stableFor time.Duration, now time.Time) (string, []string, error) {
	info, err := os.Stat(xmlPath)
	if err != nil {
		return "", nil, err
	}
	file, err := openSharedRead(xmlPath)
	if err != nil {
		return "", nil, err
	}
	// A parse error is left for the service to report with its own message.
	references, _ := waveformReferences(file)
	file.Close()

	entries := []zipEntry{{name: filepath.Base(xmlPath), path: xmlPath, size: info.Size()}}
	var waveforms []string
	included := map[string]bool{}
	total := info.Size()
	for _, reference := range references {
		normalized := strings.ReplaceAll(reference, `\`, "/")
		if strings.HasPrefix(normalized, "/") || strings.Contains(normalized, ":") {
			return "", nil, rejectError{"Waveform references must be relative paths inside the ZIP."}
		}
		relative := path.Clean(normalized)
		if relative == "." || relative == ".." || strings.HasPrefix(relative, "../") {
			return "", nil, rejectError{"A referenced waveform is missing or outside the ZIP."}
		}
		if !strings.HasSuffix(strings.ToLower(relative), ".ful") {
			return "", nil, rejectError{"Packages may contain only recording XML and FUL files."}
		}
		if included[strings.ToLower(relative)] {
			continue
		}
		included[strings.ToLower(relative)] = true
		full := filepath.Join(filepath.Dir(xmlPath), filepath.FromSlash(relative))
		waveform, err := os.Stat(full)
		if err != nil || !waveform.Mode().IsRegular() {
			return "", nil, waitError{"Waiting for the referenced waveform file " + relative + "."}
		}
		if now.Sub(waveform.ModTime()) < stableFor {
			return "", nil, waitError{"Waiting for the referenced waveform file " + relative + "."}
		}
		total += waveform.Size()
		entries = append(entries, zipEntry{name: relative, path: full, size: waveform.Size()})
		waveforms = append(waveforms, relative)
	}
	if total > maxExpandedBytes {
		return "", nil, rejectError{"Expanded ZIP exceeds the size limit."}
	}

	archive, err := os.CreateTemp(tempDir, "upload-*.zip")
	if err != nil {
		return "", nil, err
	}
	keep := false
	defer func() {
		archive.Close()
		if !keep {
			os.Remove(archive.Name())
		}
	}()
	writer := zip.NewWriter(archive)
	for i, entry := range entries {
		// Go marks non-ASCII entry names as UTF-8, which the service reads first.
		destination, err := writer.CreateHeader(&zip.FileHeader{Name: entry.name, Method: zip.Deflate, Modified: now})
		if err != nil {
			return "", nil, err
		}
		source, err := openSharedRead(entry.path)
		if err != nil {
			return "", nil, err
		}
		hash := sha256.New()
		written, err := io.Copy(io.MultiWriter(destination, hash), source)
		source.Close()
		if err != nil {
			return "", nil, err
		}
		if i == 0 && hex.EncodeToString(hash.Sum(nil)) != wantSHA {
			return "", nil, errChanged
		}
		if written != entry.size {
			return "", nil, waitError{"Waiting for the referenced waveform file " + entry.name + "."}
		}
	}
	if err := writer.Close(); err != nil {
		return "", nil, err
	}
	size, err := archive.Seek(0, io.SeekCurrent)
	if err != nil {
		return "", nil, err
	}
	if size > maxUploadBytes {
		return "", nil, rejectError{"ZIP exceeds 200 MB."}
	}
	keep = true
	return archive.Name(), waveforms, nil
}

// packageDAT writes a standalone Edan .dat recording into a temporary ZIP in tempDir.
func packageDAT(datPath, wantSHA, tempDir string, now time.Time) (string, error) {
	info, err := os.Stat(datPath)
	if err != nil {
		return "", err
	}
	if info.Size() > maxExpandedBytes {
		return "", rejectError{"Expanded ZIP exceeds the size limit."}
	}
	archive, err := os.CreateTemp(tempDir, "upload-*.zip")
	if err != nil {
		return "", err
	}
	keep := false
	defer func() {
		archive.Close()
		if !keep {
			os.Remove(archive.Name())
		}
	}()
	writer := zip.NewWriter(archive)
	destination, err := writer.CreateHeader(&zip.FileHeader{Name: filepath.Base(datPath), Method: zip.Deflate, Modified: now})
	if err != nil {
		return "", err
	}
	source, err := openSharedRead(datPath)
	if err != nil {
		return "", err
	}
	hash := sha256.New()
	_, err = io.Copy(io.MultiWriter(destination, hash), source)
	source.Close()
	if err != nil {
		return "", err
	}
	if hex.EncodeToString(hash.Sum(nil)) != wantSHA {
		return "", errChanged
	}
	if err := writer.Close(); err != nil {
		return "", err
	}
	size, err := archive.Seek(0, io.SeekCurrent)
	if err != nil {
		return "", err
	}
	if size > maxUploadBytes {
		return "", rejectError{"ZIP exceeds 200 MB."}
	}
	keep = true
	return archive.Name(), nil
}

// copyFileAtomic copies srcPath to dstPath via a temporary file in dstPath's directory,
// verifying that the copied bytes match wantSHA before renaming into place.
func copyFileAtomic(srcPath, dstPath, wantSHA string) error {
	source, err := openSharedRead(srcPath)
	if err != nil {
		return err
	}
	defer source.Close()
	tmp, err := os.CreateTemp(filepath.Dir(dstPath), ".edan-copy-*.tmp")
	if err != nil {
		return err
	}
	tmpName := tmp.Name()
	keep := false
	defer func() {
		if !keep {
			os.Remove(tmpName)
		}
	}()
	hash := sha256.New()
	_, err = io.Copy(io.MultiWriter(tmp, hash), source)
	if closeErr := tmp.Close(); err == nil {
		err = closeErr
	}
	if err != nil {
		return err
	}
	if hex.EncodeToString(hash.Sum(nil)) != wantSHA {
		return errChanged
	}
	if err := os.Rename(tmpName, dstPath); err != nil {
		return err
	}
	keep = true
	return nil
}

// copyToTemp copies filePath to a temporary file in tempDir, returning the temp file path,
// its SHA-256 hex digest, its first up to 8 bytes, and total bytes copied.
// If maxBytes > 0, at most maxBytes+1 bytes are read so callers can detect oversized files.
// The caller is responsible for removing the returned temp file.
func copyToTemp(filePath, tempDir, pattern string, maxBytes int64) (string, string, []byte, int64, error) {
	if tempDir != "" {
		if err := os.MkdirAll(tempDir, 0o700); err != nil {
			return "", "", nil, 0, err
		}
	}
	source, err := openSharedRead(filePath)
	if err != nil {
		return "", "", nil, 0, err
	}
	defer source.Close()
	tmp, err := os.CreateTemp(tempDir, pattern)
	if err != nil {
		return "", "", nil, 0, err
	}
	tmpName := tmp.Name()
	keep := false
	defer func() {
		if !keep {
			os.Remove(tmpName)
		}
	}()
	var r io.Reader = source
	if maxBytes > 0 {
		r = io.LimitReader(source, maxBytes+1)
	}
	hash := sha256.New()
	head := make([]byte, 8)
	n, err := io.ReadFull(r, head)
	if err != nil && !errors.Is(err, io.ErrUnexpectedEOF) && !errors.Is(err, io.EOF) {
		tmp.Close()
		return "", "", nil, 0, err
	}
	head = head[:n]
	var written int64
	if n > 0 {
		if _, err := tmp.Write(head); err != nil {
			tmp.Close()
			return "", "", nil, 0, err
		}
		hash.Write(head)
		written = int64(n)
	}
	copied, err := io.Copy(io.MultiWriter(tmp, hash), r)
	written += copied
	if closeErr := tmp.Close(); err == nil {
		err = closeErr
	}
	if err != nil {
		return "", "", nil, 0, err
	}
	keep = true
	return tmpName, hex.EncodeToString(hash.Sum(nil)), head, written, nil
}

// stagePDF copies the PDF to tempDir, so the bytes sent are exactly the recorded version.
func stagePDF(pdfPath, wantSHA, tempDir string) (string, error) {
	return stageFile(pdfPath, wantSHA, tempDir, "upload-*.pdf")
}

// stageFile copies a file to tempDir while verifying its SHA-256 matches the recorded version.
func stageFile(filePath, wantSHA, tempDir, pattern string) (string, error) {
	source, err := openSharedRead(filePath)
	if err != nil {
		return "", err
	}
	defer source.Close()
	staged, err := os.CreateTemp(tempDir, pattern)
	if err != nil {
		return "", err
	}
	hash := sha256.New()
	_, err = io.Copy(io.MultiWriter(staged, hash), source)
	if closeErr := staged.Close(); err == nil {
		err = closeErr
	}
	if err == nil && hex.EncodeToString(hash.Sum(nil)) != wantSHA {
		err = errChanged
	}
	if err != nil {
		os.Remove(staged.Name())
		return "", err
	}
	return staged.Name(), nil
}
