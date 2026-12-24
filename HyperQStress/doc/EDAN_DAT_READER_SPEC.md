# EDAN DAT reader and ECG rendering specification

Version: 2026-09-30. Status: verified on one SE-1515 recording with markers
`EDAN:125` and `KEP:101`.

This document contains everything needed to implement a reader for the verified
variant: the encryption key, record layout, waveform codec, lead mapping,
calibration, reference implementation, rendering example, and expected results.
An implementation needs only the DAT file. The vendor executable, DLLs,
certificates, password, and companion XML files are not runtime dependencies.

This specification supersedes the earlier hypotheses in `EDAN_DAT_FORMAT.md`.
Other EDAN versions require separate validation. Some proprietary measurement
fields remain unidentified; that does not prevent reading the primary ECG.

## 1. Implementation overview

Process the file in this exact order:

1. Read the ordered little-endian TLV records.
2. Check the first two plaintext marker records.
3. AES-decrypt every remaining record payload separately.
4. Remove its four-byte length prefix and zero padding.
5. Read sampling and calibration metadata from the decrypted text fields.
6. For each waveform field, reverse the specified byte swaps.
7. Apply the EDAN LZW decoder below, starting fresh for each waveform.
8. Interpret the decompressed bytes as signed little-endian 16-bit samples.
9. Convert sample indices to seconds and counts to millivolts, then render.

The XML files were used to verify the result, not to supply missing samples.
All 3,614,400 primary samples decoded from the supplied DAT match the HL7 export.

## 2. Password and encryption key

No password is required for this variant. The previously suggested password
`edanedan` is not used by the working decoder. Use this fixed AES key:

```text
883d5ed619385efa9e4d068f952b409a977910f3cf81aa64844351001d342f7a
```

| Parameter | Value |
| --- | --- |
| Cipher | AES-256 |
| Mode | ECB |
| Key | The 32 bytes obtained by hex-decoding the string above |
| Block size | 16 bytes |
| IV / nonce | None |
| Password derivation / salt | None |
| Padding | Zero bytes, with an explicit length prefix |

The 64 hexadecimal characters represent 32 binary key bytes. Do not pass the
64 ASCII characters as the key. Do not use PKCS#7 unpadding, CBC, or the different
string-encryption key in `ENS.Core.Ciper.dll`.

The working key was found in `ECGBrokerOCX.ocx` at file offset `0xA8350`, RVA
`0xA9550`. This explains offline decoding without a certificate/private-key
lookup. This result makes no claim about the password for `server.p12`.

## 3. Outer container

There is no separate file header or alignment gap. The whole file is a sequence
of records starting at byte zero:

| Offset within record | Bytes | Type | Meaning |
| --- | --- | --- | --- |
| 0 | 2 | uint16 little-endian | Group |
| 2 | 2 | uint16 little-endian | Element |
| 4 | 4 | uint32 little-endian | Stored payload length, `L` |
| 8 | `L` | bytes | Stored payload |

Python header format: `<HHI`. The next record starts at `offset + 8 + L`.
Group/element values in this document are hexadecimal. For example,
`003C,000A` means group `0x003C`, element `0x000A`.

The headers are always plaintext; decrypt payloads only. Tags can repeat.
Keep an ordered list and, if useful, an index mapping each tag to a list of
records. Do not silently overwrite duplicate tags with a simple dictionary.

The supplied file has 350 records and 15,851,183 bytes. These are validation
facts for this sample, not constants to impose on every future recording.

### Marker records

| Zero-based index | File offset in sample | Tag | Stored length | Plaintext |
| --- | --- | --- | --- | --- |
| 0 | `0x00` | `003B,2001` | 8 | ASCII `EDAN:125` |
| 1 | `0x10` | `003B,2003` | 7 | ASCII `KEP:101` |

Only these first two payloads are unencrypted. Record index 2 and every later
record use the AES construction below. Reject an unsupported marker combination
explicitly rather than guessing its encryption or codec.

## 4. Decrypted record framing

For each record after the two markers:

```text
P = AES_256_ECB_DECRYPT(key, stored_payload)
n = uint32_little_endian(P[0:4])
actual_payload = P[4:4+n]
padding = P[4+n:]
```

Require all of the following:

