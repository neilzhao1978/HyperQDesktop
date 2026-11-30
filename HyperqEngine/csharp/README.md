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
  Since 2026-11-29 the Rest `_bsp` also has `HRTrends` (after `RestHQDatas`, as the Stress one: one heart rate per
  10 s block, capacity 360), because the Rest analyzer now saves its HR trend; a Rest `_bsp` written before has none.
- **Settings:** the Python tool's defaults (`..\analyze\config.py`). Rest: threshold 8, at least 4 positive
  leads, MaxQRS 200. Stress: OnSet −100, OffSet 20, MaxQRS 119, relative / absolute drop 50 / 1, at least 3
  positive and 9 valid leads. Power line 50 Hz.
- **`--threads N`:** CPU threads for the per-lead work (default: all logical processors; `1` = one thread, as
  before 2026-11-16). The output is byte-identical for every N (see Threads below).
- **Options**, for comparing with `_bsp` files written under other site settings:
  - `--set Name=Value` changes a `RestTestHistory` / `StressTestHistory` value, for example `--set MaxQRS=110`.
    `--set HQ_AGE_THRESHOLD=0` gives the Rest analyzer's fixed 一级关注 threshold (default 1: the age curve, 15 below
    50 years, `HQ_RAZ_THRESHOLD` from 51; 2026-11-26).
    It is written to the history and sent to the engine parameter it feeds, as the analyzers'
    `BSPAppSettings.SetPropertyToEngine` does (Rest: `RazThreshlod`, `maxQRS`, `PowerLine` → `Param.RazThreshold`,
    `MaxQrsWidth`, `PowerLineFreq`; Stress: `OnSet`, `OffSet`, `MaxQRS`, `RelReduction`, `AbsReduction`,
    `MinPosLeads`, `MinValidLeads`, `PowerLineFilter` → `TimeFrameStartShift`, `TimeFrameEndShift`, `MaxQrsWidth`,
    `MinRelReduction`, `MinAbsReduction`, `MinPositiveLeadsStress`, `MinValidLeadsStress`, `PowerLineFreq`).
  - `--protocol Text`: the Stress `Protocol` (default empty).
  - `--selfcheck`: compares the Hilbert low-pass computed by `BuildIIRFilter` with the runtime dump.
- **Exit code:** 0 written, 1 error (message on stderr), 2 usage.
- **Speed** (Release x64, i9-14900KF, 16 logical processors): a 17 MB rest recording takes 0.54 s (1.73 s with
  `--threads 1`), a 44 MB stress recording 1.98 s (9.84 s). The Python tool needs about 10 s / 30 s with numba.

## Build

.NET Framework 4.8, **x64** (since 2026-11-16, like the rest of the suite), C# 7.3. No NuGet packages. It needs
64-bit Windows.

```
msbuild HyperqEngine.sln -restore -p:Configuration=Release -p:Platform=x64
```

