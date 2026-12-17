//go:build windows

package agent

import (
	"context"
	"os"
	"path/filepath"
	"syscall"
	"testing"
	"time"

	"github.com/neilzhao1978/HyperQDesktop/analysis-agent/internal/license"
)

func TestWindowsExclusiveLockRecoversAutomatically(t *testing.T) {
	cfgPath, watchDir, reportDir := writeTestSuiteLayout(t)
	dataDir := t.TempDir()
	store, err := OpenStore(dataDir)
	if err != nil {
		t.Fatalf("open store: %v", err)
	}
	defer store.Close()

	runner := &fakeCLIRunner{}
	restCount, stressCount := 10, 10
	now := time.Now()
	ag, err := New(Config{
		Store:           store,
		BspConfigPath:   cfgPath,
		License:         license.NewMemory(&restCount, &stressCount),
		Runner:          runner,
		StableAfter:     time.Second,
		Now:             func() time.Time { return now },
		NotifyStampPath: filepath.Join(dataDir, "notify_date.txt"),
		NotifyFunc:      func(string, string) bool { return false },
	})
	if err != nil {
		t.Fatalf("new agent: %v", err)
	}

	xmlPath := filepath.Join(watchDir, "locked_exam.xml")
	if err := os.WriteFile(xmlPath, []byte(`<?xml version="1.0"?><AnnotatedECG><exerciseTime value="0 0"/></AnnotatedECG>`), 0o644); err != nil {
		t.Fatalf("write xml: %v", err)
	}

	// Open shared-read handle (simulating upload-agent reading at the same time) — both must coexist AND allow rename.
	sharedHandle, err := openSharedRead(xmlPath)
	if err != nil {
		t.Fatalf("openSharedRead: %v", err)
	}
	secondHandle, err := openSharedRead(xmlPath)
	if err != nil {
		sharedHandle.Close()
		t.Fatalf("second openSharedRead failed while first was open: %v", err)
	}
	secondHandle.Close()
	sharedHandle.Close()

	// Register the record, then lock xmlPath exclusively (ShareMode = 0) right before processRecord runs.
	hash, err := hashFile(xmlPath)
	if err != nil {
		t.Fatalf("hashFile: %v", err)
	}
	info, _ := os.Stat(xmlPath)
	if _, err := store.Register("locked_exam.xml", xmlPath, hash, info.Size(), KindRest); err != nil {
		t.Fatalf("register: %v", err)
	}

	p, _ := syscall.UTF16PtrFromString(xmlPath)
	exclusiveHandle, err := syscall.CreateFile(p, syscall.GENERIC_READ|syscall.GENERIC_WRITE, 0, nil, syscall.OPEN_EXISTING, syscall.FILE_ATTRIBUTE_NORMAL, 0)
	if err != nil {
		t.Fatalf("exclusive CreateFile: %v", err)
	}

	// While exclusively locked, Step must NOT mark it failed ("Not a valid ECG recording XML.") — it must wait!
	ag.Step(context.Background())
	items, _ := ag.Recent(10)
	if len(items) != 1 || items[0].State != StateWaiting {
		_ = syscall.CloseHandle(exclusiveHandle)
		t.Fatalf("expected waiting state while file is exclusively locked, got %+v", items)
	}

	// Release exclusive lock; after backoff, Step automatically completes analysis & report!
	_ = syscall.CloseHandle(exclusiveHandle)
	now = now.Add(15 * time.Second)
	ag.Step(context.Background())

	items, _ = ag.Recent(10)
	if len(items) != 1 || items[0].State != StateSucceeded {
		t.Fatalf("expected succeeded state after lock release, got %+v", items)
	}
	if !fileExists(filepath.Join(reportDir, "locked_exam-R.pdf")) {
		t.Fatal("expected report PDF after lock recovery")
	}
}