- The stored payload is nonempty and its length is a multiple of 16.
- `n <= len(P) - 4`.
- `0 <= len(P) - 4 - n < 16`.
- Every padding byte is zero.

Equivalently, `L = 16 * ceil((4 + n) / 16)`. There is no extra padding block
when `4 + n` is already aligned. An empty payload is represented by a zero
length prefix followed by twelve zero bytes before encryption.

Use the prefix to remove padding. Applying `rstrip(b'\0')` to binary waveform
data would destroy legitimate trailing zero bytes.

### The 64-byte field is an identifier

`003B,2002` is AES-encrypted like the other fields. In the supplied file it
decrypts to `n = 60` and this ASCII UID/OID-style identifier:

```text
1.3.6.1.4.1.34556.1.1432909317306100980724872990391198533490
```

Its ciphertext is the previously discussed 64-byte hex string. It is not an
RSA-wrapped AES key and is not an input to key derivation.

## 5. Metadata and waveform tags

The following table describes `actual_payload`, after AES and framing removal.
The numeric values listed here are ASCII decimal strings, not binary integers.

| Tag | Meaning | Value in verified sample |
| --- | --- | --- |
| `0010,0020` | Patient ID, UTF-8 text | Matches companion XML |
| `0010,0010` | Patient name, UTF-8 text | Matches companion XML |
| `0008,1090` | Device model, UTF-8 text | `SE-1515` |
| `003A,0005` | Number of primary leads | `12` |
| `003B,0021` | Bits per sample | `16` |
| `003A,001A` | Sampling rate in Hz | `1000` |
| `003B,0022` | Amplitude scale numerator | `1575` |
| `003B,0023` | Amplitude scale denominator | `10000` |
| `003B,0024` | Rhythm samples per lead | `300000` |
| `003B,0060` | Representative-beat samples per lead | `1200` |

`003B,0022` appears twice with the same value. If scalar copies disagree in
another file, report the ambiguity instead of arbitrarily selecting one.

### Primary lead mapping

| Column | Lead label | Rhythm tag | Representative-beat tag | Duplicate rhythm tag |
| --- | --- | --- | --- | --- |
| 0 | I | `003C,0001` | `003C,0021` | `003C,0051` |
| 1 | II | `003C,0002` | `003C,0022` | `003C,0052` |
| 2 | III | `003C,0003` | `003C,0023` | `003C,0053` |
| 3 | aVR | `003C,0004` | `003C,0024` | `003C,0054` |
| 4 | aVL | `003C,0005` | `003C,0025` | `003C,0055` |
| 5 | aVF | `003C,0006` | `003C,0026` | `003C,0056` |
| 6 | V1 | `003C,0007` | `003C,0027` | `003C,0057` |
| 7 | V2 | `003C,0008` | `003C,0028` | `003C,0058` |
| 8 | V3 | `003C,0009` | `003C,0029` | `003C,0059` |
| 9 | V4 | `003C,000A` | `003C,002A` | `003C,005A` |
| 10 | V5 | `003C,000B` | `003C,002B` | `003C,005B` |
| 11 | V6 | `003C,000C` | `003C,002C` | `003C,005C` |

The twelve duplicate rhythm payloads are byte-identical in this sample. They
are copies, not another time segment; do not append them to produce 600 seconds.
Check equality before discarding a duplicate set in another recording. If it
differs, preserve it separately for investigation.

The shorter series is a representative beat. Do not append it to the rhythm,
or claim that its formation algorithm is known to be a median.

### Other fields

- `003B,4280` through `003B,4282`: three additional compressed traces, each
  decoding to 300,000 samples. Their identities are unconfirmed.
- `003B,331B` through `003B,331D`: three additional compressed traces, each
  decoding to 1,200 samples. Their identities are unconfirmed.
- Other decrypted fields include measurement tables and binary arrays. Preserve
  their raw bytes. Do not apply LZW to every binary field or invent meanings
  from its size alone.

The auxiliary traces use the same waveform decoding steps. Their lead identity
and clinical meaning are not established by the primary HL7 comparison.

## 6. Waveform byte swaps

Let `B` be a mutable copy of the waveform's `actual_payload`, and `N = len(B)`.
If and only if `N > 200`, swap these zero-based byte positions in order:

```text
(7, N-82)
(14, N-65)
(25, N-9)
(37, N-93)
(41, N-14)
(50, N-76)
(68, N-27)
(72, N-31)
(79, N-48)
(93, N-50)
```

Apply this step after AES framing removal and before LZW decompression. It
does not operate on ciphertext, the TLV header, or decompressed samples.

## 7. EDAN LZW decoding

The precise reference implementation is in section 9. Important state rules:

1. Start each waveform with literal dictionary entries `0..255`, next free
   entry `257`, code width `9`, and no previous decoded string.
2. Read codes most-significant-bit first across byte boundaries. The TLV and
   samples are little-endian, but the compressed bitstream is MSB-first.
3. For an existing code, emit its dictionary string. For `code == next_code`,
   use `previous + previous[:1]`. Reject other unknown codes.
4. Starting with the second code, add `previous + current[:1]` at `next_code`,
   then increment `next_code`.
5. After that increment, if `next_code == (1 << width) - 1`, increase width.
   If it becomes 13, immediately set it to 9. Consequently, transitions occur
   at 511, 1023, 2047, and 4095, not at 512, 1024, 2048, and 4096.
6. When `next_code >= 4096`, set `next_code = 257` and `width = 9`. Preserve
   the previous decoded string. The reference retains the table storage and
   overwrites entries as they are reused; this is not a GIF clear-code reset.
7. The current code was read with the old width; any width change affects the
   next code. Do not byte-align the stream at width changes or rollover.

The tested reference stops on reserved code 256 or when fewer than `width`
bits remain. This is the behavior of the working sample decoder, not a claim
that all EDAN versions use code 256 as an end marker. Require the exact expected
output length even if a stop condition is encountered: `2 * samples_per_lead`.
This catches premature termination and prevents accepting a partial trace.

The result is directly an array of signed int16 little-endian values. There is
no differential/delta integration, byte-order reversal, or second decryption.

## 8. Calibration and display coordinates

For sample index `i` and decoded signed count `c`:

```text
fs_hz = decimal_value(003A,001A)
scale_uv = decimal_value(003B,0022) / decimal_value(003B,0023)
t_seconds = i / fs_hz
voltage_uv = c * scale_uv
voltage_mv = voltage_uv / 1000
```

The supplied recording has zero amplitude origin, as independently verified
against HL7. Thus one count is `0.1575 uV = 0.0001575 mV` and one sample interval
is `0.001 s`. Convert to float before amplitude scaling or arithmetic that could
overflow int16. Preserve the original integer arrays for validation.

For 300,000 samples at 1,000 Hz, the last sample is at 299.999 seconds and the
recording covers 300 seconds. Do not use `linspace(0, 300, 300000)`; that would
change the sample spacing. Use `arange(sample_count) / fs_hz`.

Default ECG paper conventions:

| Property | Default |
| --- | --- |
| Horizontal speed | 25 mm/s |
| Vertical gain | 10 mm/mV |
| Small horizontal square | 1 mm = 0.04 s |
| Large horizontal square | 5 mm = 0.20 s |
| Small vertical square | 1 mm = 0.10 mV |
| Large vertical square | 5 mm = 0.50 mV |

For a canvas, choose a `pixels_per_mm` display factor and use:

```text
x_px = left_px + (t_seconds - window_start_seconds) * speed_mm_per_s * pixels_per_mm
y_px = baseline_px - voltage_mv * gain_mm_per_mv * pixels_per_mm
```

The minus sign makes positive voltage move upward on a canvas. On a normal
Cartesian plotting axis, plot positive voltage upward without a sign reversal.
At a different speed/gain, compute grid intervals as `1/speed` seconds and
`1/gain` mV for small squares, and five times those values for large squares.

A useful first display is twelve simultaneous rows showing the same ten-second
window, with a time scrollbar for the full 300 seconds. Keep the representative
beat in a separate view. Preserve lead order and label time, voltage, gain,
speed, and the selected interval. Do not silently filter, normalize, recenter,
or invert the signal. If needed, expose those as explicit display operations.

For wide time windows, render a per-pixel min/max envelope or another
peak-preserving reduction. Skipping every nth sample can hide a narrow QRS
peak. Keep the full-resolution data for zooming and measurement. Screen pixels
do not guarantee physical millimeters without display calibration; retain the
stated physical size and print at 100% when exporting a paper-scale figure.

