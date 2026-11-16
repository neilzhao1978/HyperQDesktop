# HyperqEngine (C#): `HyperqAnalyze.exe`

A console port of the Python tool in `..\analyze` (`python analyze <input> <out_bsp>`). It writes the
original HyperQ Analyzer's `_bsp` from an ECG recording, with no GUI and no license, database or launcher.

```
HyperqAnalyze.exe A.XML a_bsp
```

- **Input:** an Edan XML, rest or stress, told apart by `exerciseTime` (first number > 0 = stress); or a
  Schiller rest recording (metadata `*.xml` with the same-name `*.ful` beside it).
- **Output:** the `_bsp` in the original format. Rest: UTF-8 with BOM, one attribute per line. Stress:
  attributes on one line, no BOM. CRLF, no newline at the end.
- **Settings:** the Python tool's defaults (`..\analyze\config.py`). Rest: threshold 8, at least 4 positive
  leads, MaxQRS 200. Stress: OnSet −100, OffSet 20, MaxQRS 119, relative / absolute drop 50 / 1, at least 3
  positive and 9 valid leads. Power line 50 Hz.
- **Options**, for comparing with `_bsp` files written under other site settings:
  - `--set Name=Value` changes a `RestTestHistory` / `StressTestHistory` value, for example `--set MaxQRS=110`.
    It is written to the history and sent to the engine parameter it feeds, as the analyzers'
    `BSPAppSettings.SetPropertyToEngine` does (Rest: `RazThreshlod`, `maxQRS`, `PowerLine` → `Param.RazThreshold`,
    `MaxQrsWidth`, `PowerLineFreq`; Stress: `OnSet`, `OffSet`, `MaxQRS`, `RelReduction`, `AbsReduction`,
    `MinPosLeads`, `MinValidLeads`, `PowerLineFilter` → `TimeFrameStartShift`, `TimeFrameEndShift`, `MaxQrsWidth`,
    `MinRelReduction`, `MinAbsReduction`, `MinPositiveLeadsStress`, `MinValidLeadsStress`, `PowerLineFreq`).
  - `--protocol Text`: the Stress `Protocol` (default empty).
  - `--selfcheck`: compares the Hilbert low-pass computed by `BuildIIRFilter` with the runtime dump.
- **Exit code:** 0 written, 1 error (message on stderr), 2 usage.
- **Speed:** about 2.5 s for a 5-minute rest recording and 7 s for a 12-minute stress test (Release x86).
  The Python tool needs about 10 s / 30 s with numba.

## Build

.NET Framework 4.8, x86, C# 7.3, like the rest of the suite. No NuGet packages.

```
msbuild HyperqEngine.sln -restore -p:Configuration=Release -p:Platform=x86
```

