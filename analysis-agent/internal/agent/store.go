package agent

import (
	"database/sql"
	"errors"
	"fmt"
	"os"
	"path/filepath"
	"runtime"
	"strings"
	"time"

	_ "modernc.org/sqlite"
)

const (
	StateQueued    = "queued"
	StateAnalyzing = "analyzing"
	StateReporting = "reporting"
	StateSucceeded = "succeeded"
	StateWaiting   = "waiting"
	StateFailed    = "failed"
	StateNoLicense = "no_license"
)

// AnalysisRecord is one tracked recording in agent.db.
type AnalysisRecord struct {
	ID           int64  `json:"id"`
	FileName     string `json:"fileName"`
	SourcePath   string `json:"sourcePath"`
	SHA256       string `json:"sha256"`
	Size         int64  `json:"size"`
	TestType     string `json:"testType"`
	State        string `json:"state"`
	BspPath      string `json:"bspPath"`
	XlsxPath     string `json:"xlsxPath"`
	PdfPath      string `json:"pdfPath"`
	Summary      string `json:"summary"`
	LastError    string `json:"lastError"`
	Attempts     int    `json:"attempts"`
	CreatedAt    string `json:"createdAt"`
	UpdatedAt    string `json:"updatedAt"`
	FinishedAt   string `json:"finishedAt"`
}

// Store holds analysis history in SQLite.
type Store struct {
	db   *sql.DB
	path string
}

func OpenStore(dataDir string) (*Store, error) {
	if err := os.MkdirAll(dataDir, 0o700); err != nil {
		return nil, fmt.Errorf("create data folder: %w", err)
	}
	dbPath := filepath.Join(dataDir, "agent.db")
	if abs, err := filepath.Abs(dbPath); err == nil {
		dbPath = abs
	}
	db, err := sql.Open("sqlite", dbPath+"?_pragma=busy_timeout(5000)&_pragma=journal_mode(WAL)")
	if err != nil {
		return nil, fmt.Errorf("open database: %w", err)
	}
	db.SetMaxOpenConns(1)
	if err := initSchema(db); err != nil {
		db.Close()
		return nil, err
	}
	return &Store{db: db, path: dbPath}, nil
}

func (s *Store) Path() string {
	if s == nil {
		return ""
	}
	return s.path
}

func initSchema(db *sql.DB) error {
	const schema = `
CREATE TABLE IF NOT EXISTS analyses_v2 (
	id INTEGER PRIMARY KEY AUTOINCREMENT,
	file_name TEXT NOT NULL,
	source_path TEXT NOT NULL,
	sha256 TEXT NOT NULL,
	size INTEGER NOT NULL,
	test_type TEXT NOT NULL DEFAULT '',
	state TEXT NOT NULL,
	bsp_path TEXT NOT NULL DEFAULT '',
	xlsx_path TEXT NOT NULL DEFAULT '',
	pdf_path TEXT NOT NULL DEFAULT '',
	summary TEXT NOT NULL DEFAULT '',
	last_error TEXT NOT NULL DEFAULT '',
	attempts INTEGER NOT NULL DEFAULT 0,
	next_attempt_at TEXT NOT NULL DEFAULT '',
	created_at TEXT NOT NULL,
	updated_at TEXT NOT NULL,
	finished_at TEXT NOT NULL DEFAULT '',
	UNIQUE(source_path, sha256)
);
CREATE INDEX IF NOT EXISTS idx_analyses_v2_state ON analyses_v2(state, next_attempt_at);
CREATE TABLE IF NOT EXISTS watched_folders (
	folder_path TEXT PRIMARY KEY,
	baselined_at TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS baseline_files (
	file_path TEXT PRIMARY KEY,
	folder_path TEXT NOT NULL,
	size INTEGER NOT NULL,
	mod_time_ns INTEGER NOT NULL,
	created_at TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS idx_baseline_files_folder ON baseline_files(folder_path);
`
	_, err := db.Exec(schema)
	return err
}

func (s *Store) Close() error {
	if s == nil || s.db == nil {
		return nil
	}
	return s.db.Close()
}

func (s *Store) RecoverInterrupted() error {
	now := time.Now().UTC().Format(time.RFC3339)
	_, err := s.db.Exec(`UPDATE analyses_v2 SET state = ?, updated_at = ?, next_attempt_at = '' WHERE state IN (?, ?)`,
		StateQueued, now, StateAnalyzing, StateReporting)
	return err
}