## 9. Self-contained Python reader

Dependencies: Python 3.10+, `numpy`, and `pycryptodome`. This code block does not
import any workspace script or vendor module. Its sample count limit is an
implementation resource limit, not a field in the EDAN format.

```python
from dataclasses import dataclass
from pathlib import Path
import struct

import numpy as np
from Crypto.Cipher import AES

KEY = bytes.fromhex(
    "883d5ed619385efa9e4d068f952b409a977910f3cf81aa64844351001d342f7a"
)
LEADS = ("I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6")
SWAPS = ((7, -82), (14, -65), (25, -9), (37, -93), (41, -14),
         (50, -76), (68, -27), (72, -31), (79, -48), (93, -50))


@dataclass(frozen=True)
class Record:
    offset: int
    group: int
    element: int
    payload: bytes


def read_records(data):
    records = []
    offset = 0
    while offset < len(data):
        if len(data) - offset < 8:
            raise ValueError("Truncated TLV header")
        group, element, length = struct.unpack_from("<HHI", data, offset)
        end = offset + 8 + length
        if end > len(data):
            raise ValueError("TLV payload extends past EOF")
        records.append(Record(offset, group, element, data[offset + 8:end]))
        offset = end
    markers = [(r.group, r.element, r.payload) for r in records[:2]]
    if markers != [(0x3B, 0x2001, b"EDAN:125"), (0x3B, 0x2003, b"KEP:101")]:
        raise ValueError("Unsupported EDAN version or encryption marker")
    cipher = AES.new(KEY, AES.MODE_ECB)
    result = records[:2]
    for r in records[2:]:
        if not r.payload or len(r.payload) % 16:
            raise ValueError("Invalid encrypted payload length")
        plain = cipher.decrypt(r.payload)
        size = struct.unpack_from("<I", plain)[0]
        padding_length = len(plain) - 4 - size
        if not 0 <= padding_length < 16 or any(plain[4 + size:]):
            raise ValueError("Invalid decrypted length or zero padding")
        result.append(Record(r.offset, r.group, r.element, plain[4:4 + size]))
    return result


def decode_waveform(payload, sample_count):
    if not 0 < sample_count <= 16_000_000:
        raise ValueError("Unsupported sample count")
    data = bytearray(payload)
    if len(data) > 200:
        for a, b in SWAPS:
            data[a], data[b] = data[b], data[a]
    table = [bytes([i]) for i in range(256)] + [b""] * (4096 - 256)
    next_code, width = 257, 9
    position, buffer, bit_count = 0, 0, 0
    previous = None
    output = bytearray()
    expected_bytes = sample_count * 2
    while True:
        while bit_count < width and position < len(data):
            buffer = (buffer << 8) | data[position]
            position += 1
            bit_count += 8
        if bit_count < width:
            break
        bit_count -= width
        code = (buffer >> bit_count) & ((1 << width) - 1)
        buffer &= (1 << bit_count) - 1
        if code == 256:
            break
        if code < next_code:
            entry = table[code]
        elif code == next_code and previous:
            entry = previous + previous[:1]
        else:
            raise ValueError("Invalid LZW code")
        if not entry:
            raise ValueError("Empty LZW dictionary entry")
        if previous is not None:
            table[next_code] = previous + entry[:1]
            next_code += 1
            if next_code == (1 << width) - 1:
                width += 1
                if width == 13:
                    width = 9
            if next_code >= 4096:
                next_code, width = 257, 9
        if len(output) + len(entry) > expected_bytes:
            raise ValueError("Waveform exceeds declared sample count")
        output.extend(entry)
        previous = entry
    if len(output) != expected_bytes:
        raise ValueError("Waveform sample count mismatch")
    return np.frombuffer(bytes(output), dtype="<i2")


def read_ecg(path):
    records = read_records(Path(path).read_bytes())
    index = {}
    for r in records:
        index.setdefault((r.group, r.element), []).append(r.payload)

    def scalar(group, element):
        values = set(index.get((group, element), []))
        if len(values) != 1:
            raise ValueError("Missing or conflicting scalar metadata")
        return next(iter(values)).decode("ascii")

    def payload(group, element):
        values = index.get((group, element), [])
        if len(values) != 1:
            raise ValueError("Missing or ambiguous waveform tag")
        return values[0]

    if int(scalar(0x3A, 5)) != 12 or int(scalar(0x3B, 0x21)) != 16:
        raise ValueError("Unsupported lead count or sample width")
    fs = float(scalar(0x3A, 0x1A))
    numerator = float(scalar(0x3B, 0x22))
    denominator = float(scalar(0x3B, 0x23))
    if not all(np.isfinite(x) and x > 0 for x in (fs, numerator, denominator)):
        raise ValueError("Invalid waveform calibration")
    rhythm_count = int(scalar(0x3B, 0x24))
    beat_count = int(scalar(0x3B, 0x60))

    def series(first_element, count):
        return np.column_stack([
            decode_waveform(payload(0x3C, first_element + lead), count)
            for lead in range(12)
        ])

    rhythm = series(1, rhythm_count)
    beat = series(0x21, beat_count)
    for lead in range(12):
        duplicates = index.get((0x3C, 0x51 + lead), [])
        if duplicates and duplicates != [payload(0x3C, 1 + lead)]:
            raise ValueError("Second rhythm set differs; preserve and decode it separately")
    return {
        "records": records,
        "leads": LEADS,
        "fs_hz": fs,
        "scale_uv_per_count": numerator / denominator,
        "rhythm_counts": rhythm,
        "representative_counts": beat,
    }
```