Output: `HyperqAnalyze\bin\x86\Release\net48\HyperqAnalyze.exe`, a single file. The engine parameter
snapshots in `..\fixtures\` are embedded in it (they hold no patient data).

## Layout

| File | Python counterpart | What |
|---|---|---|
| `Program.cs` | `analyze/__main__.py` | command line |
| `Analyzer.cs` | `analyze/analyze.py`, `config.py`, `summary.py` | file → `_bsp` document, defaults, `HQSummary` |
| `BspDocument.cs` | `analyze/bspfile.py` | the two `_bsp` writers |
| `Generate.cs` | `pyhq/bsp/rest.py`, `stress.py`, `exact/leadresult.py`, `exercise.py` | computed fields |
| `EdanInput.cs`, `SchillerInput.cs` | `exact/edan*.py`, `schiller*.py` | header parse (on a real `XmlTextReader`, as the analyzers do) and waveform read |
| `Engine.cs` | `exact/pipeline.py` | `BspAlgorithm.AnalyzeData`, block by block |
| `Preprocess.cs`, `CMedian.cs`, `Filters.cs` | `exact/preprocess.py`, `cmedian.py`, `filters.py`, `iir.py` | gain, power-line cancellation, median baseline, filtfilt, IIR/FIR design |
| `PeakDetection.cs`, `Align.cs`, `Classify.cs`, `LeadAverage.cs`, `Roi.cs` | `exact/peakdet.py`, `heartrate.py`, `align.py`, `classify.py`, `leadavg.py`, `roi.py` | QRS detection, alignment, beat classification, segment averages, QRS window |
| `Icmi.cs` | `exact/icmi.py` | FFT HF filter, Hilbert envelope, `EstimateRAZ`, Rest `CalcICMI` / `GetDiag` |
| `StressParts.cs` | `exact/st.py`, `icmi_stress.py`, `rcq.py` | heart rate, noise-controlled HQ, RCQ |
| `Fixtures.cs` | `load_fields`, `constants_from_dump` | embedded parameter snapshots |
| `Num.cs` | `bsp/numfmt.py` | float32 rounding points, CRT maths, exact decimal rounding, `float.ToString()` |
| `Trace.cs` | — | `HQ_TRACE=<file>`: per-block dump for debugging (see below) |
| `EngineParams.cs` | — | `Param`: names of the engine parameters; `Units` (10 s block, 220 − age, …) |
| `ResultCodes.cs` | — | `ResultCode`, `LeadStatus`, `BeatClass`: the engine's codes by name |

### Names

Local variables and parameter fields are named after what they hold (`roiStart`, `tailRms`, `MinRr`), not the
decompiler's `num2` / `f18` / `I74` (renamed 2026-11-16; every test `_bsp` and engine trace stayed byte-identical).

There are no bare numbers in the code either (2026-11-16, also byte-identical):
- **Engine parameters:** the table `F` is indexed by name, `F[Param.TailLength]` rather than `F[86]`. `EngineParams.cs`
  lists every parameter with its number, what the engine does with it, and its value in the snapshots. The numbers
  are the original engine's `Get_Field(id)` ids; the names are ours (the engine's own names are not in the binary),
  except where an analyzer setting or the decompiled engine's README gives one.
- **Codes:** result codes (`ResultCode.Positive` = 11, …), lead statuses and beat classes are named in `ResultCodes.cs`.
  The original software has no names for them; they follow the summary text each code shows.
- **Fixed constants of the original engine** (the classifier's thresholds, the 0.85 × MPHR of the low-HR rule, the
  Hamming coefficients, …) are `const`s at the top of the class that uses them, with a comment.
  Plain arithmetic (`0.5 *`, `1.0 *`, `2.0 *`) is left as written.

The stress decision (`Rcq` in `StressParts.cs`) uses the names of
`HyperQStress\BSP_Engine_Algorithm.Decompiled\README.md` (`startSeg`, `endSeg`, `GetTimeFrame`,
`CalcRelThreshold`, `BuildSnrArray`, `BuildDiffArray`, `CalcRcqPerLead`, `CalcRcq`), which explains that algorithm.
Method names that match an original method (`AnalyzeData`, `GetLeadROI`, `EstimateRAZ`, …) are unchanged.

### Numerics

Every value is held as a `double` that carries a float32 value, and `N.F(x)` (`(double)(float)x`) is placed
exactly where the Python port has `_f` / `np.float32`, i.e. where the engine's IL has `conv.r4`. Arithmetic is
done in `double` with explicit rounding, so the x86 JIT's x87 code gives the same bits as SSE. `cos`, `sin`,
`tan` and `exp` are called from `ucrtbase.dll`, the library Python's `math` uses on Windows. Numbers are written
with .NET Framework's own `float.ToString()`, the original writer. Fixture values are parsed with a correctly
rounded parser (.NET Framework's `double.Parse` is not always correctly rounded).

Where the Python port documents undefined behaviour in the engine, the C# port does the same thing: UB-1 (global
ROI) stops with an error, UB-6 uses the "safe" length, UB-7 reads 12 zeros then NaN.

## Comparison test

`tools\Compare-WithOriginal.ps1` runs the original analyzers' command-line tools
(`Rest\bin\x86\Release\net48\HyperQAnalysisRestCli.exe`, `HyperQStress\bin\x86\Release\net48\HyperQAnalysisCli.exe`,
`-hqlab -force -lang en`) and `HyperqAnalyze.exe` on the same copies of real recordings, and compares the two
`_bsp` with `HyperqCompare.exe`. Only `UniqueId`, `Created` and `Modified` are ignored; everything else is
compared byte for byte (encoding, BOM, layout, every number) and then field by field, so a difference is
reported by field and array position.

```
powershell -File tools\Compare-WithOriginal.ps1 -Recordings $env:USERPROFILE\Desktop\TestData
```

It runs two configurations: `Default` (the Python defaults written into the analyzers' `bsp.properties`) and
`Site` (the analyzers' own `bin\x86\Release\Config\bsp.properties`, passed to `HyperqAnalyze` with `--set`).
Everything is written under `%TEMP%\hyperq-compare` (copies of the two analyzers, the recordings renamed
`r01`/`s01`…, both `_bsp` and `compare.txt`); nothing goes into the repository. Build the original analyzers
(Release x86) and this solution first.

`HyperqCompare.exe generated_bsp reference_bsp [--ignore Name,...]` can also be used on its own.

### Debugging a difference

Set `HQ_TRACE=<file>` to have `HyperqAnalyze` write, for every 10 s block, the ROI state, HR, noisy HR, beat
counts, block averages and long averages. The same lines can be produced from the original engine with a small
harness on `AlgorithmInterface.dll` (`HyperQEngineAdaptor.SetData` / `GetAnalyzedData` / `GetRelROI`, set up
like `DataManager.RunECGAnalysis`; `HyperQStress\tools\StressTrace` shows the calls), so the first differing
block can be found with a plain diff.

## Validation (2026-11-15)

115 XMLs (62 Edan rest, 50 Edan stress, 3 non-recordings), configurations `Default` and `Site`: every rest
and stress `_bsp` is identical to the original analyzer's. Three stress files first differed in `Default`
because the original Stress analyzer is not repeatable on them (UB-6, see below); `HyperqAnalyze` matches one of
its reruns, and the script reports such a file as `ORIGINAL VARIES`. Details are in the root `CLAUDE.md`,
section "HyperqEngine C# port".

- **UB-6 in the original:** the Stress engine's `GetLeadROI` reads past its buffer into neighbouring heap memory,
  so the original's QRS window (and all values derived from it) can change between runs of the same file. This
  port uses the Python port's "safe" length, which is what the original gives in most runs.
- **QRSPos before the window is confirmed** follows the analyzer (`HQHandler.GetEngineQRSPosition` copies the ST
  fallback window too), not the Python port, which wrote 0/0. Seen on short stress recordings.
- **Not covered:** Schiller (no `.xml` + `.ful` recording was available), and stress tests over 360 blocks or a
  22,500-sample HQ map (roughly 40–60 min), where the original grows its buffers and this port, like the
  Python one, stops with an error.
- The script needs a few GB free on the work drive; it deletes each recording copy after use.

`Desktop\TestData\OUTBOX\*_bsp` (written 2026-11-02) is only partly a usable reference. Its stress files match
this port apart from the `HQSummary` title, which is Chinese there (written without `-lang en`). Its rest files
were analysed with one 10 s block fewer than the current Rest analyzer reads: their long average equals the
engine's state after the second-to-last block, which is the Stress reader's stop rule
(`readPos + 10000 >= total`) applied to a recording of whole blocks. The current Rest analyzer, the original
engine driven directly through `AlgorithmInterface.dll`, and this port all read the last block.
