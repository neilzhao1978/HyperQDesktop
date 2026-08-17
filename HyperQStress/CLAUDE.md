# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**HyperQAnalysis** (Stress) is a .NET Framework 4.8 Windows Forms application by B.S.P. Ltd. that performs **stress/exercise ECG analysis** for HyperQ (myocardial ischemia) detection. It is the stress-test counterpart of the resting analyzer in the sibling repo `E:\git\RestILSpy`. It reads patient metadata (multiple vendor formats), runs analysis via the native C++ algorithm engine (`HyperQEngineAdaptor` from `AlgorithmInterface`), and displays/prints HyperQ results.

## IMPORTANT: This is decompiled source

This repository is **ILSpy-decompiled source** (ilspycmd 8.2) of the shipped binary
`E:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Stress\bin\HyperQAnalysis.exe` (hence the repo name `StressILSpy`).

- Local variable names are decompiler output (`text2`, `flag`, `num3`) and carry no semantic meaning. Method, field, and type names are original.
- When editing, match the surrounding decompiled style rather than "cleaning it up," unless explicitly asked to refactor.
- The original exe embeds 8 **empty** (0-entry) `.resources` streams (e.g. `BspUniform1.AcdResultForm`, `HyperQAnalysis.BatchRunner`, `...BasePrintForm`, `...HQLeadsControl`) that ILSpy did not emit as `.resx`. None of those classes use `ComponentResourceManager`, so their absence from the rebuilt exe is harmless. All other manifest resource names are byte-identical to the original (verified via `GetManifestResourceNames()` — use 32-bit PowerShell `C:\Windows\SysWOW64\...\powershell.exe` to reflect on the x86 exe).

## Build

```bash
# .sln at repo root, .csproj in HyperQAnalysis/ subfolder
msbuild HyperQAnalysis.sln -restore -p:Configuration=Debug -p:Platform=x86
```

MSBuild lives at `C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe` on this machine. Output goes to the shared repo-root `bin\x86\Debug\net48\` (`BaseOutputPath=..\bin\`).

SDK-style project (`Microsoft.NET.Sdk.WindowsDesktop`), `net48`, `WinExe`, `PlatformTarget=x86`, C# 11 (`LangVersion` from ilspycmd 8.2), `AllowUnsafeBlocks`. `<RootNamespace />` is intentionally **empty**: ILSpy drops `.resx` files at the project root named by fully-qualified type (`HyperQAnalysis.HyperQWin.resx`), and path-based naming with an empty root namespace yields the correct manifest names. Do not set a RootNamespace without also restructuring the resx files (see sibling RestILSpy history for how that was done there).

**Reference assemblies are vendored in repo-root `libs\`** — all B.S.P./third-party `<Reference>` HintPaths resolve to `..\libs\`, originally sourced from `E:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Stress\bin\`. No NuGet packages; no test projects.

## External Dependencies (vendored in libs\)

| Assembly | Purpose |
|---|---|
| `AlgorithmInterface` | Native C++ engine wrapper (`HyperQEngineAdaptor`) |
| `Persistence` | Data objects (patient/test/HQ data) |
| `GUIUtils` | Custom WinForms controls (graphs, panels) |
| `CommonUtils` | `BSPMessageBox`, `FileCommands`, `EventLog`, localized `Texts` |
| `BSPResources` | `ResourceManager` (`.lang` files, `ProductType.Stress`), `ButtonImages`, `ScreenManager` |
| `DAQInterface` | ECG device file readers |
| `License` | HASP dongle + soft-license |
| `ChartFX.WinForms` + `.Base`/`.Adornments`/`.Annotation` | Charting (referenced transitively via GUIUtils types) |
| `Newtonsoft.Json` | JSON metadata parsing (Beecardia, CLI JSON input) |
| `PdfSharp` | PDF report output |
| `log4net` | Logging |

GAC references: `System.Xml`, `System.Core`, `System.Configuration`, `System.Printing`.

## Source Layout (HyperQAnalysis/)

- `HyperQAnalysis/` — main namespace: `Program`, `HyperQWin` (main form), `DataManager`, `TestManager`, `StoreTests`, data handlers (`AveECGHandler`, `ExerciseEcgHandler`, `HQHandler`, `HRHandler`, `LeadResultHandler`) driven by the `Events/` pub-sub (`EventsManager`, `AnalyzedDataEvent`, ...), `BatchRunner`
- `HyperQAnalysis/TestMetaDataParsers/` — per-vendor patient metadata parsers: Schiller, GE, Norav, Edan, Beecardia, Biomedical, LandCom
- `HyperQAnalysis/UI/` — `HQGUIHandler`, `Controls/` (MainMenu, HQLeadsControl, ...), `Dialogs/` (SettingsWin, QRSEditWin, TestsWin, LoginWin, LicenseWin, ...)
- `HyperQAnalysis/Printouts/` — `PrintManager`, `PrintForm`, `HyperQSummaryForm` + print sub-controls
- `HyperQAnalysis/Settings/` — `BSPAppSettings` (bsp.properties), `Localization`
- `HyperQAnalysis/UserManagement/`, `Utils/`, `Helper/`, `PublicClass/` — support code

Architecture mirrors the Rest analyzer closely (managers + `IDataHandler` observers over `EventsManager`); see `E:\git\RestILSpy\CLAUDE.md` for the shared patterns. Notable stress-specific additions: `ExerciseEcgHandler`, `BatchRunner`, the multi-vendor `TestMetaDataParsers`, and user login/`UserManagement`.
