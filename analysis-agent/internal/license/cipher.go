package license

import (
	"bytes"
	"crypto/rand"
	"crypto/sha1"
	"encoding/base64"
	"errors"

	"golang.org/x/crypto/pbkdf2"
)

// StringCipher of the original License library: PBKDF2-HMAC-SHA1 (1000 iterations, 32-byte salt) → 256-bit key,
// Rijndael with a 256-bit block (not AES), CBC, PKCS7; the stored text is base64(salt ‖ IV ‖ ciphertext).

const (
	cipherKeyBytes   = 32
	cipherBlockBytes = 32
	cipherIterations = 1000
)

func deriveKey(passPhrase string, salt []byte) []byte {
	return pbkdf2.Key([]byte(passPhrase), salt, cipherIterations, cipherKeyBytes, sha1.New)
}

// Decrypt is StringCipher.Decrypt.
func Decrypt(cipherText, passPhrase string) (string, error) {
	data, err := base64.StdEncoding.DecodeString(cipherText)
	if err != nil {
		return "", err
	}
	if len(data) < 2*cipherBlockBytes+cipherBlockBytes || (len(data)-64)%cipherBlockBytes != 0 {
		return "", errors.New("cipher text has the wrong length")
	}
	salt, iv, body := data[:32], data[32:64], data[64:]
	c := newRijndael256(deriveKey(passPhrase, salt))
	plain := make([]byte, len(body))
	prev := append([]byte(nil), iv...)
	for off := 0; off < len(body); off += cipherBlockBytes {
		block := body[off : off+cipherBlockBytes]
		c.decrypt(plain[off:off+cipherBlockBytes], block)
		for i := 0; i < cipherBlockBytes; i++ {
			plain[off+i] ^= prev[i]
		}
		prev = block
	}
	pad := int(plain[len(plain)-1])
	if pad < 1 || pad > cipherBlockBytes || pad > len(plain) || !bytes.Equal(plain[len(plain)-pad:], bytes.Repeat([]byte{byte(pad)}, pad)) {
		return "", errors.New("bad padding (wrong key?)")
	}
	return string(plain[:len(plain)-pad]), nil
}

// Encrypt is StringCipher.Encrypt (random salt and IV).
func Encrypt(plainText, passPhrase string) (string, error) {
	salt := make([]byte, 32)
	iv := make([]byte, 32)
	if _, err := rand.Read(salt); err != nil {
		return "", err
	}
	if _, err := rand.Read(iv); err != nil {
		return "", err
	}
	c := newRijndael256(deriveKey(passPhrase, salt))
	data := []byte(plainText)
	pad := cipherBlockBytes - len(data)%cipherBlockBytes
	data = append(data, bytes.Repeat([]byte{byte(pad)}, pad)...)
	out := make([]byte, len(data))
	prev := iv
	for off := 0; off < len(data); off += cipherBlockBytes {
		block := make([]byte, cipherBlockBytes)
		for i := range block {
			block[i] = data[off+i] ^ prev[i]
		}
		c.encrypt(out[off:off+cipherBlockBytes], block)
		prev = out[off : off+cipherBlockBytes]
	}
	all := append(append(append([]byte{}, salt...), iv...), out...)
	return base64.StdEncoding.EncodeToString(all), nil
}

// ---- Rijndael, 256-bit block, 256-bit key (Nb = 8, Nk = 8, Nr = 14) ----

const (
	rjNb = 8
	rjNk = 8
	rjNr = 14
)

var sbox, invSbox [256]byte

func init() {
	// The AES S-box: multiplicative inverse in GF(2^8) followed by the affine transform.
	p, q := byte(1), byte(1)
	for {
		p = p ^ (p << 1) ^ gfIf(p&0x80 != 0, 0x1B)
		q ^= q << 1
		q ^= q << 2
		q ^= q << 4
		q ^= gfIf(q&0x80 != 0, 0x09)
		x := q ^ rotl8(q, 1) ^ rotl8(q, 2) ^ rotl8(q, 3) ^ rotl8(q, 4) ^ 0x63
		sbox[p] = x
		if p == 1 {
			break
		}
	}
	sbox[0] = 0x63
	for i := 0; i < 256; i++ {
		invSbox[sbox[i]] = byte(i)
	}
}

func gfIf(c bool, v byte) byte {
	if c {
		return v
	}
	return 0
}

func rotl8(x byte, s uint) byte { return x<<s | x>>(8-s) }

