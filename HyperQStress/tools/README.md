# tools

Small PowerShell helpers for editing the app's *baked* resources — the two places
where user-visible strings are not plain text in the source — plus `StressTrace`
(section 3), which traces the HyperQ engine for the algorithm specification.

## 1. Main-menu captions are images, not strings

The captions on the main menu (打印/报告预览, 打开测试, 监测历史, 设置, 帮助, 退出)
are **painted into PNGs**, not drawn from a string table. The chain is:

```
UI\Controls\MainMenu.cs        printButton.Image = ResourcesUtils.GetImageByName(ButtonImages.PrintMenuItem(state))
BSPResources\ButtonImages.cs   -> ResourceManager.GetResourceName("PrintMenuItem.Default", ...)
Resources\Resources.cn.lang    <Image name="PrintMenuItem" state="Default" resourceName="PrintMenuItem_cn_white" />
Properties\Resources.resx      <data name="PrintMenuItem_cn_white" ...> — the PNG, BinaryFormatter-serialized
```

So the `.lang` file only maps a *logical* button state to a resource **name**; the
text itself lives in the exe's embedded `Properties.Resources`. Changing a menu
caption means regenerating three PNGs (`_white` = default, `_hover`, `_click`).

Workflow:

```bash
# 1. pull the current images out of the resx
powershell -NoProfile -File tools/ExtractMenuImages.ps1 \
  -Resx HyperQAnalysis/Properties/Resources.resx -OutDir <dir> \
  -Names PrintMenuItem_cn_white,PrintMenuItem_cn_hover,PrintMenuItem_cn_click

# 2. re-caption each one (keeps the original icon + background pixels,
#    re-centres the icon+caption group the way the shipped buttons are centred)
powershell -NoProfile -File tools/RebuildMenuButton.ps1 \
  -In <dir>/PrintMenuItem_cn_hover.png -Out <out>/PrintMenuItem_cn_hover.png \
  -Text "报告预览" -FontFamily "Microsoft YaHei" -FontSizePx 13 -AntiAlias

# 3. write them back into the resx (surgical: only those <value> elements change)
powershell -NoProfile -File tools/PatchResxImages.ps1 \
  -Resx HyperQAnalysis/Properties/Resources.resx -ImageDir <out> \
  -Names PrintMenuItem_cn_white,PrintMenuItem_cn_hover,PrintMenuItem_cn_click

# 4. after building, confirm the exe really carries them (32-bit PS — the exe is x86)
C:/Windows/SysWOW64/WindowsPowerShell/v1.0/powershell.exe -NoProfile \
  -File tools/DumpExeImage.ps1 -Exe bin/x86/Debug/net48/HyperQAnalysis.exe \
  -Name PrintMenuItem_cn_hover -Out <png>
```

Notes that matter:

- **Font.** The shipped Chinese captions were matched against the untouched
  `OpenMenuItem_cn_hover` (打开测试, the other four-character button) by re-rendering
  it and pixel-comparing. `Microsoft YaHei` at **13 px** with `AntiAliasGridFit`
  reproduces the anti-aliased strokes; SimSun/JhengHei at 13 px hit the same
  50x12 ink box but render as hard-edged bitmaps and look wrong next to the
  originals. This is a build-time asset step, so the font only has to exist on
  the machine doing the edit.
- **Layout.** Shipped buttons put the icon and caption 10 px apart and centre the
  pair in the 145 px button; `RebuildMenuButton.ps1` reproduces that, so a caption
  that changes length shifts the icon too (as it must — compare 打开测试).
- **Serialization.** Entries in `Properties\Resources.resx` are
  `mimetype="...object.binary.base64"`, i.e. BinaryFormatter-serialized `Bitmap`.
  `ResXResourceWriter` would instead emit the `bytearray.base64` form, which does
  not match the mimetype already on the entry and makes the resx unreadable —
  `PatchResxImages.ps1` uses BinaryFormatter directly for that reason.
- `menu-buttons/` holds the regenerated PNGs that were patched in, so the change
  is reviewable without decoding base64 out of the resx.

## 2. `Resources.*.lang` are plain XML (they used to be encrypted)

