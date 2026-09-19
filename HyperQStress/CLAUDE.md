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

**Every solution platform (Any CPU / x64 / x86) maps to the projects' x86 configuration** in the .sln. The app is inherently x86 (native engine), and only `bin\x86\...` is seeded with runtime data — an Any CPU build once produced a bare `bin\Debug\net48\` tree whose exe started and exited silently (missing `Resources\`). Keep any new project's solution mappings pointed at x86, and never launch an exe from a `bin\` path other than `bin\x86\...`. (Sole exception: `PrintPlugin` maps to `Any CPU` — it defines no x86 platform, and its post-build event pins the DLL into `bin\x86\...` regardless; see Solution Projects.)

## Run (runtime data requirements)

The app dies silently at startup (no window, quick exit) if its runtime data is missing — `Program.Main` probes `<exeDir>\Resources\*.lang` first thing, and any exception is swallowed by the outer catch into `EventLog` before a window exists. Two layers of runtime data are required, and **both are tracked in the repo-root `runtime\` template** and restored after every build by the `EnsureRuntimeFolders` target in `HyperQAnalysis.csproj`. `bin\` is fully disposable: `rm -rf bin` followed by a normal build yields a working app with no manual seeding (verified 2026-09-06, twice).

1. **Siblings of the exe folder** (`bin\x86\Debug\` level) ← `runtime\`: `Config\` (bsp.properties, HyperQAnalysis.exe.config), `Help\`, `reports\`.
2. **Inside the exe folder** (`bin\x86\Debug\net48\`) ← `runtime\net48\` (~33 MB): `Resources\` (`Resources.en.lang` / `Resources.cn.lang`), `Templates\` (the print `.xlsx`), `x86\libSkiaSharp.dll`, and the 20-odd transitive DLLs that no `ProjectReference` or `HintPath` brings in — `BSP_Engine_Algorithm` + `hasp_windows_84934`, `ECGConversion`, the ChartFX runtime satellites (Data/Wrapper/Wrapper.Exporter/Designer/Wizard), `PdfSharp.Charting`, `Newtonsoft.Json.Bson`, GemBox, SkiaSharp/HarfBuzz, BouncyCastle, Enums.NET, and the `System.*` facades.

The copy is conditioned on `!Exists`, so live `bsp.properties` edits and generated reports are never overwritten. A file's path under `runtime\` decides where it lands: `runtime\net48\` is what puts it next to the exe.

Two traps this layout encodes, both of which cost a debugging session:

- **`x86\`/`x64\` are SkiaSharp native assets, not the engine.** They hold only `libSkiaSharp.dll` (and `libHarfBuzzSharp.dll` in PrintPlugin's own output); the native engine is `BSP_Engine_Algorithm.dll` at the folder root. Only `x86\` is seeded — the process is x86, so `x64\`/`arm64\` are dead weight (9 MB).
- **`hasp_windows_84934.dll` is still mandatory.** `BSP_Engine_Algorithm.dll` has a *static* native import on it (`dumpbin /DEPENDENTS` confirms), so removing managed HASP support in 2026-08 did **not** make it optional. Without it, `AlgorithmInterface` fails to load with `FileNotFoundException: Could not load file or assembly 'AlgorithmInterface.dll' or one of its dependencies` at `DataManager..ctor` — a message that names the managed assembly and gives no hint that a *native* dependency is what's missing. Its managed sibling `hasp_net_windows.dll` really is unreferenced and is not seeded.

Deliberately not seeded, all still available in the deployment bin if ever needed: `x64\`/`arm64\`, `Spire.XLS.dll` (22 MB, referenced by no project or source), `hasp_net_windows.dll`, `libSkiaSharp.dylib`, third-party `.xml` docs and `.pdb`, and the `licenseInfo` / `vshost` / `*.bkp` tools. Two DLLs have unmet native dependencies that predate this layout and only bite if the corresponding hardware path is used: `BSPAccess.dll` → `BSPCardDriver.dll` and `MortaraAccess.dll` → `MSVCR90D.dll` (a *debug* CRT); neither ships in the deployment bin either.

PrintPlugin restores most of these same DLLs via NuGet into its own `bin\Debug`, but its post-build copies only `PrintPlugin.dll`/`.pdb` into the shared bin — deliberately, because four `System.*` facades (Buffers, Memory, Numerics.Vectors, Runtime.CompilerServices.Unsafe) resolve to *newer* versions there than the known-good deployment set, and `HyperQAnalysis.exe.config` carries **no binding redirects** at all (the redirects in `PrintPlugin.dll.config` are inert — .NET Framework reads only the host process config). The seeded versions are the ones proven to work.

SDK-style project (`Microsoft.NET.Sdk.WindowsDesktop`), `net48`, `WinExe`, `PlatformTarget=x86`, C# 7.3, `AllowUnsafeBlocks`. `RootNamespace` is `HyperQAnalysis`, and each form's `.resx` sits next to its `.cs` in namespace-mirroring folders (`UI\Dialogs\About.resx`), exactly like RestILSpy — this is what lets the VS designer open and edit the forms, and path-based resource naming (`RootNamespace` + folder path) reproduces the original manifest names with no per-file `LogicalName` overrides. Every resource-owning type here lives in a `HyperQAnalysis.*` namespace that mirrors its folder, so there is no outlier like Rest's `MainMenu`.

## Solution Projects

The solution contains **seven decompiled projects** (all ilspycmd 8.2, `-lv CSharp7_3`, from the same deployment bin) plus three original-source projects (`PrintPlugin`, `HyperQAnalysisCli`, `LicenseGenerator`):

| Project | TFM | Purpose |
|---|---|---|
| `HyperQAnalysis` (WinExe) | net48 | The Stress analyzer application |
| `Persistence` | net40 | Data objects (patient/test/HQ data), XML/DB layers |
| `CommonUtils` | net40 | `BSPMessageBox`, `FileCommands`, `EventLog`, localized `Texts` |
| `License` | net40 | Registry soft-license (`RegistryHelper`/`ProductKey`; HASP dongle support removed 2026-08) |
| `GUIUtils` | net40 | Custom WinForms controls (graphs, panels, base forms) |
| `BSPResources` | net40 | `ResourceManager` (`.lang` files, `ProductType.Stress`), `ButtonImages`, `ScreenManager` — no embedded resources, images/lang load from disk. Local names refreshed 2026-08 from the deployment `BSPResources.pdb` |
| `DAQInterface` | net40 | ECG device/file readers (per-vendor `*ECGInterface` + `*DataTransform`: Schiller, GE, Norav, Edan, Beecardia, Biomedical, LandCom, Mortara, HAD, Simulator). Decompiled 2026-08 **with the deployment `DAQInterface.pdb`** (`ilspycmd -usepdb`), so locals carry original names, unlike the older projects. One embedded resource (`DAQInterface.Norav.Resource.resources`, pinned via `LogicalName`) |
| `PrintPlugin` | net48 | **Original source, not decompiled** — print/Excel-report plugin (`MedicalAnalysisForm`, exporters, `PostgreSQLReader`), loaded reflectively by `PrintManager` (`Assembly.LoadFrom("PrintPlugin.dll")` → `PrintPlugin.Plugin.Show/AutoPrint`) |
| `HyperQAnalysisCli` | net48 | **Original source (2026-08), not decompiled** — headless console analyzer: `HyperQAnalysisCli.exe [-force] [-parallel N] [-lang en\|cn] <file.xml\|folder>...` runs the exact GUI `-edan -h` analysis pipeline (metadata parse → registry license consumption → `RunECGAnalysisSync` → `StoreTests.Save` → ported `<HQSummary/>` append) with no WinForms window; output `_bsp` is value-identical to the GUI's. Skips inputs with an existing `_bsp` unless `-force`. A folder input analyzes every `*.xml` in it **and in all of its subfolders** (see below). Multiple files run one **child process per file** (the native engine is a stateful per-process singleton — process isolation is the only way analyses use multiple cores); a named mutex serializes `RegistryHelper.UseTest` so parallel runs don't race the license counter. **Does not reference `HyperQAnalysis.exe`**: the pipeline sources (TestManager, DataManager, StoreTests, handlers, Events, metadata parsers, BSPAppSettings, ...) are compiled in as shared `<Compile Include>` links from the exe project, with a `HEADLESS` define stripping the GUI-only members (`DataManager.RunECGAnalysis`/ProgressWin plumbing, `TestManager.Run`) via `#if !HEADLESS` guards in those two files. Language: `-lang` > `language` key in its own `HyperQAnalysisCli.exe.config` > sibling `HyperQAnalysis.exe.config` (shared-bin case) > default; log4net likewise prefers its own config (separate `log\log-hyperQCli.txt`, minimal lock) |
| `LicenseGenerator` (WinExe) | net48 | **Original source (2026-09), not decompiled** — internal B.S.P. tool that turns the 18-char machine id from the analyzer's license dialog (许可证 → 复制身份识别号) into the `XXXX-XXXX-XXXX-XXXX` product key for N tests (1–9999) or unlimited, and lists the tests left / keys applied per product and version from **this PC's** HKCU license counters (`LocalLicenseReader`, read-only, via `RegistryHelper.Values`). References `License.csproj` for `Characters`/`MachineId`/`ProductKey`; the product-key position tables are mirrored from the private `ProductKey.Structure` and every key is verified with `ProductKey.Match` before it is shown, so a drift fails loudly. Builds into its own `LicenseGenerator\bin\x86\...`, deliberately **not** the shared deployment bin. Key format, registry effects and support notes (a key is bound to the machine id *and* to the number of keys already applied, which changes after every key) are in `LicenseGenerator/README.md` |

