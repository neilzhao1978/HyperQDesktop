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

The project uses the legacy `Microsoft.NET.Sdk.WindowsDesktop` SDK with `<UseWindowsForms>True</UseWindowsForms>`, targeting `net48`, `OutputType=WinExe`, `PlatformTarget=x86`, C# 7.3, `AllowUnsafeBlocks`. Solution configs: `Debug`/`Release` × `Any CPU`/`x86`.

**Retargeted net40 → net48 (2026-09-23)**, matching StressILSpy and the already-net48 `PrintPlugin`: all five formerly-net40 projects (exe, CLI, `DAQInterface`, `GUIUtils`, `Persistence`) now target `net48`. Fallout handled with it: the run folder moved to `bin\x86\Debug\net48\` (the live `Config`/`Help`/`reports` siblings at `bin\x86\Debug\` are one level up and unaffected; the stale `net40\` tree was deleted); `PrintPlugin.csproj`'s hardcoded `OutputPath` and its `HyperQAnalysisRest.exe` HintPath moved to `net48`; the exe's `AddNpgsqlReferences` injection target became ordinary `libs\` references (it only existed because net40 reference resolution rejected the net451 Npgsql — MSB3274); both app.configs now declare sku `.NETFramework,Version=v4.8` (`useLegacyV2RuntimeActivationPolicy` stays — the mixed-mode HASP interop still needs it; StressILSpy's config still says v4.0, an oversight there, harmless because the machine CLR is 4.8 either way); and the GemBox report templates `Templates\Rprint_template.xlsx` / `Rdiagnosis.xlsx`, which PrintPlugin reads next to the exe but which no build step produced (hand-placed in the old bin only), are now tracked in `runtime\Templates\` and seeded by `EnsureRuntimeFolders`. Verified: GUI loads a cached Edan test with all 12 lead graphs on the rebuilt exe; CLI prints usage and its config/log4net/references load.

**Every solution platform (Any CPU / x86) maps to the projects' x86 configuration** (mirroring StressILSpy; fixed 2026-08-20 — before that, `Any CPU` mapped to the projects' own `Any CPU` config). Only `bin\x86\Debug\net48\` is a valid run folder: the exe's `BaseOutputPath=..\bin\` sends an Any CPU build to `bin\Debug\net48\`, while the old-style `PrintPlugin.csproj` (AnyCPU-only, so its solution rows stay `Any CPU`) hardcodes `OutputPath=..\bin\x86\$(Configuration)\net48\` regardless. That mismatch created a `bin\Debug\net40\` tree that received fresh exes but **never a fresh `PrintPlugin.dll`** — and since `PrintManager` loads the plugin reflectively (`Assembly.LoadFrom(<exeDir>\PrintPlugin.dll)`, no compile-time reference), the app silently ran months-old plugin code with no version error. That is exactly how the "print produces two PDF files" regression resurfaced after it had been fixed in source. The stale `bin\Debug\net40\HyperQAnalysisRest.exe` + `PrintPlugin.dll` were deleted; **never launch an exe from a `bin\` path other than `bin\x86\...`**, and when print/report behavior looks like old code, check the plugin's timestamp next to the exe first.

**Reference assemblies are vendored in the repo-root `libs\` folder** — every B.S.P./third-party `<Reference>` resolves via a relative HintPath to `..\libs\` (originally sourced from the HyperBio deployment at `E:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Rest\bin\`). The build is self-contained; no external checkout is required. There are no unit test projects.

**`bin\` is disposable, `libs\` is not** (2026-09-06): `bin/` is gitignored, so deleting it must be safe. Until now it wasn't — a `rm -rf bin` broke the build *and* the app in four separate ways, each hidden behind a different kind of error:

1. **Compile.** `GUIUtils` resolved its ChartFX/CommonUtils/log4net references from the *deleted* Any CPU tree `..\bin\Debug\net40\`, `Persistence` from `..\bin\x86\Debug\net40\`. Both now use `..\libs\` HintPaths like everything else.
2. **Compile.** `MySql.Data.dll` (5.1.4.0, needed by `Persistence`) existed **nowhere but the seeded bin**. Vendored into `libs\`.
3. **Runtime, silent.** `hasp_net_windows.dll` (4.0.1.12423, the mixed-mode HASP interop `License.dll` binds to) likewise. Vendored into `libs\`; both it and `MySql.Data.dll` now reach the shared bin transitively via the exe's copy-local `License`/`Persistence` references.
4. **Runtime, unlogged.** `Program.Main` calls `ResourceManager.LoadResource("Resources\\", ...)` **before log4net is configured**, so a missing `<exeDir>\Resources\Resources.<lang>.lang` is a `DirectoryNotFoundException` that crashes the process with an empty log and only a WER `CLR20r3` event to go on. The `.lang` files are now tracked in `runtime\Resources\`, and `EnsureRuntimeFolders` seeds them to `$(OutDir)Resources\` (the other `runtime\` subfolders go one level up, to the exe's *parent*).
5. **Runtime.** `BSP_Engine_Algorithm.dll` imports the native `hasp_windows_84934.dll`, and the HASP runtime `LoadLibrary`s `haspds_windows.dll` / `hdinst_windows.dll` — none reachable by any `<Reference>`. Missing, the engine fails as `Could not load file or assembly 'AlgorithmInterface.dll' or one of its dependencies`, naming the *managed wrapper* rather than the native DLL actually absent; `dumpbin -dependents` on the native pair is what identifies it. All three are vendored in `libs\` and copied by an explicit `<None CopyToOutputDirectory>` item in the exe project.

Everything above was recovered from the original deployment at `E:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Rest\bin\` — the same source `libs\` came from. A `rm -rf bin && msbuild` cycle now reproduces a bin the GUI runs from. When hunting the next one, diff the rebuilt `bin\x86\Debug\net48\` against that deployment folder rather than against `PrintPlugin\bin\Debug\` (which is itself an incomplete snapshot: no `Resources\`, no natives).

**Decompiled library projects in the solution**: besides the exe and the two original-source projects (`PrintPlugin`, and `HyperQAnalysisRestCli` — see Headless analyzer below), the solution carries decompiled projects for `GUIUtils`, `Persistence`, and `DAQInterface` (added 2026-08, ilspycmd 8.2 `-lv CSharp7_3 --nested-directories -usepdb` from `bin\x86\Debug\net40\DAQInterface.dll` + its 2014 `DAQInterface.pdb`, so locals carry original names; vendors: Schiller, Norav, Mortara, HAD, Simulator; one embedded resource `DAQInterface.Norav.Resource.resources` pinned via `LogicalName`). `GUIUtils` and `Persistence` are **browsable/buildable but not wired into the exe by ProjectReference** — the exe binds to the `libs\` binaries and each builds into its own `bin\` subfolder. **`DAQInterface` is the exception**: since the Edan reader was added (2026-08, ported from StressILSpy) the exe **ProjectReferences** it, and the rebuilt `DAQInterface.dll` replaces the seeded 2014 copy in the shared `bin\`. `DAQInterface` references `..\libs\` (`BSPAccess.dll`/`MortaraAccess.dll` were vendored into `libs\` for it).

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

**Main-menu captions are baked into images, not strings (2026-09-08)**: the main-menu buttons are `PictureBox`es whose `.Image` comes from `Properties/Resources.resx`; the caption text (报告预览, 打开测试, ...) is *painted into the PNG*. `runtime\Resources\*.lang` only maps `PictureBox` state → resource **name** (`<Image name="PrintMenuItem" state="Default" resourceName="PrintMenuItem_cn_white" />`), and the same-named `.lang` `<Label>` (e.g. `Texts.Print`) is a message-box title used elsewhere — editing it does not touch the menu. Renaming a button means regenerating three PNGs (`_white`/`_hover`/`_click`); see `tools/menu-buttons/README.md` for the extract → re-caption → patch workflow and the BinaryFormatter-vs-`ResXResourceWriter` mimetype trap that silently corrupts the resx. Note this repo's `.lang` files are **plain XML** — the `BSPResources.dll` in `libs\` reads them with a plain `File.ReadAllText`, no decryption. StressILSpy's build used to AES-decrypt its own `.lang` files with a hard-coded `"bspresources"` key; that was removed there on 2026-09-09, so both products now load resources the same way and nothing in either repo reads an encrypted `.lang`.

### Persistence

- **`StoreTests`**: Saves/loads binary analysis results as XML files with `_bsp` suffix. Format: root `<HyperQTest>` containing serialized `AnalysisTestInfo`, `PatientInfo`, `RestHQData`, `LongAveECGData`, `RestTestHistory` list, and `LeadResult` list. Uses `XmlLayer` from Persistence for object serialization.

- **`TestMetaData`**: Parses Schiller-format patient XML files (elements: `PATDATA`, `EXAMDESCRIPTION`, `EVENTDATA`) to extract patient demographics, test timing, and the `.ful` ECG filename reference.

- **`MatchFiles`**: Maintains a `Patients.csv` index mapping patient XML files to their ECG data files in the data directory. **The same file is written by the Stress analyzer** (StressILSpy) when it scans the same folder, and cached rows are trusted without re-parsing; only the `<testType>` field decides which product lists a test (`IsValidRecord`). Older Stress builds labelled every Edan recording `Stress`, which hid rest recordings from 打开测试 for good (found 2026-09-03 with `D:\testData`). Self-heal: a cached `Stress,Edan` row is now re-checked with `TestFileType.IsStressFile` (header-only probe); if the file has no exercise phase the row is dropped, `Patients.csv` is rewritten without it, and the normal scan re-parses the file. StressILSpy's `EdanMetaDataParser` labels such recordings `Rest` since the same date, so new indexes are correct from either side.

### Settings & Configuration

- **`BSPAppSettings`**: Reads/writes `../config/bsp.properties` (relative to EXE directory). Key settings: `HQ_RAZ_THRESHOLD`, `HQ_MIN_POS_LEADS`, `HQ_MAX_QRS`, `FILTER_POWERLINE`, `FILES_DIRECTORY`, `LICENSE`. Defaults to 12 leads (I, II, III, aVR, aVL, aVF, V1-V6).

- **`app.config`**: `language` (en/cn), `applicationType` (SHA256 hash of "hyperBio" determines branding mode), log4net configuration.

- **`Localization`**: Unit conversion (kg↔lbs, cm↔ft/in).

### Printing

`PrintManager.Execute()` loads a `PrintPlugin.dll` via reflection and calls either `ShowRest` or `AutoPrint` (depending on `-p` CLI flag). Print forms (e.g., `HyperQSummaryForm`) extend `BasePrintForm` and compose `BasePrintControl` sub-controls for clinic info, doctor name, patient data, and HQ summary table.

**One print job, one PDF**: both the 打印 button (`RestMedicalAnalysisForm.BtnPrint_Click`) and `AutoPrint` (single-job since 2026-08-20) must produce a *single* spooler job — a PDF printer writes one file per job, so the older "print the form, then GemBox-print the workbook" flow produced two independent PDFs. The report is exported to `<parentOfExeDir>\reports\*.xlsx`, rendered to page images by `RestExcelReportExporter.CreatePrintDocument` (GemBox → 200-DPI multi-frame TIFF → 24bpp bitmaps, working around PDF drivers that mishandle TIFF pixel formats), and handed to `PrintForm.Execute(ContinuationPrintDocument)`. That host `Execute` builds **one** `PrintDocument` and, once its own `_formPageCount` pages are drawn, forwards `BeginPrint`/`QueryPageSettings`/`PrintPage` to the continuation, so the report pages spool as further pages of the same document. `RestExcelReportExporter.Print` (direct GemBox printing) is the legacy second-job path — kept but unused; it also fails on machines whose system fonts GemBox cannot parse.

**Print dialog opening speed (2026-10-28)**: 报告预览 took about 3.5 s from the click to a usable dialog (Release; longer under the debugger), almost all of it window layout. The report data and template take about 0.15 s. The form's cards are `AutoSize` TableLayoutPanels nested six deep (`PrintFormStyle`), and every change inside one — a control added, a handle created, the form shown — re-laid the whole chain up to the scroll panel: 301 layout passes before the first paint. Now the helpers and the form add children in one batch (`SuspendLayout` / adds / `ResumeLayout(true)`), and the form holds the whole tree with `PrintFormStyle.SuspendLayoutTree` / `ResumeLayoutTree` from the end of the constructor to `OnLoad`, and around `OnVisibleChanged`. That gives about 1.1 s and 186 passes, and the dialog is pixel-identical to the old one. **Keep suspensions that short.** Containers created suspended and resumed later, resumed parents first, or resumed without layout and then laid out from the top all left `AutoSize` cards at stale sizes (a stretched 患者信息 card, a 200 px 检查信息 column). Verify any layout change against a screenshot of the old dialog, not by eye. The Stress plugin carries the same `PrintFormStyle.cs` and the same change.

**Standard Windows dialogs (2026-10-28)**: the analyzer's dialogs used to be skinned. They were borderless windows drawn from stretched background images: a rounded frame, pill-shaped `BSPImageButton`s, a hand-drawn title and close button, and fake transparency (`CopyFromScreen`). Now they are plain system dialogs. `GUIUtils\SystemDialogStyle.cs` (new; the same file in Stress) does the work:
- **Frame:** `FixedDialog` with a system title bar and close box.
- **Colours:** system colours; labels and plain panels are transparent.
- **Images:** every `BackgroundImage` is removed. A `PictureBox`'s `Image` stays, so logos and icons remain, and so do button icons such as the search arrows.
- **Buttons:** `BSPImageButton.SystemLook` draws a standard push button.
- **Grids:** system column headers.
- **Top band:** `TrimTop` moves the content up into the band where the skin drew its title.

`BSPBaseForm` applies it to every dialog derived from it, which includes `BSPMessageBox`. The `About` / `HyperBioAbout` boxes call it themselves. `ProgressWin` hides its decorative frame picture and shows a standard `ProgressBar` in place of the skin's `ProgressPanel`. The main window and its menu (`HyperQWin`, `MenuHelp`) are unchanged: their captions are painted into the images. Every dialog was checked by screenshot (Win32 `PrintWindow`); dialogs with docked content (`TestHistSelectWin`, `QRSEditWin`) keep their top band.

**Dialog layout (2026-10-28)**: every popup of the analyzer is now laid out by `GUIUtils\DialogLayout.cs` (the same file in Stress), in the manner of Windows' own dialogs: the system message font, a white content area with captions and fields in aligned columns, a grey button bar with the buttons on the right (恢复默认, the data folder link on the left), standard grids with a standard scroll bar (`BSPDataGridView.SystemLook`), and the Windows icons in `BSPMessageBox`. Each dialog's constructor ends with `LayoutDialog()`, which hands its existing controls to the layout, so names, events and filling code are unchanged. The list dialogs are resizable; the others size themselves to their content. Not touched: `QRSEditWin` and `AboutWin` are unused, and `QrsEditor` is not a window. `BSPBaseForm.OnLoad` copies the title into the caption once more. Details are in Stress's CLAUDE.md.

**Lead concerns on the main window (2026-10-28)**: the 检查结果 line of the patient panel (`UI\Controls\InfoControl.cs`) now ends with the print form's lead lists, for example `一级关注：无    二级关注：aVR, V3, V4    噪声导联：无`. `LeadConcerns.cs` (exe, public) holds the one rule both use: 一级关注 = HFMI (`LeadResult.RAZ`) ≥ `HQ_RAZThreshold`, 二级关注 = `HQ_Borderline` ≤ HFMI < `HQ_RAZThreshold`, 噪声导联 = a NaN `ICMINoiseData` value; the print form's `GetPositiveLeadNames` / `GetSignificantLeadNames` call `LeadConcerns.IsPrimary` / `IsSecondary`. `HyperQWin.UpdateHQSummary` sets `InfoControl.Concerns` whenever the summary is drawn (fresh analysis, reopened `_bsp`, history, re-analysis) and leaves it empty when the index could not be computed. It shows in the HyperBio variant too, where the line otherwise stays empty. Note the 一级关注 rule is the print form's plain threshold, not the age-adjusted `GetNewThreshold` behind the lead status, so it can differ from the "N 阳性导联" count in the non-HyperBio line. Verified with a copy of a real rest recording: main window and report CLI both give 二级关注 aVR, V3, V4. The captions read `PrimaryConcern`, `SecondaryConcern`, `NoisyLeadsCaption` and `NoneValue` from the .lang files, with Chinese defaults.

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

### Headless analyzer (`HyperQAnalysisRestCli`, 2026-08)

**Original source, not decompiled** — the Rest counterpart of StressILSpy's `HyperQAnalysisCli`:

```
HyperQAnalysisRestCli.exe [-force] [-parallel N] [-lang en|cn] <file.xml|folder> ... [file.ful]
```

Runs the exact GUI analysis pipeline (metadata parse → registry license consumption → `RunECGAnalysisSync` → `StoreTests.Save` → ported `_vis.xml`) with no WinForms window. Verified: its `_bsp` is byte-identical to the one `HyperQAnalysisRest.exe <xml> <ful> -h` writes for the same input, apart from the per-run record GUIDs and analysis timestamps. Skips inputs with an existing `_bsp` unless `-force`; a folder input analyzes every `*.xml` in it **and in all of its subfolders** (`_vis.xml` files excluded, stress recordings reported and skipped — see below).

- **No reference to `HyperQAnalysisRest.exe`**: the pipeline sources (TestManager, DataManager, StoreTests, TestMetaData, EdanMetaData, the handlers, `Events\`, BSPAppSettings, ...) are compiled in as shared `<Compile Include>` links from the exe project, with a `HEADLESS` define stripping the GUI-only members (`DataManager.RunECGAnalysis`/ProgressWin plumbing, `TestManager.Run`) via `#if !HEADLESS` guards in those two files. Their headless twins are `RunECGAnalysisSync` (same engine setup and `AnalysisWork` loop, on the calling thread instead of a BackgroundWorker watched by `ProgressWin`, which needs `Program.MainWinHandle`) and `RunSync`.
- **Multiple files run one child process per file** (`Process.Start` of self): the native engine is a stateful per-process singleton, so process isolation is both a clean engine state per test and the only way `-parallel N` uses more than one core. A named mutex (`BSP.HyperQ.Rest.LicenseCounter`) serializes `RegistryHelper.UseTest` so parallel runs don't race the license counter. Redirected child output is decoded with the parent's `Console.OutputEncoding` (`StandardOutputEncoding` is left unset — a net40 leftover, net40 didn't have it), so parent and child both set UTF-8.
- **`.ful` resolution** (Schiller): explicit `.ful` argument → sibling file with the same base name → the name written inside the `.xml` (`StoreTests.GetFulFile`). That last one is deliberately last: it regex-scans the raw file text, so a name with non-ASCII characters comes back XML-escaped (`new_&#23447;...ful`) and never resolves — which is why the GUI always requires the `.ful` on its command line. Edan FDA-XML needs none (`EdanMetaData.IsEdanFile`).
- Its `App.config` repeats the GUI's `useLegacyV2RuntimeActivationPolicy="true"`: `libs\License.dll` still carries the mixed-mode HASP interop (Rest never dropped it, unlike StressILSpy), which a v4 runtime refuses to load otherwise. The dongle probe is additionally wrapped in try/catch.
- Language: `-lang` > `language` key in its own `HyperQAnalysisRestCli.exe.config` > sibling `HyperQAnalysisRest.exe.config` (shared-bin case) > default. Note the deployment's `Resources.en.lang` currently holds Chinese values, so `-lang en` looks like it has no effect.
- log4net likewise prefers its own config (separate `log\log-hyperQRestCli.txt`, `MinimalLock` so parallel processes can share it).
- **Fixed `-parallel` bug — the engine's working directory** (2026-08-21): `BSP_Engine_Algorithm` opens its own log, `log\BSPAlgorithm.log`, **relative to the process working directory**, and that logging is not multi-process safe: when two engines initialized against the same file at once, one process died in native code with no managed exception at all (exit `0xC0000409`, `STATUS_STACK_BUFFER_OVERRUN`, no WER event) inside `RunSync`. The shipped build lost 1–2 of 3 files per run at `-parallel 3`, *silently*, because `Math.Max(worstExitCode, child.ExitCode)` also swallowed the negative NTSTATUS into exit 0. The fix: `RunBatch` hands out numbered concurrency slots (a `BlockingCollection<int>` instead of a `SemaphoreSlim`) and passes each child a private engine directory `<exeDir>\log\engine\slot<N>` via the `HYPERQRESTCLI_ENGINE_DIR` environment variable; `AnalysisRunner.IsolateEngineDirectory` does the `SetCurrentDirectory` **immediately before the engine is created**, i.e. after log4net has resolved `log\log-hyperQRestCli.txt` to an absolute path, so all children still share one CLI log while each gets its own `slot<N>\Log\BSPAlgorithm.log`. Child input paths are made absolute for the same reason, and a failing child now prints its exit code instead of a blank line. Verified: 9 files × `-parallel 4`, repeatedly, 0 failures. StressILSpy's `HyperQAnalysisCli` carries the identical fix (`HYPERQCLI_ENGINE_DIR`).
- **Folder inputs skip stress recordings** (2026-08-24): clinical folders hold `<name>_rest.XML` and `<name>_stress.XML` side by side, and the rest analyzer happily analyzed the stress ones too (`EdanMetaData.Parse` sets `TestType = "Stress"` and analyzes the 150 s window before the exercise onset), burning a license test and leaving a `_bsp` for a test nobody asked it to judge. `TestFileType.IsStressFile` (`HyperQAnalysisRest/TestFileType.cs` — moved into the exe project 2026-09-03 so `MatchFiles` can share it; the CLI compiles it as a link like the other pipeline sources) now classifies every file a **folder** input expands to, using the two criteria the pipeline's own parsers key on: Edan `<exerciseTime value="<onset> <recovery>">` with a non-zero onset (`EdanMetaData.Parse`), and Schiller `<rectype>EXERCISE_ECG</rectype>` (`TestMetaData.ParseTestInfo`). Matches print `SKIP (stress test, not a rest recording): <path>  [exerciseTime 181 541]` and log a `WARN`; a folder that holds nothing else exits 0 rather than "no .xml input files found". It is a **streaming header probe**, not a parse — it stops at the first `sequenceSet`/`eventdata` element, so a 39 MB Edan recording is classified in ~30 ms. **Files named explicitly on the command line are not filtered** (the operator's own choice, and what the GUI does with the same file). Logging in the batch parent is now lazy — `ConfigureLogging` is extracted from `InitEnvironment` behind a `_loggingConfigured` guard and called only when there is a skip to record, so a run without stress files behaves exactly as before. StressILSpy's `HyperQAnalysisCli` has no counterpart (nobody has reported rest files in a stress folder).
- **Folder inputs recurse** (2026-08-24): recordings arrive filed one directory per patient or per day, so a folder input now means "everything under here". `Program.EnumerateXmlFiles` walks the tree with an explicit stack rather than `SearchOption.AllDirectories`, which abandons the whole enumeration the moment one subdirectory refuses access — a realistic way to lose an entire batch on a share; here only the unreadable directory is lost, and it prints `WARNING: cannot read <dir>: <reason>`. The stress filter and the `_vis.xml` exclusion apply at every depth, `_bsp` results stay next to their input, and `orderby f` on full paths keeps the batch grouped by folder. StressILSpy's `HyperQAnalysisCli` carries the identical change (same helper, same warning).
- **Internal license switch `-hqlab`** (2026-08-21): runs the analysis without consuming *or* requiring a registry test — `ConsumeLicenseTest` returns immediately, skipping the dongle probe as well, so the counter is neither read nor decremented (verified byte-identical `HKCU\Software\BSP\HyperQ Rest-emu` values across a run). Deliberately **absent from `PrintUsage`** and from the customer-facing deploy `README.md`; the only trace is `License check skipped (internal switch)` in the log. The literal lives in one place — `SKIP_LICENSE_SWITCH` in `HyperQAnalysisRestCli/Program.cs` — matched case-insensitively, and `RunBatch` forwards it to each child process. StressILSpy's `HyperQAnalysisCli` has the same switch under the same name.