func (s *Store) Register(fileName, sourcePath, sha256 string, size int64, testType TestKind) (bool, error) {
	now := time.Now().UTC().Format(time.RFC3339)
	res, err := s.db.Exec(`
		INSERT OR IGNORE INTO analyses_v2 (file_name, source_path, sha256, size, test_type, state, created_at, updated_at)
		VALUES (?, ?, ?, ?, ?, ?, ?, ?)
	`, fileName, sourcePath, sha256, size, string(testType), StateQueued, now, now)
	if err != nil {
		return false, err
	}
	n, _ := res.RowsAffected()
	return n > 0, nil
}

func (s *Store) NextDue(now time.Time) (*AnalysisRecord, error) {
	nowStr := now.UTC().Format(time.RFC3339)
	row := s.db.QueryRow(`
		SELECT id, file_name, source_path, sha256, size, test_type, state, bsp_path, xlsx_path, pdf_path,
		       summary, last_error, attempts, created_at, updated_at, finished_at
		FROM analyses_v2
		WHERE state = ? OR (state = ? AND (next_attempt_at = '' OR next_attempt_at <= ?))
		ORDER BY id ASC
		LIMIT 1
	`, StateQueued, StateWaiting, nowStr)
	rec, err := scanRecord(row)
	if errors.Is(err, sql.ErrNoRows) {
		return nil, nil
	}
	if err != nil {
		return nil, err
	}
	_, err = s.db.Exec(`UPDATE analyses_v2 SET state = ?, attempts = attempts + 1, updated_at = ? WHERE id = ?`,
		StateAnalyzing, nowStr, rec.ID)
	if err != nil {
		return nil, err
	}
	rec.State = StateAnalyzing
	rec.Attempts++
	return rec, nil
}

func (s *Store) SetState(id int64, state, bspPath, summary string) error {
	now := time.Now().UTC().Format(time.RFC3339)
	_, err := s.db.Exec(`UPDATE analyses_v2 SET state = ?, bsp_path = ?, summary = ?, updated_at = ? WHERE id = ?`,
		state, bspPath, summary, now, id)
	return err
}

func (s *Store) MarkSucceeded(id int64, testType, bspPath, xlsxPath, pdfPath, summary string) error {
	now := time.Now().UTC().Format(time.RFC3339)
	_, err := s.db.Exec(`
		UPDATE analyses_v2
		SET state = ?, test_type = ?, bsp_path = ?, xlsx_path = ?, pdf_path = ?, summary = ?,
		    last_error = '', next_attempt_at = '', updated_at = ?, finished_at = ?
		WHERE id = ?
	`, StateSucceeded, testType, bspPath, xlsxPath, pdfPath, summary, now, now, id)
	return err
}

func (s *Store) MarkWaiting(id int64, reason string, nextAttempt time.Time) error {
	now := time.Now().UTC().Format(time.RFC3339)
	_, err := s.db.Exec(`
		UPDATE analyses_v2
		SET state = ?, last_error = ?, next_attempt_at = ?, updated_at = ?
		WHERE id = ?
	`, StateWaiting, reason, nextAttempt.UTC().Format(time.RFC3339), now, id)
	return err
}

func (s *Store) MarkFailed(id int64, state, testType, bspPath, errMsg string) error {
	now := time.Now().UTC().Format(time.RFC3339)
	_, err := s.db.Exec(`
		UPDATE analyses_v2
		SET state = ?, test_type = ?, bsp_path = ?, last_error = ?, next_attempt_at = '', updated_at = ?
		WHERE id = ?
	`, state, testType, bspPath, errMsg, now, id)
	return err
}

func (s *Store) Retry(id int64) (bool, error) {
	now := time.Now().UTC().Format(time.RFC3339)
	res, err := s.db.Exec(`
		UPDATE analyses_v2
		SET state = ?, attempts = 0, last_error = '', next_attempt_at = '', updated_at = ?
		WHERE id = ? AND state IN (?, ?, ?)
	`, StateQueued, now, id, StateFailed, StateNoLicense, StateWaiting)
	if err != nil {
		return false, err
	}
	n, _ := res.RowsAffected()
	return n > 0, nil
}

func (s *Store) Delete(id int64) error {
	_, err := s.db.Exec(`DELETE FROM analyses_v2 WHERE id = ?`, id)
	return err
}

// RetryNoLicense requeues no_license items when license tests become available.
func (s *Store) RetryNoLicense(kind TestKind) error {
	now := time.Now().UTC().Format(time.RFC3339)
	_, err := s.db.Exec(`
		UPDATE analyses_v2 SET state = ?, last_error = '', next_attempt_at = '', updated_at = ?
		WHERE state = ? AND (test_type = '' OR test_type = ?)
	`, StateQueued, now, StateNoLicense, string(kind))
	return err
}

