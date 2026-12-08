// Package license is the analyzers' registry soft licence, ported from the desktop suite's License library
// (HyperQDesktop\HyperQStress\License: RegistryHelper, StringCipher, MachineId, ProductKey, Characters) and the
// CLIs' ConsumeLicenseTest. Each product keeps an encrypted test counter in HKCU, per Windows account:
//
//	HKCU\Software\BSP\HyperQ Rest-emu   "Index 96"  (Rest 2.0.x)
//	HKCU\Software\BSP\HyperQ Stress-emu "Index C3"  (Stress 3.1.x)
//
// −1 = unlimited, 0 = none left, n > 0 = n tests. A product key (XXXX-XXXX-XXXX-XXXX, made by the internal
// LicenseGenerator from this PC's 18-character machine id) adds tests; applied keys are kept, encrypted, under
// HKCU\Software\WNP Config\Outlets Diffs. The values are the same ones the desktop analyzers and the former web
// CLIs read and write, so an existing licence carries over (same Windows account, same product version).
package license

import (
	"errors"
	"fmt"
	"strconv"
	"strings"
)

// Product is an analyzer product.
type Product int

const (
	Stress Product = 1
	Rest   Product = 2
)

func (p Product) String() string {
	if p == Stress {
		return "Stress"
	}
	return "Rest"
}

// Version is the product version whose counter is used: the versions of the analyzers the web workstation
// shipped (their cn resources, which the backend always used): Rest 2.0.4, Stress 3.1.1.
type Version struct{ Major, Minor, Build int }

func (v Version) String() string { return fmt.Sprintf("%d.%d.%d", v.Major, v.Minor, v.Build) }

// ProductVersion returns the version a product's licence is counted under.
func ProductVersion(p Product) Version {
	if p == Stress {
		return Version{3, 1, 1}
	}
	return Version{2, 0, 4}
}

// Registry locations; Store fields so tests can use a scratch key.
const (
	stressCounterPath = `Software\BSP\HyperQ Stress-emu`
	restCounterPath   = `Software\BSP\HyperQ Rest-emu`
	keyHistoryPath    = `Software\WNP Config\Outlets Diffs`
	valueCipherKey    = "pzoldxcxcdskl245940tulfgngsdfgkjhfgkg"
	masterKey         = "Bsp1bSp2bsP3BSP4bsp5"
	unlimitedTests    = 1000 // what UseTest reports as "remaining" for an unlimited licence
)

// registry is HKCU string values (RegistryUtils); the Windows implementation is in registry_windows.go.
type regStore interface {
	get(path, name string) (string, bool)
	set(path, name, value string) error
}

// Store reads and writes the licence values of one Windows account.
type Store struct {
	reg         regStore
	stressPath  string
	restPath    string
	historyPath string
}

// Default returns the store of the current Windows account (HKCU), or the desktop user's HKEY_USERS hive when running as LocalSystem.
func Default() *Store {
	return ForUser("")
}

// ForUser returns a store targeting the given user SID when running as LocalSystem (or HKCU for normal user processes).
func ForUser(preferredSID string) *Store {
	return &Store{reg: newUserReg(preferredSID), stressPath: stressCounterPath, restPath: restCounterPath, historyPath: keyHistoryPath}
}

// counterPath is Keys.GetTestCounterPath.
func (s *Store) counterPath(p Product) string {
	if p == Stress {
		return s.stressPath
	}
	return s.restPath
}

// counterName is Keys.GetTestCounterKey: "Index " + swapped major + swapped minor.
func counterName(v Version) string {
	return "Index " + swapString(strconv.Itoa(v.Major)) + swapString(strconv.Itoa(v.Minor))
}

func (s *Store) getString(path, name string) (string, bool) {
	raw, ok := s.reg.get(path, name)
	if !ok {
		return "", false
	}
	plain, err := Decrypt(raw, valueCipherKey)
	if err != nil {
		return "", false
	}
	return plain, true
}