**Fixed `-parallel` bug — the engine's working directory (2026-08-21)**: `BSP_Engine_Algorithm` opens its own log, `log\BSPAlgorithm.log`, **relative to the process working directory**, and that logging is not multi-process safe: when two engines initialized against the same file at once, one process died in native code with no managed exception at all (exit `0xC0000409`, `STATUS_STACK_BUFFER_OVERRUN`, no WER event) part-way through `RunECGAnalysisSync` — the shipped batch build lost 4 of 8 files at `-parallel 4`, *silently*, because `Math.Max(worstExitCode, child.ExitCode)` also swallowed the negative NTSTATUS into exit 0. The fix: `RunBatch` hands out numbered concurrency slots (a `BlockingCollection<int>` instead of a `SemaphoreSlim`) and passes each child a private engine directory `<exeDir>\log\engine\slot<N>` via the `HYPERQCLI_ENGINE_DIR` environment variable; `AnalysisRunner.IsolateEngineDirectory` does the `SetCurrentDirectory` **immediately before the engine is created**, i.e. after log4net has resolved `log\log-hyperQCli.txt` to an absolute path, so all children still share one CLI log while each gets its own `slot<N>\Log\BSPAlgorithm.log`. Child input paths are made absolute for the same reason. Verified: 8 files × `-parallel 4` and 3 files × `-parallel 3`, repeatedly, 0 failures, results value-identical to a sequential run (only GUIDs/timestamps differ). `HyperQAnalysisRestCli` carries the identical fix (`HYPERQRESTCLI_ENGINE_DIR`).

