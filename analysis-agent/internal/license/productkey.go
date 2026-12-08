package license

import (
	"errors"
	"fmt"
	"strconv"
	"strings"
)

// Characters, MachineId and ProductKey of the original License library.

var swapLetters = map[byte]byte{
	'0': '6', '1': '3', '2': '9', '3': 'C', '4': 'A', '5': '7', '6': 'B', '7': '5', '8': 'F', '9': '4',
	'A': '2', 'B': '8', 'C': 'E', 'D': 'W', 'E': 'U', 'F': 'P', 'G': 'X', 'H': 'S', 'I': 'D', 'J': 'T',
	'K': 'J', 'L': 'K', 'M': 'N', 'N': 'R', 'O': 'H', 'P': 'I', 'Q': 'Y', 'R': 'Q', 'S': 'M', 'T': 'L',
	'U': 'Z', 'V': 'V', 'W': 'G',
}

// Ordered as the C# dictionaries are filled: FirstOrDefault returns the first match in that order.
var hexOrder = "0123456789ABCDEF"
var hexCharacters = map[byte]string{
	'0': "diJR", '1': "tyGW", '2': "ns7F", '3': "MVU", '4': "m8LX", '5': "aw2S", '6': "pCN", '7': "fPY",
	'8': "kvA", '9': "cu5B", 'A': "eqz4", 'B': "rDK", 'C': "hx3T", 'D': "j9Q", 'E': "bEHZ", 'F': "go6",
}
var numberOrder = "0123456789-"
var numberCharacters = map[byte]string{
	'0': "ikov4T", '1': "f6DIRV", '2': "n58EK", '3': "euCZ", '4': "sxGJM", '5': "brz3Q", '6': "mqHPX",
	'7': "ht9F", '8': "c27ASW", '9': "awyNU", '-': "gjpBLY",
}

const swapOrder = "0123456789ABCDEFGHIJKLMNOPQRSTUVW"

func swapString(s string) string {
	var b strings.Builder
	for i := 0; i < len(s); i++ {
		c, ok := swapLetters[s[i]]
		if !ok {
			panic("license: no swap letter for " + string(s[i]))
		}
		b.WriteByte(c)
	}
	return b.String()
}

// swapStringBack: the first key (in fill order) whose value is the letter; '\x00' when none (C# default char).
func swapStringBack(s string) string {
	var b strings.Builder
	for i := 0; i < len(s); i++ {
		var found byte
		for j := 0; j < len(swapOrder); j++ {
			if swapLetters[swapOrder[j]] == s[i] {
				found = swapOrder[j]
				break
			}
		}
		b.WriteByte(found)
	}
	return b.String()
}

func fromRandomized(order string, table map[byte]string, c byte) byte {
	for j := 0; j < len(order); j++ {
		if strings.IndexByte(table[order[j]], c) >= 0 {
			return order[j]
		}
	}
	return 0
}

func hexFromRandomized(s string) string {
	var b strings.Builder
	for i := 0; i < len(s); i++ {
		b.WriteByte(fromRandomized(hexOrder, hexCharacters, s[i]))
	}
	return b.String()
}

func numberFromRandomized(s string) (int, error) {
	var b strings.Builder
	for i := 0; i < len(s); i++ {
		b.WriteByte(fromRandomized(numberOrder, numberCharacters, s[i]))
	}
	d := b.String()
	if d == "----" {
		return -1, nil
	}
	return strconv.Atoi(d)
}

func productChar(p Product) byte {
	if p == Stress {
		return 'B'
	}
	return 'C'
}

func productByChar(c byte) Product {
	switch c {
	case 'B':
		return Stress
	case 'C':
		return Rest
	}
	return 0
}

// hexCheckSum is Helper.GetHexCheckSum(source, 0): the sum of the hex digits, in upper-case hex.
func hexCheckSum(s string) (string, error) {
	sum := 0
	for i := 0; i < len(s); i++ {
		v, err := strconv.ParseUint(string(s[i]), 16, 8)
		if err != nil {
			return "", fmt.Errorf("not a hex digit: %q", s[i])
		}
		sum += int(v)
	}
	return strings.ToUpper(strconv.FormatInt(int64(sum), 16)), nil
}

func checkSum2(s string) (string, error) {
	h, err := hexCheckSum(s)
	for err == nil && len(h) > 2 {
		h, err = hexCheckSum(h)
	}
	if err != nil {
		return "", err
	}
	for len(h) < 2 {
		h = "0" + h
	}
	return h, nil
}

// Machine id layout (MachineId.Structure): 18 characters.
var (
	midNetwork    = []int{8, 1, 11, 15, 7, 10, 17, 5, 12, 13, 16, 6}
	midKeyHistory = []int{14, 3}
	midProduct    = 2
	midVersion    = []int{4, 9, 0}
)

const midLength = 18

// keyHistoryCounter is RegistryHelper.KeyHistoryCounter: keys applied for this product, any version.
func (s *Store) keyHistoryCounter(p Product) int {
	count := 0
	for i := 1; ; i++ {
		v, ok := s.getString(s.historyPath, strconv.Itoa(i))
		if !ok || v == "" {
			return count
		}
		if newProductKey(v).product() == p {
			count++
		}
	}
}

