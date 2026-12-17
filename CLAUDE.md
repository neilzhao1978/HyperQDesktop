# CLAUDE.md — HyperQ Desktop (product overview)

This folder holds **one product, the B.S.P. HyperQ desktop suite**, split over three
Visual Studio solutions. Read this file first, then the per-solution CLAUDE.md for
details. HyperQ detects myocardial ischemia from the **high-frequency QRS (HF-QRS)**
content of a 12-lead ECG: a lead is suspicious when its HF-QRS amplitude drops
(stress test) or shows a reduced-amplitude zone, RAZ (rest ECG).

| Folder | Solution | What it is | Source kind | Detailed docs |
|---|---|---|---|---|
| `HyperQStress\` | `HyperQAnalysis.sln` | **Stress analyzer**, `HyperQAnalysis.exe`, for exercise/stress ECG | ILSpy-decompiled (repo was called `StressILSpy`), plus original CLI/print/license tools | `HyperQStress\CLAUDE.md`, `AGENTS.md`, `doc\`, `*.Decompiled\README.md`, `LicenseGenerator\README.md`, `tools\README.md` |
| `Rest\` | `HyperQAnalysisRest.sln` | **Rest analyzer**, `HyperQAnalysisRest.exe`, for resting ECG | ILSpy-decompiled (repo was called `RestILSpy`), plus original CLI/print tools | `Rest\CLAUDE.md`, `Rest\Persistence\README.md`, `HyperQAnalysisRest\SelfDevIndex.md`, `tools\menu-buttons\README.md` |
| `BspUniform1\` | `BspUniform1.sln` | **Unified launcher/workstation front end**, `BspUniform1.exe`. It browses the data folder, starts the two analyzers, runs batch analysis/export and handles login and licensing | Original hand-written source (no CLAUDE.md of its own; documented below) | this file |
| `HyperqEngine\` | `csharp\HyperqEngine.sln` | **Stand-alone engine**: the Python port of the HyperQ engine (`analyze\`, `python analyze <xml> <out_bsp>`) and its C# port `HyperqAnalyze.exe`, a console exe with the same command line that writes the original `_bsp` with no GUI, license or launcher; since 2026-11-16 also the analyzers' engine, the managed `AlgorithmInterface.dll` (`csharp\AlgorithmInterface`) | Python: line-by-line port of `BSP_Engine_Algorithm.dll` + app layer; C#: port of the Python (2026-11-15) | `HyperqEngine\README.md` (Chinese), `HyperqEngine\csharp\README.md`, section below |
| `upload-agent\` | Go module (`go.mod`) | **Auto upload agent**, `upload-agent.exe`, Windows service + local web UI (`127.0.0.1:9001`) that watches clinic export folders and uploads recording XMLs (zipped with `.ful`) and source PDFs to `CloudHyperQAnalysis` | Original Go 1.26+ source + PowerShell 5.1 installer (moved from `CloudHyperQAnalysis`, 2026-12-07) | `upload-agent\README.md`, `upload-agent\docs\upload-agent-guide.md`, `upload-agent\docs\HyperQ客户端安装手册.docx` |
| `analysis-agent\` | Go module (`go.mod`) | **Auto analysis agent**, `analysis-agent.exe`, Windows service + read-only local web UI (`127.0.0.1:9002`) that reads `BspUniform1.exe.config` and invokes the Stress/Rest Analysis + Report CLIs in the background (`_bsp`, `.xlsx`, `.pdf`), sharing the desktop soft license | Original Go source + PowerShell 5.1 installer (2026-12-07) | `analysis-agent\README.md` |

Path aliases: the per-solution docs were written when the code sat elsewhere.
- `E:\git\StressILSpy` = `HyperQStress\`, `E:\git\RestILSpy` = `Rest\`.
- `BspUniform1` used to refer to the stress project as `..\HyperQ\HyperQAnalysis\...`, a folder that does not exist here. On 2026-10-25 that path was repointed to `HyperQStress\HyperQAnalysis\HyperQAnalysis.csproj` in three places: `BspUniform1.sln`, `BspUniform1\BspUniform1.csproj` and `LicenseServer\LicenseServer.csproj`. The old top-level `BspUniform1\BspUniform1.csproj` copy still points at `..\decompile\`; it is not in the .sln, so this does no harm.
- Shipped deployments: `E:\HyperBio\HyperBio HyperQ Analyzer\Analyzer Stress\bin\` and `...\Analyzer Rest\bin\`. These are where each `libs\` folder and runtime data came from.

## How the pieces fit together

```
                BspUniform1.exe  (launcher, PostgreSQL ENS + SQLite user.db, Git-based license)
                 │  Process.Start                │  Process.Start               │ in-process
                 ▼                               ▼                              ▼
 stresslib\HyperQAnalysis.exe       restlib\HyperQAnalysisRest.exe     TestManager (ProjectReference
   (-edan|-bio [-p] [-h] <xml>)      (<xml> [<ful>] [-p] [-h])          to the Stress exe; used for
                 │                               │                       Schiller batch runs)
                 └──────────► AlgorithmInterface.dll (managed, HyperQEngineAdaptor; since 2026-11-16 built
                               from HyperqEngine\csharp\AlgorithmInterface = the C# engine port. Until then:
                               C++/CLI wrapper → BSP_Engine_Algorithm.dll → hasp_windows_84934.dll)
 Results: <name>_bsp (XML <HyperQTest>) next to the input; PrintPlugin.dll → reports\*.xlsx / PDF
 Extra side tool: ECGViewer.exe (心电图查看器, replaces ecgview1.exe, 2026-10-31)
