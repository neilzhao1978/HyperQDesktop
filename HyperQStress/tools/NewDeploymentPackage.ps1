[CmdletBinding()]
param(
    [string]$OutputDirectory,
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
if (-not $OutputDirectory) {
    $OutputDirectory = Join-Path $repoRoot 'bin\deployment'
}
$OutputDirectory = [IO.Path]::GetFullPath($OutputDirectory)
$buildDirectory = Join-Path $repoRoot 'bin\x86\Release\net48'

if (-not $SkipBuild) {
    $msbuild = Join-Path ${env:ProgramFiles} 'Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe'
    if (-not (Test-Path -LiteralPath $msbuild)) {
        $msbuild = (Get-Command MSBuild.exe -ErrorAction Stop).Source
    }
    & $msbuild (Join-Path $repoRoot 'HyperQAnalysis.sln') -restore -t:Rebuild -p:Configuration=Release -p:Platform=x86 -v:minimal -nologo
    if ($LASTEXITCODE -ne 0) { throw 'Release/x86 build failed.' }
}

$packageName = 'HyperQAnalysis-' + [DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss') + '-win-x86'
$packageDirectory = Join-Path $OutputDirectory $packageName
if (Test-Path -LiteralPath $packageDirectory) { throw "Package already exists: $packageDirectory" }
$null = New-Item -ItemType Directory -Path $packageDirectory -Force

# Seed from the tracked runtime, never from local Config/reports/log folders.
Get-ChildItem -LiteralPath (Join-Path $repoRoot 'runtime') -Force | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination $packageDirectory -Recurse -Force
}
$packageBin = Join-Path $packageDirectory 'net48'
# The shared build output contains the managed projects and their binary references.
# Only deployment binaries/configuration are selected; PDBs and local tools stay out.
Get-ChildItem -LiteralPath $buildDirectory -File | Where-Object {
    $_.Extension -eq '.dll' -or
    $_.Name -in @('HyperQAnalysis.exe', 'HyperQAnalysisCli.exe', 'HyperQReportCli.exe') -or
    $_.Name -match '\.(exe|dll)\.config$'
} | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination $packageBin -Force
}

$required = @(
    'net48\HyperQAnalysis.exe', 'net48\HyperQAnalysis.exe.config',
    'net48\HyperQAnalysisCli.exe', 'net48\HyperQAnalysisCli.exe.config',
    'net48\HyperQReportCli.exe', 'net48\HyperQReportCli.exe.config',
    'net48\PrintPlugin.dll', 'net48\GUIUtils.dll',
    'net48\AlgorithmInterface.dll', 'net48\BSP_Engine_Algorithm.dll',
    'net48\hasp_windows_84934.dll', 'net48\x86\libSkiaSharp.dll',
    'net48\Resources\Resources.cn.lang', 'net48\Resources\Resources.en.lang',
    'net48\Templates\Sprint_template.xlsx', 'net48\Templates\Sdiagnosis.xlsx',
    'Config\bsp.properties', 'Help\HyperQ AN-S UserManual.pdf'
)
foreach ($relativePath in $required) {
    if (-not (Test-Path -LiteralPath (Join-Path $packageDirectory $relativePath))) {
        throw "Missing deployment file: $relativePath"
    }
}

$readme = @'
# HyperQ Stress deployment - Release/x86

This package contains the current Stress analyzer GUI, headless analysis CLI,
report/PDF CLI, matching print plugin, native engine, dependencies, Chinese and
English language files, report/advice templates, and the user manual.

## Install or upgrade

1. Stop the analyzer and any processes using its executables or DLLs.
2. Extract the entire package into a new application directory. Keep net48,
   Config, Help, and reports together; configuration is resolved relative to net48.
