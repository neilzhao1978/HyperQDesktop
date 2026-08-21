# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**HyperQAnalysisRest** is a .NET Framework 4.0 Windows Forms application by B.S.P. Ltd. that performs resting ECG analysis for HyperQ (myocardial ischemia) detection. It reads patient metadata (XML) and raw ECG data (.ful files), runs analysis via a native C++ algorithm engine (`HyperQEngineAdaptor`), and displays results including averaged ECG waveforms, ICMI (Ischemic Myocardial Index) values per lead, and a positive/negative HyperQ diagnosis.

## IMPORTANT: This is decompiled source

This repository is **ILSpy-decompiled source** of a shipped binary (hence the repo name `RestILSpy` and commits like "Normalize whitespace: collapse ILSpy blank lines"). Consequences that matter when working here:

- Local variable names are decompiler output (`text2`, `flag`, `array`, `num3`) and carry no semantic meaning — do not treat them as intentional. Method, field, and type names are original.
- The code is primarily read and analyzed, not routinely edited. It is a faithful reconstruction, not hand-written source, so expect non-idiomatic control flow and redundant temporaries.
- When editing, match the surrounding decompiled style rather than "cleaning it up," unless the user explicitly asks to refactor.

## Build & Run

```bash
# The .csproj lives in the HyperQAnalysisRest/ subfolder; the .sln is at repo root.
msbuild HyperQAnalysisRest.sln /p:Configuration=Debug /p:Platform=x86

# Or build the project directly:
msbuild HyperQAnalysisRest/HyperQAnalysisRest.csproj /t:Build /p:Configuration=Debug /p:Platform=x86
```

The project uses the legacy `Microsoft.NET.Sdk.WindowsDesktop` SDK with `<UseWindowsForms>True</UseWindowsForms>`, targeting `net40`, `OutputType=WinExe`, `PlatformTarget=x86`, C# 7.3, `AllowUnsafeBlocks`. Solution configs: `Debug`/`Release` × `Any CPU`/`x86`.

