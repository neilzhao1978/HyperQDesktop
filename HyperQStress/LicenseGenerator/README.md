# LicenseGenerator

Internal B.S.P. tool. It turns the machine id a customer copies out of the
analyzer's license dialog (许可证 → 复制身份识别号) into the product key
(`XXXX-XXXX-XXXX-XXXX`) that `RegistryHelper.ApplyProductKey` accepts, for a
chosen number of tests or for unlimited tests. Original source (2026-09), not
decompiled. It builds into its own `LicenseGenerator\bin\x86\<Configuration>\net48\`,
deliberately **not** the shared `bin\` the analyzer is deployed from, so it can
never ride along into a customer installation.

## How the scheme works (the `License` project)

Both strings are fixed-layout: every field lives at hard-coded character
positions, and the only "encryption" is a per-character substitution.

### Machine id — 18 characters, `License.MachineId`

Built live by `MachineId.GetMachineId(productType, HyperQWin.Version)` every
time the dialog opens (`HyperQWin.GetNewLicense`).

| Field | Positions | Content |
|---|---|---|
| `NetworkCharacters` | 8, 1, 11, 15, 7, 10, 17, 5, 12, 13, 16, 6 | The 12 hex digits of the MAC of the first Ethernet adapter (else the first Wi-Fi adapter), each replaced through `Characters.SwapString`, a fixed 33-symbol substitution (`0→6, 1→3, 2→9, 3→C, … W→G`; it never produces `0`, `1` or `O`) |
| `KeyHistory` | 14, 3 | Number of product keys already applied for this product on that PC, as 2 **hex** digits, swapped |
| `ProductType` | 2 | `B` = Stress, `C` = Rest (not swapped) |
| `ProductVersion` | 4, 9, 0 | Major, Minor, Build as one hex digit each, swapped |

Example, the dialog in the request: `36B6CP3A63EU9B663F` → HyperQ Stress,
version 3.1.1, MAC `00-E0-4C-8F-26-11`, 0 keys applied.

### Product key — 16 characters, `License.ProductKey`

| Field | Positions | Content |
|---|---|---|
| `CheckSum` | 3, 15 | Sum of the 12 MAC hex digits as 2 hex digits, each spelled with a random character from `Characters.hexCharacters[digit]` |
| `TestCounter` | 9, 5, 13, 1 | Tests to add as 4 decimal digits (`0100`), each from `numberCharacters[digit]`; `----` means unlimited (counter set to −1) |
| `MachineId` | 0, 14, 2, 4, 12, 10, 8 | The first 7 MAC hex digits, from `hexCharacters` |
| `KeyHistory` | 7, 11 | Keys already applied, as 2 **decimal** digits, from `numberCharacters` (so an id whose count is ≥ 100 cannot be keyed) |
| `ProductType` | 6 | `B` / `C`, from `hexCharacters` |

`hexCharacters` and `numberCharacters` map each digit to a 3–6 character
alphabet (`'0' → "diJR"`, `'1' → "tyGW"`, `'-' → "gjpBLY"`, …). The alphabets
are disjoint, so decoding is a reverse lookup and one key content has thousands
of valid spellings — every generated key looks different. The alphabets mix
upper and lower case, so **keys are case-sensitive**; the dialog does not fold
case.

### What the analyzer checks — `RegistryHelper.ApplyProductKey`

1. `ProductKey.Validate`: checksum, product type, key history and the 7-digit
   MAC prefix must all match the machine id computed *at that moment* on that
   PC. (Or the key is the 20-character master key `Bsp1bSp2bsP3BSP4bsp5`,
   which the 4×4-box dialog cannot even accept.)
2. The exact key string must not already be stored under
   `HKCU\Software\WNP Config\Outlets Diffs`.
3. The counter `HKCU\Software\BSP\HyperQ Stress-emu\Index <swapped major+minor>`
   (`StringCipher`-encrypted) is increased by `TestCount`, or set to −1 for
   unlimited. An existing −1 is never overwritten.
4. The key is appended to `Outlets Diffs`, which increments `KeyHistory` — so
   the machine id **changes after every applied key**, and a key is only good
   for the id it was generated from.

Support consequences: always ask for a freshly copied machine id. A key
rejected with 许可证无效 usually means another key was applied after the id was
copied (key-history mismatch) or the PC's primary network adapter changed (MAC
mismatch). The version is not part of the key; it only names the registry
counter the tests are added to.

## Using the tool

1. Paste the machine id. Whitespace and dashes are ignored and the text is
   upper-cased. The decoded product, version, MAC and keys-applied count are
   shown immediately — check it is the product you meant to license.
2. Enter the number of tests (1–9999) or tick **Unlimited**.
3. **Generate key**. The key is verified with `License.ProductKey.Validate`
   against the pasted id before it is shown. **Copy** puts
   `XXXX-XXXX-XXXX-XXXX` on the clipboard; the dialog's paste handler splits
   that form into its four boxes.

## Reading the tests left on this machine

The **This machine** list at the bottom shows, for HyperQ Stress and HyperQ
Rest, every license counter the analyzer keeps on the PC the tool runs on:

| Column | Source |
|---|---|
| Version | Decoded from the counter's value name (`Index <swapped major><swapped minor>`), so `3.1` means analyzer versions 3.1.x |
| Tests left | The decrypted counter: a number, **Unlimited** (−1), **No license** (no counter for that product, what the analyzer reports as `NoLicense`), or **Unreadable** (the value is not a valid `StringCipher` blob) |
| Keys applied | Product keys stored under `Outlets Diffs` for that product — the key-history count the next machine id will carry |

Rows in red need attention (0 tests, no license, unreadable). The counters
live under **HKCU**, so run the tool as the Windows user who runs the analyzer;
another account (or an elevated session under a different user) sees a
different registry. **Refresh** re-reads after a key was applied. The reader is
`LocalLicenseReader.cs`; it goes through `RegistryHelper.Values` and
`RegistryHelper.KeyHistoryCounter`, so it decrypts with the analyzer's own code
and never writes.

## Implementation notes

- `KeyGenerator.cs` is the only file that knows the layout. It references
  `License.csproj` for `Characters` (the alphabets), `MachineId` (decoding) and
  `ProductKey` (verification). The five product-key position tables are
  mirrored from the private `ProductKey.Structure`; because every generated
  key is run through `ProductKey.Match` (and its decoded `TestCount` is
  compared), a drift between the two fails loudly instead of issuing keys the
  analyzer rejects.
- The `License` project itself is untouched: nothing generation-related is
  added to the DLL that ships to customers.