3. For an upgrade, migrate the server's Config/bsp.properties. Preserve the
   server's data paths, LANGUAGE, HOSPITAL_NAME, ENS connection and any custom
   report templates. Keep the packaged plain XML Resources/*.lang files;
   obsolete encrypted language files cannot be used.
4. The minimum/maximum marks on the lead graphs are HQ_PLOT_INDICATORS in
   Config/bsp.properties (1 = shown, the default); the GUI and the report CLI
   both read it there. An old server's language, ensHospitalName,
   significantReductionThr or showPlotIndicators exe-config value still applies
   while its bsp.properties has no line for it.
5. Point upload-agent/service commands at the new net48/HyperQReportCli.exe.
   Keep the executables and DLLs from this package together.

The application requires Windows and .NET Framework 4.8. PDF generation requires
the Windows "Microsoft Print to PDF" printer. The x86 application also runs on
64-bit Windows. Existing licensing and database connections remain applicable;
machine-specific licenses and database services are not installed by this ZIP.

## Commands (PowerShell, from this package directory)

GUI:
    & .\net48\HyperQAnalysis.exe

Analyze a recording or folder:
    & .\net48\HyperQAnalysisCli.exe -lang cn 'D:\recordings\test.xml'
    & .\net48\HyperQAnalysisCli.exe -parallel 2 -lang cn 'D:\recordings'

Generate Excel and PDF reports from a saved stress result:
    & .\net48\HyperQReportCli.exe -force -lang cn -out 'D:\reports' 'D:\recordings\test_bsp'

Use -lang en for English. Run either CLI with -help for its supported options.
The report CLI reads saved results without consuming another analysis test.

## Included report settings

Config/bsp.properties defaults to PRINT_PAGES 2: the summary and report pages.
Set PRINT_PAGES 1 for a summary-only PDF/printout; Excel export still works.
HQ_COLOR_CURVES controls curve coloring. The packaged language defaults to Chinese.
FILES_DIRECTORY is a template value; set it to the server's recording directory.

The internal product-key generator is distributed separately. This deployment
does not contain patient recordings, generated reports, local logs, or debug symbols.
manifest.json records the build and SHA-256 hash of every other packaged file.
'@
[IO.File]::WriteAllText((Join-Path $packageDirectory 'README.md'), $readme, [Text.UTF8Encoding]::new($false))

$revision = & git -C $repoRoot rev-parse HEAD
if ($LASTEXITCODE -ne 0) { throw 'Cannot read source revision.' }
$changes = & git -C $repoRoot status --porcelain
$files = @(Get-ChildItem -LiteralPath $packageDirectory -Recurse -File | Sort-Object FullName | ForEach-Object {
    [ordered]@{
        path = $_.FullName.Substring($packageDirectory.Length + 1).Replace('\', '/')
        bytes = $_.Length
        sha256 = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash
    }
})
$manifest = [ordered]@{
    package = $packageName
    configuration = 'Release'
    platform = 'x86'
    framework = '.NET Framework 4.8'
    builtAtUtc = [DateTime]::UtcNow.ToString('o')
    sourceRevision = $revision
    includesWorkingTreeChanges = [bool]$changes
    files = $files
}
[IO.File]::WriteAllText((Join-Path $packageDirectory 'manifest.json'), ($manifest | ConvertTo-Json -Depth 5), [Text.UTF8Encoding]::new($false))

Add-Type -AssemblyName System.IO.Compression.FileSystem
$archivePath = Join-Path $OutputDirectory ($packageName + '.zip')
[IO.Compression.ZipFile]::CreateFromDirectory($packageDirectory, $archivePath, [IO.Compression.CompressionLevel]::Optimal, $true)
$archiveHash = (Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash
[IO.File]::WriteAllText(($archivePath + '.sha256'), ($archiveHash + '  ' + [IO.Path]::GetFileName($archivePath) + [Environment]::NewLine), [Text.UTF8Encoding]::new($false))

[pscustomobject]@{
    PackageDirectory = $packageDirectory
    Archive = $archivePath
    Sha256 = $archiveHash
    FileCount = $files.Count + 1
    ArchiveBytes = (Get-Item -LiteralPath $archivePath).Length
}