func (s *Store) Recent(limit int) ([]AnalysisRecord, error) {
	if limit <= 0 {
		limit = 20
	}
	rows, err := s.db.Query(`
		SELECT id, file_name, source_path, sha256, size, test_type, state, bsp_path, xlsx_path, pdf_path,
		       summary, last_error, attempts, created_at, updated_at, finished_at
		FROM analyses_v2
		ORDER BY id DESC
		LIMIT ?
	`, limit)
	if err != nil {
		return nil, err
	}
	defer rows.Close()
	var out []AnalysisRecord
	for rows.Next() {
		rec, err := scanRecord(rows)
		if err != nil {
			return nil, err
		}
		out = append(out, *rec)
	}
	return out, rows.Err()
}

func (s *Store) Counts() (map[string]int, error) {
	counts := map[string]int{
		StateQueued:    0,
		StateAnalyzing: 0,
		StateReporting: 0,
		StateSucceeded: 0,
		StateWaiting:   0,
		StateFailed:    0,
		StateNoLicense: 0,
	}
	rows, err := s.db.Query(`SELECT state, COUNT(*) FROM analyses_v2 GROUP BY state`)
	if err != nil {
		return nil, err
	}
	defer rows.Close()
	for rows.Next() {
		var state string
		var count int
		if err := rows.Scan(&state, &count); err != nil {
			return nil, err
		}
		counts[state] = count
	}
	return counts, rows.Err()
}

type scanner interface {
	Scan(dest ...any) error
}

func scanRecord(s scanner) (*AnalysisRecord, error) {
	var r AnalysisRecord
	err := s.Scan(
		&r.ID, &r.FileName, &r.SourcePath, &r.SHA256, &r.Size, &r.TestType, &r.State,
		&r.BspPath, &r.XlsxPath, &r.PdfPath, &r.Summary, &r.LastError, &r.Attempts,
		&r.CreatedAt, &r.UpdatedAt, &r.FinishedAt,
	)
	if err != nil {
		return nil, err
	}
	return &r, nil
}

// BaselineFile describes a pre-existing XML file recorded when a watch folder is first baselined.
type BaselineFile struct {
	Path      string
	Size      int64
	ModTimeNS int64
}

func canonicalPath(p string) string {
	clean := filepath.Clean(p)
	if runtime.GOOS == "windows" {
		return strings.ToLower(clean)
	}
	return clean
}

// LoadBaseline returns all previously baselined watch folders and their pre-existing XML files.
func (s *Store) LoadBaseline() (folders map[string]bool, files map[string]BaselineFile, err error) {
	folders = make(map[string]bool)
	files = make(map[string]BaselineFile)

	fRows, err := s.db.Query(`SELECT folder_path FROM watched_folders`)
	if err != nil {
		return nil, nil, err
	}
	defer fRows.Close()
	for fRows.Next() {
		var folder string
		if err := fRows.Scan(&folder); err != nil {
			return nil, nil, err
		}
		folders[folder] = true
	}
	if err := fRows.Err(); err != nil {
		return nil, nil, err
	}

	rows, err := s.db.Query(`SELECT file_path, size, mod_time_ns FROM baseline_files`)
	if err != nil {
		return nil, nil, err
	}
	defer rows.Close()
	for rows.Next() {
		var bf BaselineFile
		if err := rows.Scan(&bf.Path, &bf.Size, &bf.ModTimeNS); err != nil {
			return nil, nil, err
		}
		files[bf.Path] = bf
	}
	if err := rows.Err(); err != nil {
		return nil, nil, err
	}
	return folders, files, nil
}

// SaveFolderBaseline marks folderPath as baselined and records all pre-existing XML files inside it.
func (s *Store) SaveFolderBaseline(folderPath string, files []BaselineFile) error {
	now := time.Now().UTC().Format(time.RFC3339)
	canonFolder := canonicalPath(folderPath)

	tx, err := s.db.Begin()
	if err != nil {
		return err
	}
	defer func() { _ = tx.Rollback() }()

	if _, err := tx.Exec(`INSERT OR IGNORE INTO watched_folders (folder_path, baselined_at) VALUES (?, ?)`,
		canonFolder, now); err != nil {
		return err
	}
	if len(files) > 0 {
		stmt, err := tx.Prepare(`INSERT OR REPLACE INTO baseline_files (file_path, folder_path, size, mod_time_ns, created_at) VALUES (?, ?, ?, ?, ?)`)
		if err != nil {
			return err
		}
		defer stmt.Close()
		for _, f := range files {
			if _, err := stmt.Exec(canonicalPath(f.Path), canonFolder, f.Size, f.ModTimeNS, now); err != nil {
				return err
			}
		}
	}
	return tx.Commit()
}