func (s *Store) hasProductKey(k productKey) bool {
	for i := 1; ; i++ {
		v, ok := s.getString(s.historyPath, strconv.Itoa(i))
		if !ok || v == "" {
			return false
		}
		if v == k.value {
			return true
		}
	}
}

func (s *Store) nextKeyIndex() int {
	i := 1
	for {
		v, ok := s.getString(s.historyPath, strconv.Itoa(i))
		if !ok || v == "" {
			return i
		}
		i++
	}
}

// MachineID is MachineId.GetMachineId: the 18-character id shown in the analyzers' licence dialog
// (复制身份识别号), from the first Ethernet (else Wi-Fi) adapter's MAC, the keys applied so far and the version.
func (s *Store) MachineID(p Product, v Version) (string, error) {
	mac, err := networkKey()
	if err != nil {
		return "", err
	}
	if len(mac) != len(midNetwork) {
		return "", fmt.Errorf("network address %q has the wrong length", mac)
	}
	network := swapString(mac)
	history := fmt.Sprintf("%02X", s.keyHistoryCounter(p))
	if len(history) != 2 {
		return "", errors.New("too many keys applied")
	}
	history = swapString(history)
	hex1 := func(n int) string { return strings.ToUpper(strconv.FormatInt(int64(n), 16)) }
	version := swapString(hex1(v.Major)[:1]) + swapString(hex1(v.Minor)[:1]) + swapString(hex1(v.Build)[:1])
	b := []byte(strings.Repeat(" ", midLength))
	for i, pos := range midNetwork {
		b[pos] = network[i]
	}
	for i, pos := range midKeyHistory {
		b[pos] = history[i]
	}
	b[midProduct] = productChar(p)
	for i, pos := range midVersion {
		b[pos] = version[i]
	}
	return string(b), nil
}

func extract(s string, positions []int) string {
	var b strings.Builder
	for _, p := range positions {
		b.WriteByte(s[p])
	}
	return b.String()
}

// Product key layout (ProductKey.Structure): 16 characters.
var (
	pkCheckSum    = []int{3, 15}
	pkTestCounter = []int{9, 5, 13, 1}
	pkMachineID   = []int{0, 14, 2, 4, 12, 10, 8}
	pkKeyHistory  = []int{7, 11}
	pkProduct     = 6
)

const pkLength = 16

type productKey struct{ value string }

func newProductKey(v string) productKey { return productKey{strings.ReplaceAll(v, "-", "")} }

func (k productKey) product() Product {
	if len(k.value) <= pkProduct {
		return 0
	}
	return productByChar(fromRandomized(hexOrder, hexCharacters, k.value[pkProduct]))
}

func (k productKey) testCount() (int, error) {
	return numberFromRandomized(extract(k.value, pkTestCounter))
}

// match is ProductKey.Match against a machine id.
func (k productKey) match(machineID string) bool {
	if len(k.value) != pkLength || len(machineID) != midLength {
		return false
	}
	network := swapStringBack(extract(machineID, midNetwork))
	sum, err := checkSum2(network)
	if err != nil || sum != hexFromRandomized(extract(k.value, pkCheckSum)) {
		return false
	}
	if k.product() != productByChar(machineID[midProduct]) {
		return false
	}
	keyHist, err := numberFromRandomized(extract(k.value, pkKeyHistory))
	if err != nil {
		return false
	}
	midHist, err := strconv.ParseInt(swapStringBack(extract(machineID, midKeyHistory)), 16, 32)
	if err != nil || int(midHist) != keyHist {
		return false
	}
	prefix := hexFromRandomized(extract(k.value, pkMachineID))
	return prefix != "" && strings.HasPrefix(network, prefix)
}

// Errors of ApplyProductKey (RegistryHelper.ApplyKeyResult).
var (
	ErrInvalidKey     = errors.New("the key is not valid for this computer and product")
	ErrKeyAlreadyUsed = errors.New("the key has already been applied")
)

// ApplyProductKey is RegistryHelper.ApplyProductKey: it validates the key against this PC's machine id and adds
// its tests (or makes the licence unlimited), then records the key.
func (s *Store) ApplyProductKey(p Product, key string) (Status, error) {
	k := newProductKey(strings.TrimSpace(key))
	v := ProductVersion(p)
	if k.value != masterKey {
		id, err := s.MachineID(p, v)
		if err != nil {
			return Status{}, err
		}
		if !k.match(id) {
			return Status{}, ErrInvalidKey
		}
	}
	if s.hasProductKey(k) {
		return Status{}, ErrKeyAlreadyUsed
	}
	unlock, err := lockCounter(p)
	if err != nil {
		return Status{}, err
	}
	n, ok := s.counter(p, v)
	if !(ok && n < 0) { // not already unlimited
		tests, err := k.testCount()
		if err != nil {
			unlock()
			return Status{}, ErrInvalidKey
		}
		if tests < 0 {
			n = -1
		} else {
			if !ok {
				n = 0
			}
			n += tests
		}
		if err := s.setCounter(p, v, n); err != nil {
			unlock()
			return Status{}, err
		}
	}
	unlock()
	enc, err := Encrypt(k.value, valueCipherKey)
	if err != nil {
		return Status{}, err
	}
	if err := s.reg.set(s.historyPath, strconv.Itoa(s.nextKeyIndex()), enc); err != nil {
		return Status{}, err
	}
	return s.GetStatus(p), nil
}