```

## Shared concepts (true for both analyzers)

- **Target and build:** .NET Framework 4.8, WinForms, **x64** (x86 until 2026-11-16; see "x64" below), C# 7.3. The only valid run folder is `bin\x64\<Config>\net48\`; never launch from any other `bin\` path. Every solution platform maps to x64, except `PrintPlugin`, which is AnyCPU with a post-build copy. Build details are in "Building on this machine" below.
- **Decompiled code style:** local names such as `text2`, `flag` and `num3` are ILSpy output and mean nothing. Type, method and field names are original. Match the surrounding style and do not clean it up unless asked.
- **Runtime data:** the tracked `runtime\` template is copied into `bin\` by the `EnsureRuntimeFolders` target, and only when a file is missing. Without `Resources\*.lang`, an analyzer exits silently at startup. `bin\` can be deleted; `libs\` (vendored DLLs) cannot.
- **Architecture** (both analyzers): singleton `TestManager` / `DataManager` / `EventsManager`. The data handlers `AveECGHandler`, `HQHandler`, `HRHandler` and `LeadResultHandler` (plus Stress-only `ExerciseEcgHandler`) are `IDataHandler`s on a simple pub/sub bus. `HyperQWin` is the main form. `StoreTests` writes `_bsp`. `PrintManager` loads `PrintPlugin.dll` by reflection.
- **Settings:** `..\Config\bsp.properties` relative to the exe (`BSPAppSettings`). Stress keys: `HQ_ABS_REDUCTION`, `HQ_REL_REDUCTION`, `HQ_MAX_QRS`, `HQ_MIN_POS_LEADS`, `HQ_MIN_VALID_LEADS` (never read by the engine), `HQ_ONSET`/`HQ_OFFSET`, `FILTER_POWERLINE`, `FILES_DIRECTORY`. Rest keys: `HQ_RAZ_THRESHOLD`, `HQ_BORDERLINE`, `USE_CUSTOM_ICMI`, ... A test's lead status is **recomputed from the current properties every time the test is opened**.
- **Stress decision rule:** see `HyperQStress\BSP_Engine_Algorithm.Decompiled\README.md`. A lead is Positive when its HF-QRS drops by at least 1.0 µV **and** by at least a per-test relative threshold (50 %, lowered toward 40 % for a low peak HR and raised for patients under ~40). The patient is 阳性 (positive) with at least 3 positive leads.
- **Rest custom index:** "自研指数", `SelfDevIndex` (dent area of the HF envelope). When `USE_CUSTOM_ICMI` is on, it replaces the engine's relative ICMI.
- **Input formats:** Schiller (`.xml` + `.ful`; stress if `<rectype>EXERCISE_ECG</rectype>`) and Edan HL7 aECG / FDA-XML (one `AnnotatedECG` XML; stress if `<exerciseTime value="onset recovery">` has onset > 0, `"0 0"` = rest). Stress also reads GE, Norav, Beecardia, Biomedical and LandCom. (The Mortara and HAD live-device readers were removed on 2026-11-16; no analyzer path selected them.) `HyperQStress\doc\EDAN_DAT_READER_SPEC.md` documents the encrypted Edan SE-1515 `.dat` format, which both analyzers read since 2026-11-17 (`.dat` + its `<root>` `.xml`; see "Edan .dat recordings").
- **Shared `Patients.csv`:** both analyzers read and write the same index in the data folder. Its `testType` field (`Stress`/`Rest`) decides which product lists a test in 打开测试 (Open test).
- **Licensing (analyzers):** a registry soft license under `HKCU\Software\BSP\HyperQ Stress-emu` / `HyperQ Rest-emu`. Tests are counted down with `StringCipher`-encrypted counters. The 18-char machine id (product `B` = Stress, `C` = Rest) is turned into a `XXXX-XXXX-XXXX-XXXX` key by `HyperQStress\LicenseGenerator`, an internal tool that must never ship. Stress removed HASP dongle support (2026-08), Rest on 2026-11-16 with the move to x64 (its HASP interop `hasp_net_windows.dll` is 32-bit only; see "x64" below). `hasp_windows_84934.dll` (and `haspds_windows.dll` / `hdinst_windows.dll`, which it loads) was mandatory for both only because the native engine imported it; since 2026-11-16 neither analyzer ships them.
- **Charged once per recording (2026-11-24):** a recording costs one licence test (analyzers) and one launcher point the first time only; analysing it again (launcher 重分析, a deleted `_bsp`, `-force` / batch re-runs, the analyzer's own re-analysis) is free. `License\License\AnalyzedRecordings.cs` (the same file in Stress and Rest) keeps the charged recordings per ledger (`Stress` / `Rest` under the test-counter key, `Launcher` under `HKCU\Software\BSP\HyperQ Launcher`), subkey `Recordings`: value name = SHA-256 of the whole recording (XML + its `.ful` / `.dat`, each length-prefixed), data = HMAC-SHA256 of ledger + fingerprint keyed by a secret in `License.dll` and the machine's network key (`MachineId.GetNetworkKey`). So a renamed recording stays charged, any other or altered recording is charged, a forged or copied `_bsp` proves nothing, and a registry entry typed in or copied from another PC does not verify (logged, charged as usual). Callers: both GUIs' `CalcAnalysis`, both CLIs' `ConsumeLicenseTest`, the launcher's `RecordingCharge.ChargeOnce` (`ReAnalyzer.OpenRecording`, `DataBrowser`). Recordings analysed before the update are not in the ledger and pay once more on their next analysis. A changed network card changes the key, so earlier entries stop verifying (like the licence keys). Not covered: restoring an exported copy of the registry test counter, which was already possible.
- **Headless tools (original source):** `HyperQAnalysisCli` / `HyperQAnalysisRestCli` take `[-force] [-parallel N] [-lang en|cn] <file|folder>`, recurse into folders and run one child process per file, each with its own engine directory. `HyperQReportCli` / `HyperQReportRestCli` produce xlsx + PDF from `_bsp`. The undocumented `-hqlab` switch skips the license check; keep it out of customer docs.- **Menu button captions** are painted into PNGs in `Properties\Resources.resx`, not stored as strings. To change one, follow the `tools` README.
- **ENS database:** PostgreSQL on `localhost`, database `ENS`. It belongs to the Edan ECG workstation and is read by PrintPlugin (`PostgreSQLReader`), the Rest exe (`EnsDbReader`) and BspUniform1. Schema docs: `HyperQStress\doc\ENS数据库结构说明书.docx` and the dump `ens_dump_*.sql`.

## BspUniform1 solution (the launcher) — details

`BspUniform1\BspUniform1.sln` projects:

| Project | Kind | Purpose |
|---|---|---|
| `BspUniform1\BspUniform1.csproj` | WinExe, net48, SDK-style, x64 (x86 until 2026-11-16) | The launcher. NuGet: Npgsql 6, System.Data.SQLite, NPOI, FreeSpire.XLS/PDF, iText7 pdfHTML, Select.HtmlToPdf, ScottPlot, MathNet, alglib, LibGit2Sharp, ECGConversion. It ProjectReferences the Stress `HyperQAnalysis` exe, `ECGViewer` and `RamerDouglasPeuckerNetV2`, and has a HintPath to `bin\Debug\net48\stresslib\Persistence.dll` |
| `ECGViewer`, `ECGConversion\*` | Library | Open-source ECG Conversion Toolkit (Apache-2.0): aECG, DICOM, ISHNE, MUSE-XML, Omron, PDF |
| `RamerDouglasPeuckerNetV2` | Library | Polyline simplification for waveform drawing |
| `dataMasker` (`DataMasker.csproj`) | Exe, net48 | Uploads SE-1515 data (`D:\SE-1515\DATA\`) to `https://hyperq.xyz:8443/web/api/ExamService/...`, with optional encryption and a per-client token. It has a twin csproj named `HyperQAnalysis.csproj` |
| `LicenseServer` | WinExe, net48 | Internal license tool (`LicenseToolWindow`) for the Git-based license; `LicenseServer_back\` is an old copy |
| `HrOutput` | WinExe, net48 | Small utility that exports heart rate from HL7 XML (`MDC_ECG_HEART_RATE`) to `exportStressHr.txt` / `exportRestHr.txt`; reads `BspUniform1.exe.config` |
| `BspUniform1Tests` | MSTest | `FileSeparatorTests` (not in the .sln) |

The top-level `BspUniform1\*.cs` and `BspUniform1\BspUniform1.csproj` (FreeSql/Dapper/RestSharp, `SoftRegCode.cs`, `Encrypt.cs`) are an **older copy** of the launcher and are not in the .sln. The live code is in `BspUniform1\BspUniform1\`.

**Startup** (`Program.cs`): the launcher is single-instance (it counts processes named `BspUniform1`). It probes PostgreSQL through `NpgSqlDataContext` (default `Host=localhost;Database=ENS;Username=postgres`) and sets `Program.hasDb`. With `NewUI=true` it runs `MDIParent1`; otherwise it runs the older `MainForm`.

**App settings** (`App.config` / `BspUniform1.exe.config`):
- `HyperQPath` / `HyperQRestPath`: analyzer exe paths, used only when `NewUI=false`. With `NewUI=true` the launcher uses `.\stresslib\HyperQAnalysis.exe` and `.\restlib\HyperQAnalysisRest.exe` next to itself, so the deployment layout is `BspUniform1.exe` + `stresslib\` + `restlib\`.
- **Defaults since 2026-10-26** (`App.config` and the 默认值 button), following the package layout: `NewUI=false`, `HyperQPath=..\Analyzer Stress\bin\HyperQAnalysis.exe`, `HyperQRestPath=..\Analyzer Rest\bin\HyperQAnalysisRest.exe`.
  - Relative paths are resolved against the launcher's folder by `Util.ResolveAppPath`; absolute paths still work.
  - At startup the launcher also sets its working directory to its own folder, because log4net 1.2.10 resolves its file paths against the working directory.
  - `FilePath` (default `D:\testData`) and `EdanPath` (empty) are site settings, not part of the package.
- `FilePath`: the data folder, e.g. `D:\testData`.
- `StressDataPath` / `RestDataPath` (2026-11-01, 设置 → 数据与报告 运动数据路径 / 静息数据路径): the analyzers' data folders; empty = `FilePath`, and both may be the same folder. `AnalyzerDataFolders.Sync` writes each into its analyzer's `Config\bsp.properties` as `FILES_DIRECTORY` (the analyzers' 打开测试 folder) when the settings are saved and at every launcher start after login, so a value changed in an analyzer's own 设置 is set back.
  - Targets: `<exe folder>\..\Config\bsp.properties` of the `HyperQPath` / `HyperQRestPath` exes and of `.\stresslib` / `.\restlib`. Only existing files are changed; only that one line is replaced or appended, and comments stay. `stresslib` and `restlib` share `System\Config`, so if that file exists it can hold only one folder: Stress wins, with a warning in the log.
  - A file that cannot be written gets a message after saving. The launcher's own lists (data browser, batch) still use `FilePath`.
- `EdanPath`: the acquisition software; `ECG Workstation.exe` means Edan (`-edan`), `TeleECGU.exe` means Boying/Biomedical (`-bio`).
- **No bsp.exe / bsp_mi.exe (2026-11-18):** the launcher no longer starts the side tools `bsp.exe` (wave `.json`) and `bsp_mi.exe` (AI ischemia `_mi.json`): batch phases 2 and 3, 重分析's rerun, the AI button of `AcdResultForm` and the `AcdAnalysisPath` setting (设置 field, app configs) are gone. Exports keep their columns: the launcher's 波形 / AI columns and HyperQBatch's 结论 and 高频QRS趋势图（波形） are written empty. 重分析 still deletes old `.json` / `_mi.json` files, and the package script deletes the two exes if `-ExtrasFrom` brings them. `rest_data_wave_recog.exe` (never started; its caller had been commented out) and `bsp_mi.exe`'s `model\` folder went the same day, so the package has no side tools and no VC++ runtime; the script deletes them if `-ExtrasFrom` brings them.
- log4net writes to `Logs\`.

**Main features** (`MDIParent1` menus):
- `DataBrowser` (数据浏览分析, data browsing and analysis): lists the data folder and opens `HyperqTrends` (stress) or `HyperqRestWave` (rest) for the selected file.
- `BatchAnalyzer` (运动数据批量分析, batch stress analysis) produces `_bsp` for every stress/rest XML: Schiller in-process through `TestManager.Run`, other formats through `stresslib\HyperQAnalysis.exe -x <xml>` / the rest flow, on a 10-thread pool. (Until 2026-11-18 two more phases ran `bsp.exe` and `bsp_mi.exe`.)
- `FileExtractor` (运动数据批量分割, batch stress-data splitting): cuts an Edan stress XML into `_rest` / `_exe` / `_rec` copies (sample rate 1000, by `effectiveTime`) so each phase can be analyzed separately.
- Rest flow (`Util.openRest`): the original XML goes straight to the Rest exe (`cn "<xml>" ["<ful>"] [-h [-p]]`, `buildRestEngineArguments`). The Rest exe reads Edan XML itself, and a Schiller file gets its `.ful` from `GetFulFile`. There is no conversion step.
- `AcdResultForm` and `exportExcelItem*.cs`: a combined report and Excel export (templates `Resources\*template*.xlsx`, HTML→PDF). `bspFileFormat\` holds `XmlSerializer` models of the `_bsp` file (`HyperQTest`, `HyperQRestTest`, ...).
- **Tools menu (2026-11-01):** Shift + right-click anywhere in the launcher's main window opens a menu that starts the helper programs (批量分析, XML 分段, PDF 合并, 数据脱敏, 心电图查看器, the HIS connectors) or opens the program folder. `ToolsMenu.cs`; details in `BspUniform1\CLAUDE.md`.
- `ReAnalyzer`, `Setting`, `UserEditor`/`AddUserForm`/`LoginForm` (users in SQLite `user.db`, `DbConn.DBFile`), and `About`.
- **`user.db`:** the login and user editor open it **without a key** and expect a table `user(用户名, 密码, 角色)`; passwords are compared exactly, including case.
  - **Login name (2026-11-09):** the table also has `登录名` (and `ImagePath`). The login form matches `登录名` (case-insensitive, unique) and the password; `用户名` is the display name used everywhere else. An older table gets the column at startup, filled with each user's `用户名`, so existing accounts keep logging in. Details in `BspUniform1\docs\user-management.md`.
  - Since 2026-10-26, `DbConn.EnsureUserTable()` runs at startup. If the file is missing or empty (the package ships none), it creates the table with the default account `admin` / `admin` role; the default password is in the code.
  - A file that is not plain SQLite gets an error message and is left untouched.
  - The `user.db` committed at the repo root is a different, older database: SQLCipher 3 encrypted with the key in `DbConn`, holding `UserInfo` / `LicenseInfo` tables from the old `Entities` project. The current launcher cannot use it.
  - **Medicine list (2026-10-29):** table `medicine(id, 药品名称, 拼音首字母)`, created with a default list of common cardiac drugs at startup and edited in 设置 → 药品管理. The analyzers' print plugins read it read-only for the 48小时内用药 dropdown (pinyin-initial search). They find `user.db` through `USER_DB_PATH` in their `bsp.properties`, else in the package layout (`SystemSer.db`), and ship `System.Data.SQLite` from `libssqlite`. Details in each analyzer's CLAUDE.md.
  - **Suggestion list (2026-10-29):** table `suggestion(ID, TYPE, DESCRIPTION, TEST_TYPE, SORT_ORDER)` (`TEST_TYPE` = `STRESS` / `REST`) replaces the analyzers' `Sdiagnosis.xlsx` / `Rdiagnosis.xlsx` for the print window's 显示建议>> list. The launcher imports those files on first start and edits the table in 设置 → 建议管理; the plugins read it read-only and fall back to the Excel file when there is no `user.db`.
  - **ECG结论 (2026-11-15):** STRESS rows of type `ECG结论` (`SuggestionCatalog.ECG_CONCLUSION_TYPE`, in the launcher and both plugins) are the Sprint_WH print form's 1、ECG运动负荷试验检测结论 list (its 显示结论), not suggestions: the standard form's 显示建议 and the WH form's 2、高频QRS list leave them out. 建议管理 always offers the type. At startup the launcher adds four starter rows once (`AddEcgConclusionsOnce`; table `catalog_seed(NAME)` records it, so deleted rows don't come back; a table that already has such rows gets none).
  - **Standard lists (2026-12-03):** the user's standard `user.db` (20261203) is the reference for the shipped lists. `SuggestionCatalog.DefaultStress` (20 suggestions, led by 冠脉病变 and the new CTA line; the three graded 冠脉狭窄 lines are gone) and `DefaultRest` (14; the 心肌损伤 lines without 新冠后遗症) are its suggestion rows, ECG结论 aside (`DefaultEcgConclusions`, unchanged). `Sdiagnosis.xlsx` / `Rdiagnosis.xlsx` in the `runtime` Templates were regenerated from it (the plugins' fallback, and what a new table imports). At startup `UpdateUneditedList` replaces a test type's rows (ECG结论 kept, renumbered after the list) only when they are still exactly a list shipped before (`FormerDefaultStress`; `Rest20261106`, `FormerDefaultRest`), so an edited list stays. The medicine list gained 见医嘱, added once to an existing table (`catalog_seed` `MEDICINE_SEE_ORDERS`). The waveform lists already matched. The file itself is not shipped: it also holds site data (users, login log, re-analysis counts).
  - **Waveform lists (2026-11-03):** table `waveform(ID, TEST_TYPE, NAME, SORT_ORDER)` (`TEST_TYPE` = `STRESS` / `REST`) holds the values of the print windows' lead-table waveform row (Stress 高频QRS时间-强度曲线(波形), Rest 高频QRS波形). The launcher creates it at startup with the values the rows used to cycle through (Stress L, U, V, bV, 其他; Rest 单峰, 双峰, 三峰, 多峰, 平直, 拖尾; `WaveformCatalog.cs`) and edits it in 设置 → 数据管理 → 运动波形管理 / 静息波形管理 (`WaveformEditor.cs`: add, rename, delete, 上移 / 下移). In the print windows a click on a waveform cell now opens a dropdown of that list under the cell (`PrintPlugin\WaveformPicker.cs` and `WaveformCatalog.cs`, the same in both plugins; read read-only each time); a value the list lacks is offered first so it can be kept. Without the table the built-in list is used.
- `LicenseToolWindow` / `License.cs`: the launcher's own license. It clones a private Git repository (LibGit2Sharp) into `<exeDir>\License\` and reads and pushes `license.txt` / `addlicense.txt` per machine code. A connectivity probe targets `hyperq.xyz`.

**Caveats noticed while reading:**
- `License.cs`, `NpgSqlDataContext.cs` and `dataMasker` contain **hard-coded credentials**: the Git repo user/password, the PostgreSQL password, and an upload token. Do not copy them into docs or logs. Moving them to configuration or a secret store is a good idea.
- The launcher passes `-x <xml>` to the analyzers. Neither analyzer's `Program.Main` has an `-x` branch. It works only because Stress falls through to "first argument containing `.xml`" and Rest's `fillArgs` picks the XML out the same way.
- File-type detection (`Util.GetFileType`) relies partly on file size: over 30 MB is stress, 3–30 MB is rest, and a small file is rest if it is named `*_rest.xml`. This is weaker than the analyzers' header probe (`TestFileType.IsStressFile`).
- Many processes are started with `Verb = "runas"` and `KillProcess("HyperQAnalysis")`. Batch runs kill any open Stress GUI.

## HyperqEngine C# port (2026-11-15)

`HyperqEngine\csharp\HyperqEngine.sln` ports the Python tool in `HyperqEngine\analyze\` to C#: .NET Framework 4.8,
**x64** (like the whole suite since 2026-11-16; build with `-p:Platform=x64`, output
`bin\x64\Release\net48`; it needs 64-bit Windows), C# 7.3, no NuGet packages. Details are in `HyperqEngine\csharp\README.md`.
- **`HyperqAnalyze.exe <input.xml> <out_bsp>`**: the Python tool's command line and defaults (`analyze\config.py`).
  Edan rest/stress is told apart by `exerciseTime`; a Schiller rest recording needs its `.ful` beside the XML.
  Rest `_bsp`: UTF-8 with BOM, one attribute per line; Stress: one line per element, no BOM. A single file: the
  engine parameter snapshots in `HyperqEngine\fixtures\` are embedded.
  - **Threads (2026-11-16):** the per-lead work (preprocessing, peak detection, classification, averaging, the
    alignment leads, XML digit parsing) runs on all cores (`Workers.ForEach`); `--threads N` limits it, `1` = one
    thread. Output and error messages are byte-identical for every N (checked at 1, 4 and 16 on the 38 test XMLs).
    i9-14900KF, x64: a rest recording 0.54 s (1.73 s single-threaded), a 44 MB stress recording 1.98 s (9.84 s).
  - **x64 (2026-11-16):** 26-29 % faster than the former x86 build (x87 vs SSE2 for the float32 rounding points) and
    byte-identical on all test files. A measured Go port of the hottest kernel was no faster than C# x64; see the
    README's x64 section.
    `HQ_PROFILE=1` prints the time per stage. The Edan header is read once (`DetectApp` passes it to `LoadInput`);
    the rest of reading the XML is sequential by nature.
  - **Names (2026-11-16):** no bare numbers: engine parameters are `F[Param.Name]` (`EngineParams.cs`), codes are
    in `ResultCodes.cs`, fixed thresholds are named `const`s.
  - `--set Name=Value` overrides a `RestTestHistory` / `StressTestHistory` value and the engine parameter it feeds
    (as `BSPAppSettings.SetPropertyToEngine`), `--protocol` sets the Stress protocol; both only to reproduce `_bsp`
    files written under other site settings.
- **Numerics:** values are doubles holding float32 values, rounded with `N.F` exactly where the Python port has
  `_f` / `np.float32` (the engine IL's `conv.r4`). `cos`/`sin`/`tan`/`exp` come from `ucrtbase.dll` (what Python's
  `math` uses), numbers are written with .NET Framework's `float.ToString()`, and fixture values are parsed with a
  correctly rounded parser.
- **Header parse:** on a real `XmlTextReader` (`WhitespaceHandling.None`), like the analyzers' `EdanMetaData` /
  `TestMetaData`; the Python port emulates that reader.
- **`HyperqCompare.exe gen_bsp ref_bsp`** compares two `_bsp` files, ignoring only UniqueId, Created and Modified:
  whole text byte for byte, then field by field with the first differing array position.
- **`tools\Compare-WithOriginal.ps1 -Recordings <folders/files>`** is the comparison test. It copies the two
  original analyzers' Release builds and the recordings (renamed `r01`/`s01`…, the name map in `names.csv`) to
  `%TEMP%\hyperq-compare`, runs the original CLIs (`-hqlab -force -lang en`) and `HyperqAnalyze.exe` on the same
  copies, and compares. Configurations: `Default` (the Python defaults written into both analyzers'
  `bsp.properties`) and `Site` (the analyzers' own `bin\x64\Release\Config\bsp.properties`, passed with `--set`).
  Nothing is written into the repo.
- **The analyzers' engine since 2026-11-16: managed `AlgorithmInterface.dll`** (`HyperqEngine\csharp\AlgorithmInterface`,
  x64 since 2026-11-16, x86 before; in all four .sln files). It compiles this port (all of `HyperqAnalyze\*.cs` but `Program.cs`) behind the
  original API (`HyperQEngineAdaptor`, `ECGData`, `SegmentData`, `RCQData`, `RCQAvgECG`, `ICMIData`, ...; both
  analyzers' signatures), so the decompiled analyzer code is unchanged. Every project that referenced
  `libs\AlgorithmInterface.dll` (both analyzers' exe, CLI, DAQInterface and PrintPlugin) has a ProjectReference
  instead; Rest's PrintPlugin also dropped its unused `BSP_Engine_Algorithm` reference. `BSP_Engine_Algorithm.dll`
  and `hasp_windows_84934.dll` are no longer shipped (Stress moved them from `runtime\net48\` to `libs\`; Rest
  stopped copying its three HASP natives, see Licensing); the original DLLs stayed in each `libs\` for the oracle and
  `StressTrace` until 2026-11-22, when they were deleted from the repo (see "Original engine DLLs removed" below). `Preprocess` / `Engine` take the samples incrementally (`Append` / `TryAnalyzeNext`), as the
  analyzers feed 10 s at a time; `HyperqAnalyze`'s output is unchanged (byte-identical on the 38 test XMLs).
  Checked with `Compare-WithOriginal.ps1` on 23 recordings, both configurations: the analyzers' CLIs on the new
  engine wrote `_bsp` identical to `HyperqAnalyze`'s for all 20 recordings (40 of 40), the 3 non-recordings
  rejected by both. Not run: the GUIs, reopening a test, launcher batch runs, Schiller, recordings over 60 min.
  The ST analysis, `RepeatAnalysis` and the live-display filter calls are not ported (no analyzer path calls them;
  they throw `NotSupportedException`). Details: `HyperqEngine\csharp\README.md`.
- **Engine oracle:** `tools\Build-EngineOracle.ps1 -RestEngineDir <dir> -StressEngineDir <dir>` builds `EngineOracle.exe` against each analyzer's original
  engine, taken from the `bin\` of an original (pre-2026-11-16) deployment (output outside the repo). It drives `AlgorithmInterface.dll` block by block, set up like `DataManager`, and writes the
  same per-block lines (ROI, HR, beat counts, block and long averages; Rest also `CalcICMI`) as `HyperqAnalyze`
  with the environment variable `HQ_TRACE=<file>`, so a difference is located with a plain diff.
- **Validation (2026-11-15):** 115 XMLs from `Desktop\TestData` and `Desktop\TestData-old-20261102` (62 Edan rest,
  50 Edan stress, 3 that are not recordings), both configurations. **Every rest and stress `_bsp` is identical** to
  the original analyzer's (only UniqueId/Created/Modified ignored); the 3 non-recordings are rejected by both tools.
  In `Default`, 3 stress files first differed in QRSPos and everything derived from it, because the original
  Stress analyzer is not repeatable there: its own reruns disagree with its first run, and `HyperqAnalyze` matches
  a rerun (the script reports `ORIGINAL VARIES`). This is UB-6 in the Python notes: the Stress engine's
  `GetLeadROI` reads past its buffer into neighbouring heap memory. Per-block engine traces were also diffed against
  `EngineOracle` (identical, Rest and Stress). Not covered: Schiller (no `.xml` + `.ful` recording on this PC), and
  stress tests over 360 blocks / a 22,500-sample map (60 or ~40 min; the analyzer grows its buffers there, the
  Python and C# ports stop with an index error).
  - **One deliberate difference from the Python port:** the Stress `QRSPos` follows `HQHandler.GetEngineQRSPosition`,
    which copies `GetRelROI` after every block until the window is confirmed, including the ST fallback window. The
    Python port kept 0/0 when the engine never confirms a window; short recordings (s22, s29) showed the analyzer
    writes the fallback window.
  - **Disk:** drive C: was full during the run (0 MB free), which killed runs and made files vanish from `%TEMP%`.
    The script now deletes each recording copy after use; keep `-WorkDir` on a drive with a few GB free.
- **Reference files:** the 2026-11-02 `Desktop\TestData\OUTBOX\*_bsp` stress files match apart from their Chinese
  `HQSummary` title. Their rest files were analysed with one 10 s block fewer than today's Rest analyzer reads
  (their long average is the engine state after the second-to-last block, the Stress reader's
  `readPos + 10000 >= total` rule on a recording of whole blocks), so they are not a reference for rest. The
  `restlib\DAQInterface.dll` of package `HyperQ-20261115-184249` differs from `Rest\bin`'s; not investigated.
- **Python:** Python 3.12 is installed on this PC, but without numpy, so the Python tool itself was not run.

## Original engine DLLs removed (2026-11-22)

No project references the original engine any more: the analyzers use the managed `AlgorithmInterface.dll`
built from `HyperqEngine\csharp\AlgorithmInterface` (since 2026-11-16). The prebuilt originals were deleted from
the repo: `AlgorithmInterface.dll`, `BSP_Engine_Algorithm.dll`, `hasp_windows_84934.dll` and
`hasp_net_windows.dll` from `HyperQStress\libs\` and `Rest\libs\`, plus Rest's `haspds_windows.dll` /
`hdinst_windows.dll`. Stale `AlgorithmInterface` / `BSP_Engine_Algorithm` `<Reference>`s with HintPaths outside the
repo were removed from `BspUniform1\HrOutput` (in the .sln; its code used neither) and the unused
`BspUniform1\BspUniform1.csproj`, `HyperQStressEngine\HyperQAnalysis.csproj` and `dataMasker\HyperQAnalysis.csproj`.
The two developer tools that load the original engine now take it from an original deployment's `bin\`:
`HyperqEngine\csharp	ools\Build-EngineOracle.ps1 -RestEngineDir … -StressEngineDir …` and
`HyperQStress	ools\StressTrace\Build-StressTrace.ps1 -EngineDir …` (e.g. `E:\HyperBio\HyperBio HyperQ AnalyzerAnalyzer Stressin`). `libscruntime\` stays for them. The decompiled sources (`AlgorithmInterface.Decompiled\`,
`BSP_Engine_Algorithm.Decompiled\`) stay as reference. The package script still deletes these DLLs if an old bin or
`-ExtrasFrom` brings them.

## Edan .dat recordings (2026-11-17)

Both analyzers read Edan SE-1515's own recording directly: `<name>.dat` (encrypted, all samples) with
`<name>.xml` beside it (root element `<root>`: patient, exam and Edan's measurements, no samples). The
format and the evidence are in `HyperQStress\doc\EDAN_DAT_READER_SPEC.md` (section 12 for stress).
- **Entry point is the `.xml`**, so the data folder lists, 打开测试, the CLIs' folder inputs, the launcher
  and HyperQBatch need no new file type. A `.dat` given on a command line (GUI or CLI) is mapped to its
  `.xml`. An XML with root `<root>` but no `.dat` beside it is not a recording.
- **Reader:** `DAQInterface\Edan\EdanDatFile.cs`, the same file in Stress and Rest. `XmlFile.ReadFile`
  hands a `<root>` XML with a `.dat` to it, so `EdanECGInterface` and the rest of the Edan path are
  unchanged. The int16 counts are the HL7 export's `<digits>`. Anything not as verified (other
  version markers, lead count, bits, 1000 Hz, 0.1575 µV) is refused. A 47 MB stress `.dat` decodes in
  about 0.5 s.
- **Metadata:** Stress `EdanMetaDataParser.ParseDatCompanion`, Rest `EdanMetaData.ParseDatCompanion`
  fill the test as the HL7 export would: id `1.<PatientID>.<yyyyMMdd>.<HHmmss>` of `ExamDateTime`, start
  = `ExamDateTime`, end = start + `SamplingPeriod / SamplingFreq`, name, sex, age, height, weight. The
  exercise phases (`EdanDatFile.ReadExercisePhases`, field `003B,3215`) play the role of
  `exerciseTime`: Stress analyzes the whole recording with them, Rest the 150 s before the onset (as for
  an HL7 stress file; its CLI skips such files in folders). Stress's protocol is the `.dat`'s
  (女(30-70)), and since the XML is not `AnnotatedECG`, `TestManager.RecordingProtocol` treats it as the
  recording's own.
- **Detection:** Stress `Devices.GetDeviceTypeFromXml` (root `root` + `.dat` → `DeviceType.Edan`), Rest
  `EdanMetaData.IsEdanFile` / `TestFileType.IsStressFile`, launcher `Util.GetFileType` /
  `Util.IsEdanDatRecording` and HyperQBatch `RecordingScanner.TryClassify` (`DataMode` `STRESS` = stress).
- **ENS:** `EnsExamKey` (both) also reads `ExamID` (the exam id) and `InstitutionName` from that XML.
- **Verified (Debug x64, 2026-11-17)** on the two recordings in `Desktop\edanData`, copied to a scratch
  folder: rest (300 s) with the Rest CLI, stress (798 s, exercise 180–612 s) with the Stress CLI; on
  every sample III = II − I and the augmented leads match. Stress `_bsp`: protocol 女(30-70), phases
  180 / 612, peak HR 163.6 in 610–620 s (Edan: 164). Rest CLI skipped the stress file in a folder.
  HyperQBatch classified both. No HL7 export of either exists, so no `_bsp` comparison with the HL7
  path. Not run: the GUIs, reports, the launcher's own windows, the side tools (`bsp.exe` etc. expect
  HL7 XML and get the `<root>` XML), HyperqEngine's `HyperqAnalyze` (does not read `.dat`).

## x64 (2026-11-16)

The whole suite (both analyzers, their CLIs and report CLIs, the launcher, HyperQBatch and the other launcher
tools, `AlgorithmInterface`) is built and run as **x64**: every project that was x86 has `PlatformTarget x64`, and
every solution platform maps to x64 (`-p:Platform=x64`; output `bin\x64\<Config>\net48\`). AnyCPU projects
(`PrintPlugin`, ECGConversion, ...) stay AnyCPU. What it took:
- **Rest's dongle licence is gone.** Rest's `License.dll` checked the dongle through `hasp_net_windows.dll`, a
  mixed-mode HASP interop that exists only as 32-bit. Rest now builds `Rest\License\` from source: a copy of
  `HyperQStress\License\` (decompiled from the same binary, which is byte-identical to Rest's), with the dongle
  removed the same way (`HaspAdaptor` reports "no dongle"), built against Rest's own `CommonUtils`. The registry soft
  licence is unchanged; existing keys stay valid (the machine id is built from the network card's MAC address, and
  the counters live under HKCU, which WOW64 never redirected).
- **Rest's prebuilt `libs\CommonUtils.dll`, `GUIUtils.dll` and `Persistence.dll`** were flagged 32-bit only. They are
  pure IL and unsigned, so the flag was cleared with `tools\Clear-32BitFlag.ps1` (what `corflags /32BITREQ-` does);
  their code is unchanged. Run the script again on any replacement. (Rest's decompiled `GUIUtils` / `Persistence`
  projects are still not what the exe uses; Stress's `CommonUtils` source lacks four members Rest's has, e.g.
  `TestFilesInfo.Date`.)
- **Native DLLs:** `libs\sqlite\x64\SQLite.Interop.dll` (1.0.118, net46, the launcher's NuGet copy) replaces the
  `x86\` one in both analyzers; SkiaSharp/HarfBuzz `x64\` natives come from the print plugins' NuGet packages; the
  launcher's LibGit2 and SQLite x64 natives from NuGet. None of them imports the VC++ runtime (statically linked).
- **VC++ runtime:** the analyzers no longer copy `libs\vcruntime\` (the x86 set was for the native engine and
  `BSPAccess`, both gone). The launcher copied the x86 set into `System\` for its 32-bit side tools until those were removed on 2026-11-18;
  since then no project copies it.
- **Paths:** `bin\x86` became `bin\x64` in the projects (`PrintPlugin` output paths and HintPaths),
  `BspUniform1\CopyToLauncher.targets`, the package scripts (which now prune `x86\` and `arm64\` and require the `x64\`
  natives, and name the package `HyperQ-<timestamp>-<Config>-x64`) and `Compare-WithOriginal.ps1`. The `Site`
  configuration reads `bin\x64\Release\Config\bsp.properties`; this PC's site settings were copied there from `bin\x86`.
  The old `bin\x86\` trees are stale; delete them when convenient.
- **Not affected:** HyperqEngine's `EngineOracle` and Stress's `StressTrace` stay x86, because they load the original
  32-bit engine from `libs\`. Norav's live USB driver (`nvecgusb`, x86) is used by no file-analysis path. No code
  writes HKLM; no P/Invoke assumes 32-bit pointers apart from the unused MAPI mail helper in Stress's `CommonUtils`.
- **Verified:** all five builds (HyperqEngine, Stress, Rest, BspUniform1, Stress) Release x64 with 0 errors; no
  32-bit-only or mixed-mode assembly in the three run folders. `Compare-WithOriginal.ps1` on 23 recordings, both
  configurations: the x64 analyzers' CLIs are identical to `HyperqAnalyze` for all 40 analyses (20 recordings), the 3 non-recordings
  rejected by both. Both GUI exes (`-hqlab -h`) wrote `_bsp` identical to their CLIs'. Both report CLIs wrote xlsx
  and PDF; the xlsx sheets are identical to the x86 build's, the PDFs differ by about 0.1 % in size (not inspected
  page by page). Not tested: the GUIs interactively, printing, the launcher (login, batch runs, in-process Stress),
  HyperQBatch, the HIS connectors, Schiller recordings.

## Building on this machine (verified 2026-10-25)

This machine has Visual Studio Community 2026 (18.11):
`C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe`. The VS 2022 path in the sub-docs does not exist here. The .NET Framework 4.0–4.8 targeting packs are installed. There was no Python on 2026-10-25; by 2026-11-15 Python 3.12 is installed, without numpy.

```
msbuild <sln> -restore -p:RestorePackagesConfig=true -p:Configuration=Debug -p:Platform=x64 -m
```

`RestorePackagesConfig=true` is required. Rest's `PrintPlugin`, `RamerDouglasPeuckerNetV2` and `DataMasker` use `packages.config`, which plain `-restore` skips. Packages land in each solution's own `packages\` folder (`Rest\packages\`, `BspUniform1\packages\`).

**Build order: Stress, Rest, BspUniform1, then Stress again.** BspUniform1's .sln contains only the Stress *exe* project. Building it therefore builds the Stress libraries in their default (AnyCPU) configuration and copies them over the x64 ones in `HyperQStress\bin\x64\Debug\net48\`. Rebuilding Stress afterwards puts the x64 builds back. (x86 until 2026-11-16.)

Result: all three solutions build with 0 errors. Stress has about 67 warnings and Rest about 29: unused-field noise from the decompiled code, plus MSB3270 AnyCPU-vs-x64 notices for PrintPlugin, which are expected. BspUniform1 has 17 warnings, including MSB3245 "could not resolve" for its stale `Persistence` HintPath and for 8 references in `HrOutput` that have no HintPath. Both are harmless: `Persistence` comes in through the project reference, and `HrOutput`'s code uses none of the 8. A build does **not** create the `stresslib\` / `restlib\` folders that `BspUniform1.exe` expects with `NewUI=true`. They are a deployment step.

Project-file fixes needed to get there (2026-10-25):
- `Rest\PrintPlugin\PrintPlugin.csproj`: 35 package paths changed from `packages\` to `..\packages\`. The project came from a repo whose .sln sat in the PrintPlugin folder itself.
- `BspUniform1\dataMasker\DataMasker.csproj`: removed `IntermediateOutputPath` entries hard-coded to another PC's temp folder (`C:\Users\12590\...`), and pointed the `Newtonsoft.Json` HintPath at `..\..\HyperQStress\libs\Newtonsoft.Json.dll`. Its twin `dataMasker\HyperQAnalysis.csproj` is not in the .sln and still has the old paths.
- The `HyperQ` → `HyperQStress` reference repoint described under "Path aliases".

## Packaging (the shipped layout)

`tools\New-HyperQPackage.ps1` builds all three solutions in the right order (Release by default) and packs them into the layout the product ships as, `package\HyperQ-<timestamp>-<Config>-x64\HyperBio HyperQ Analyzer\` plus a `.zip`:
- `Analyzer Stress\` and `Analyzer Rest\`: `bin\` is the analyzer's exe folder. `Config\`, `Help\` and `reports\` come from the tracked `runtime\` template.
- `System\`: the BspUniform1 launcher, then the Stress runtime files it needs for in-process analysis (copied only where the launcher has no file of the same name), then `stresslib\` and `restlib\` copies of the two analyzer `bin\` folders.
- Log folders are created empty, and `.pdb` files are left out.
- **Helper programs from `BspUniform1`'s `dev` branch (2026-10-26):** the HIS connectors are each built into their own `bin\<Config>\net48` and copied into their own folder under `System\`: `DongShengHisConnector\` (with an empty `logs\`) and `ZoeHisConnector\`. The launcher's `HisConnectorPath` default is `.\DongShengHisConnector\DongshengHisConnector.exe`; the tools menu (Shift + right-click) starts it. The 文件列表 button has no right-click menu any more (2026-11-05).
  - **Tools beside the launcher (2026-10-29):** `HyperQBatch.exe`, `StressExamSplitter.exe`, `PdfMerger.exe` (with `PdfMergerLib\`, its own PdfSharp 1.50) and `EcgDataMasker.exe` (心电数据脱敏: masked copies of SE-1515 XMLs and PDF reports, with `DataMaskerLib\`) are copied next to `BspUniform1.exe` by their builds (`BspUniform1\CopyToLauncher.targets`), so they ship flat in `System\`; each has its own icon. Details in `BspUniform1\CLAUDE.md`.
  - **`HyperQBatch.exe`** (HyperQ 批量分析): a standalone GUI over the analyzers' CLIs. It analyzes every recording in a data folder that has no `_bsp` yet, N at a time, and optionally writes xlsx + PDF reports to a chosen output folder (the `_bsp` stays beside the XML and is copied there too). It finds the CLIs in `System\stresslib` / `System\restlib`. Details in `BspUniform1\CLAUDE.md`.
  - **导出Excel (2026-11-09):** HyperQBatch's 导出Excel button exports the `_bsp` results of a folder (运动 or 静息, test-time range, file-name wildcards) to one xlsx, with the columns chosen per group or per lead. The column list is HyperQBatch's own two templates (`HyperQBatch\Export\Templates\export_stress.xlsx` / `export_rest.xlsx`: the 南华大学附属二医院 layout, a group row merged over a lead row, header rows only); the code maps each header to its value. 导出方式 保持模板格式 writes every column in the template's own layout, values as Chinese text (`7分36秒`, `290s`, 三峰). HyperQBatch has the Stress analyzer's bitness (x86 then, **x64** since 2026-11-16), because six stress groups need the Stress engine's data, loaded in-process from `HyperQAnalysis.exe` beside it (the launcher folder). It shares the launcher's `_bsp` models as linked source. The launcher's own batch export is still in place.
- **Passwords:** the connectors' `appsettings.json` files in the repo contain real passwords: a cloud SQL Server login and a report-storage password. The script blanks every `Password=` / `"Password"` value in the packaged copies and fails if any remain. Each site enters its own credentials. The Zoe connector's `Interop.Certificate` value is shipped as-is.
- **App-local VC++ runtime (2026-10-26):** each solution vendors the x86 VC++ 2015–2022 runtime in `libs\vcruntime\`. That is 9 DLLs (`msvcp140*`, `vcruntime140*`, `concrt140`, `vcomp140`), version 14.51.36247, copied from `SysWOW64`; the README there has the details. Since 2026-11-16 (x64) the analyzers copy none, and since 2026-11-18 the launcher neither: its 32-bit side tools are gone, `BspUniform1\libscruntime\` is deleted, and the package script removes any copy an old bin still holds. Stress's and Rest's `libscruntime\` stay for `StressTrace` / `EngineOracle`, which load the original 32-bit engine.
  - Until 2026-11-16 Stress's `BSPAccess` and the native engine imported `MSVCP140`/`VCRUNTIME140`.
  - The Universal CRT (`api-ms-win-crt-*`) is built into Windows 10 and 11 and is not included.
  - **Acquisition drivers removed (2026-11-16):** `BSPAccess.dll` (B.S.P.'s HAD card, via `BSPCardDriver.dll`; Rest's copy needed `MSVCR100.dll`) and `MortaraAccess.dll` (Mortara USB device; needed the non-redistributable debug CRT `MSVCR90D.dll`) were used only by the `HAD\` and `Mortara\` readers of both `DAQInterface`s, which no analyzer selects (Stress maps only Schiller, GE, Norav, LandCom, Beecardia, Biomedical and Edan; Rest only Schiller and Edan). The readers, the references and the `libs\` copies are gone; `DAQDevice.CreateDAQDevice` gives those two types the simulator, like any unknown type, and the enum values stay. The package script deletes the drivers and the HASP natives if an old bin or `-ExtrasFrom` brings them. Checked: both analyzer CLIs wrote byte-identical `_bsp` (one rest, one stress recording) from bins without the five DLLs. `BspUniform1\HrOutput` and the unused `HyperQStressEngine` / `dataMasker\HyperQAnalysis.csproj` still name `BSPAccess` by paths outside the repo.

Options: `-SkipBuild`, `-Configuration Debug`, `-NoZip`, `-Obfuscate`, `-ExtrasFrom <existing System folder>`. Not built from this source: `DongShengHisConnector\` and `image\`. `-ExtrasFrom` copies whatever the package lacks from an existing deployment, and never copies `License\` (the runtime Git clone), logs, `Reports\` or `model\`.

**Assembly protection (2026-11-22; opt-in since 2026-11-24):** only with **`-Obfuscate`** (the default package is unprotected; the former `-NoObfuscate` switch is gone), after the cleanup step and before its checks, the package script protects the two first-party "crown jewel" assemblies in every exe folder (`Analyzer Stress\bin`, `Analyzer Rest\bin`, `System`, `System\stresslib`, `System\restlib`) with **ConfuserEx** (`Protect-Assemblies` → `Confuser.CLI.exe`): the managed engine `AlgorithmInterface.dll` (the HF-QRS algorithm, the `HyperqEngine\csharp` port) and `License.dll` (the soft-license logic). Every third-party DLL is left untouched (ChartFX, GemBox, Spire, SkiaSharp, Npgsql, Newtonsoft, SQLite, ECGConversion, …), so none of their licence/reflection checks break. (It replaced the first-cut Obfuscar step the same day — Obfuscar only renamed; ConfuserEx also mangles control flow, encrypts constants and adds runtime self-defence.)
- **Protections** (`.crproj` rule, `pattern="true"`): `rename`, `ctrl flow`, `constants`, `ref proxy`, `anti ildasm` (+ invalid-metadata, to break ILSpy/Reflector), `anti debug` and `anti tamper`. `rename` keeps public members (ConfuserEx default `renPublic=false`), so the analyzer exes/CLIs, `DAQInterface` and `PrintPlugin` that call the engine's public API (`HyperQEngineAdaptor`, `ECGData`, `SegmentData`, `RCQData`, `RCQAvgECG`, `ICMIData`, …) by reference still bind, and `PrintPlugin` loaded by reflection through the public `IPrintPlugin` interface still resolves — only internal `HyperqEngine.*` names and private members are renamed. `baseDir` is the exe folder, so ConfuserEx resolves the suite's other assemblies; only the two listed modules are protected.
- **Anti-tamper encrypts method bodies and decrypts them at load time**, so the IL runs unchanged and the engine's `_bsp` output stays byte-identical (the comparison guarantees still hold). Caveat: a protected PE must not be modified afterwards — if Authenticode signing is ever added, **sign before protecting** (anti-tamper would reject a post-signed file). Neither DLL is strong-named or uses `InternalsVisibleTo`, so nothing re-binds. Stress and Rest build their own `License.dll`, so each folder's copy is protected in place.
- **Tool:** ConfuserEx community fork (mkaring) **v1.6.0** CLI, pinned by URL + SHA256 (`A00DE7CD…53D7`). With `-Obfuscate` the script downloads it to `tools\ConfuserEx\` (gitignored) and verifies the hash on first use; pre-place the extracted CLI there to build offline. Without the switch ConfuserEx is not needed.
- **Validated** (2026-11-22, tool only; the user tests the GUIs/reports): ConfuserEx ran all protections on the Stress Release crown jewels (AlgorithmInterface 207→524 KB from control-flow/constant encryption); a consumer exe compiled against the original and **run against the protected DLL** called `HyperQEngineAdaptor.GetInstance()`/`GetParam()` successfully, proving anti-tamper's runtime decryption works, anti-debug doesn't false-trigger and the public API stays callable. `Protect-Assemblies` was then run end-to-end in PowerShell against a staged package folder (download + hash verify + protect + copy-back), and that script-produced DLL was likewise callable. Not yet exercised: a full `New-HyperQPackage.ps1` run, and running the protected analyzers/launcher/reports interactively.

**Left out of the package (2026-11-05):** before its checks, the script removes from each exe folder (`Analyzer *\bin`, `System`, `System\stresslib`, `System\restlib`): `arm64\` and `x86\` (every exe that loads those natives is x64 since 2026-11-16; it removed `x64\` before), `*.dylib`, library docs (`<name>.xml` beside `<name>.dll`), and in `Templates\` the `*_prev`, `*_old` and `*_back` xlsx and `Sdiagnosis.xlsx` / `Rdiagnosis.xlsx`. The repo's `runtime\` keeps them. Without the Excel files the launcher fills the `suggestion` table from its own list in `SuggestionCatalog`, and a print form that cannot read the table says so instead of falling back. The script now also requires the current templates, `report_logo.png`, `System\x64\SQLite.Interop.dll` and each analyzer's `x64\libSkiaSharp.dll` and `x64\SQLite.Interop.dll` (x86 before 2026-11-16).

## Report templates (2026-10-26)

The print plugins fill `Templates\Sprint_template.xlsx` (Stress) and `Templates\Rprint_template.xlsx` (Rest). The files come from `runtime\...\Templates\`; the user keeps a working copy in each exe project's `Resources\` folder. `StressReportTemplate` / `RestReportTemplate` recognise which layout is installed and map every field to a cell; nothing else in the plugins holds a cell address.
- **Current layout:** recognised by the report title in A2.
  - A1 is the hospital name on its own (see **Hospital name** below); it is left empty if there is none.
  - Row 3: 姓名 / 性别 / 年龄. Row 4: 申请科室 / 门诊号 / 住院号 / 病床号, plus 运动方案 for Stress. Row 5: 身高 / 体重 / BMI. Row 6: 用药. There is no ID field.
  - The tables sit one row lower than in the Previous layout.
- **Rest template 2026-12-03:** `Rprint_template.xlsx` (in `runtime` and `Resources\`) was replaced by the user's version. Only B15 / B16 changed, to plain 第一等级关注导联 / 第二等级关注导联 without the HFMI range, so `WriteConcernRange` (it rewrites only captions containing 高频形态指数) leaves them as they are.
- **Older layouts:** Previous, Graded (Stress) and Legacy are still recognised. The replaced runtime templates are kept as `*_prev.xlsx`.
- **病床号:** read from ENS `exam_master.sickbed_no` through `EnsExamInfo.BedNo` and then `TestManager.BedNo`, in both analyzers.
- **检查医生:** ENS `users.user_name` of the exam's `technician` (else `reporter`). On the dev server those are the login `ECG` with an empty name, so it stays blank there.
- **Fonts must not be theme fonts (2026-11-03):** GemBox renders the report pages of the PDF, and it resolves a font marked `<scheme val="minor"/>` (the theme's body font) to the theme's Latin font, Calibri, ignoring the 宋体 stored with it and the theme's per-script 宋体 entry that Excel uses. Calibri has no Chinese, so the text fell back to the system font (Microsoft YaHei on Chinese Windows) although Excel showed 宋体. Both templates had the flag on nearly every font and on 12 rich-text runs; it was removed, and GemBox now reads 宋体 for every character. Digits and Latin letters print in 宋体 too. A template saved from Excel can bring the flag back (Excel adds it when a font is picked from the theme fonts): check `xl/styles.xml` and `xl/sharedStrings.xml` for `<scheme` before replacing one. The PC also needs SimSun: Windows outside the zh-CN locale may lack it (this dev PC has only SimSun-ExtG) until the Chinese supplemental fonts feature is installed. **Since then the font is also forced in code:** `PrintPlugin\ReportFont.cs` (the same in both plugins) sets every used cell and every rich-text character of every sheet to 宋体 when the template is loaded for writing and again before the pages are drawn (and on the legacy direct-print path), so an old report or a template with theme fonts still prints in 宋体. It logs one warning per process when SimSun is not installed ("Font SimSun (宋体) is not installed on this PC ..."), because the pages then print in a substitute font whatever the report says. **Report pages drawn with Free Spire.XLS since 2026-11-03:** on another PC the PDF was still not in 宋体, so the pages are no longer drawn by GemBox (WPF) but by Free Spire.XLS 12.7.0 (GDI+): `PrintPlugin\ReportPages.cs` (the same in both plugins) loads the report with GemBox, applies `ReportFont`, and has Spire draw that copy (`Workbook.SaveAsImage`, 200 DPI, one image per page, redrawn onto 24bpp white bitmaps as before). GemBox still writes the report xlsx. The DLLs are vendored in each analyzer's `libs\spire\` (`Spire.XLS.dll`, `Spire.Pdf.dll`; README there), copied next to the exe by the exe project and referenced by the plugin with `Private=false`, like `libs\sqlite`; the package script requires them in `Analyzer *\bin`, `stresslib` and `restlib`. The free edition's limits (5 sheets, 200 rows, 3 PDF pages) do not apply to one sheet drawn as images; there is no watermark. Rest's plugin had an unused reference to the commercial `Spire.XLS` 15.8.3 package (it would stamp an evaluation warning); it was removed. Verified with both report CLIs on real recordings: xlsx and PDF written, the table page drawn with values, logo and layout as before.

## ENS exam lookup and report formats (Stress, 2026-10-26)

- **Matching a recording to ENS** (`DAQInterface\Edan\EnsExamKey` / `EnsDbReader.GetExamRecord`), strongest first:
  1. `exam_master.exam_id` = the Edan XML's `<timepointEvent><code code="…">`; this is unique and exact.
  2. `patient_id` + `exam_date_time` within 120 s. The Edan id `1.<patient_id>.<yyyyMMdd>.<HHmmss>` carries both, and ENS stores the time to the second.
  3. `patient_id` alone, taking the nearest exam. This is logged as a warning, because `patient_id` is not unique (`DEMOTest` has 8 exams).

  For a `_bsp`, the XML next to it supplies the exam id. Never match by patient name; the old `PostgreSQLReader` did, and the Stress form no longer uses it.
- **The main window owns the ENS connection** (current design, the third 2026-10-26 change; both analyzers).
  - `HyperQWin`'s constructor calls `EnsDbReader.OpenAsync()`, before the analysis worker starts, and `FormClosed` calls `Close()`.
  - In between, every query runs on that one connection under a lock. A dropped connection is reopened once and the query retried. `Close` doesn't wait more than 2 s for a running lookup; that lookup closes the connection when it finishes.
  - **Connection string (since 2026-10-27):** a plain-text line in each analyzer's `Config\bsp.properties`, `ENS_CONNECTION_STRING Host=localhost;Port=5432;Database=ENS;Username=postgres;Password=…`. The value runs to the end of the line.
    - `EnsDbReader` reads it from `<exe folder>\..\config\bsp.properties`; at start-up it logs host, port, database and user, never the password.
    - Without the key nothing is read from ENS: a warning, no connection attempts, and cached copies only. An existing site needs the line added when it is updated.
    - Both `runtime\Config\bsp.properties` templates carry the localhost line.
    - The former AES-encrypted constant, and the unused `PrintPlugin\PostgreSQLReader.cs` copies that held it, are gone.
    - The launcher (BspUniform1) still has its own plain-text string in `NpgSqlDataContext.cs`.
  - The reader adds `Pooling=false` (so a close really closes), a 5 s connect timeout, a 10 s command timeout and `KeepAlive=60` to the configured string.
  - Npgsql 3.2.7's connect timeout covers only the TCP connect, so since 2026-10-31 `EnsureOpen` also gives the whole `Open()` 5 s (`OpenWithin`: it disposes the connection when the time is up). Before, a peer that accepted the connection and stayed silent blocked it for about 60 s.
  - Verified: one TCP connection per report-CLI run; a cut connection reconnects; after `Close`, lookups use one-off connections.
- **When the lookup runs:** `TestManager.StartEnsLookup()` starts it in the background when a test opens. For Stress that is after `PrepareMetaData` parses and after `Load`; for Rest, after `PrepareMetaData`, in `Run` once parsed, and after `Load`. Reopening the same exam reuses the running lookup.
  - Lookups happen only while `EnsDbReader.IsOpenForMainWindow` is true. BspUniform1 runs Stress's `TestManager` in-process for batch analysis, and this keeps it from querying ENS for every file.
  - When the lookup answers, `ExamInfo` gets its values and `ExamInfoChanged` refreshes the patient panel (hospital, department, visit numbers, Stress 运动方案), unless the plugin has already published its own.
- **Local cache in the `_bsp` (both analyzers):** `EnsExamCache` keeps the last ENS record found for an exam as the last child of `<HyperQTest>`: `<EnsExamCache version="1" savedAt=… matchedBy=…>` holding one `<Field name="…" value="…"/>` per `EnsExamRecord` property.
  - **Compatible:** `Persistence.XmlLayer.ReadObject` only takes an element whose **first attribute is `type`**, so the node is skipped by the current code and by older builds. Never give it, or a `Field`, a leading `type` attribute. The `XmlSerializer` models in BspUniform1 and Rest's plugin ignore unknown elements.
    - Verified with the 030629 package's analyzers (`StoreTests.Load` returns identical objects with and without the node) and the launcher models `BspUniform1.HyperQTest` and `BspUniform1.bspFileFormat.HyperQTest`.
  - **Writing:** `StoreTests.SaveEnsExamCache` writes the node (temp-then-swap). `StoreTests.Save` carries an existing node over, so it survives re-analysis and history appends. One lock (`StoreTests._fileLock`) serialises all `_bsp` writers in a process. The Rest CLI links `Ens\EnsExamCache.cs` and `EnsExamRecord.cs` for this.
  - **Use:** `StartEnsLookup` shows the cached copy at once, then asks ENS.
    - A found answer replaces the cache when it differs. A fresh analysis caches it as soon as its `_bsp` exists.
    - No answer (database down, exam gone) keeps the cached copy. The plugin's status line then says 本地缓存 with the date.
  - **Offline speed:** after a failed connect the reader doesn't try again for 10 s, and skips the hospital-name query when the database wasn't reached. An offline report takes about 7 s, not 16.
  - **Hospital-name fix:** the name is cached only after the database has answered; previously one outage fixed it as empty for the session.
- **The print plugin reads nothing from ENS (2026-10-27):** it takes the main window's result with `TestManager.GetLoadedEnsExam()`, which starts no query. That result is reset when another test opens, so it always belongs to the open test.
  - When the main window has already loaded the data (the normal case), the dialog fills at once, with no waiting state.
  - Only if the dialog opens while the main window's lookup is still running does it wait for that same answer: 打印 disabled, at most 15 s, status 主界面正在读取ENS数据…. The headless paths wait for it synchronously.
  - There is no retry from the plugin any more; the cached copy covers an earlier database outage.
  - The form publishes what it holds (ENS values plus edits) with `TestManager.SetExamInfo(ExamInfo)`: after filling, right before every print or PDF, and when it closes.
  - Before printing, `PrintForm.RefreshExamInfo()` makes the summary page (`HeaderForm.RefreshExamInfo`) print those values. The page is built before the plugin has them.
  - Opening a different recording clears the exam info (`TestManager.SetCurrentTestFile`); reopening the same one keeps it.
- **Hospital name (2026-10-31, both analyzers):** first the recording's own site name (`trialSite/location/name`, else `testingSite`), then ENS `custom_title` code 1, then `HOSPITAL_NAME` in `bsp.properties` (the former `ensHospitalName` app setting).
  - **Why:** the Edan workstation's 系统设置 → 医院名称 is not stored in ENS at all. Checked on a live server (192.168.2.85): every table, binary column and large object was searched. Edan writes the name into each exported recording instead. `custom_title` holds the 自定义1 / 自定义2 lines (codes 1 and 2), so code 1 is only a stand-in.
  - **Code:** `EnsDbReader.GetExamRecord` takes `EnsExamKey.SiteName` first. `TestManager.ReadCachedEnsExam` gives a copy cached in the `_bsp` the recording's name too, so an older cache with the 自定义1 value is not shown.
  - **Verified:** report CLIs against 192.168.2.85 printed the recording's 欣脉康全息数字心脏健康管理中心; the same recording with its site name blanked printed 测试医院1 from `custom_title`.
- **Report format (abstract factory):** `PrintPlugin\StressReportFactory.cs`.
  - `IStressReportFactory` creates the print form (`CreateForm`; `PrintPlugin.Show` / `AutoPrint` / `ExportReport` ask it), the layout, the exam-information fields, the writer (`ExcelReportExporter`) and the reader (`StressExcelReportImporter`) of one format. `SprintReportFactoryBase` holds what the Sprint formats share.
  - **Formats (2026-11-08):** `Sprint` (standard form `MedicalAnalysisForm`, `Templates\Sprint_template.xlsx`) and `Sprint_WH` (a customer's own, from the old zhulihua branch: `MedicalAnalysisFormWH`, which derives from the standard form, and `Templates\Sprint_WH_template.xlsx`, layout `StressReportTemplate.SprintWH`, recognised by the A2 title 高频QRS运动负荷检查报告; its sheet adds 操作人员 (`ExamInfoField.Operator`, F31) and calls the doctor 报告医师 (J31, where the signature goes)). Since 2026-11-09 the WH form has the customer's conclusion part instead of the ST and 心肌缺血程度 cards (1、ECG / 2、高频QRS with 显示结论 / 3、建议 with 显示建议, A30), and an 操作人员 picked from the launcher's users whose own signature prints at F31 (details in `HyperQStress\CLAUDE.md`).
  - The format is chosen in `bsp.properties` with `REPORT_FORMAT` (default `Sprint`). **The template belongs to the format** (since 2026-11-08): `REPORT_TEMPLATE` only mirrors it, a different value is ignored with a warning, and 设置 shows it read-only and changes it with 报告格式 (`PropertyKind.Bound` in `PropertySettings.cs`, the same file in Rest; `SettingsWin.ReportFormats`).
  - To add a format, implement the interface (or derive from `SprintReportFactoryBase`), register it in `StressReportFactories`, and add it to `SettingsWin.ReportFormats`.
- **The form's 检查信息 panel** (`MedicalAnalysisForm.ExamInfo.cs`) is built from the format's field list: 医院名称, 申请科室, 门诊号, 住院号, 病床号, 运动方案, BMI, 检查时间 and 检查医生 for the current template.
  - ENS only fills fields that are still empty, so values from the recording, the analysis or a saved report win.
  - ENS also fills age, height and weight, and resting HR, max HR and exercise time, when the analysis lacks them.
  - For a new report, the ST remark is built from Edan's `stress_st_*` / METs / Duke / stop reason.
  - 用药 is prefilled from `medicine_history`, but 是/否 stays the operator's choice, and 否 now prints no medication.
- **检查信息 card: 保存 and layout (2026-11-01, both plugins):** the card is fields, a 保存 button (right-aligned), the status line, and the 签名 box at the bottom of the card. The status texts no longer say "ENS" (已匹配检查 …, 未找到本次检查的登记信息…, 正在读取检查数据…).
  - **保存** writes the card's values (calculated BMI excluded) into the test's `_bsp` as `<SavedExamInfo version savedAt savedBy><Field name="<ExamInfoField>" value="…"/>…</SavedExamInfo>`, a child of `<HyperQTest>` like `EnsExamCache`, and never with a leading `type` attribute (`SavedExamInfo.cs` in each exe project, linked into the analysis CLIs; `StoreTests.SaveExamInfo`; `TestManager.SaveExamInfo` / `GetSavedExamInfo`). `StoreTests.Save` carries it over. A test without a `_bsp` gets a message.
  - **Use:** when the test is opened again, the saved values win: the print form applies them after filling from the recording and the main window (`ApplySavedExamInfo`), ENS then fills only empty fields, the main window panel shows them over the ENS values (`TestManager.ShowEnsExam`), Stress 运动方案 puts a saved value right after the form's published one, and the report CLIs print them. An empty saved value doesn't clear a field.
  - **Verified** (both GUIs, driven by window messages on test copies): 保存 with 申请科室 changed wrote the node; on reopening, the form and the main window showed the value, and the report CLI's xlsx carried it.
- **运动方案 (2026-11-01):** first the recording's own protocol, then ENS `stress_project_name` (e.g. `女(30-70)`, from the lookup or the copy cached in the `_bsp`), then the current `PROTOCOL` setting. The same rule applies to the main window, the printed summary page and the print form (`TestManager.GetDisplayProtocol` / `RecordingProtocol`); a value the print form has published (the operator's choice) comes first.
  - Schiller, GE, Norav, LandCom and Biomedical recordings carry a protocol. An Edan SE-1515 export carries none (its header was checked: only `exerciseTime`). Its parser puts the `PROTOCOL` setting in `AnalysisTestInfo.Protocol`, and a `_bsp` keeps that value, so for an Edan test it is ignored. A test counts as Edan when its XML (the file itself, or the XML beside the `_bsp`) has the root `AnnotatedECG`; a `_bsp` without its XML is judged by the Edan patient id `1.<id>.<yyyyMMdd>.<HHmmss>`.
  - Before, the main window showed the value stored at analysis time (the old setting) until ENS answered, and the print form took a stored value that differed from the current setting for the recording's own.
  - Verified with the report CLI and the GUI (`-hqlab -edan <xml>`): an Edan test without ENS shows the current setting; with a cached `stress_project_name` it shows `女(30-70)`; a non-Edan stand-in shows its stored protocol.
- **Testing against the dev ENS (192.168.2.70):** point the untracked `bin\x86\<Config>\Config\bsp.properties` at it for the test and restore `localhost` afterwards; the user-mode relay from `127.0.0.1:5432` still works too. Never put the dev address into code, the `runtime\` templates or a package. The lookup also has a mock mode: app setting `ensMockVisitInfo` = `outpatient` | `inpatient` | `both`.
- **Rest carries the same design (2026-10-26).**
  - **Reader:** `EnsExamKey`, `EnsExamRecord` and `EnsDbReader` live in `Rest\HyperQAnalysisRest\Ens\`, inside the exe's assembly for historical reasons. The connection lifetime and lookup timing are the same as Stress's. The record adds `heart_rate`.
  - **Factory:** `PrintPlugin\RestReportFactory.cs`. The formats are `Rprint` and, since 2026-11-09, `Rprint_WH` (the customer form `RestMedicalAnalysisFormWH` on `Templates\Rprint_WH_template.xlsx`, the Rest twin of `Sprint_WH`; details in `Rest\CLAUDE.md`), selected with `REPORT_FORMAT` in Rest's own `bsp.properties`; as in Stress the factory creates the form and the template belongs to the format (`REPORT_TEMPLATE` only mirrors it). It has no reader product, because the Rest form doesn't reload saved reports.
  - **Panel:** `RestMedicalAnalysisForm.ExamInfo.cs` shows 医院名称, 申请科室, 门诊号, 住院号, 病床号, 检查时间 and 检查医生 (N22). BMI stays in the form's own box.
  - **Analyzer side:** `ExamInfo`, `SetExamInfo`, `HeaderForm.RefreshExamInfo` and `PrintForm.RefreshExamInfo` mirror the Stress analyzer.
  - **Rest-only fills:** 常规心电图报告 comes from the matched exam's `diag_result`; it used to be looked up by patient name when the form was constructed. 静息心率 falls back to `heart_rate`, which fixes the long-standing 0 for reopened tests.
  - **Rest exam ids:** they often can't be derived from the patient id. The sample rest file's exam id is `2026080600076` for patient `202602110003`, so the timepointEvent code is required.

## Login record and report signature (2026-10-27)

- **Launcher (`BspUniform1\LoginSession.cs`):** after a successful login it does two things.
  - Adds a row to `login_log(id, 用户名, 角色, 登录时间, 退出时间, 计算机)` in `user.db`. The table is created on first use; 退出时间 is set when the launcher exits and stays empty after a crash.
  - Publishes the session for the analyzers in `%ProgramData%\BSP\HyperQ\Login\`: `session.xml` (user, role, login time, the launcher's process id and start time) and `signature.png` (`signature.jpg` for a JPEG saved by an earlier version), a transparent cut-out copy of the user's 用户签名图片 (`user.ImagePath` → `UserImages\`).
  - Both files are removed when the launcher exits. Changing the logged-in user's signature in 用户管理 republishes it.
- **Print plugins (`PrintPlugin\LoginSession.cs`, the same file in Stress and Rest):** `LoginSession.ReadCurrent()` reads the session and ignores it unless that launcher process is still running, checked by process id, name and start time.
  - The form's 检查信息 card shows the signature and the user.
  - **Only after 确认签名 in the print form (2026-11-05; details in `HyperQStressCLAUDE.md`).** `ReportSignature.Place` puts the signature (PNG or JPEG, by its content) in the 检查医生 value cell (N28:O28 Stress, N22:O22 Rest), scaled to fit, instead of the doctor's name. A row lower than 36 pt is raised; both templates fit to one page.
  - With no session, or a user without a signature, the name prints as before.
- An analyzer started on its own, AutoPrint and the report CLIs print unsigned reports.
- **Analyzers require the launcher login (2026-11-01):** `HyperQAnalysis.exe` and `HyperQAnalysisRest.exe` start only while that session is valid (`LauncherGate.cs`, the same file in both exe projects, called from `Program.Main` right after logging is set up). Otherwise they log `Not started: no user is logged in to the launcher`, show a message and exit. If no launcher is running but one is found in the package layout (`..\..\System\BspUniform1.exe` from `Analyzer *\bin`, `..\BspUniform1.exe` from `stresslib` / `restlib`), the message offers to start it. With `-h` there is no message.
  - The undocumented `-hqlab` switch skips the check (for development and service); it is removed from the arguments before they are parsed. Keep it out of customer docs.
  - The CLIs (`HyperQAnalysisCli`, `HyperQAnalysisRestCli`, the report CLIs, and so `HyperQBatch.exe`) are not gated.
  - The check runs only at startup; an analyzer keeps running if the launcher exits later.
  - Verified with both Debug builds: no launcher → refused; `-hqlab` → starts; a session written by a running process named `BspUniform1` → starts and logs the user.
  - **当前用户 on the main window (2026-11-15):** `LauncherGate.CurrentUser` keeps the session's user (the launcher's 用户名) and the patient panel (`UI\Controls\InfoControl.cs`) shows it as 当前用户 at the right end of row 0: Stress in its free sixth field column, Rest in a new sixth column pair (value widths 19/16/15/16/17/17 %, 检查结果 spans 11). It is read once at startup, is not cleared when a test opens, and is empty with `-hqlab`. The printed summary page does not show it. Built; not yet run.

## Product logo (2026-10-27)

The 毕胜普 HyperQ logo (source `tools\logo\hyperq_logo.png` in both analyzer repos; 631×121 px, cropped, with the white background made transparent):
- **Main window:** written with `tools\PatchResxImages.ps1` into `Properties\Resources.resx` → `HyperBio_logo` and `HyperQWin.resx` → `pictureBox6.Image`, in both analyzers. `HyperBio_logo` is what the shipped HyperBio variant shows; `pictureBox6.Image` is the default for the other variants. The HyperBio About dialogs use `HyperBio_logo` too.
- **Report (print / 保存PDF):** `PrintPlugin\ReportLogo.cs` (the same file in both plugins) places `Templates\report_logo.png` in the sheet's top-left corner, over the first two rows. Its width is 13 % of the sheet width, so it prints the same size although the templates are fitted to the page at different scales. A site can swap the file; without it the report has no logo.
  - **Launcher setting (2026-11-02):** 设置 → 数据管理 → 报告 LOGO (`BspUniform1\ReportLogoEditor.cs`, `ReportLogoStore.cs`) keeps the choice in `user.db`, table `report_logo(ID, SHOW_LOGO, IMAGE, UPDATED_AT)`, one row: 在报告上显示 LOGO on or off, and optionally the site's own picture (PNG, JPEG, BMP or GIF; stored as PNG, scaled to at most 1200 px wide). `ReportLogo.Place` reads it read-only through `LauncherDatabase`: off = no logo; on with a stored picture = that picture; on without one = `Templates\report_logo.png`. **Off by default (2026-11-05):** no `user.db`, no table, no row or a read error = no logo, so the report CLIs without a `user.db` print none either. It applies from the next report. **Old rows switched off once (2026-12-02):** until 2026-11-05 the editor opened ticked, so any save stored the default logo as on; at startup `ReportLogoStore.HideDefaultLogoOnce` sets such a row (`SHOW_LOGO` 1, no `IMAGE`) to off once per `user.db` (recorded in `catalog_seed` as `REPORT_LOGO_DEFAULT_OFF`), so the box opens unticked. A row with the site's own picture is kept, and turning the logo on afterwards sticks. The file is tracked in each `runtime` Templates folder.
- The analyzers' own summary page draws no product logo (`SupportVerticalLogo()` is true, so `BSP_logo_horiz` is never drawn), and none was added there.

## Print dialog opening speed (2026-10-28)

The print dialog (报告预览) was slow to open: about 3.5 s in Rest and 4.7 s in Stress (Release builds). Almost all of that was WinForms layout. The data, template and ENS work take about 0.15 s.
- **Cause:** the form's cards are `AutoSize` TableLayoutPanels nested six deep (`PrintFormStyle`). Each control added, handle created or visibility change re-laid the whole chain up to the scroll panel, 300+ times before the first paint.
- **Fix (both plugins):** children are added in one batch. Each form holds its whole tree (`PrintFormStyle.SuspendLayoutTree` / `ResumeLayoutTree`) from the end of its constructor to `OnLoad`, and around `OnVisibleChanged`. Now about 1.1 s (Rest) and 1.4 s (Stress), pixel-identical to the old dialogs.
- **Trap:** longer suspensions, such as creating containers suspended, left `AutoSize` cards at stale sizes. Compare a layout change against a screenshot of the old dialog.
- **Not the font:** this PC has no Microsoft YaHei (en-SG Windows), so many glyphs show as boxes here. Switching fonts did not change the time.

## Standard Windows dialogs (2026-10-28)

The analyzers' dialogs used to be skinned: borderless windows drawn from stretched background images (rounded frame, pill-shaped image buttons, drawn title and close button, fake transparency). In both analyzers they are now standard Windows dialogs. This covers 打开测试, history, settings, password, licence, login, QRS edit, progress, About and the message box.
- **Shared code:** `GUIUtils\SystemDialogStyle.cs` (the same file in both repos), applied by `BSPBaseForm` and called directly by the About boxes. `BSPImageButton.SystemLook` draws a standard push button.
- **What changes:** a system title bar and close box, system colours, every `BackgroundImage` removed (a `PictureBox`'s `Image`, such as a logo, stays), and the title band the skin left at the top trimmed off. `ProgressWin` shows a standard `ProgressBar`.
- **Not changed:** the main window and its menu. Their captions are painted into the button images (see the menu-button README).
- **Dialog layout (2026-10-28):** `GUIUtilsDialogLayout.cs` (the same file in both repos) now lays every popup out like a Windows dialog: system font, white content with aligned caption/field columns, a grey button bar with the buttons on the right, standard grids, Windows icons in the message box, and resizable list dialogs. Each dialog ends its constructor with `LayoutDialog()` and keeps its control names and events. Details are in `HyperQStressCLAUDE.md`.

**Main-window patient panel (2026-10-28):** Stress now uses Rest's design. One aligned table holds four rows: ID/姓名/年龄/性别/检查时间; 医院名称/申请科室/门诊号/住院号/病床号; 身高/体重/运动方案/运动持续时间/最大心率/高频QRS时限; and the 检查结果 line. Details are in `HyperQStress\CLAUDE.md`.

**Rest lead concerns (2026-10-28):** Rest's 检查结果 line also lists the print form's 一级关注 / 二级关注 / 噪声导联, from one shared rule in `RestHyperQAnalysisResteadconcerns.cs`. details are in `restclaude.md`.

**检查结果 = leads only (2026-11-15, both analyzers):** the main window's 检查结果 line, and so the printed summary page, no longer shows the HyperQ conclusion (HyperQ重大变化 …). One layout in both, every part always shown, 无 when empty: Stress `阳性导联：…    临界导联：…    噪声导联：…`, Rest `一级关注：…    二级关注：…    噪声导联：…`. Details in each analyzer's CLAUDE.md.

**Required 48小时内用药 (2026-10-28):** in both print forms the 48小时内用药 caption has a red `*`, and a red reminder (请选择是或否 / 请填写药物名称) stays beside the choice until 打印 and 保存PDF become available.

## Logging (2026-10-26)

Every program writes one log file per day; a new file starts automatically at midnight. The files are named `<base>.<yyyyMMdd>.<ext>` and are never renamed, so several processes can share one log safely (`MinimalLock`).

| Program | Log file |
|---|---|
| Stress GUI | `log\log-hyperQ.<date>.txt` |
| Rest GUI | `log\log-hyperQ_Rest.<date>.txt` (was next to the exe) |
| CLIs | `log\log-hyperQCli.<date>.txt`, `log\log-hyperQRestCli.<date>.txt` |
| Report CLIs | `log\log-hyperQReportCli.<date>.txt`, `log\log-hyperQReportRestCli.<date>.txt` |
| Launcher | `Logs\syslog.<date>.log`; the launcher, and the Stress code it runs in-process, write to this file |

- **log4net is 1.2.10 everywhere.** It does not support `preserveLogFileNameExtension`, and Windows drops a trailing dot from a path. So the date and extension go in `datePattern` (`'.'yyyyMMdd'.txt'`) and the `file` value has neither.
- **Configuring log4net:** it cannot find the exe config on its own (`DllNotFoundException` in `GetModuleHandle`), so always call `XmlConfigurator.Configure(new FileInfo(<exe>.config))`.
- **What is logged:**
  - Both analyzers: startup arguments, license checks and key entry (never the key), tests used and tests left, re-analysis, every `bsp.properties` change (password and license masked), logins, ENS exam info including the bed number, the report layout used, and crashes. A crash still shows the standard WinForms error dialog.
  - Launcher (`BspUniform1`): it had no logging before.
    - Startup, the database probe and crashes.
    - Every helper program it starts (`Util.StartProcess`): the command line, the exit code and how long it ran.
    - Batch phases and per-file failures.
    - Deleting generated files, Excel exports, file splitting and re-analysis.
    - Logins, user changes and settings changes.
    - The Git-based license: points used and added, and pushes (never the credentials).

## Working conventions

- **One git repo for the whole suite (since 2026-11-01):** this top folder is the repo `HyperQDesktop`, branch `main`, with remote `origin` (GitHub `neilzhao1978/HyperQDesktop`).
  - It merges the three former repos with their full histories, each rewritten into its folder: HyperQStress `main`, Rest `main` and BspUniform1 `dev`. `git log -- <path>` follows a file back through the old commits.
  - The old repos (GitHub `HyperQStress`, `Rest`, `BspUniform1`; bsphyperq `BspUniform1`) are no longer worked on. BspUniform1's other branches (`Space_UI`, `master`, `devRest`, `hyperq_rest_only`, `noLogo`, `data-export-for-old-version`) exist only there. `Space_UI` is an old branch, last committed 2025-03.
  - The old local `.git` folders, including a stash on `Space_UI` holding the original 2026-10-25/26 session changes, are kept in `..\HyperQDesktop-old-git-backup\`.
  - `log\`, `package\` and the root screenshots are ignored.
- When something changes in one analyzer, check its twin. Many fixes are mirrored in both, for example the CLI `-parallel` engine-dir fix, recursive folders, `-hqlab`, Edan support and `Patients.csv`. The per-solution docs mark these "carries the identical fix".
- **Feature change log (`BspUniform1\BspUniform1\Resources\AddedFeatures.txt`):** Whenever committing code that adds or modifies user-facing features, append an entry to `BspUniform1\BspUniform1\Resources\AddedFeatures.txt` using the `YYYY-MM-DD：简短标题；` + numbered-item Chinese format. This file is embedded in `BspUniform1.exe` and displayed in the **Feature Additions** dialog (`FeatureAdditionsForm`).
- Verify a change by building the affected solution (x64) and running the GUI or CLI path. Only BspUniform1 has a test project.
- Reference material in Chinese: `HyperQStress\HyperQ阳性阈值计算详解.docx` (positive-threshold calculation), `doc\HyperQAnalysis近期功能说明书_*.docx` (recent features), `doc\HyperQ许可证生成器使用手册.docx` (license generator manual).

## Printed summary page (2026-10-28)

The analyzers' own report page (the page before the plugin's xlsx pages) now has the hospital name above the title and four rows like the main window's panel: ID/姓名/年龄/性别/检查时间; 申请科室/门诊号/住院号/病床号; 身高/体重/(Stress) 运动方案/运动持续时间/最大心率 or (Rest) 心率/高频QRS时限; 检查结果. Layout: `Printouts\InfoGrid.cs` (same file in both) and `HeaderForm.ArrangeInfo`. **Stress since 2026-11-03:** four columns over five rows instead - ID/姓名/年龄/性别; 检查时间/申请科室/身高/体重; 门诊号/住院号/病床号/运动方案; 运动持续时间/最大心率/高频QRS时限; 检查结果 - so that 门诊号, 住院号 and 病床号 each have a column with room for 16 characters (`InfoGrid.Reserve`, `HeaderForm.VISIT_NUMBER_LENGTH`); six columns with that room do not fit the page. Rest keeps its four rows in five columns, which fit with the same 16-character room for the three numbers. Stress no longer prints the 高频QRS时间强度变化 table, and its lead charts print with the phase backgrounds (pre-exercise lavender, exercise yellow, recovery green; `GUIUtils\BackgroundMarkerGraph.Copy`). Details in each analyzer's CLAUDE.md.

## Printed page order (2026-10-30)

`PRINT_PAGE_ORDER` in each analyzer's `Config\bsp.properties`: `WAVEFORM_FIRST` (default; also when the line is missing or the value unknown) prints the analyzer's waveform page first and the report table pages after it; `TABLE_FIRST` prints the table pages first. It applies to 打印, 保存PDF, AutoPrint and the report CLIs. Code: `PrintPlugin\ReportPageOrder.cs` → `PrintForm.ReportPagesFirst`, in both analyzers. Details in each analyzer's CLAUDE.md.

**Printer box (2026-11-02, both print forms):** 打印机 in the button bar chooses the printer for 打印 / AutoPrint (`PrintPlugin\PrinterChoice.cs` → `PrintForm.PrinterName`); the Windows default printer is never changed. The choice is remembered per Windows user (`%LOCALAPPDATA%\BSP\HyperQ\PrintPlugin\printer.txt`, shared by both analyzers); a printer no longer installed falls back to the default. 保存PDF uses no printer (see **保存PDF written directly** below). Details in each analyzer's CLAUDE.md.

**保存PDF written directly (2026-12-02, both analyzers):** 保存PDF, and the report CLIs' PDF, no longer go through the "Microsoft Print to PDF" spooler and then wait for the file. `PrintForm.Execute(continuation, pdfPath)` runs the same job (summary page + report pages, in `PRINT_PAGE_ORDER`) into a `PreviewPrintController`, and `Printouts\PdfPageWriter.cs` (the same file in both exes, apart from the namespace; no library) draws each recorded page onto a white 200 DPI bitmap (the report pages' own resolution) and writes one lossless Flate RGB image per page into the PDF, page size from the job. The file exists when `Execute` returns, so the plugins' `WaitForFile` polling is gone. The page settings still come from Microsoft Print to PDF (A4) when it is installed, else from the default printer (`PrintForm.CanSavePdf`, which the report CLIs check instead of requiring the PDF printer); nothing is sent to either. The PDF is image-only (no selectable text), as the report pages already were. 打印 and AutoPrint are unchanged. Built (Stress and Rest Debug x64); not yet run.

**同时保存Excel (2026-11-23, both print forms):** a check box left of 关闭 in the button bar. When it is ticked, 保存PDF also copies the report's Excel file (written to the report folder as always) next to the PDF, under the PDF's name with `.xlsx`, overwriting a file of that name; the message after saving lists both paths, and a failed copy gets its own warning (the PDF stays). The choice is remembered per Windows user (`%LOCALAPPDATA%\BSP\HyperQ\PrintPlugin\save_excel.txt`, shared by both analyzers; off by default). `PrintPlugin\ExcelCopyChoice.cs`, the same file in both plugins; the WH forms inherit it. 打印, AutoPrint and the report CLIs are not affected. Built (Debug x64); not yet run.

**Report folder (2026-11-02, both analyzers):** `REPORT_DIRECTORY` in `Config\bsp.properties` (设置 → 显示与打印 → 报告保存位置) is the folder for the print form's Excel report; a full path or one relative to the exe folder. Missing or empty = `..\reports`, as before. `PrintPlugin\ReportDirectory.cs`. The field has a 浏览… button (folder picker; `PropertyKind.Folder` in `UI\Dialogs\PropertySettings.cs`, the same file in both analyzers), which writes the chosen folder's full path; the box can still be typed into or cleared. The report CLIs are not affected. Details in each analyzer's CLAUDE.md.

Comments: in each analyzer's `bsp.properties`, a line starting with `#` is a comment. It is ignored when the file is read and kept when 设置 saves a setting (since 2026-10-30; older Rest builds could overwrite a comment that mentioned a key). A `#` after a value belongs to the value. Details in each analyzer's CLAUDE.md. Both `runtime\Config\bsp.properties` templates explain every key in Chinese comments and list the optional keys as commented-out lines (both: `USER_DB_PATH`, `MIN_DISK_SPACE_MB`, `MIN_RAM_SPACE_MB`, `REPORT_DIRECTORY`; Rest also `HQ_BORDERLINE`, `USE_CUSTOM_ICMI`). `LONG_DATE_FORMAT` and `HQ_MIN_VALID_LEADS` are marked unused.