// counter is RegistryHelper.GetTestCounter: the counter and whether it could be read.
func (s *Store) counter(p Product, v Version) (int, bool) {
	plain, ok := s.getString(s.counterPath(p), counterName(v))
	if !ok {
		return -1, false
	}
	n, err := strconv.Atoi(strings.TrimSpace(plain))
	if err != nil {
		return -1, false
	}
	return n, true
}

func (s *Store) setCounter(p Product, v Version, n int) error {
	enc, err := Encrypt(strconv.Itoa(n), valueCipherKey)
	if err != nil {
		return err
	}
	return s.reg.set(s.counterPath(p), counterName(v), enc)
}

// Status is the licence of one product.
type Status struct {
	Product   string `json:"product"`
	Version   string `json:"version"`
	Licensed  bool   `json:"licensed"`  // a counter exists
	Unlimited bool   `json:"unlimited"` // −1
	Remaining int    `json:"remaining"` // tests left (0 when unlimited or none)
	MachineID string `json:"machineId"` // what LicenseGenerator needs for a new key; "" if no network card
}

// GetStatus reads a product's licence without changing it.
func (s *Store) GetStatus(p Product) Status {
	v := ProductVersion(p)
	st := Status{Product: p.String(), Version: v.String()}
	n, ok := s.counter(p, v)
	st.Licensed = ok
	if ok {
		st.Unlimited = n < 0
		if n > 0 {
			st.Remaining = n
		}
	}
	if id, err := s.MachineID(p, v); err == nil {
		st.MachineID = id
	}
	return st
}

// HasAvailableTests is RegistryHelper.HasAvailableTests.
func (s *Store) HasAvailableTests(p Product) bool {
	n, ok := s.counter(p, ProductVersion(p))
	return ok && n != 0
}

// ErrNoTests is returned by UseTest when the counter is missing or at 0 (the CLIs' exit code 3).
var ErrNoTests = errors.New("no license tests remaining")

// UseTest is RegistryHelper.UseTest under the CLIs' named mutex: it takes one test and returns the tests left
// (1000 for an unlimited licence, as the original reports).
func (s *Store) UseTest(p Product) (int, error) {
	unlock, err := lockCounter(p)
	if err != nil {
		return 0, err
	}
	defer unlock()
	v := ProductVersion(p)
	n, ok := s.counter(p, v)
	if !ok || n == 0 {
		return 0, ErrNoTests
	}
	if n < 0 {
		return unlimitedTests, nil
	}
	if err := s.setCounter(p, v, n-1); err != nil {
		return 0, fmt.Errorf("cannot write the license counter: %w", err)
	}
	return n - 1, nil
}

// mutexName is the CLIs' LICENSE_MUTEX_NAME, shared with any desktop analyzer CLI of the same account session.
func mutexName(p Product) string {
	return "BSP.HyperQ." + p.String() + ".LicenseCounter"
}

// memRegistry keeps the values in memory (NewMemory).
type memRegistry map[string]string

func (m memRegistry) get(path, name string) (string, bool) { v, ok := m[path+"|"+name]; return v, ok }
func (m memRegistry) set(path, name, value string) error   { m[path+"|"+name] = value; return nil }

// NewMemory returns a store that keeps its values in memory, with the given counters (nil = no licence),
// for tests that must not touch the real registry.
func NewMemory(rest, stress *int) *Store {
	s := &Store{reg: memRegistry{}, stressPath: stressCounterPath, restPath: restCounterPath, historyPath: keyHistoryPath}
	if rest != nil {
		s.setCounter(Rest, ProductVersion(Rest), *rest)
	}
	if stress != nil {
		s.setCounter(Stress, ProductVersion(Stress), *stress)
	}
	return s
}

// Remaining returns a product's counter (−1 unlimited) and whether one exists.
func (s *Store) Remaining(p Product) (int, bool) { return s.counter(p, ProductVersion(p)) }