An unknown field is retained in `records` without an invented interpretation.
The example returns primary series only. To decode an auxiliary field, pass its
decrypted payload and expected sample count to `decode_waveform`.

## 10. Reference ECG rendering

This second code block can follow the reader code in the same Python module.
It requires `matplotlib` in addition to the reader dependencies. It renders
twelve simultaneous rows. Every row uses the same gain; its height grows when
necessary to accommodate the signal without clipping.

At the saved image's declared DPI, the axes use 25 mm/s and 10 mm/mV.
Resizing the image in a viewer changes its physical size. The figure includes
no patient-identifying text and does not modify sample values.

```python
def render_ecg(ecg, output_path, start_s=0.0, duration_s=10.0, dpi=120):
    import matplotlib.pyplot as plt
    from matplotlib.ticker import MultipleLocator

    counts = ecg["rhythm_counts"]
    fs = ecg["fs_hz"]
    start = int(round(start_s * fs))
    stop = min(len(counts), start + int(round(duration_s * fs)))
    if not 0 <= start < stop <= len(counts) or stop - start < 2:
        raise ValueError("Invalid ECG display window")
    times = np.arange(start, stop, dtype=np.float64) / fs
    mv = counts[start:stop].astype(np.float64) * ecg["scale_uv_per_count"] / 1000.0
    window_start, window_end = start / fs, stop / fs
    speed, gain = 25.0, 10.0
    half_ranges = np.maximum(1.5, np.ceil((np.max(np.abs(mv), axis=0) + 0.1) * 2) / 2)
    heights_mm = 2 * half_ranges * gain
    left_mm, right_mm, top_mm, bottom_mm, gap_mm = 18, 5, 12, 12, 3
    axis_width_mm = (window_end - window_start) * speed
    figure_width_mm = left_mm + axis_width_mm + right_mm
    figure_height_mm = top_mm + bottom_mm + sum(heights_mm) + 11 * gap_mm
    fig = plt.figure(figsize=(figure_width_mm / 25.4, figure_height_mm / 25.4), dpi=dpi)
    fig.text(left_mm / figure_width_mm, 1 - 5 / figure_height_mm,
             f"ECG  |  {window_start:g}-{window_end:g} s  |  25 mm/s  |  10 mm/mV",
             fontsize=9, va="top")
    row_top = figure_height_mm - top_mm
    for lead, label in enumerate(ecg["leads"]):
        height = heights_mm[lead]
        bottom = row_top - height
        ax = fig.add_axes([left_mm / figure_width_mm, bottom / figure_height_mm,
                           axis_width_mm / figure_width_mm, height / figure_height_mm])
        ax.set_xlim(window_start, window_end)
        ax.set_ylim(-half_ranges[lead], half_ranges[lead])
        ax.xaxis.set_major_locator(MultipleLocator(0.2))
        ax.xaxis.set_minor_locator(MultipleLocator(0.04))
        ax.yaxis.set_major_locator(MultipleLocator(0.5))
        ax.yaxis.set_minor_locator(MultipleLocator(0.1))
        ax.grid(which="minor", color="#f3dada", linewidth=0.3)
        ax.grid(which="major", color="#d99898", linewidth=0.6)
        ax.set_axisbelow(True)
        ax.plot(times, mv[:, lead], color="#171717", linewidth=0.65)
        ax.tick_params(which="both", length=0, labelsize=6, labelbottom=(lead == 11))
        ax.set_ylabel(label + "\n(mV)", fontsize=8, rotation=0, labelpad=20, va="center")
        for spine in ax.spines.values():
            spine.set_visible(False)
        if lead == 11:
            ax.set_xlabel("Time (s)", fontsize=8)
        row_top = bottom - gap_mm
    fig.savefig(output_path, dpi=dpi, facecolor="white")
    plt.close(fig)
```

