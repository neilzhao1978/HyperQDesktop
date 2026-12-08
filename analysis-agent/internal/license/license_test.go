package license

import (
	"errors"
	"os"
	"testing"
)

type memReg map[string]string

func (m memReg) get(path, name string) (string, bool) { v, ok := m[path+"|"+name]; return v, ok }
func (m memReg) set(path, name, value string) error  { m[path+"|"+name] = value; return nil }

func memStore() (*Store, memReg) {
	m := memReg{}
	return &Store{reg: m, stressPath: "S", restPath: "R", historyPath: "H"}, m
}

func TestSbox(t *testing.T) {
	if sbox[0] != 0x63 || sbox[1] != 0x7c || sbox[0x53] != 0xed || invSbox[0xed] != 0x53 {
		t.Fatalf("S-box wrong: %x %x %x", sbox[0], sbox[1], sbox[0x53])
	}
}

func TestCipherRoundTrip(t *testing.T) {
	for _, s := range []string{"", "5", "-1", "1234", "Bsp1bSp2bsP3BSP4bsp5", "这是一个更长的文本，超过一个三十二字节的分组"} {
		enc, err := Encrypt(s, valueCipherKey)
		if err != nil {
			t.Fatal(err)
		}
		dec, err := Decrypt(enc, valueCipherKey)
		if err != nil || dec != s {
			t.Fatalf("%q → %q (%v)", s, dec, err)
		}
		if wrong, err := Decrypt(enc, "other key"); err == nil && wrong == s {
			t.Fatalf("wrong key decrypted %q identically", s)
		}
	}
}

func TestCounterName(t *testing.T) {
	if got := counterName(ProductVersion(Rest)); got != "Index 96" {
		t.Errorf("rest: %s", got)
	}
	if got := counterName(ProductVersion(Stress)); got != "Index C3" {
		t.Errorf("stress: %s", got)
	}
}

func TestUseTest(t *testing.T) {
	s, _ := memStore()
	if _, err := s.UseTest(Rest); !errors.Is(err, ErrNoTests) {
		t.Fatalf("no counter: %v", err)
	}
	s.setCounter(Rest, ProductVersion(Rest), 2)
	for want := 1; want >= 0; want-- {
		n, err := s.UseTest(Rest)
		if err != nil || n != want {
			t.Fatalf("use: %d %v", n, err)
		}
	}
	if _, err := s.UseTest(Rest); !errors.Is(err, ErrNoTests) {
		t.Fatalf("exhausted: %v", err)
	}
	if s.HasAvailableTests(Rest) {
		t.Fatal("still available")
	}
	s.setCounter(Stress, ProductVersion(Stress), -1)
	if n, err := s.UseTest(Stress); err != nil || n != unlimitedTests {
		t.Fatalf("unlimited: %d %v", n, err)
	}
	if n, _ := s.counter(Stress, ProductVersion(Stress)); n != -1 {
		t.Fatalf("unlimited counter changed to %d", n)
	}
}

func TestProductKeyRoundTrip(t *testing.T) {
	// a key built the way LicenseGenerator builds one, for this PC's machine id
	s, _ := memStore()
	id, err := s.MachineID(Rest, ProductVersion(Rest))
	if err != nil {
		t.Skip("no network adapter:", err)
	}
	key := makeKey(t, id, 25)
	st, err := s.ApplyProductKey(Rest, key)
	if err != nil || st.Remaining != 25 {
		t.Fatalf("apply: %+v %v", st, err)
	}
	if _, err := s.ApplyProductKey(Rest, key); err == nil {
		t.Fatal("same key accepted twice")
	}
	id2, _ := s.MachineID(Rest, ProductVersion(Rest))
	if id2 == id {
		t.Fatal("machine id did not change after a key")
	}
	st, err = s.ApplyProductKey(Rest, makeKey(t, id2, 3))
	if err != nil || st.Remaining != 28 {
		t.Fatalf("second key: %+v %v", st, err)
	}
	if _, err := s.ApplyProductKey(Stress, makeKey(t, id2, 3)); !errors.Is(err, ErrInvalidKey) {
		t.Fatalf("rest key accepted for stress: %v", err)
	}
	st, err = s.ApplyProductKey(Stress, makeKeyUnlimited(t, mustID(t, s, Stress)))
	if err != nil || !st.Unlimited {
		t.Fatalf("unlimited: %+v %v", st, err)
	}
}

