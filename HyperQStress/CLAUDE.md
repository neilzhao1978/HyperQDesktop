# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**HyperQAnalysis** (Stress) is a .NET Framework 4.8 Windows Forms application by B.S.P. Ltd. that performs **stress/exercise ECG analysis** for HyperQ (myocardial ischemia) detection. It is the stress-test counterpart of the resting analyzer in the sibling repo `E:\git\RestILSpy`. It reads patient metadata (multiple vendor formats), runs analysis via the native C++ algorithm engine (`HyperQEngineAdaptor` from `AlgorithmInterface`), and displays/prints HyperQ results.

## IMPORTANT: This is decompiled source

This repository is **ILSpy-decompiled source** (ilspycmd 8.2, `-lv CSharp7_3`) of the shipped binary
`E:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Stress\bin\HyperQAnalysis.exe` (hence the repo name `StressILSpy`). The C# 7.3 language level was chosen deliberately: it makes ILSpy emit block-scoped namespaces, which the VS WinForms designer's CodeDom reader requires (file-scoped namespaces break form editing).

- Local variable names are decompiler output (`text2`, `flag`, `num3`) and carry no semantic meaning. Method, field, and type names are original.
- When editing, match the surrounding decompiled style rather than "cleaning it up," unless explicitly asked to refactor.
- The original exe embeds 8 **empty** (0-entry) `.resources` streams (e.g. `BspUniform1.AcdResultForm`, `HyperQAnalysis.BatchRunner`, `...BasePrintForm`, `...HQLeadsControl`) that ILSpy did not emit as `.resx`. None of those classes use `ComponentResourceManager`, so their absence from the rebuilt exe is harmless. All other manifest resource names are byte-identical to the original (verified via `GetManifestResourceNames()` — use 32-bit PowerShell `C:\Windows\SysWOW64\...\powershell.exe` to reflect on the x86 exe).

## Build

```bash
# .sln at repo root, .csproj in HyperQAnalysis/ subfolder
msbuild HyperQAnalysis.sln -restore -p:Configuration=Debug -p:Platform=x86
```

MSBuild lives at `C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe` on this machine. Output goes to the shared repo-root `bin\x86\Debug\net48\` (`BaseOutputPath=..\bin\`).

## Run (runtime data requirements)

The app dies silently at startup (no window, quick exit) if its runtime data is missing — `Program.Main` probes `<exeDir>\Resources\*.lang` first thing, and any exception is swallowed by the outer catch into `EventLog` before a window exists. Two layers of runtime data are required:

1. **Siblings of the exe folder** (`bin\x86\Debug\` level): `Config\` (bsp.properties, HyperQAnalysis.exe.config), `Help\`, `reports\`. These are restored automatically after every build by the `EnsureRuntimeFolders` csproj target from the tracked repo-root `runtime\` template — only absent files are copied, so live edits to `bsp.properties` and generated reports survive rebuilds.
2. **Inside the exe folder** (`bin\x86\Debug\net48\`): `Resources\` (`Resources.en.lang` / `Resources.cn.lang`), `Templates\`, native engine folders `x86\`/`x64\`, and the transitive runtime DLLs (BSP_Engine_Algorithm, BSPAccess, MortaraAccess, ECGConversion, GemBox, SkiaSharp/HarfBuzz, Npgsql, MySql.Data, ...). These are **seeded, not tracked** (bin\ is gitignored): if bin\ is ever wiped, re-copy everything except `HyperQAnalysis.*` from `E:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Stress\bin\` (including the `Resources`, `Templates`, `x86`, `x64` subfolders).

Verified working: launching the built exe with no args shows the full-screen main window ("HyperQ Analyzer-Stress", 12-lead HF-QRS grid).

SDK-style project (`Microsoft.NET.Sdk.WindowsDesktop`), `net48`, `WinExe`, `PlatformTarget=x86`, C# 7.3, `AllowUnsafeBlocks`. `RootNamespace` is `HyperQAnalysis`, and each form's `.resx` sits next to its `.cs` in namespace-mirroring folders (`UI\Dialogs\About.resx`), exactly like RestILSpy — this is what lets the VS designer open and edit the forms, and path-based resource naming (`RootNamespace` + folder path) reproduces the original manifest names with no per-file `LogicalName` overrides. Every resource-owning type here lives in a `HyperQAnalysis.*` namespace that mirrors its folder, so there is no outlier like Rest's `MainMenu`.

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

## Source Layout (HyperQAnalysis/ project folder)

Namespace folders sit directly at the project root (the extra `HyperQAnalysis\` nesting from ILSpy's `--nested-directories` was flattened, matching RestILSpy):

- project root — main namespace: `Program`, `HyperQWin` (main form), `DataManager`, `TestManager`, `StoreTests`, data handlers (`AveECGHandler`, `ExerciseEcgHandler`, `HQHandler`, `HRHandler`, `LeadResultHandler`) driven by the `Events/` pub-sub (`EventsManager`, `AnalyzedDataEvent`, ...), `BatchRunner`
- `TestMetaDataParsers/` — per-vendor patient metadata parsers: Schiller, GE, Norav, Edan, Beecardia, Biomedical, LandCom
- `UI/` — `HQGUIHandler`, `Controls/` (MainMenu, HQLeadsControl, ...), `Dialogs/` (SettingsWin, QRSEditWin, TestsWin, LoginWin, LicenseWin, ...)
- `Printouts/` — `PrintManager`, `PrintForm`, `HyperQSummaryForm` + print sub-controls
- `Settings/` — `BSPAppSettings` (bsp.properties), `Localization`
- `UserManagement/`, `Utils/`, `Helper/`, `PublicClass/` — support code (`Helper` and `PublicClass` are their own root namespaces)

Architecture mirrors the Rest analyzer closely (managers + `IDataHandler` observers over `EventsManager`); see `E:\git\RestILSpy\CLAUDE.md` for the shared patterns. Notable stress-specific additions: `ExerciseEcgHandler`, `BatchRunner`, the multi-vendor `TestMetaDataParsers`, and user login/`UserManagement`.