**Folder inputs recurse (2026-08-24)**: recordings arrive filed one directory per patient or per day, so a folder input means "everything under here". `Program.EnumerateXmlFiles` walks the tree with an explicit stack rather than `SearchOption.AllDirectories`, which abandons the whole enumeration the moment one subdirectory refuses access — a realistic way to lose an entire batch on a share; here only the unreadable directory is lost, and it prints `WARNING: cannot read <dir>: <reason>`. `_bsp` results stay next to their input, and `orderby f` on full paths keeps the batch grouped by folder. `HyperQAnalysisRestCli` carries the identical change (same helper, same warning), where it also applies the stress-recording filter at every depth.

**Internal license switch (`-hqlab`, 2026-08-21)**: an undocumented CLI argument that runs the analysis without consuming *or* requiring a registry license test — `ConsumeLicenseTest` returns immediately, so the counter is neither read nor decremented (verified: the encrypted `HKCU\Software\BSP\HyperQ Stress-emu` values are byte-identical before and after). It is deliberately **absent from `PrintUsage`** and from the customer-facing deploy `README.md`; the only trace of a run is `License check skipped (internal switch)` in the log. The literal lives in one place — `SKIP_LICENSE_SWITCH` in `HyperQAnalysisCli/Program.cs` — and is matched case-insensitively; `RunBatch` forwards it to each child process. `HyperQAnalysisRestCli` has the same switch under the same name.