**Every solution platform (Any CPU / x86) maps to the projects' x86 configuration** (mirroring StressILSpy; fixed 2026-08-20 — before that, `Any CPU` mapped to the projects' own `Any CPU` config). Only `bin\x86\Debug\net40\` is a valid run folder: the exe's `BaseOutputPath=..\bin\` sends an Any CPU build to `bin\Debug\net40\`, while the old-style `PrintPlugin.csproj` (AnyCPU-only, so its solution rows stay `Any CPU`) hardcodes `OutputPath=..\bin\x86\$(Configuration)\net40\` regardless. That mismatch created a `bin\Debug\net40\` tree that received fresh exes but **never a fresh `PrintPlugin.dll`** — and since `PrintManager` loads the plugin reflectively (`Assembly.LoadFrom(<exeDir>\PrintPlugin.dll)`, no compile-time reference), the app silently ran months-old plugin code with no version error. That is exactly how the "print produces two PDF files" regression resurfaced after it had been fixed in source. The stale `bin\Debug\net40\HyperQAnalysisRest.exe` + `PrintPlugin.dll` were deleted; **never launch an exe from a `bin\` path other than `bin\x86\...`**, and when print/report behavior looks like old code, check the plugin's timestamp next to the exe first.

**Reference assemblies are vendored in the repo-root `libs\` folder** — every B.S.P./third-party `<Reference>` resolves via a relative HintPath to `..\libs\` (originally sourced from the HyperBio deployment at `E:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Rest\bin\`). The build is self-contained; no external checkout is required. There are no unit test projects.

**Decompiled library projects in the solution**: besides the exe and `PrintPlugin` (original source), the solution carries decompiled projects for `GUIUtils`, `Persistence`, and `DAQInterface` (added 2026-08, ilspycmd 8.2 `-lv CSharp7_3 --nested-directories -usepdb` from `bin\x86\Debug\net40\DAQInterface.dll` + its 2014 `DAQInterface.pdb`, so locals carry original names; vendors: Schiller, Norav, Mortara, HAD, Simulator; one embedded resource `DAQInterface.Norav.Resource.resources` pinned via `LogicalName`). `GUIUtils` and `Persistence` are **browsable/buildable but not wired into the exe by ProjectReference** — the exe binds to the `libs\` binaries and each builds into its own `bin\` subfolder (`Persistence` still points its HintPaths at the seeded repo-root `bin\`). **`DAQInterface` is the exception**: since the Edan reader was added (2026-08, ported from StressILSpy) the exe **ProjectReferences** it, and the rebuilt `DAQInterface.dll` replaces the seeded 2014 copy in the shared `bin\`. `DAQInterface` references `..\libs\` (`BSPAccess.dll`/`MortaraAccess.dll` were vendored into `libs\` for it).

**Edan FDA-XML support (2026-08, ported from StressILSpy)**: the analyzer can read Edan HL7 aECG files natively — one XML carries both patient metadata and the 12-lead waveform. `DAQInterface.Edan` (`EdanECGInterface`/`EdanDataTransform`/`EdanData`/`XmlFile`, `DEVICE_TYPES.Edan`) reads leads I, II, V1–V6 and derives III/aVR/aVL/aVF; two deliberate deviations from the Stress copy: `GetWaitingSamples` returns the remaining sample count (this repo's `DAQDevice.Read` gate is strict `>`), and `OpenFile` computes `_readPos = StartTime * SamplingRate` (the Schiller byte-buffer formula doesn't apply to per-lead float arrays, and here `StartTime` can be non-zero). On the exe side, `EdanMetaData` (port of Stress's `EdanMetaDataParser`) parses the metadata; files are auto-detected by their `AnnotatedECG` root (`EdanMetaData.IsEdanFile`) in `TestManager`/`Program`, so `HyperQAnalysisRest.exe cn <edan.xml> -h` works with no separate `.ful` argument. A recording with a real exercise phase (`exerciseTime` stress onset > 0) is analyzed from `REST_TIME` (150 s) before the stress onset, mirroring the Schiller path; `exerciseTime value="0 0"` means a pure rest recording. The GUI's 打开测试 dialog (`TestsSelectWin`/`TestsWin`) also lists Edan files: `MatchFiles` records grew a 9th device field (`...,<testType>,<device>`; legacy 8-field `Patients.csv` rows are normalized to `Schiller` on read, non-conforming rows trigger the existing delete-and-rescan self-heal), and the grid gained a `Device` column appended **after** the hidden file columns so the `Cells[4]`/`Cells[5]` indexes stay valid — it still displays right after the name column. Verified: per-lead RAZ values match the legacy convert-to-`.ful` pipeline within a few percent on the same recording. **Hidden-mode trap (pre-existing)**: if the input file path doesn't exist, `CalcAnalysisWork` returns silently and the hidden window never closes — the process lingers invisibly.

## External Dependencies (Assemblies)

**Direct `<Reference>` HintPaths** point to the repo-root `libs\` folder — vendored binaries, **not NuGet packages**:

| Assembly | Purpose |
|---|---|
| `AlgorithmInterface` | Native C++ engine wrapper (`HyperQEngineAdaptor`, `ECGData`, `SegmentData`) |
| `Persistence` | Data objects: `PatientInfo`, `AnalysisTestInfo`, `RestHQData`, `LongAveECGData`, `LeadResult`, `RestTestHistory` |
| `GUIUtils` | Custom WinForms controls: `RestHQGraph`, `SingleAveECGChart`, `BSPLeadPanel`, `BSPImageButton` |
| `CommonUtils` | Utilities: `BSPMessageBox`, `FileCommands`, `DiskInfo`, `EventLog`, `Texts` (localized strings) |
| `BSPResources` | `ButtonImages`, `ResourceManager`, `ScreenManager` |
| `DAQInterface` | ECG device file reader (Schiller format) |
| `License` | HASP dongle + soft-license (`BSPLicense`, `RegistryHelper`, `MachineId`, `ProductKey`) |
| `ChartFX.WinForms` + `.Base` / `.Adornments` / `.Annotation` | Third-party charting |
| `log4net` | Logging |

GAC references: `System.Xml`, `System.Core`, `System.Configuration`, `System.Printing`.

Other DLLs in the output `bin/` (`Npgsql`, `MySql.Data`, `BouncyCastle.Crypto`, `Enums.NET`, `ICSharpCode.SharpZipLib`, `Newtonsoft.Json`, `PrintPlugin`, etc.) are **transitive/runtime dependencies of the referenced assemblies**, not direct project references. `PrintPlugin.dll` is loaded at runtime via reflection (see Printing).

## Architecture

### Lifecycle

```
Program.Main()
  ├─ Load language resources (.lang files)
  ├─ Parse CLI args: [en|cn] <patient.xml> <ecg.ful> [-p (auto-print)] [-h (hidden)]
  ├─ new HyperQWin → constructor wires events, starts BackgroundWorker
  └─ Application.Run(MainWinHandle)
