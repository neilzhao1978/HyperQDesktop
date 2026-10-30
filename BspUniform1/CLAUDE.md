# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A Chinese-language medical WinForms application ("BspUniform1" / HyperQ) for ECG data acquisition, high-frequency QRS (HyperQ) analysis, and report generation, targeting .NET Framework 4.8 / x86. UI strings, comments, and the user-facing changelog are in Simplified Chinese.

## Build and test

```
dotnet restore BspUniform1.sln
dotnet build BspUniform1.sln -c Debug -p:Platform=x86
dotnet build BspUniform1.sln -c Release -p:Platform=x86
dotnet test BspUniform1Tests/BspUniform1Tests.csproj
dotnet test BspUniform1Tests/BspUniform1Tests.csproj --filter "FullyQualifiedName~TestMethodName"   # single test
```

Tests are MSTest (`[TestClass]`/`[TestMethod]`) in `BspUniform1Tests/`.

**Out-of-repo dependencies:** building the full solution requires sibling directories next to the repo root — `..\HyperQ\HyperQAnalysis\HyperQAnalysis.csproj` is a direct project reference from both the solution and `BspUniform1.csproj`. The main project also references a prebuilt `Persistence.dll` via hint path `BspUniform1\bin\Debug\net48\stresslib\Persistence.dll`. If these are missing, individual projects (e.g. the test project's dependencies) may still build, but the solution will not.

## Solution layout

- `BspUniform1/` — the main WinForms app. **Root-level `.cs`/`.resx` files (MainForm.cs, Setting.cs, etc. in the repo root) are legacy copies; always edit the versions under `BspUniform1/` when both exist.**
- `BspUniform1Tests/` — MSTest project referencing the main app.
- `ECGViewer/`, `ECGConversion/`, `RamerDouglasPeuckerNetV2/` — libraries referenced by the main app (ECG display, format conversion, waveform simplification).
- `EcgDongshengWinForms/` (project name **DongshengHisConnector**) — standalone WinForms exe implementing the Dongsheng physical-exam HIS/PACS interface: reads worklist/result views over SQL Server or MySQL (`Repositories/`), syncs status and uploads PDF reports (`Services/`), configured via `appsettings.json`. Interface spec and SQL view scripts are in `EcgDongshengWinForms/DongshengHisConnector/`. This project uses modern C# (`Nullable`, `ImplicitUsings`); the rest of the codebase does not.
- `LicenseServer/`, `HrOutput/`, `dataMasker/` — auxiliary tools (license management, HR text output, data masking/upload).
- `HyperQBatch/` (2026-10-29) — standalone WinForms exe (net48, AnyCPU), copied next to `BspUniform1.exe` (see below): batch analysis and reports for a data folder. It scans the XMLs (stress/rest by the analyzers' header probe, `_vis.xml` and launcher `new_*` copies skipped), runs `HyperQAnalysisCli` / `HyperQAnalysisRestCli` for recordings without a `_bsp` (written next to the XML, then copied to the chosen output folder), and optionally `HyperQReportCli` / `HyperQReportRestCli -out` for xlsx + PDF, N workers at once. It references none of the analyzers: it finds their CLIs in `.\stresslib` / `.\restlib` (else `..\Analyzer *\bin`, the older `System\HyperQBatch\` layout's `..\stresslib`, or a dev checkout's `bin\x86\Release`), and the data folder in `BspUniform1.exe.config`. Each worker slot gets its own native-engine folder (`HYPERQ(REST)CLI_ENGINE_DIR` for analysis, the working folder for reports), because two engines sharing one log can crash. Settings per user in `%LOCALAPPDATA%\BSP\HyperQBatch\settings.xml`; log `Logs\HyperQBatch.<date>.log`. Not started from the launcher.
- **Helper tools next to the launcher (2026-10-29):** `HyperQBatch`, `StressExamSplitter`, `PdfMerger` and `EcgDataMasker` import `CopyToLauncher.targets`, which copies each exe and `.exe.config` into `BspUniform1\bin\x86\<Config>\net48\` after every build, so the package ships them flat in `System\`. PdfMerger needs PdfSharp 1.50 but the launcher folder holds the Stress code's PdfSharp 1.32, so PdfSharp 1.50 goes into `PdfMergerLib\` and `PdfMerger\App.config` points to it with a `codeBase`. Each tool has its own icon (`<Tool>\<Tool>.ico`, also the window icon), drawn by `tools\New-ToolIcons.ps1`; rerun it after changing a design.
- `EcgDataMasker/` (2026-10-29) — standalone WinForms exe (net48, AnyCPU, title 心电数据脱敏), copied next to `BspUniform1.exe` with `DataMaskerLib\` (its PdfSharp 1.50, same arrangement as PdfMerger). Not to be confused with `dataMasker/`, the old SE-1515 uploader. It writes masked copies of Edan SE-1515 exports to an output folder, and the originals are never changed; or, with 直接替换原文件 (off by default, not remembered, confirmed with a warning), each file is replaced by its masked copy under the masked name in its own folder: the copy is written beside it first, so a failure leaves the original as it was.
  - **Fields** (`MaskField`, check boxes): 姓名, 患者ID, 检查编号, 出生日期, 年龄, 性别, 身高体重, 检查日期, 医院名称, 医生姓名, 设备序列号. Identity is on by default; age, sex, height/weight and the exam date are off because the analysis needs them. Name becomes prefix + number (`受检者001`), IDs become random digits of the same length, dates move by one random 1–5-year shift; all of it is consistent per patient within one run (`MaskSession`) and never saved.
  - **XML** (`EcgXmlMasker`): line by line, so the layout stays byte for byte except the values; waveform lines (> 20 000 chars, one `<digits>` per lead) pass through untouched. Values are placed by element path (`subjectDemographicPerson/name`, `trialSubject/id@extension`, `timepointEvent/code@code`, every `root="1.<patient id>.<yyyyMMdd>.<HHmmss>"`, `low`/`high`/`head@value`, ...), then any leftover original name/ID/exam id in a short line is replaced too, and with 性别 the protocol's `男(50-100)`. Output file names (XML and PDF) are masked with the values of every patient in the run (name, ID, exam id; dates shifted, age/sex dropped when ticked), and an Edan-style name `<name>-yyyyMMdd-HHmmss...` whose patient is unknown gets its first part replaced; the final check also searches the output file name. A name in a file name that matches no known value and no Edan pattern cannot be recognised. A masked stress XML analyses to the same result as the original (verified with the CLI).
  - **PDF** (`PdfReportMasker`, `PdfTextRuns`): real removal, not boxes. Each text run (`Tj`/`TJ`) is decoded through its font's ToUnicode CMap; matched values are taken out of the string operand, a replacement (masked ID, shifted date, the fake name) is written into the run when the embedded subset font has its glyphs and it fits before the next text. Removed glyphs are made up for with a TJ number (a Tj becomes a TJ), so the following text keeps its place. Otherwise (usually the fake name: the subset lacks `受检者`) the value is removed and the replacement drawn on top at the same baseline and size with XGraphics, set smaller (down to 60 %) to fit before the next text, in an installed font that has all its characters (`FontFinder`: the report's own family, then SimHei, DengXian, ...). PdfSharp 1.50 cannot embed `.ttc` collections (Microsoft YaHei, SimSun), so on Chinese Windows that is SimHei; with no such font (this dev PC) the name is only removed and the row says so. Values come from the run's XMLs, plus the report's own `ID:` header line for a report without its XML. Form XObjects are included; Info and XMP metadata are cleared. Limitation: the embedded font subsets (and their ToUnicode maps) still contain the glyphs of removed characters, though not their order.
  - **Check:** after writing, every output is read back and searched for the original values of the chosen fields; a hit marks the row 请检查. The log (`Logs\EcgDataMasker.<date>.log`) names files only by number and never holds patient values. Settings in `%LOCALAPPDATA%\BSP\EcgDataMasker\settings.xml`.
- `HyperQStressEngine/`, `HyperQAnalysisRestEngine/` — resources/sources related to the analysis engines; the engines themselves build from the sibling `..\HyperQ` repo.

## Architecture

- **Process orchestration:** the main app is a launcher/hub. It starts and monitors external executables via `Process.Start`: `HyperQAnalysis` (stress analysis engine), `HyperQAnalysisRest` (rest analysis), the Edan `ECG Workstation` acquisition software, and `DongshengHisConnector.exe` (path configured in `Setting.cs`). `Program.getProccessNum` guards against duplicate instances and blocks exit while child processes run.
- **Startup flow:** `Program.Main` → `LoginForm` (users stored in SQLite `user.db`) → either `MainForm` (classic UI) or `MDIParent1` MDI shell, chosen by the `NewUI` app setting.
- **UI variants:** the `UiType` app setting (`Changsha` or `Xiangxi`) switches product branding, About-box info, and the default ECG mode — Changsha = stress ECG, Xiangxi = rest ECG (`Program.GetConfiguredEcgType`).
- **Data stores:** PostgreSQL via Npgsql (`BspUniform1/DbTools/NpgSqlDataContext.cs`) for test data; SQLite for local users; the app tolerates a missing database (`Program.hasDb`).
- **Medicine list (2026-10-29):** table `medicine(id, 药品名称, 拼音首字母)` in `user.db`, created with a default list at startup (`MedicineCatalog.EnsureTable`) and edited in 设置 → 药品管理 (`MedicineEditor`). `PinyinInitials` derives the initials from Windows' zh-CN (pinyin) sort order, no dictionary. The two analyzers' print plugins read the table read-only for their 48小时内用药 dropdown, so keep its name and columns stable.
- **Suggestion list (2026-10-29):** table `suggestion(ID, TYPE, DESCRIPTION, TEST_TYPE, SORT_ORDER)` in `user.db`, `TEST_TYPE` being `STRESS` or `REST`. It replaces the analyzers' `TemplatesSdiagnosis.xlsx` / `Rdiagnosis.xlsx` for the print window's 显示建议>> list. `SuggestionCatalog.EnsureTable` creates it at startup and fills it from those Excel files next to the configured analyzers (NPOI), else from the shipped lists in the code; 设置 → 建议管理 (`SuggestionEditor`) edits it, with 上移/下移 for `SORT_ORDER`. The print plugins read it read-only, so keep its name and columns stable.
- **Settings dialog (2026-10-29):** `Setting.Designer.cs` builds a left navigation (程序路径 / 数据与报告 / 界面 / 数据管理) over one page per topic. Path boxes are editable, with 浏览… and a status line (`Setting.UpdatePathHint`: resolved through `Util.ResolveAppPath`, green when the file or folder exists, red when not). 数据管理 opens `UserEditor`, `MedicineEditor` and `SuggestionEditor`. The control names `Setting.cs` loads and saves are unchanged.
- **File format:** `BspUniform1/bspFileFormat/` defines the proprietary HyperQ test file classes (stress and rest variants) with encryption via `StringCipher`.
- **Reports:** Excel templates and HTML-to-PDF templates are embedded resources under `BspUniform1/Resources/` (`printTemplate*.xlsx`, `pageTemplateToPdf*.html`), rendered with ClosedXML/NPOI/GemBox and iText7-pdfhtml/SelectPdf. `_rest` suffixed templates are the rest-ECG variants.
- **Signal processing:** `BspUniform1/WaveTools/` (trend detection, dent-area calculation) plus MathNet.Numerics and alglib.

## Conventions

- Follow existing C# style: four-space indent, braces on their own lines, PascalCase types/members, camelCase locals. Keep designer-generated code in `.Designer.cs` files and user-facing strings in `.resx`/resources. Avoid broad refactors when fixing isolated behavior.
- `BspUniform1/Resources/AddedFeatures.txt` (embedded resource) is the user-facing feature changelog, dated and in Chinese — append an entry when adding user-visible features.
- Commit messages are short and imperative (e.g. "Add HIS connector and PDF settings").
- Do not commit real credentials, license keys, patient data, or machine-specific paths. Treat `user.db` and app config files as sensitive unless intentionally updating a sample.
- The Java backend MySQL database is `hyperq_back` at `wh.hyperq.xyz:3306` (user `root`); never store its password in the repo.

See [AGENTS.md](AGENTS.md) for additional repository guidelines (this file summarizes and extends it).
