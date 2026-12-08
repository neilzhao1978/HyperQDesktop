package license

import (
	"errors"
	"fmt"
	"strings"
	"time"
	"unsafe"

	"golang.org/x/sys/windows"
	"golang.org/x/sys/windows/registry"
)

// userReg accesses HKCU for normal processes, or HKEY_USERS\<SID> when running as LocalSystem (S-1-5-18).
type userReg struct {
	preferredSID string
}

func newUserReg(preferredSID string) regStore {
	return userReg{preferredSID: strings.TrimSpace(preferredSID)}
}

// ResolveTargetSID returns the HKEY_USERS SID to use when running as LocalSystem, or "" for normal user processes.
func ResolveTargetSID(preferredSID string) string {
	token := windows.GetCurrentProcessToken()
	user, err := token.GetTokenUser()
	if err != nil || user == nil || user.User.Sid == nil {
		return ""
	}
	if user.User.Sid.String() != "S-1-5-18" {
		return ""
	}
	preferredSID = strings.TrimSpace(preferredSID)
	if preferredSID != "" && hiveExists(preferredSID) {
		return preferredSID
	}
	usersKey, err := registry.OpenKey(registry.USERS, "", registry.ENUMERATE_SUB_KEYS)
	if err != nil {
		return preferredSID
	}
	defer usersKey.Close()
	names, _ := usersKey.ReadSubKeyNames(-1)
	var fallback string
	for _, name := range names {
		upper := strings.ToUpper(name)
		if !strings.HasPrefix(upper, "S-1-5-21-") || strings.HasSuffix(upper, "_CLASSES") {
			continue
		}
		if fallback == "" {
			fallback = name
		}
		if subExists(name+`\`+stressCounterPath) || subExists(name+`\`+restCounterPath) {
			return name
		}
	}
	if fallback != "" {
		return fallback
	}
	return preferredSID
}

func hiveExists(sid string) bool {
	k, err := registry.OpenKey(registry.USERS, sid, registry.QUERY_VALUE)
	if err != nil {
		return false
	}
	k.Close()
	return true
}

func subExists(subPath string) bool {
	k, err := registry.OpenKey(registry.USERS, subPath, registry.QUERY_VALUE)
	if err != nil {
		return false
	}
	k.Close()
	return true
}

func (u userReg) openRoot(path string) (registry.Key, string) {
	if sid := ResolveTargetSID(u.preferredSID); sid != "" {
		return registry.USERS, sid + `\` + path
	}
	return registry.CURRENT_USER, path
}

func (u userReg) get(path, name string) (string, bool) {
	root, full := u.openRoot(path)
	k, err := registry.OpenKey(root, full, registry.QUERY_VALUE)
	if err != nil {
		return "", false
	}
	defer k.Close()
	v, _, err := k.GetStringValue(name)
	if err != nil {
		return "", false
	}
	return v, true
}

func (u userReg) set(path, name, value string) error {
	root, full := u.openRoot(path)
	k, _, err := registry.CreateKey(root, full, registry.SET_VALUE)
	if err != nil {
		return err
	}
	defer k.Close()
	return k.SetStringValue(name, value)
}

// lockCounter takes the CLIs' named mutex (local namespace, as new Mutex(false, name)), waiting up to 30 s;
// a mutex abandoned by a crashed holder counts as taken, as in the CLIs.
func lockCounter(p Product) (func(), error) {
	name, err := windows.UTF16PtrFromString(mutexName(p))
	if err != nil {
		return nil, err
	}
	h, err := windows.CreateMutex(nil, false, name)
	if h == 0 {
		return nil, fmt.Errorf("license mutex: %w", err)
	}
	ev, err := windows.WaitForSingleObject(h, uint32((30 * time.Second).Milliseconds()))
	switch ev {
	case windows.WAIT_OBJECT_0, windows.WAIT_ABANDONED:
		return func() { windows.ReleaseMutex(h); windows.CloseHandle(h) }, nil
	}
	windows.CloseHandle(h)
	if err == nil {
		err = errors.New("timed out")
	}
	return nil, fmt.Errorf("license mutex: %w", err)
}

const (
	ifTypeEthernet = 6
	ifTypeWireless = 71
)

// networkKey is MachineId.GetNetworkKey: the MAC of the first Ethernet adapter in GetAdaptersAddresses order
// (what .NET's NetworkInterface.GetAllNetworkInterfaces returns), else of the first Wi-Fi adapter.
func networkKey() (string, error) {
	flags := uint32(windows.GAA_FLAG_INCLUDE_WINS_INFO | windows.GAA_FLAG_INCLUDE_GATEWAYS)
	size := uint32(15000)
	var buf []byte
	for {
		buf = make([]byte, size)
		err := windows.GetAdaptersAddresses(windows.AF_UNSPEC, flags, 0, (*windows.IpAdapterAddresses)(unsafe.Pointer(&buf[0])), &size)
		if err == nil {
			break
		}
		if err != windows.ERROR_BUFFER_OVERFLOW {
			return "", fmt.Errorf("GetAdaptersAddresses: %w", err)
		}
	}
	var wifi string
	haveWifi := false
	for a := (*windows.IpAdapterAddresses)(unsafe.Pointer(&buf[0])); a != nil; a = a.Next {
		mac := strings.ToUpper(fmt.Sprintf("%X", a.PhysicalAddress[:a.PhysicalAddressLength]))
		switch a.IfType {
		case ifTypeEthernet:
			return mac, nil
		case ifTypeWireless:
			if !haveWifi {
				wifi, haveWifi = mac, true
			}
		}
	}
	if haveWifi {
		return wifi, nil
	}
	return "", errors.New("no Ethernet or Wi-Fi network adapter")
}