```

**Two analysis paths** (in `HyperQWin.CalcAnalysisWork`):
1. **New analysis**: If no cached `_bsp` file exists → `CalcAnalysis()` → `TestManager.Run()` → `DataManager.RunECGAnalysis()`
2. **Cached replay**: If `_bsp` exists and QRS is valid → `reCalcBspFile()` (re-runs algorithm on cached data), else `LoadTest()`

### Core Managers (Singletons)

- **`DataManager`**: Owns the ECG device interface (`DAQDevice`), feeds raw data into `HyperQEngineAdaptor`, dispatches analysis results via `EventsManager`. The `AnalysisWork()` thread reads ECG data in a loop, sending segments to the engine and publishing `AnalyzedDataEvent`.

- **`TestManager`**: Orchestrates test lifecycle — parses patient metadata XML, calls `DataManager.RunECGAnalysis()`, persists results via `StoreTests`, loads historical tests.

- **`EventsManager`**: Simple pub/sub — handlers implementing `IDataHandler` register themselves, and `Publish(BaseEvent)` iterates all registered handlers calling `UpdateData()`. Events: `AnalyzedDataEvent`, `HQDataEvent`, `RepeatAnalyzedDataEvent`.

### Data Handlers (Observer Pattern)

All inherit from `BaseDataHandler` (abstract) which implements `IDataHandler` and auto-registers with `EventsManager` on `Init()`:

| Handler | Listens to | Produces |
|---|---|---|
| `AveECGHandler` | `AnalyzedDataEvent` | Averaged ECG segments, single/long average ECG data |
| `HQHandler` | `AnalyzedDataEvent` | ICMI calculation, HF/envelope data, lead status (Positive/Noisy/Negative/PostureChange), final diagnosis summary |
| `HRHandler` | `AnalyzedDataEvent` | Heart rate trend data |
| `LeadResultHandler` | `AnalyzedDataEvent` | Per-lead RAZ/ICMI values |

### GUI Layer

- **`HyperQWin`** (main form): Full-screen borderless window with patient info panel, averaged ECG chart, 12-lead HQ result graphs, toolbar menu. Handles open/save/print/history/settings workflows.

- **`HQGUIHandler`** (extends `BaseGUIHandler`): Renders HF data and envelope data onto `RestHQGraph` controls (one per lead). Computes zoom ranges, axis scaling, and positive lead tracking.

- **Custom controls** (from `GUIUtils`): `RestHQGraph` (ChartFX-based graph showing HF trend + envelope), `SingleAveECGChart` (average ECG waveform with draggable QRS markers), `BSPLeadPanel`/`BSPLeadComboBox` (lead selector).

- **`QrsEditor`**: Handles QRS marker drag interaction on the averaged ECG chart. User can adjust QRS onset/offset positions, which triggers re-analysis (`reCalcBspFile`).

### Persistence

- **`StoreTests`**: Saves/loads binary analysis results as XML files with `_bsp` suffix. Format: root `<HyperQTest>` containing serialized `AnalysisTestInfo`, `PatientInfo`, `RestHQData`, `LongAveECGData`, `RestTestHistory` list, and `LeadResult` list. Uses `XmlLayer` from Persistence for object serialization.

- **`TestMetaData`**: Parses Schiller-format patient XML files (elements: `PATDATA`, `EXAMDESCRIPTION`, `EVENTDATA`) to extract patient demographics, test timing, and the `.ful` ECG filename reference.

- **`MatchFiles`**: Maintains a `Patients.csv` index mapping patient XML files to their ECG data files in the data directory.

### Settings & Configuration

- **`BSPAppSettings`**: Reads/writes `../config/bsp.properties` (relative to EXE directory). Key settings: `HQ_RAZ_THRESHOLD`, `HQ_MIN_POS_LEADS`, `HQ_MAX_QRS`, `FILTER_POWERLINE`, `FILES_DIRECTORY`, `LICENSE`. Defaults to 12 leads (I, II, III, aVR, aVL, aVF, V1-V6).

- **`app.config`**: `language` (en/cn), `applicationType` (SHA256 hash of "hyperBio" determines branding mode), log4net configuration.

- **`Localization`**: Unit conversion (kg↔lbs, cm↔ft/in).

### Printing

`PrintManager.Execute()` loads a `PrintPlugin.dll` via reflection and calls either `ShowRest` or `AutoPrint` (depending on `-p` CLI flag). Print forms (e.g., `HyperQSummaryForm`) extend `BasePrintForm` and compose `BasePrintControl` sub-controls for clinic info, doctor name, patient data, and HQ summary table.

**One print job, one PDF**: both the 打印 button (`RestMedicalAnalysisForm.BtnPrint_Click`) and `AutoPrint` (single-job since 2026-08-20) must produce a *single* spooler job — a PDF printer writes one file per job, so the older "print the form, then GemBox-print the workbook" flow produced two independent PDFs. The report is exported to `<parentOfExeDir>\reports\*.xlsx`, rendered to page images by `RestExcelReportExporter.CreatePrintDocument` (GemBox → 200-DPI multi-frame TIFF → 24bpp bitmaps, working around PDF drivers that mishandle TIFF pixel formats), and handed to `PrintForm.Execute(ContinuationPrintDocument)`. That host `Execute` builds **one** `PrintDocument` and, once its own `_formPageCount` pages are drawn, forwards `BeginPrint`/`QueryPageSettings`/`PrintPage` to the continuation, so the report pages spool as further pages of the same document. `RestExcelReportExporter.Print` (direct GemBox printing) is the legacy second-job path — kept but unused; it also fails on machines whose system fonts GemBox cannot parse.

### Licensing

Dual-mode: HASP hardware dongle (`BSPLicense.IsHaspConnected()`) or soft-license (`RegistryHelper.HasAvailableTests()`). `HyperQWin.ChecksValidHasp()` / `ChecksValidSoftHasp()` gate analysis. Failed checks show `LicenseWin` dialog for entering new license keys tied to machine ID.

### Key Data Flow

```
ECG .ful file + patient .xml
  → DAQDevice (SchillerECGInterface) reads raw samples
  → HyperQEngineAdaptor processes segments in a background thread
  → SegmentData published as AnalyzedDataEvent
  → AveECGHandler accumulates average ECG beats
  → HQHandler.CalcICMIAlg() computes ICMI per lead from averaged data
  → HQHandler.Save() updates RestHQData with HF/env/ICMI values
  → HQGUIHandler.Load() renders graphs with zoom/axis
  → HyperQWin.UpdateHQSummary() determines positive/negative diagnosis
  → StoreTests.Save() persists all results to _bsp XML
```

### CLI Arguments

```
HyperQAnalysisRest.exe [en|cn] [patient.xml] [ecg.ful] [-p] [-h]
  en/cn    : language override
  -p       : auto-print after analysis (then exit if combined with -h)
  -h       : hidden mode (window off-screen, no taskbar, auto-close)
```