func xtime(b byte) byte { return b<<1 ^ gfIf(b&0x80 != 0, 0x1B) }

func gmul(a, b byte) byte {
	var r byte
	for b != 0 {
		if b&1 != 0 {
			r ^= a
		}
		a = xtime(a)
		b >>= 1
	}
	return r
}

type rijndael256 struct{ w [rjNb * (rjNr + 1)][4]byte }

func newRijndael256(key []byte) *rijndael256 {
	c := &rijndael256{}
	for i := 0; i < rjNk; i++ {
		copy(c.w[i][:], key[4*i:4*i+4])
	}
	rcon := byte(1)
	for i := rjNk; i < len(c.w); i++ {
		t := c.w[i-1]
		if i%rjNk == 0 {
			t = [4]byte{sbox[t[1]] ^ rcon, sbox[t[2]], sbox[t[3]], sbox[t[0]]}
			rcon = xtime(rcon)
		} else if i%rjNk == 4 {
			t = [4]byte{sbox[t[0]], sbox[t[1]], sbox[t[2]], sbox[t[3]]}
		}
		for j := 0; j < 4; j++ {
			c.w[i][j] = c.w[i-rjNk][j] ^ t[j]
		}
	}
	return c
}

// Row shifts for an 8-column state.
var rjShift = [4]int{0, 1, 3, 4}

func (c *rijndael256) addRoundKey(s *[4][rjNb]byte, round int) {
	for col := 0; col < rjNb; col++ {
		for row := 0; row < 4; row++ {
			s[row][col] ^= c.w[round*rjNb+col][row]
		}
	}
}

func load(s *[4][rjNb]byte, in []byte) {
	for i := 0; i < 4*rjNb; i++ {
		s[i%4][i/4] = in[i]
	}
}

func store(out []byte, s *[4][rjNb]byte) {
	for i := 0; i < 4*rjNb; i++ {
		out[i] = s[i%4][i/4]
	}
}

func (c *rijndael256) encrypt(out, in []byte) {
	var s [4][rjNb]byte
	load(&s, in)
	c.addRoundKey(&s, 0)
	for round := 1; round <= rjNr; round++ {
		for r := 0; r < 4; r++ {
			var row [rjNb]byte
			for col := 0; col < rjNb; col++ {
				row[col] = sbox[s[r][(col+rjShift[r])%rjNb]]
			}
			s[r] = row
		}
		if round != rjNr {
			for col := 0; col < rjNb; col++ {
				a0, a1, a2, a3 := s[0][col], s[1][col], s[2][col], s[3][col]
				s[0][col] = gmul(a0, 2) ^ gmul(a1, 3) ^ a2 ^ a3
				s[1][col] = a0 ^ gmul(a1, 2) ^ gmul(a2, 3) ^ a3
				s[2][col] = a0 ^ a1 ^ gmul(a2, 2) ^ gmul(a3, 3)
				s[3][col] = gmul(a0, 3) ^ a1 ^ a2 ^ gmul(a3, 2)
			}
		}
		c.addRoundKey(&s, round)
	}
	store(out, &s)
}

func (c *rijndael256) decrypt(out, in []byte) {
	var s [4][rjNb]byte
	load(&s, in)
	c.addRoundKey(&s, rjNr)
	for round := rjNr - 1; round >= 0; round-- {
		for r := 0; r < 4; r++ {
			var row [rjNb]byte
			for col := 0; col < rjNb; col++ {
				row[(col+rjShift[r])%rjNb] = invSbox[s[r][col]]
			}
			s[r] = row
		}
		c.addRoundKey(&s, round)
		if round != 0 {
			for col := 0; col < rjNb; col++ {
				a0, a1, a2, a3 := s[0][col], s[1][col], s[2][col], s[3][col]
				s[0][col] = gmul(a0, 14) ^ gmul(a1, 11) ^ gmul(a2, 13) ^ gmul(a3, 9)
				s[1][col] = gmul(a0, 9) ^ gmul(a1, 14) ^ gmul(a2, 11) ^ gmul(a3, 13)
				s[2][col] = gmul(a0, 13) ^ gmul(a1, 9) ^ gmul(a2, 14) ^ gmul(a3, 11)
				s[3][col] = gmul(a0, 11) ^ gmul(a1, 13) ^ gmul(a2, 9) ^ gmul(a3, 14)
			}
		}
	}
	store(out, &s)
}