Example use after both code blocks:

```python
ecg = read_ecg("recording.dat")  # Supply the actual DAT path.
render_ecg(ecg, "ecg_first_10_seconds.png", start_s=0, duration_s=10)
```

For a representative-beat view, use `representative_counts` and the same sample
interval and amplitude scale; its time origin is relative to that template.
The DAT-to-HL7 sample equality does not establish an absolute alignment of the
template to a specific rhythm event.

## 11. Known-answer checks

### AES and field framing

The model field provides a short test independent of personal identifiers:

```text
Tag:                  0008,1090
Ciphertext hex:       f0dce32193f2ffb06442d4f275ea75a9
Decrypted block hex:  0700000053452d313531350000000000
Length prefix:        7
Actual UTF-8 text:    SE-1515
```

### Whole recording

| Item | Expected result for the supplied sample |
| --- | --- |
| Source bytes | 15,851,183 |
| TLV records | 350, consuming the complete file |
| Encrypted records | 348, all length and zero-padding checks pass |
| Rhythm array | `(300000, 12)`, signed int16 |
| Representative-beat array | `(1200, 12)`, signed int16 |
| Sampling rate | 1,000 Hz |
| Scale | 0.1575 uV/count |
| Rhythm comparisons with HL7 | 3,600,000 samples, zero mismatches |
| Representative comparisons with HL7 | 14,400 samples, zero mismatches |

First twenty rhythm samples for lead I, before scaling:

```text
819, 871, 812, 796, 759, 722, 759, 768, 663, 512,
409, 373, 373, 391, 429, 452, 442, 449, 461, 480
```

SHA-256 values:

```text
Original DAT:
02d6af81aeab337d4a18b401266602480580487269c303a73b4d0657af93f49b

Rhythm samples:
43104e8a8b5abbb61089f6e61a5e9b4b42db47a9c3a53aa95f97ae436f4fdf71

Representative-beat samples:
5fe6f7c189b2a2abb484102494290654eeadd698c4a9ebe52069e8401bab7ff2
```

The sample hashes cover matrices serialized in **C row-major order as
little-endian int16**, with shape `(samples, 12)` and columns in the lead-table
order. This interleaves twelve leads per time point in the hashed byte stream,
although the original DAT stores compressed leads separately. Hashes do not
include metadata, array headers, calibration, or NPZ/ZIP compression.

```python
import hashlib

def sample_hash(matrix):
    return hashlib.sha256(np.asarray(matrix, dtype="<i2").tobytes(order="C")).hexdigest()

assert sample_hash(ecg["rhythm_counts"]) == (
    "43104e8a8b5abbb61089f6e61a5e9b4b42db47a9c3a53aa95f97ae436f4fdf71"
)
assert sample_hash(ecg["representative_counts"]) == (
    "5fe6f7c189b2a2abb484102494290654eeadd698c4a9ebe52069e8401bab7ff2"
)
```

These exact hashes apply only to the supplied recording. For another recording,
validate framing and sample counts and compare against an independent export
when available. Do not reject a different recording merely because its samples
or file size differ.

## 12. Stress recordings and the analyzers (2026-11-17)