func mustID(t *testing.T, s *Store, p Product) string {
	id, err := s.MachineID(p, ProductVersion(p))
	if err != nil {
		t.Fatal(err)
	}
	return id
}

// makeKey mirrors LicenseGenerator: checksum, test count, machine-id prefix, key history, product.
func makeKey(t *testing.T, machineID string, tests int) string {
	return buildKey(t, machineID, func(b []byte) {
		d := []byte(func() string { s := "0000" + itoa(tests); return s[len(s)-4:] }())
		for i, p := range pkTestCounter {
			b[p] = numberCharacters[d[i]][0]
		}
	})
}

func makeKeyUnlimited(t *testing.T, machineID string) string {
	return buildKey(t, machineID, func(b []byte) {
		for _, p := range pkTestCounter {
			b[p] = numberCharacters['-'][0]
		}
	})
}

func itoa(n int) string {
	s := ""
	for n > 0 || s == "" {
		s = string(rune('0'+n%10)) + s
		n /= 10
	}
	return s
}

func buildKey(t *testing.T, machineID string, tests func([]byte)) string {
	b := make([]byte, pkLength)
	network := swapStringBack(extract(machineID, midNetwork))
	sum, err := checkSum2(network)
	if err != nil {
		t.Fatal(err)
	}
	for i, p := range pkCheckSum {
		b[p] = hexCharacters[sum[i]][0]
	}
	for i, p := range pkMachineID {
		b[p] = hexCharacters[network[i]][0]
	}
	hist := swapStringBack(extract(machineID, midKeyHistory)) // two hex digits
	n := 0
	for _, c := range hist {
		v := int(c - '0')
		if c >= 'A' {
			v = int(c-'A') + 10
		}
		n = n*16 + v
	}
	h := []byte(func() string { s := "00" + itoa(n); return s[len(s)-2:] }())
	for i, p := range pkKeyHistory {
		b[p] = numberCharacters[h[i]][0]
	}
	b[pkProduct] = hexCharacters[productChar(productByChar(machineID[midProduct]))][0]
	tests(b)
	return string(b)
}

// TestRealRegistry prints this account's real licence, read-only (HQ_LICENSE_READ=1).
func TestRealRegistry(t *testing.T) {
	if os.Getenv("HQ_LICENSE_READ") == "" {
		t.Skip("HQ_LICENSE_READ not set")
	}
	for _, p := range []Product{Rest, Stress} {
		t.Logf("%+v", Default().GetStatus(p))
	}
}

// TestCrossCheck: HQ_LICENSE_ENC=1 prints a Go-encrypted value for the C# side; HQ_LICENSE_KEYS="rest=KEY;stress=KEY"
// checks keys made by LicenseGenerator for this PC against the real machine id (read-only).
func TestCrossCheck(t *testing.T) {
	if os.Getenv("HQ_LICENSE_ENC") != "" {
		enc, _ := Encrypt("12345", valueCipherKey)
		t.Logf("ENC %s", enc)
	}
	for _, kv := range splitNonEmpty(os.Getenv("HQ_LICENSE_KEYS"), ';') {
		parts := splitNonEmpty(kv, '=')
		p := Rest
		if parts[0] == "stress" {
			p = Stress
		}
		id := mustID(t, Default(), p)
		k := newProductKey(parts[1])
		n, _ := k.testCount()
		t.Logf("%s key %s for %s: match=%v tests=%d", parts[0], parts[1], id, k.match(id), n)
		if !k.match(id) {
			t.Fail()
		}
	}
}

func splitNonEmpty(s string, sep byte) []string {
	var out []string
	start := 0
	for i := 0; i <= len(s); i++ {
		if i == len(s) || s[i] == sep {
			if i > start {
				out = append(out, s[start:i])
			}
			start = i + 1
		}
	}
	return out
}
