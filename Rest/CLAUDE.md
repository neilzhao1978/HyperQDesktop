# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**HyperQAnalysisRest** is a .NET Framework 4.0 Windows Forms application by B.S.P. Ltd. that performs resting ECG analysis for HyperQ (myocardial ischemia) detection. It reads patient metadata (XML) and raw ECG data (.ful files), runs analysis via a native C++ algorithm engine (`HyperQEngineAdaptor`), and displays results including averaged ECG waveforms, ICMI (Ischemic Myocardial Index) values per lead, and a positive/negative HyperQ diagnosis.

## Build & Run

```bash
# Build (targets .NET Framework 4.0, x86/WinExe)
msbuild HyperQAnalysisRest.sln /p:Configuration=Debug /p:Platform=x86

# Or from Visual Studio Developer Command Prompt:
msbuild HyperQAnalysisRest.csproj /t:Build /p:Configuration=Debug
```

The solution file is `HyperQAnalysisRest.sln` (VS 2022 format). The project uses the legacy `Microsoft.NET.Sdk.WindowsDesktop` SDK with `<UseWindowsForms>True</UseWindowsForms>`, targeting `net40` with C# 7.3 and `AllowUnsafeBlocks`.

There are no unit test projects in this repository.

## External Dependencies (Assemblies)

All binary dependencies are referenced via HintPath pointing to `..\HyperBio\HyperBio HyperQ Analyzer\Analyzer Rest\bin\`. These are sibling-repo assemblies, **not NuGet packages**:

| Assembly | Purpose |
|---|---|
| `AlgorithmInterface` | Native C++ engine wrapper (`HyperQEngineAdaptor`, `ECGData`, `SegmentData`) |
| `Persistence` | Data objects: `PatientInfo`, `AnalysisTestInfo`, `RestHQData`, `LongAveECGData`, `LeadResult`, `RestTestHistory` |
| `GUIUtils` | Custom WinForms controls: `RestHQGraph`, `SingleAveECGChart`, `BSPLeadPanel`, `BSPImageButton` |
| `CommonUtils` | Utilities: `BSPMessageBox`, `FileCommands`, `DiskInfo`, `EventLog`, `Texts` (localized strings) |
| `BSPResources` | `ButtonImages`, `ResourceManager`, `ScreenManager` |
| `DAQInterface.Schiller` | Schiller ECG device file reader |
| `License` | HASP dongle + soft-license (`BSPLicense`, `RegistryHelper`, `MachineId`, `ProductKey`) |
| `ChartFX.WinForms.*` | Third-party charting (4 DLLs) |
| `log4net` | Logging |
| `BouncyCastle.Crypto` | Cryptographic operations |
| `Npgsql` / `MySql.Data` | Database drivers |
| `Enums.NET` | Enum utilities |
| `ICSharpCode.SharpZipLib` | Compression |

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