### Report CLI (`HyperQReportRestCli`, 2026-10)

**Original source, not decompiled** — command-line 保存PDF, the Rest twin of StressILSpy's `HyperQReportCli`:

```
HyperQReportRestCli.exe [-force] [-out <dir>] [-lang en|cn] <file_bsp|folder> ...
```

Writes `<name>-R.xlsx` + `<name>-R.pdf` (the GUI's names) next to each `<name>_bsp`, or into `-out`; folders recurse; an existing pair is skipped unless `-force`. Records the Stress analyzer wrote (root child `<HQTrends>` instead of `<RestHQDatas>`) are skipped — `TestType` can't tell them apart, Rest stores `Stress` for a stress recording it analyzed. Exit 0 = all written, 2 = any failed. Needs the Windows printer "Microsoft Print to PDF". Log: `log\log-hyperQReportRestCli.txt`.

- **Not window-free, by design**: the PDF's first page is drawn from `HyperQWin`'s own controls, so each test is opened in an off-screen `HyperQWin` (`OpenSavedTest`) → `CreateSummaryPrintForm` (what `PrintManager.Execute` builds) → `PrintManager.ExportReport` → reflection → `PrintPlugin.Plugin.ExportReport` → `RestMedicalAnalysisForm.ExportReport` (AutoPrint's load logic + the 保存PDF single print job). References the exe project; PrintPlugin is loaded at run time like the GUI does (the .sln gives the CLI a build dependency on it).
- **Read-only**: `OpenSavedTest` loads through `TestManager.Load(..., saveHistory: false)`. A normal 打开测试 open appends the current settings to the record's history and rewrites the `_bsp`; the computed results are the same either way. (Passing a history entry instead would *not* do: `UpdateHQSummary(bHist: true)` skips the `HQ_MaxQRSROI` wide-QRS override.)
- **Records the GUI would re-analyze are refused**: 打开测试 does not load a record whose stored diag code is 1 (QRS too wide) when the current `HQ_MaxQRSROI` accepts its QRS — it re-runs the analysis from the recording (`reCalcBspFile`: license, rewritten `_bsp`). The stored values would print a different report, so the CLI fails such a test (`HyperQWin.OpenRequiresReanalysis`) and says to run `HyperQAnalysisRestCli -force` first.
- **ChartFX license**: the runtime key is looked up in the *entry* assembly's `<exe>.licenses`; `GuiExeLicenseContext` redirects the lookup to `HyperQAnalysisRest.exe.licenses` (else "Couldn't get Run Time license for 'ChartFX.WinForms.Chart'"). `applicationType` is read from the sibling `HyperQAnalysisRest.exe.config` so `HyperQWin.IsHyperBio` (which hides the result label the summary copies) matches the GUI.
- **Fixed shipped bug — stale report values (2026-10-08)**: `RestMedicalAnalysisForm_Load` called `EcgEnvCache.Initialize`, which builds the envelope cache only once per process, and PrintPlugin stays loaded — so the second and later reports of a session (GUI: open A, 报告预览, open B, 报告预览) printed the first test's 峰值电压 / 高频QRS波形 rows (and the derived voltage averages). Now `Reinitialize` on every load. Found by comparing CLI batch output with single-file runs; afterwards batch and single runs are identical to the pixel and cell. StressILSpy's PrintPlugin carries an old copy of this form with the same line, unused by the Stress analyzer.
- **静息心率 is 0 for opened tests** (pre-existing, GUI identical): `RefreshRestingHeartRate` finds no HR data after a load and falls back to `..\reports\heart_rate.txt`, keyed by the record's per-save `PatientInfo.ID` GUID — in practice only filled right after a fresh analysis in the same session.

**Fixed shipped bug — upper-case `.XML` (2026-08-21)**: `GetVisualizationFilename` derived the `_vis.xml` name with `patientfilename.Substring(0, patientfilename.LastIndexOf(".xml"))`. The search is case-sensitive, so an input named `case.XML` (what the Edan acquisition software writes) gave `-1`, `Substring` threw, and the only trace was `ERROR ... Error creating visualization file: Length cannot be less than zero` in the log — no `_vis.xml`, `_bsp` unaffected. Now `LastIndexOf(".xml", StringComparison.OrdinalIgnoreCase)` with a no-match fallback that appends the suffix instead of throwing. Fixed in **both** the CLI (`HyperQAnalysisRestCli/ResultSummary.cs`) and the decompiled GUI (`HyperQAnalysisRest/HyperQWin.cs:767`) — one of the few deliberate edits to decompiled source, so the rebuilt exe no longer matches the shipped binary here.

**Known divergence — `_vis.xml`**: `HyperQWin.UpdateHQSummary` ends with `patientTestInfoControl.Result.HQResult += "   "` (HyperQWin.cs:284) *after* stashing the untrailed text in `LastHQSummaryText`, and `HQResultControl.HQResult`'s getter returns the label text verbatim. `GetHyperQResult()`/`IsHyperQPositive` then compare a string with three trailing spaces against `Texts.HyperQSummaryNeg`/`HyperQSummaryPos`, which never match — so the **GUI's `_vis.xml` always says "not available" with `<suspectedregion>None</suspectedregion>`**, whatever the analysis found. The CLI uses the obviously-intended untrailed comparison and therefore writes the real result and regions. Fixing the GUI means comparing against `LastHQSummaryText` instead.

**Required 48小时内用药 (2026-10-28, both print plugins)**: the caption carries a red `*` (`PrintFormStyle.CreateRequiredCaption`), and a red reminder (`CreateRequiredHint`, `lblMedRequired`) sits beside 是 / 否 until the field is complete: 请选择是或否 while neither is chosen, 请填写药物名称 for 是 without a drug name. `UpdateMedicationHint` runs at the top of `UpdatePrintButtonState`, so the reminder disappears exactly when 打印 / 保存PDF become available (they still also wait for the ENS data / the report). `PrintFormStyle.cs` stays identical in both plugins.


**Print form conclusions (2026-10-29)**: the two conclusion cards are titled 心电图结论 (was 常规心电图报告) and 高频 QRS 分析结论 (was 高频QRS静息检测报告); the risk sentence inside the conclusion reads `高频QRS分析结论：<level>` (`RISK_LEVEL_TITLE`; it was `高频QRS静息检测报告：<level>`). **Fixed:** choosing a risk level replaced the whole conclusion and unticked every suggestion (`ClearAllAdviceChecks`), so suggestions picked first were lost. Now `ReplaceRiskLine` replaces every whole risk sentence (`RiskLinePattern`: old or new prefix, the new one also with spaces, full-width or ASCII colon, one of the five levels) and keeps everything else; with no such sentence it puts the new one on top. Ticks stay. Tested: empty box; an old-prefix sentence among other lines (only it changes); text without a sentence (inserted on top); 极高风险 → 存在风险 (matched whole). Verified in the print window: tick a suggestion, choose 中风险, then 高风险 → the conclusion reads the 高风险 line followed by the suggestion, still ticked. The Stress form already kept the text (its own regex swap) and was not changed.

**Conclusion suggestions from the database (2026-10-29, both print plugins)**: the 显示建议>> list comes from the table `suggestion(ID, TYPE, DESCRIPTION, TEST_TYPE, SORT_ORDER)` in the launcher's `user.db`, rows of this analyzer's `TEST_TYPE` (`STRESS` / `REST`) in `SORT_ORDER`. The launcher edits it in 设置 → 建议管理 and filled it on first start from the Excel file this replaces (`Templates\Sdiagnosis.xlsx` / `Rdiagnosis.xlsx`).
- **Code:** `PrintPlugin\SuggestionCatalog.cs` reads it, read-only, each time the list opens, so a launcher edit shows at the next 显示建议>>. The form's `LoadAdvice` fills the grid from it. `LauncherDatabase.cs` finds and opens `user.db` for both lists (`USER_DB_PATH`, then the package layout; see the dropdown note below) and `MedicineCatalog` now uses it too. All three files are the same in both plugins.
- **Fallback:** without the database or table, or when it cannot be read, `LoadAdviceFromExcel` reads the Excel file as before, so an analyzer installed without the launcher keeps its list. The file therefore still ships in `runtime\`.
- **Verified:** with a test `user.db` holding a marker row, the list showed the database rows (Stress 23, Rest 17), and ticking the marker put it in the conclusion. With no `user.db`, the list came from the Excel file (Stress 22).

**48小时内用药 dropdown (2026-10-29, both print plugins)**: the medication name box offers the launcher's medicine list. Typing a name or its pinyin initials (`asp` → 阿司匹林) lists matches under the box; ↑/↓, Enter, Tab or a click picks one, Esc closes, and the ▼ at the box's right end (or ↓) lists them all. Several medicines can be listed, joined with 、, and free text still works. Letters typed right after a chosen medicine (`阿司匹林a`) start a new search without a separator (2026-10-29).
- **Code:** `PrintPlugin\MedicineSuggest.cs` attaches to the existing `txtMedName` TextBox, so `Wire` / `SetTextSilently` are unchanged. The list is a ListBox on the form, and it opens upwards when there is no room below. `MedicineCatalog.cs` reads the table `medicine(id, 药品名称, 拼音首字母)` from the launcher's `user.db` (through `LauncherDatabase.cs`), read-only, the first time the list is needed. `PinyinInitials.cs` fills missing initials from Windows' zh-CN pinyin sort order. All three files are the same in both plugins.
- **Finding user.db:** first the `USER_DB_PATH` line of `Config\bsp.properties` (relative to the exe folder, or absolute). Otherwise the package layout: `<exe>\..\user.db` (System\stresslib, System\restlib), then `<exe>\..\..\System\user.db` (Analyzer *\bin). No database or no table gives an empty list, logged at INFO, and the box works as plain text.
- **SQLite:** `libs\sqlite\` vendors `System.Data.SQLite.dll` 1.0.118 (net46) and `x86\SQLite.Interop.dll`, byte-identical to the launcher's. The exe project copies them to the bin (`x86\` for the native one), and the plugin references the managed DLL with `Private=false`.
- **Verified:** typing `xs`, ↓ Enter, `,asp` Enter, then ▼ ↓ Enter gave `硝酸异山梨酯、阿司匹林、阿托伐他汀` in both analyzers' print windows. The test hook used for that was removed.

**Printed summary page (2026-10-28)**: the analyzer's own first page of the report (报告预览 → 打印 / 保存PDF, `Printouts\HeaderForm` + `HyperQSummaryForm`) follows the main window's patient panel. The hospital name prints on its own line in large bold type above the report title, then four rows: ID / 姓名 / 年龄 / 性别 / 检查日期; 申请科室 / 门诊号 / 住院号 / 病床号; 身高 / 体重 / 心率 / 高频QRS时限; and 检查结果. ID, 姓名, 检查日期, 心率 and 检查结果 (with its colour) are read from the main window's labels by name (`patientId`, `patientDisplayName`, `examinationTime`, `heartRate`, `resultSummary`), and 病床号 from `ExamInfo`. `Printouts\InfoGrid.cs` (the same file in Stress) places the pairs in shared columns sized from the measured texts; `HeaderForm.ArrangeInfo` runs it at the end of every `RefreshExamInfo`, because the plugin publishes the ENS values just before printing. This replaces `LayoutEnsLabels`. Rest has no reduction table and no exercise phases, so the charts are unchanged.

**Printed page order (2026-10-30, both analyzers)**: `PRINT_PAGE_ORDER WAVEFORM_FIRST | TABLE_FIRST` in `Config\bsp.properties` puts the waveform page(s) before the report table pages (default, also when the key is missing or unknown) or after them, for 打印, 保存PDF, AutoPrint and the report CLI. `PrintPlugin\ReportPageOrder.cs` sets `PrintForm.ReportPagesFirst` in `PrepareHostPage`; with it, `PrintForm` raises the continuation's pages first and then draws its own `_formPageCount` pages (`_formPageIndex` counts those separately from the job's page index). Details in Stress's CLAUDE.md.

**Comments in bsp.properties (2026-10-30, both analyzers)**: a line whose first non-blank character is `#` is a comment. Every reader already ignored it, because its first word is no key: `BSPAppSettings.InitSettings`, `EnsDbReader`, and the plugins' `BspProperties` / `PdfSaveLocation`. Saving a setting now keeps it too: `BSPAppSettings` saves through `SetPropertyLine`, which replaces only lines whose first word is the key (case-insensitive) and keeps comments and blank lines. Before, Rest replaced every line that merely *contained* the key, so a comment mentioning it was overwritten and a commented-out `#KEY value` became active; Stress matched by `StartsWith`, skipped saving a key that appeared only in a comment, and dropped blank lines, as `PdfSaveLocation` did. A `#` after a value is part of the value (a password or path may contain one); there are no end-of-line comments. Both `runtime` templates carry a comment line above `PRINT_PAGE_ORDER`.

**Hospital name order (2026-10-31, both analyzers)**: 医院名称 is the recording's own site name first (`EnsExamKey.SiteName`: `trialSite/location/name`, else `testingSite`), then ENS `custom_title` code 1, then `HOSPITAL_NAME` in `bsp.properties` (the former `ensHospitalName` app setting). Edan does not store its 系统设置 → 医院名称 in ENS (checked on a live server: no table, binary column or large object holds it) but writes it into every exported recording; `custom_title` holds the 自定义1 / 自定义2 lines, so code 1 is only a stand-in. `EnsDbReader.GetExamRecord` applies the order, and `TestManager.ReadCachedEnsExam` puts the recording's name on a copy cached in the `_bsp` too.

**Headless reports wait for the ENS lookup again (2026-10-31)**: `ExportReport` (`HyperQReportRestCli`) and `AutoPrint` exported as soon as the template was loaded, applying the main window's ENS lookup only if it had already finished. With the database offline the report was written about 1 s before the lookup answered, so even the `HOSPITAL_NAME` fallback (which comes back on that same record) was missing from the header. Both now call `WaitForMainWindowExam()` (`RestMedicalAnalysisForm.ExamInfo.cs`) after `EnsureReportInitialized()`. It waits up to `ENS_WAIT_SECONDS` (15 s) on `TestManager.GetLoadedEnsExam()`, like Stress's `WaitForEnsExam`, then fills the still-empty fields (`ApplyEnsExam` only fills empty ones). It runs after initialization because `ApplyAvailableMainWindowExam` copies `TestManager.ExamInfo` over the fields, and that can still be empty while the lookup is running. The dialog doesn't call it and keeps its non-blocking `BeginApplyMainWindowExam`. Verified with a copy of a `_bsp` that has no recording beside it and no `EnsExamCache`, `HOSPITAL_NAME OfflineTestHospital`, and ENS at a refused port (`127.0.0.1:1`): the report waited about 1.1 s, and `-R.xlsx` carries the name. Against the live server, the `custom_title` name printed. A server that accepts the connection but never answers used to outlast that wait; fixed the same day (next note).

**ENS open bounded at 5 s (2026-10-31, both analyzers)**: `EnsDbReader.EnsureOpen` now opens through `OpenWithin`, which runs `NpgsqlConnection.Open()` on a worker thread and, after `LOOKUP_CONNECT_TIMEOUT_SECONDS` (5 s), disposes the connection and throws `TimeoutException`. Disposing closes the socket, so the stuck `Open` ends at once instead of leaving a thread behind.
- **Cause:** Npgsql 3.2.7 (`libs\Npgsql.dll`) applies `Timeout` only to the TCP connect (non-blocking connect + `Socket.Select`). Once the connection is accepted, the startup/authentication read has no time limit. A host that drops packets fails within the 5 s; a peer that *accepts* and then stays silent blocked `Open()` for about 60 s. That second case is what the `192.0.2.1` test hit: this PC routes all TCP through a fake-IP tunnel adapter ("Meta Tunnel", local address `198.18.0.1`), which accepts every connection itself. A firewall, proxy or hung server can do the same at a site. A refused port (`127.0.0.1:1`) was never affected.
- **Verified** with the report CLIs on a copy of a `_bsp` (no recording beside it, no `EnsExamCache`) and `HOSPITAL_NAME OfflineTestHospital`: with `Host=192.0.2.1` the open fails 5.0 s after it starts and the `-R.xlsx` carries the name; a refused port and the live server (192.168.2.85, `custom_title` name) behave as before. Stress's `HyperQReportCli` gives the same results. Stress's `DAQInterface\Edan\EnsDbReader.cs` carries the identical change.

**Settings moved from the exe config to bsp.properties (2026-10-31)**: `language` → `LANGUAGE`, `ensHospitalName` → `HOSPITAL_NAME`, and in Stress `significantReductionThr` → `HQ_SIGNIFICANT_REDUCTION` and `showPlotIndicators` → `HQ_PLOT_INDICATORS`. Each falls back to the old app setting when its line is missing, so an old exe config still works. `BSPAppSettings.ReadProperty` / `SaveProperty` read and write single keys without `InitSettings`, and `GetLanguage()` defaults to `cn`. The 帮助 → language button now writes `LANGUAGE`; it used to rewrite the exe config, which a protected install folder may refuse. All four CLIs take `-lang`, then `LANGUAGE`, then their own config, then the GUI exe config. `GUIUtils\HyperQAnalysis\Settings\BSPConfig` (Stress graph options) reads `..\config\bsp.properties` itself, once per process; that also fixes a difference: the report CLIs never had these keys in their own config and used 1.0, where the GUI used 0.9. The exe config keeps `applicationType` (product variant, hashed), `ensMockVisitInfo` (developer switch), `<log4net>` and `<startup>`. Both templates list the moved keys with Chinese comments.

**Launcher login required (2026-11-01, both analyzers)**: the GUI exe starts only while a user is logged in to a running BspUniform1 launcher (`LauncherGate.cs` in the exe project, the same file in both analyzers, called from `Program.Main`). It reads the session the launcher publishes in `%ProgramData%\BSP\HyperQ\Login\session.xml` and checks that launcher process is still running (id, name, start time). Otherwise it logs, shows a message (offering to start the launcher when it finds it in the package layout; no message with `-h`) and exits. `-hqlab` skips the check and is stripped from the arguments. The CLIs are not gated. Details in the root CLAUDE.md.

**检查信息 card: 保存 and layout (2026-11-01, both plugins)**: the card holds the fields, a 保存 button, the status line (no "ENS" in its texts any more) and, at the bottom, the 签名 box. 保存 stores the card's values in the test's `_bsp` (`SavedExamInfo.cs`, `StoreTests.SaveExamInfo`, `TestManager.SaveExamInfo` / `GetSavedExamInfo`; the analysis CLI links the file because `StoreTests.Save` carries the node over). Reopening the test applies them over the recording and ENS values, in the print form (`ApplySavedExamInfo`), the main window panel and the report CLI. Details in the root CLAUDE.md.

**设置 dialog covers bsp.properties (2026-11-01, both analyzers)**: `SettingsWin` has tabs 分析参数 / 显示与打印 / 数据与连接 / 系统, built by `UI\Dialogs\PropertySettings.cs` (the same file in both) from the table in `SettingsWin.DescribedFields()`; the original fields keep their code on 分析参数. Any further key in the file shows on 其他设置, so dialog and file stay in step. Keys an older file lacks show the program's current value, a notice counts them, and 确定 appends them with the template comment. Details in the root CLAUDE.md.

**Printer box (2026-11-02, both plugins)**: the print form's button bar has 打印机 (`PrinterChoice.cs`, the same file in both plugins), listing the installed printers. 打印 (and AutoPrint) go to the chosen printer through `PrintForm.PrinterName`, set in `PrepareHostPage` like `ReportPagesFirst`; the Windows default printer is never changed (Stress used to change it with `SetDefaultPrinter`, Rest had no choice). The box starts at the printer chosen last time, remembered per Windows user in `%LOCALAPPDATA%\BSP\HyperQ\PrintPlugin\printer.txt` and shared by both analyzers, else at the Windows default. A remembered or chosen printer that is no longer installed falls back to the default (a warning in the log). 保存PDF still always uses "Microsoft Print to PDF". Verified in both Debug GUIs: with PDFCreator as the Windows default and Microsoft Print to PDF chosen, 打印 went to Microsoft Print to PDF, the default stayed PDFCreator, and reopening the form kept the choice.