**设置 dialog covers bsp.properties (2026-11-01, both analyzers):** `SettingsWin` is now tabbed: 分析参数 (its original fields, plus Rest's `HQ_BORDERLINE`, `USE_CUSTOM_ICMI`, `HQ_MAX_PEAK_RATIO`), 显示与打印 (colour curves, Stress graph markers and 显著下降 ratio, `PRINT_PAGES`, `PRINT_PAGE_ORDER`, `REPORT_FORMAT`, `REPORT_TEMPLATE`), 数据与连接 (`FILES_DIRECTORY` read-only because the launcher sets it, `HOSPITAL_NAME`, `ENS_CONNECTION_STRING` as server/port/database/user/password, `USER_DB_PATH`) and 系统 (`SETTING_PASSWORD`, `MIN_DISK_SPACE_MB` / `MIN_RAM_SPACE_MB`).

**Always Chinese (2026-11-05, both analyzers):** the interface is always Chinese and offers no switch. `BSPAppSettings.GetLanguage()` returns `cn`, so a `LANGUAGE` line in `bsp.properties` or an old `language` app setting is ignored; the line is gone from both `runtime` templates and is in `SettingsWin.HiddenKeys`, so an old file's line isn't shown. Stress's 帮助 → 切换语言 is hidden (`AppType.CanSwitchLanguage` is false, and the menu closes up), and 设置 → 系统 no longer has 界面语言. Rest's 帮助 had no such button. The four CLIs use `-lang`, else `cn`. The GUI's `en` / `cn` start argument still works, for service. This replaces the language order described under "Analyzer settings in one place" and in each analyzer's CLAUDE.md.
- **Code:** `UI\Dialogs\PropertySettings.cs` (the same file in both, apart from the namespace) builds the pages from a table in `SettingsWin.DescribedFields()` (key, caption, editor kind, range, hint, the default the program uses without the key, the template comment, restart needed). The original fields keep their `UpdateSettingParam` code and are placed on 分析参数 with `AddRow`.
- **Kept consistent:** any key of the file that is neither one of the form's own, nor described, nor hidden (`LICENSE`, `PASSWORD`, `USERNAME`, `LONG_DATE_FORMAT`, `PDF_DIRECTORY`) appears on an extra 其他设置 tab as plain text with the comment above it as its hint. Add new keys to `DescribedFields` to give them a proper editor.
- **Old files:** a key the file lacks shows the value the program uses meanwhile, and a notice above the tabs says how many are missing. 确定 appends them with their template comment (`AddWhenMissing`; keys the template leaves commented out, such as `HQ_BORDERLINE` or `USER_DB_PATH`, are appended only when changed). Values are written only when they differ from what was shown; comments and other lines stay. Settings read once per run (language, the database, graph markers, hospital name, user.db, disk/RAM) bring a 重新启动程序后生效 note.
- **Not shown, as before:** Rest's 最少阳性导联数 stays hidden (the shipped `SettingsWin.resx` sets it invisible). Rest's 一级关注阈值 is shown since 2026-11-25 (below).
- **Verified** with both Debug GUIs and copies of the test configs: all tabs drawn; 确定 on a file from before the new keys appended exactly the missing standard keys with comments and the edited 医院名称, leaving every existing line unchanged; an unknown key showed on 其他设置.

**一级关注导联阈值 in 设置 (2026-11-25, Rest):** 设置 → 分析参数 now shows `HQ_RAZ_THRESHOLD` as 一级关注导联阈值 (between QRS间期 最大值 and 二级关注下限; hint: HFMI 大于等于此值的导联为一级关注（阳性导联）). It is a described field (`PropertyKind.Decimal`, 0–100, default 8, in 恢复默认), no longer the hidden designer box, so it saves through `BSPAppSettings.SaveProperty` (comments kept, `Setting changed:` logged). 确定 refuses 二级关注下限 ≥ 一级关注导联阈值 with a message naming both values (`SettingsWin.validateConcernBounds`, via the new `PropertySettings.TryNumber`, copied to Stress to keep the file identical). Everything that classifies leads already read `BSPAppSettings.HQ_RAZThreshold`: `HQHandler` (lead status and positive-lead count, through the age curve `GetNewThreshold`, which equals the setting above about age 2), `LeadConcerns` (检查结果 line, print form 一级/二级关注, 心肌缺血程度), and both CLIs. One hard-coded 8 was fixed: the report templates caption the rows "（高频形态指数≥8%）" / "(高频形态指数5～8%)", and `RestExcelReportExporter.WriteConcernRange` now writes the values in use. The `SMALL_RAZ_THREASHOLD = 8` constants in `PrintPlugin\bspFileFormat\HyperQTestRest.cs` / `HyperQTest_1.cs` are dead code. Stress needs nothing (its thresholds `HQ_ABS_REDUCTION` / `HQ_REL_REDUCTION` are already on 分析参数). Details in Rest's CLAUDE.md.

**一级关注阈值随年龄调整 (2026-11-26, Rest):** `HQ_AGE_THRESHOLD` in Rest's `bsp.properties` (设置 → 分析参数, check box 一级关注阈值随年龄调整, **on by default**; also when the line is missing) brings back the original analyzer's age-dependent 一级关注 threshold, which was switched off on 2026-08-16 by hard-coding the curve's centre age to 1 in `HQHandler.GetNewThreshold`. The curve is `max(F221 - (F221 - HQ_RAZ_THRESHOLD) / (1 + e^(F222 · (F220 - age))), HQ_RAZ_THRESHOLD)` with the Rest engine table's F220 = 50 years, F221 = 15, F222 = 10 (the same curve the engine's own `GetDiag` uses), so in practice 15 up to 49 years, 11.5 at 50 and `HQ_RAZ_THRESHOLD` (8) from 51; an unknown age counts as old. `HQ_BORDERLINE` (5) stays fixed, so a young patient's 二级关注 is 5–15. Code: `Rest\HyperQAnalysisRest\LeadThreshold.cs` (`Primary`, `LeadStatus`; linked into the analysis CLI), used by `HQHandler` (lead status, positive-lead count, HF curve colour), `LeadConcerns` (检查结果 line, print form 一级 / 二级关注, 心肌缺血程度) and `RestExcelReportExporter.WriteConcernRange` (captions ≥15% / 5～15% for a young patient). Off (`0`) gives exactly the behaviour from 2026-08-16 on. The runtime template has the line `HQ_AGE_THRESHOLD 1`. **Mirrored in the engine ports** (same day): `HyperqAnalyze` (`RestGenerator.NewThreshold`, `Config.RestAgeThreshold`, default on, `--set HQ_AGE_THRESHOLD=0` for the fixed threshold; `Compare-WithOriginal.ps1`'s `Site` configuration passes the analyzer's value), the Python port (`config.REST_AGE_THRESHOLD`, `pyhq.bsp.rest.new_threshold(age_threshold=)`; `pyhq.bsp.generate`, which regenerates reference `_bsp` files written with it off, defaults to off unless `inp.params` has `HQ_AGE_THRESHOLD`) and HyperQWeb's Go port (`Settings.RestAgeThreshold`, read from `HQ_AGE_THRESHOLD` in `engines\rest\Config\bsp.properties`, `Set("HQ_AGE_THRESHOLD", …)`). The setting is not part of `RestTestHistory`, so the `_bsp` does not record which mode it was analysed with. Built (Rest Debug x64, HyperqEngine Release x64, HyperQWeb `go build`, `go test ./internal/hqengine`); no recording analysed, `Compare-WithOriginal.ps1` not run.
- **共识标准 step (2026-12-03):** with the switch on, the threshold is now a plain step, F221 (15) below F220 (50) years and `HQ_RAZ_THRESHOLD` (8) from 50 on (never below `HQ_RAZ_THRESHOLD`), as the 共识标准 says; the curve above gave 11.5 at exactly 50 and differed from the step by under 0.001 at 49 and 51. Off is unchanged (the curve centred at 1 year). Changed in `LeadThreshold` (`AgeStep`) and mirrored in `HyperqAnalyze` (`RestGenerator.NewThreshold`), the Python port (`pyhq.bsp.rest.new_threshold`) and HyperQWeb's Go port (`newThreshold`). The engine's own `GetICMIDiagnosis` (`Icmi.GetDiag`) still uses the curve; Rest's summary is corrected by `HQHandler`'s positive-lead count, which follows the step. The print form explains the standard on hover (Rest CLAUDE.md). Built (Rest Debug/Release x64, HyperqEngine Debug/Release x64, HyperQWeb `go build`, `go test ./internal/hqengine`); no recording analysed.
- **Off by default (2026-12-03):** at the user's request the switch now defaults to **off** (企业标准, `HQ_RAZ_THRESHOLD` for every age), also when the line is missing: `BSPAppSettings` (default and reset), 设置 (default, 恢复默认, the hint and the template comment rewritten for 共识标准 / 企业标准), `Rest\runtime\Config\bsp.properties` (`HQ_AGE_THRESHOLD 0`), `HyperqAnalyze` (`RestAgeThreshold = false`; `--set HQ_AGE_THRESHOLD=1` for the age rule), the Python port (`REST_AGE_THRESHOLD` / `HQ_AGE_THRESHOLD` False) and HyperQWeb (`RestAgeThreshold: false`, `engines\rest\Config\bsp.properties` `HQ_AGE_THRESHOLD 0`). A site whose `bsp.properties` already has `HQ_AGE_THRESHOLD 1` keeps the age rule until it is unticked. Built and Go-tested as above.

**Rest HR trend in the `_bsp` (2026-11-29):** a Rest `_bsp` now carries `<HRTrends><HRTrend>` like a Stress one, right after `RestHQDatas` (`NumOfSamples` = blocks + 1, `ValData` / `NoisyData` = one heart rate per 10 s block, NaN where the block had none, capacity 360). `HRHandler` always built it during the analysis; `StoreTests.Save` / `Load` now write and read it (`TestManager` passes it through every save, so reopening, history appends and `UpdatePatientData` keep it), and `TestManager.Load` puts it back into `HRHandler`. The test's heart rate is `HRHandler.GetAverageHR()`: the mean of the blocks' `ValData`, NaN and values outside 30–230 bpm left out. It is the main window's 心率 (and so the printed summary page's) and the print form's 静息心率, also for a reopened test and in the report CLI; before, both fell back to ENS `heart_rate` or the print form's `reports\heart_rate.txt` cache for a reopened test, and they still do for a `_bsp` written earlier (no trend). Older builds and the launcher / HyperQBatch / HyperQWeb `_bsp` readers skip the element. **Mirrored in the engine ports** so the comparison stays byte-identical: `HyperqAnalyze` (`RestGenerator`, `Analyzer.Rest`), the Python port (`pyhq.bsp.rest`, `fields.REST_FIELDS`, `analyze.py`; reference `_bsp` files from before have no HRTrend) and HyperQWeb's Go port (`generateRest`, `analyzeRest`). HyperQWeb's own result page still takes the rest heart rate from its ENS cache. Built (Rest Debug x64, HyperqEngine Release x64, HyperQWeb `go build`, `go test ./internal/hqengine`); no recording analysed, `Compare-WithOriginal.ps1` not run.

**Startup free-space check in both analyzers (2026-11-02):** `MIN_DISK_SPACE_MB` / `MIN_RAM_SPACE_MB` in `bsp.properties` (设置 → 系统) now default to 200 / 20 MB (were 2 / 2 in Rest). Stress, which had no such check, got Rest's: `Program.CheckFreeSpace` after `LauncherGate`; below either value it shows 硬盘空间不足 / 内存不足 and exits (with `-h` only the log). Both templates list the keys commented out.

**Analyzer settings in one place (2026-10-31):** `LANGUAGE`, `HOSPITAL_NAME` and Stress's `HQ_SIGNIFICANT_REDUCTION` / `HQ_PLOT_INDICATORS` moved from the exe config into `bsp.properties`. The old app settings are still read as a fallback. The exe config now holds only `applicationType`, `ensMockVisitInfo`, logging and the runtime element. Details in each analyzer's CLAUDE.md.

## Upload Agent (`upload-agent/`, moved from `CloudHyperQAnalysis` on 2026-12-07)

A standalone Go module (`github.com/neilzhao1978/HyperQDesktop/upload-agent`, Go 1.26+, pure Go SQLite via `modernc.org/sqlite`, no cgo) built as a Windows service (`HyperQUploadAgent`) with an embedded local web UI (`127.0.0.1:9001`, English and Chinese). It watches up to two clinic folders for recording XMLs and source PDFs saved today, waits until file size and mtime are stable for 10 s, dedupes by name + SHA-256 in `agent.db`, zips each XML with referenced `.ful` files, and uploads to `CloudHyperQAnalysis` (`/api/jobs` `type=AUTO` and `/api/pdfs`). Keep its file-name regex, waveform-reference rules, and size limits in step with `CloudHyperQAnalysis` (`ExamMetadataParser`, `RecordingInspector`, `ZipExtractor`).
- **Build & test:** `cd upload-agent && go test ./...`, `GOOS=windows GOARCH=amd64 go vet ./...`, `pwsh -NoProfile -File installer/test-common.ps1`, and `./installer/build-package.ps1` (outputs `upload-agent/dist/HyperQUploadAgent-<version>-windows-x64.zip`). `tools\New-HyperQPackage.ps1` runs `build-package.ps1` and packs the extracted installer + guides into `HyperBio HyperQ Analyzer\upload-agent\`.
- **Docs:** `upload-agent/README.md`, `upload-agent/docs/upload-agent-guide.md`, `upload-agent/docs/HyperQ客户端安装手册.docx`.

## Analysis Agent (`analysis-agent/`, added 2026-12-07)

A standalone Go module (`github.com/neilzhao1978/HyperQDesktop/analysis-agent`, pure Go SQLite via `modernc.org/sqlite`, no cgo) built as a Windows service (`HyperQAnalysisAgent`) with an embedded **read-only** configuration and status web UI (`127.0.0.1:9002`, English and Chinese). It dynamically reads `BspUniform1.exe.config` (`FilePath`, `StressDataPath`, `RestDataPath`, `PdfFilesPath`, `HyperQPath`, `HyperQRestPath`, `NewUI`), watches the configured folders for recordings missing `_bsp` / `.xlsx` / `.pdf`, and runs `HyperQAnalysis(Rest)Cli.exe` followed by `HyperQReport(Rest)Cli.exe` in the background. Both `License.dll` (`LicenseUserHive.cs` in Stress and Rest) and `analysis-agent/internal/license` resolve the desktop user's `HKEY_USERS\<SID>` hive when running under `LocalSystem`, so the service and the desktop Stress/Rest GUIs share the exact same soft-license counter and `AnalyzedRecordings` charged-once ledger.
- **Build & test:** `cd analysis-agent && go test ./...`, `GOOS=windows GOARCH=amd64 go vet ./...`, `pwsh -NoProfile -File installer/test-common.ps1`, and `./installer/build-package.ps1` (outputs `analysis-agent/dist/HyperQAnalysisAgent-<version>-windows-x64.zip`). `tools\New-HyperQPackage.ps1` runs `build-package.ps1` and packs the extracted installer into `HyperBio HyperQ Analyzer\analysis-agent\`.