Two more SE-1515 recordings (`EDAN:125` / `KEP:101`) were read with the reader
above, both with every check passing: a resting one (300 s, 349 records) and a
stress one (798.37 s, 144 records, 46,953,135 bytes). There is no HL7 export of
either, so the samples were checked against Einthoven's law instead: on every
sample, III = II − I exactly and aVR / aVL / aVF match −(I+II)/2, I − II/2 and
II − I/2 to within the 0.5-count rounding. The six limb leads are stored
separately, so a wrong decode would break this. Amplitudes agree with Edan's own
measurements in the companion XML. The duplicate rhythm set was byte-identical in
both.

**Recording mode.** `003B,0012` is `STRESS` for an exercise test (`AUTO` in the
resting one). The companion XML's `Waveform/DataMode` carries the same word.

**Exercise phases.** `003B,3215`, present only in the stress recording (50 bytes):

| Offset | Bytes | Meaning | Value in the stress sample |
| --- | --- | --- | --- |
| 0 | 30 | Protocol name, UTF-8, zero-padded | `女(30-70)` |
| 30 | 4 | int32 LE, pre-exercise seconds | 180 |
| 34 | 4 | int32 LE, exercise seconds | 432 |
| 38 | 4 | int32 LE, recovery seconds | 186 |
| 42 | 8 | Not identified (int32 432, then `00 00 00 01`) | |

Evidence: 180 + 432 + 186 = 798 s recorded; 432 = the XML's `ExerciseTotalTime`;
the per-second heart-rate trend `003B,0017` (ASCII, `/`-separated) stays near 87
until about 190 s, rises steadily and peaks at 167 at 613 s; `003B,321C` holds 90
(rest HR), 164 (max HR) and 612. The HL7 export's `exerciseTime` would therefore
be `"180 612"` (onset = pre-exercise, recovery start = pre-exercise + exercise).
Only one stress recording was available, so this layout is verified once.

Other stress-only fields seen, not used: `003B,390A` (the Chinese summary text),
`003B,3212` (blood-pressure readings, 16 bytes each: seconds, 0, seconds,
SBP/DBP as uint16), `003B,3213` (six int64 sample positions), `003B,3201` /
`3202` / `3205`… (averaged beats), `003C,0041`…`004C` (a third 12-lead set).

**In the analyzers.** `DAQInterface\Edan\EdanDatFile.cs` (the same file in Stress
and Rest) implements this reader (`ReadAnalyzerLeads`, accepting both `EDAN:125`
and `EDAN:128`) and the phases (`ReadExercisePhases`, which seeks past the
waveforms and decrypts only the mode, sample count, rate and phase fields). A
stress recording whose phases are missing or do not add up to its length within
2 s is refused. Both analyzers take the pair through its `.xml`; see the root
`CLAUDE.md`, "Edan .dat recordings".

**Raw vs. pre-filtered rhythm (`003C,0051..005C` vs. `003C,0001..000C`, 2026-12-24).**
On an SE-1515 rest recording saved with `<HighFilter>100</HighFilter>` (`003A,0221`
= `100`, `003B,4200` = `YES`), `003C,0001..000C` carries the 100 Hz low-pass
display-filtered rhythm (-3 dB at 100 Hz, -7 dB across the 150-250 Hz HF-QRS band),
whereas `003C,0051..005C` carries the raw unfiltered rhythm and matches all
3,600,000 `<digits>` of the HL7 aECG export with zero mismatches. On recordings
with `HighFilter` = `350` and `003B,4200` = `NO`, the two sets are byte-identical.
`EdanDatFile.ReadPrimaryLeads` therefore reads `003C,0051..005C` whenever present
and falls back to `003C,0001..000C` only if `003C,0051..005C` is absent.

## 13. Guidance for an implementing AI agent

Treat the record framing, key, byte swaps, lead mapping, and tested decoder above
as the implementation basis. Use a maintained cryptographic library for AES.
Do not replace the specific LZW state transitions with assumed TIFF/GIF rules.
First reproduce the sample counts and hashes, then build the ECG display using
the declared sampling rate and amplitude scale. Keep unknown tags accessible as
raw bytes and preserve duplicate records. Clearly reject unsupported versions
and malformed data; do not display guessed or partial waveforms as successful
decoding. Additional measurement interpretation is a separate task.