Edit `runtime\net48\Resources\Resources.cn.lang` / `Resources.en.lang` directly —
they are ordinary UTF-8 XML and `BSPResources.ResourceManager` reads them with a
plain `File.ReadAllText`. `Resources.cn.lang` is authored as a single long line;
that is how it was written, not a decryption artefact.

Until 2026-09-09 both files were AES-encrypted and `ResourceManager` ran them
through `StringCipher.Decrypt(..., "bspresources")` (Rijndael-256 CBC, PKCS7,
Rfc2898/1000 iterations, 32-byte salt + 32-byte IV prefixed to the ciphertext,
whole thing base64). The encryption bought nothing, so the files were decrypted
in place and the `Decrypt` call was dropped, which also makes this build match
the Rest analyzer's `BSPResources`, which has read plain XML all along.

`LangCipher.ps1` is kept for reading **old** encrypted `.lang` files — e.g. one
that is still sitting in a deployed `bin\Resources\`, or the copies under
`E:\HyperBio\...\Analyzer Stress\bin\Resources\`:

```bash
powershell -NoProfile -File tools/LangCipher.ps1 -Mode decrypt \
  -In <old>/Resources.cn.lang -Out runtime/net48/Resources/Resources.cn.lang
```

Its `-Mode encrypt` direction still works (the round-trip is byte-exact), but
nothing in the build reads an encrypted `.lang` any more — re-encrypting a file
would make the app fail to load it.

`runtime\net48\Resources\` is the tracked template; `EnsureRuntimeFolders` copies
it into the exe folder **only when the file does not already exist**, so after
editing a `.lang` also copy it over `bin\x86\Debug\net48\Resources\` (or delete
the stale copy) or the running app keeps the old strings. The same applies when
overlaying a build onto `E:\HyperQTest`: an encrypted `.lang` left behind there
will not load.

## 3. `StressTrace` — engine trace for the algorithm specification

`StressTrace\StressTrace.cs` drives the shipped engine (`AlgorithmInterface.dll` →
`BSP_Engine_Algorithm.dll`) the way the Stress analyzer does for an Edan HL7 aECG
recording. It prints every intermediate result, numbered like the stages of
`doc\STRESS_ALGORITHM_SPEC.md`: per-segment beats and heart rate, the QRS window, the
noise-controlled HF-QRS trend, and the lead verdicts and summary type. It also
re-computes the HF-QRS measurement, the trend and the lead verdicts independently from
the spec and prints the difference to the engine. Use it to check a spec change or a
port of the engine against the real thing.

```powershell
# copies the ORIGINAL engine DLLs from an original Stress deployment's bin (no longer in the repo) next to the exe
tools\StressTrace\Build-StressTrace.ps1 -EngineDir 'E:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Stress\bin'

tools\StressTrace\bin\StressTrace.exe <recording.xml> <outDir> [HQ_MAX_QRS]
```

- Output in `<outDir>`: `trace.txt` (what the console shows), `hq_trend.csv` (final RMS
  and noise per lead and segment) and the engine's own `Log\BSPAlgorithm.log`.
- No licence is used and nothing is written next to the recording; the analyzer's
  `Patients.csv`, `_bsp` and registry are not touched.
- Engine settings are the `runtime\Config\bsp.properties` defaults (HQ_ABS_REDUCTION 1,
  HQ_REL_REDUCTION 50, HQ_ONSET −100, HQ_OFFSET 20, FILTER_POWERLINE 50,
  HQ_MIN_POS_LEADS 3). Only `HQ_MAX_QRS` is an argument (default 110).
- Edan files only (one `AnnotatedECG` XML with `exerciseTime`).
- The build uses the .NET Framework 4 `csc.exe` (C# 5), so the source avoids newer
  syntax. `bin\` is ignored by git.

The spec's worked example (Section 16) is this tool's output for
an Edan SE-1515 stress recording of a 45-year-old man. The recording is patient data
and is not in the repository.

## The Rest analyzer

`E:\git\RestILSpy` carries the same four image scripts and its own
`tools\menu-buttons\`. Its `.lang` files were never encrypted — the
`BSPResources.dll` vendored in that repo's `libs\` is a later build that already
reads them as plain XML — so it needs no `LangCipher.ps1` and needed no change
when this repo dropped the encryption.