Dependency wiring is by **ProjectReference**: the exe references all the library projects; `Persistence`, `License`, `GUIUtils`, and `DAQInterface` each reference `CommonUtils`. The library projects keep ILSpy's layout (empty `<RootNamespace />`, nested namespace folders); `GUIUtils`' 13 `.resx` files sit next to their forms with explicit `DependentUpon` + `LogicalName` entries (designer-ready, manifest names pinned). The rebuilt DLLs land in the shared `bin\...\net48\` via the exe build, overwriting the seeded deployment copies.

**PrintPlugin specifics**: imported (2026-08) from its own repo (`C:\Users\Administrator\source\repos\PrintPlugin`, branch `stressMaster`) with full git history grafted under `PrintPlugin/` via `git filter-repo --to-subdirectory-filter` + `merge --allow-unrelated-histories`. It is the solution's only **old-style (non-SDK) csproj** and the only project using **NuGet PackageReference** (GemBox.Spreadsheet, Npgsql, SkiaSharp, Newtonsoft.Json, BouncyCastle, ... — versions pinned to match the seeded runtime DLLs; `msbuild -restore` handles them). It ProjectReferences the exe plus `Persistence`/`CommonUtils`/`License`/`GUIUtils`. No project references it back — the exe loads it at runtime, so its post-build event copies `PrintPlugin.dll`/`.pdb` into the shared `bin\x86\$(Configuration)\net48\` (its NuGet dependency DLLs are deliberately NOT copied there; the seeded bin already carries working versions). It only defines an `AnyCPU` platform, so it is the one project whose solution mappings point at `Any CPU` instead of x86 — harmless because the AnyCPU DLL loads into the x86 process and the post-build copy pins the output location.

**Remaining binary references are vendored in repo-root `libs\`** — HintPaths resolve to `..\libs\`, originally sourced from `E:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Stress\bin\`. No NuGet packages outside PrintPlugin; no test projects.

| Assembly | Referenced by | Purpose |
|---|---|---|
| `AlgorithmInterface` | exe, PrintPlugin | Native C++ engine wrapper (`HyperQEngineAdaptor`) — mixed-mode C++/CLI, cannot be rebuilt from decompiled source (embedded native x86 code calling `BSP_Engine_Algorithm.dll`). ILSpy output is vendored as browsable reference in `AlgorithmInterface.Decompiled\` (also a non-building solution folder in the .sln); see its README |
| `HyperQAnalysisRest.exe` | PrintPlugin | The **Rest** analyzer exe (from `Analyzer Rest\bin`) — PrintPlugin's Rest-flavored forms/exporters compile against it |
| `ChartFX.WinForms` + `.Base`/`.Adornments`/`.Annotation` | exe, GUIUtils | Third-party charting |
| `MortaraAccess`, `BSPAccess` | DAQInterface | Mortara/BSP device access layers. `BSPAccess` is mixed-mode C++/CLI (FTDI/HAD hardware I/O, cannot be rebuilt) — PDB-assisted ILSpy output vendored as browsable reference in `BSPAccess.Decompiled\` (non-building solution folder in the .sln); `MortaraAccess` (2009) ships without a PDB |
| `Newtonsoft.Json` | exe, DAQInterface | JSON metadata parsing (Beecardia, CLI JSON input) |
| `PdfSharp` | exe | PDF report output |
| `log4net` | all | Logging |
| `MySql.Data` | Persistence | MySQL access |
| `ICSharpCode.SharpZipLib` | CommonUtils | Zip archives |
| `hasp_net_windows` | (none) | HASP dongle interop — unreferenced since dongle support was removed (2026-08); kept for diffing |

`libs\` also still holds the **original** `Persistence/License/CommonUtils/GUIUtils/BSPResources/DAQInterface` DLLs — no longer referenced by any project, kept as reference binaries for diffing rebuilt output against the shipped versions. None of the B.S.P. assemblies are strong-named, so the prebuilt DLLs in bin bind to the rebuilt versions without issue.

GAC references: `System.Xml`, `System.Core`, `System.Configuration`, `System.Printing`, `System.Data`, `System.Management`, `Microsoft.VisualC`.

Like the exe, the original `GUIUtils.dll` embeds 9 empty (0-entry) `.resources` streams that ILSpy skips (`BSPGraph`, `HQGraphControl`, `MenuForm`, ...); none of those classes use `ComponentResourceManager`, so the rebuilt DLL is functionally equivalent. `Persistence`, `License`, and `CommonUtils` embed no resources at all.

## Source Layout (HyperQAnalysis/ project folder)

Namespace folders sit directly at the project root (the extra `HyperQAnalysis\` nesting from ILSpy's `--nested-directories` was flattened, matching RestILSpy):

- project root — main namespace: `Program`, `HyperQWin` (main form), `DataManager`, `TestManager`, `StoreTests`, data handlers (`AveECGHandler`, `ExerciseEcgHandler`, `HQHandler`, `HRHandler`, `LeadResultHandler`) driven by the `Events/` pub-sub (`EventsManager`, `AnalyzedDataEvent`, ...), `BatchRunner`
- `TestMetaDataParsers/` — per-vendor patient metadata parsers: Schiller, GE, Norav, Edan, Beecardia, Biomedical, LandCom
- `UI/` — `HQGUIHandler`, `Controls/` (MainMenu, HQLeadsControl, ...), `Dialogs/` (SettingsWin, QRSEditWin, TestsWin, LoginWin, LicenseWin, ...)
- `Printouts/` — `PrintManager`, `PrintForm`, `HyperQSummaryForm` + print sub-controls
- `Settings/` — `BSPAppSettings` (bsp.properties), `Localization`
- `UserManagement/`, `Utils/`, `Helper/`, `PublicClass/` — support code (`Helper` and `PublicClass` are their own root namespaces)

Architecture mirrors the Rest analyzer closely (managers + `IDataHandler` observers over `EventsManager`); see `E:\git\RestILSpy\CLAUDE.md` for the shared patterns. Notable stress-specific additions: `ExerciseEcgHandler`, `BatchRunner`, the multi-vendor `TestMetaDataParsers`, and user login/`UserManagement`.

**Main-menu captions are baked into images, not strings (2026-09-08)**: the six main-menu buttons are `PictureBox`es whose `.Image` comes from `Properties/Resources.resx`; the caption text (打印, 打开测试, ...) is *painted into the PNG*. The `.lang` file only maps `PictureBox` state → resource **name** (`<Image name="PrintMenuItem" state="Default" resourceName="PrintMenuItem_cn_white" />`), and the same-named `.lang` `<Label>` (e.g. `Texts.Print`) is a message-box title used elsewhere — editing it does not touch the menu. Renaming a button means regenerating three PNGs (`_white`/`_hover`/`_click`); see `tools/README.md` for the extract → re-caption → patch workflow and the BinaryFormatter-vs-`ResXResourceWriter` mimetype trap that silently corrupts the resx.

**`Resources.*.lang` are plain XML (2026-09-09)**: they used to be AES-encrypted and `BSPResources.ResourceManager` ran them through `StringCipher.Decrypt(..., "bspresources")`. The encryption protected nothing, so `runtime\net48\Resources\Resources.{en,cn}.lang` were decrypted in place and the `Decrypt` call was replaced with a plain `File.ReadAllText` — which is exactly what the Rest analyzer's (later) `BSPResources.dll` has always done, so the two products now load resources identically. `StringCipher`/`Constants.ENC_KEY` are left in the project (unused, as in Rest's build), and `tools\LangCipher.ps1` is kept only for reading *old* encrypted `.lang` files. Consequence for deployment: an overlay onto `E:\HyperQTest` must also replace `bin\Resources\*.lang` — the new loader cannot read a leftover encrypted one, and `EnsureRuntimeFolders` copies the template only when the file is absent.

**Shared `Patients.csv` index (2026-09-03)**: `MatchFiles` caches one row per patient XML in `<dataDir>\Patients.csv`, and the Rest analyzer (RestILSpy) reads and writes **the same file** for the same folder; cached rows are trusted without re-parsing, and only the `<testType>` field (`Stress`/`Rest`) decides which product lists a test in 打开测试. `EdanMetaDataParser` used to label every Edan recording `Stress`, so a folder scanned by Stress first left its rest recordings (`exerciseTime value="0 0"`) invisible to the Rest analyzer until the index was deleted. It now labels a recording with no exercise phase (`StartStress <= 0`) as `Rest`, matching Rest's `EdanMetaData`; the visible consequence here is that pure rest recordings no longer appear in Stress's 打开测试 list (they never were stress tests — the parser gave them `StartStress = 0`). Rest's `MatchFiles` additionally self-heals indexes written by older Stress builds.
