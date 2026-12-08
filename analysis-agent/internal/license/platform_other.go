//go:build !windows

package license

import "errors"

// The registry licence exists only on Windows.

type hkcu struct{}

func newUserReg(string) regStore { return hkcu{} }

func ResolveTargetSID(string) string { return "" }

func (hkcu) get(path, name string) (string, bool) { return "", false }
func (hkcu) set(path, name, value string) error   { return errors.New("the registry licence needs Windows") }

func lockCounter(p Product) (func(), error) { return func() {}, nil }

func networkKey() (string, error) { return "", errors.New("the machine id needs Windows") }
