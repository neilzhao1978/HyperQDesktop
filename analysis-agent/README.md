# HyperQ Analysis Agent

A Windows service (`HyperQAnalysisAgent`) that automatically analyzes new ECG recordings and generates Excel/PDF reports in the background using the settings from **BspUniform** (`BspUniform1.exe.config`).

- **Read-only configuration & status UI**: `http://127.0.0.1:9002/` (English and Simplified Chinese, loopback-only by default). All folder and analyzer paths are read live from `BspUniform1.exe.config`; changes saved in `BspUniform1`'s **设置** dialog take effect automatically.
- **Background CLI pipeline**:
  1. Watches `StressDataPath` and `RestDataPath` (defaulting to `FilePath`) from `BspUniform1.exe.config`.
  2. Calls `HyperQAnalysisCli.exe` (Stress) or `HyperQAnalysisRestCli.exe` (Rest) to generate `<name>_bsp` beside the XML recording.
  3. Calls `HyperQReportCli.exe` (Stress) or `HyperQReportRestCli.exe` (Rest) to generate `<name>-S|R.xlsx` and `<name>-S|R.pdf` into `PdfFilesPath` (or beside `<name>_bsp` when `PdfFilesPath` is unset).
- **Shared license**: shares the exact same desktop Stress/Rest soft license counter and `AnalyzedRecordings` charged-once ledger (`HKCU` / `HKEY_USERS\<User-SID>` under `LocalSystem`).
- **Data folder**: `C:\ProgramData\HyperQAnalysisAgent` (`agent.db` SQLite history, `agent.log`).

## Build & Test

```powershell
cd analysis-agent
go test ./...
$env:GOOS='windows'; $env:GOARCH='amd64'; go vet ./...
pwsh -NoProfile -File installer/test-common.ps1
./installer/build-package.ps1
```