Output: `HyperqAnalyze\bin\x64\Release\net48\HyperqAnalyze.exe`, a single file. The engine parameter
snapshots in `..\fixtures\` are embedded in it (they hold no patient data).

The solution also builds `AlgorithmInterface\AlgorithmInterface.csproj` (x64 like the analyzers, see the next section), mapped to
x64 in every solution configuration.

## `AlgorithmInterface.dll`: this engine inside the analyzers (2026-11-16)

Both analyzers (`HyperQAnalysis.exe`, `HyperQAnalysisRest.exe`), their CLIs and the launcher's in-process Stress
analysis used the original engine: `AlgorithmInterface.dll` (C++/CLI wrapper) → `BSP_Engine_Algorithm.dll` →
`hasp_windows_84934.dll`, 32-bit native code. `AlgorithmInterface\` builds a **managed `AlgorithmInterface.dll`**
from this port instead, with the same assembly name, namespace and public API (`HyperQEngineAdaptor`, `ECGData`,
`SegmentData`, `RCQData`, `RCQAvgECG`, `ICMIData`, `STData`, `EngineSettings`, `SettingName2AlgorithmIdConverter`;
both analyzers' signatures, e.g. Rest's six-argument `CalcICMI`). The analyzers' decompiled code is unchanged:
their projects (exe, CLI, DAQInterface, PrintPlugin, in both solutions) reference this project instead of
`libs\AlgorithmInterface.dll`, and the native engine and its HASP DLLs are no longer shipped (Rest dropped its
dongle with the move to x64). It is x64 like the analyzers since 2026-11-16 (x86 before); nothing in it is 32-bit specific.

- **Sources:** the project compiles `HyperqAnalyze\*.cs` (all but `Program.cs`) and the same embedded fixtures, plus
  `HyperQEngineAdaptor.cs` (the calls), `ECGData.cs`, `SegmentData.cs`, `Results.cs` (`RCQData`, `RCQAvgECG`,
  `ICMIData`, `STData`), `EngineSettings.cs` (ids and the two name tables, read from the original DLLs) and
  `NativeBuffer.cs` (the API hands out `float*` / `float**`: unmanaged memory that does not move).
- **Block engine:** `SetData` hands over any number of samples (`Engine.Append`), `GetAnalyzedData` analyses the
  next whole 10 s block (`Engine.TryAnalyzeNext`) and fills the reused `SegmentData`: block average and beat count
  per lead, long average, HR and noisy HR, and (Stress) the block's HQ envelope as the map row. A block without
  enough beats gives what the generators assume: an empty average, HR 0, the previous long average and map.
  For this, `Preprocess` became incremental: it keeps the streaming median (`CMedian.Streamer`) and only the samples
  the next block reads; `Engine.Run` (HyperqAnalyze) appends the whole recording and takes the blocks, so its
  output is byte-identical to before (38 test XMLs, `_bsp` and `HQ_TRACE`).
- **Parameters:** the snapshot of the test type (Stress, or Rest after `SetTestType(3)`) with every `SetParam`
  value over it; `StartTest` starts a new engine with them, `RecalcRCQ` / `CalcICMI` use the current ones.
- **Stress:** `RecalcRCQWithNoiseRed` = `IcmiStress.Calculate` (the window made absolute when it is relative, as
  `SetROI(qrs, false)`), `RecalcRCQ` = `Rcq.Recalc`, which now also reports the drop's baseline / nadir segment
  (`GetMaxDiffInd` / `GetMinDiffInd`, the arrow on the trend graph) and the thresholds used (`GetMinRelReduction`
  / `GetMinAbsReduction`). The per-block HF RMS (`GetRMSData`) is NaN: `HQHandler.RecalcDataNoiseRedAlg` replaces
  all of it before anything is saved or judged.
- **Rest:** `CalcICMI` = `Icmi.BuildAvgSignal` + `Icmi.CalcLead` (HF, envelope inside the window, RAZ, abs, noise,
  MinNoiseIndx), `GetICMIDiagnosis` = `Icmi.GetDiag` over the last `CalcICMI` window. The lead status from
  `GetICMIStatus` is 0: `HQHandler.Save` sets it from the RAZ.
- **Not ported** (no analyzer path calls them; they throw `NotSupportedException`): the ST analysis (`RecalcST`),
  `RepeatAnalysis`, the filter calls for live display (`FilterData`, `GetProcessedData`), `IsValidLead`,
  `GetLeadStatus(bool*)`, `BuildMultiCycleAveECG`, `SetRelROI`, `PlayAudioSignal`. No arrhythmia detection.
- **Speed:** the analyzers get the port's threads too: in the comparison run below, a stress recording took
  2.8-3.8 s through `HyperQAnalysisCli` (x86, managed engine), against 1.5-2.2 s with `HyperqAnalyze` (x64).
- **The original engine** (`AlgorithmInterface.dll`, `BSP_Engine_Algorithm.dll`, `hasp_windows_84934.dll`) is no
  longer in the repo (deleted from both analyzers' `libs\` on 2026-11-22). `tools\Build-EngineOracle.ps1`
  (`-RestEngineDir` / `-StressEngineDir`) and `HyperQStress\tools\StressTrace` (`-EngineDir`) take it from the `bin\`
  of an original pre-2026-11-16 deployment. Its decompiled source is in `HyperQStress\AlgorithmInterface.Decompiled\`.
- **Checked (2026-11-16):** `tools\Compare-WithOriginal.ps1` on the 23 recordings in `Desktop\TestData`,
  `TestData\OUTBOX` and `TestData-old-20261102`, both configurations: the analyzers' CLIs on the managed engine
  wrote `_bsp` files identical to `HyperqAnalyze`'s for all 9 rest and 11 stress recordings (40 of 40); the 3
  non-recordings are rejected by both. Since `HyperqAnalyze` equals the original analyzers on these files (see
  Validation), so do the analyzers now. Not run: the GUIs, reopening a test, the launcher's batch analysis,
  Schiller recordings, and recordings longer than 60 min (the analyzers grow their own buffers there; the engine's
  trend buffers hold 1000 blocks, about 2.8 h).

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
| `Workers.cs` | — | `Workers.ForEach`: runs per-lead work on several threads (`--threads`) |
| `Profile.cs` | — | `HQ_PROFILE=1`: time per stage on stderr |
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
done in `double` with explicit rounding, so 32-bit (x87) and 64-bit (SSE2) code give the same bits. `cos`, `sin`,
`tan` and `exp` are called from `ucrtbase.dll`, the library Python's `math` uses on Windows. Numbers are written
with .NET Framework's own `float.ToString()`, the original writer. Fixture values are parsed with a correctly
rounded parser (.NET Framework's `double.Parse` is not always correctly rounded).

Where the Python port documents undefined behaviour in the engine, the C# port does the same thing: UB-1 (global
ROI) stops with an error, UB-6 uses the "safe" length, UB-7 reads 12 zeros then NaN.

## Comparison test

`tools\Compare-WithOriginal.ps1` runs the analyzers' command-line tools
(`Rest\bin\x64\Release\net48\HyperQAnalysisRestCli.exe`, `HyperQStress\bin\x64\Release\net48\HyperQAnalysisCli.exe`,
`-hqlab -force -lang en`) and `HyperqAnalyze.exe` on the same copies of real recordings, and compares the two
(since 2026-11-16 the analyzers run on this engine's managed `AlgorithmInterface.dll`, so the test checks the
analyzers' application code on top of it; the original native engine is compared block by block with the
engine oracle below)
`_bsp` with `HyperqCompare.exe`. Only `UniqueId`, `Created` and `Modified` are ignored; everything else is
compared byte for byte (encoding, BOM, layout, every number) and then field by field, so a difference is
reported by field and array position.

```
powershell -File tools\Compare-WithOriginal.ps1 -Recordings $env:USERPROFILE\Desktop\TestData
```

It runs two configurations: `Default` (the Python defaults written into the analyzers' `bsp.properties`) and
`Site` (the analyzers' own `bin\x64\Release\Config\bsp.properties`, passed to `HyperqAnalyze` with `--set`).
Everything is written under `%TEMP%\hyperq-compare` (copies of the two analyzers, the recordings renamed
`r01`/`s01`…, both `_bsp` and `compare.txt`); nothing goes into the repository. Build the original analyzers
(Release x64) and this solution (Release x64) first.

`HyperqCompare.exe generated_bsp reference_bsp [--ignore Name,...]` can also be used on its own.

### x64 (2026-11-16)

The project was x86 like the rest of the suite, but it loads no 32-bit DLL (only Windows' `ucrtbase.dll`, which
exists in both). On x86 the .NET Framework JIT does floating point on the x87 unit, where every float32 rounding
point (`N.F`) is a store to memory and a reload; on x64 it uses SSE2. The x64 build is 26-29 % faster
(single-threaded: rest 2.44 -> 1.73 s, stress 12.94 -> 9.84 s) and byte-identical: every `_bsp`, `HQ_TRACE` file
and error message of the 38 test XMLs, at 1 and 16 threads. Only `tools\Build-EngineOracle.ps1` stays x86, because
it loads the original 32-bit engine.

A Go port was measured too (the classifier's correlation kernel, with the same per-step float32 rounding): Go 1.27
0.35 s, C# x64 0.32 s, C# .NET 10 x64 0.35 s, C# x86 0.42 s. The exact rounding makes every step wait for the one
before, so no compiler can do much better; a rewrite in Go would gain about what the x64 build gives. .NET 10
computes the same values but formats an exact tie (0.61328125) as `0.6132812`, not `0.6132813`.

### Threads (2026-11-16)

The engine used one CPU core. The work that dominates is done lead by lead with each lead's own state, so those
loops now run in parallel through `Workers.ForEach`: preprocessing (gain, median baseline, power-line removal),
peak detection, beat classification (`ExamineComplexes`), segment averaging, the 5 alignment leads of each beat,
and parsing the 8 digit lists of an Edan XML. What depends on all leads (merging R waves, the beat classes, the
QRS window, heart rate, RCQ) stays sequential, and blocks and beats still go in order. A lead's arithmetic does not
change, only the core it runs on, so the output is the same bits: on the 38 test XMLs every `_bsp` and
`HQ_TRACE` file is byte-identical at 1, 4 and 16 threads (and twice at 16), and so is every error message;
`Workers.ForEach` rethrows the lowest-numbered lead's exception, as a sequential run would. The only shared lazy
data (the FineAlign interpolation matrix and the 512-point FFT) is built under a lock.

Speed-up on the PC above: 4× (rest) to 4.8× (stress). It is limited by the 12 leads (the slowest lead decides),
the sequential parts and reading the XML. To analyse many files at once, run several `HyperqAnalyze` processes
with `--threads 1` or a small N instead.

`HQ_PROFILE=1` prints the time of each stage (read input, preprocess, peak detection, align, classify, average, …)
to stderr.

Reading an Edan XML is mostly sequential (one header pass with `XmlTextReader`, reading and decoding the file,
finding the 8 `<sequence>` blocks); only parsing the digit lists runs per lead. The header is read once:
`Analyzer.DetectApp` passes it to `LoadInput` / `EdanInput.Parse` (until 2026-11-16 it was read twice, about
0.13 s for a 44 MB file).

### Debugging a difference

Set `HQ_TRACE=<file>` to have `HyperqAnalyze` write, for every 10 s block, the ROI state, HR, noisy HR, beat
counts, block averages and long averages. The same lines can be produced from the original engine with a small
harness on `AlgorithmInterface.dll` (`HyperQEngineAdaptor.SetData` / `GetAnalyzedData` / `GetRelROI`, set up
like `DataManager.RunECGAnalysis`; `HyperQStress\tools\StressTrace` shows the calls), so the first differing
block can be found with a plain diff. `tools\Build-EngineOracle.ps1` builds that harness against the original
DLLs of an original deployment (`-RestEngineDir` / `-StressEngineDir`). An analyzer itself writes the same trace when `HQ_TRACE` is set, since
2026-11-16 its engine is this code.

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
