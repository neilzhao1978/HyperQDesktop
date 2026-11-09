<#
.SYNOPSIS
  Rebuilds only the Stress analyzer and copies it into an existing, unzipped package made by
  New-HyperQPackage.ps1, without rebuilding Rest or the launcher.

.DESCRIPTION
  Updates the two Stress exe folders of the package:
    HyperBio HyperQ Analyzer\Analyzer Stress\bin\   (the analyzer the user starts from its folder)
    HyperBio HyperQ Analyzer\System\stresslib\      (the copy the launcher starts)
  with the build output of HyperQStress\HyperQAnalysis.sln, and refreshes their Resources\ and
  Templates\ from the tracked HyperQStress\runtime\net48 template, as New-HyperQPackage does.
  Analyzer Stress\Help\ is refreshed from runtime\Help.

  Not touched: Analyzer Stress\Config\ (bsp.properties may hold site settings), reports\, the
  log folders, Analyzer Rest\ and the launcher in System\.

  System\ itself also holds copies of the Stress assemblies (HyperQAnalysis.exe, GUIUtils.dll,
  ...) that the launcher loads in-process for batch analysis. The full package takes those from
  the launcher's own build, which is compiled against them, so they are left alone by default.
  -IncludeSystem overwrites them with this Stress build as well; only use it when the Stress
  change must reach the launcher's in-process analysis and changes no API the launcher uses
  (otherwise rebuild the whole package with New-HyperQPackage.ps1).

  Files are only added or overwritten, never deleted, and .pdb files are skipped. Afterwards the
  same clean-up as the full package runs on the updated folders (arm64\ x64\, *.dylib, library
  .xml docs, replaced templates), and the Stress files the package requires are checked.

.PARAMETER Package
  The unzipped package: the "HyperBio HyperQ Analyzer" folder, or the folder that contains it
  (package\HyperQ-<timestamp>-<Config>-x86). Default: the newest package folder under package\.

.EXAMPLE
  .\tools\Update-HyperQPackageStress.ps1
  .\tools\Update-HyperQPackageStress.ps1 -Package 'D:\Deploy\HyperQ-20261108-221231-Release-x86' -Zip
  .\tools\Update-HyperQPackageStress.ps1 -SkipBuild -IncludeSystem
#>
[CmdletBinding()]
param(
    [string]$Package,
    [ValidateSet('Release', 'Debug')]
    [string]$Configuration = 'Release',
    [switch]$SkipBuild,
    [switch]$IncludeSystem,
    [switch]$Zip
)

$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$stressRoot = Join-Path $root 'HyperQStress'
$stressBin = Join-Path $stressRoot "bin\x86\$Configuration\net48"
$suiteName = 'HyperBio HyperQ Analyzer'

# --- Find the package -------------------------------------------------------------------
if (-not $Package) {
    $packageDir = Join-Path $root 'package'
    $latest = Get-ChildItem -LiteralPath $packageDir -Directory -ErrorAction SilentlyContinue |
        Where-Object { Test-Path -LiteralPath (Join-Path $_.FullName $suiteName) } |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not $latest) { throw "No unzipped package found under $packageDir; pass -Package <folder>." }
    $Package = $latest.FullName
}
$Package = [IO.Path]::GetFullPath($Package)
if (Test-Path -LiteralPath (Join-Path $Package $suiteName)) {
    $suite = Join-Path $Package $suiteName
} elseif (Test-Path -LiteralPath (Join-Path $Package 'Analyzer Stress')) {
    $suite = $Package
} else {
    throw "Not an unzipped HyperQ package (no '$suiteName' or 'Analyzer Stress' folder): $Package"
}
$stressTarget = Join-Path $suite 'Analyzer Stress'
$system = Join-Path $suite 'System'
$targets = @((Join-Path $stressTarget 'bin'), (Join-Path $system 'stresslib'))
foreach ($t in $targets) {
    if (-not (Test-Path -LiteralPath $t)) { throw "Package folder not found: $t" }
}
Write-Host "Package: $suite"

# --- Nothing may run from the package while its files are replaced ------------------------
$running = @(Get-Process -ErrorAction SilentlyContinue | Where-Object {
    try { $_.Path -and $_.Path.StartsWith($suite, [StringComparison]::OrdinalIgnoreCase) } catch { $false } })
if ($running.Count) {
    throw "Close these programs first, they run from the package:`n  " + (($running | ForEach-Object { "$($_.ProcessName) ($($_.Id))" }) -join "`n  ")
}

# --- Build Stress only ------------------------------------------------------------------
if (-not $SkipBuild) {
    $msbuild = Join-Path ${env:ProgramFiles} 'Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe'
    if (-not (Test-Path -LiteralPath $msbuild)) { $msbuild = (Get-Command MSBuild.exe -ErrorAction Stop).Source }
    $sln = Join-Path $stressRoot 'HyperQAnalysis.sln'
    Write-Host "Building $sln ($Configuration|x86)"
    & $msbuild $sln -restore -p:RestorePackagesConfig=true "-p:Configuration=$Configuration" -p:Platform=x86 -m -v:minimal -nologo
    if ($LASTEXITCODE -ne 0) { throw "Build failed: $sln" }
}
if (-not (Test-Path -LiteralPath (Join-Path $stressBin 'HyperQAnalysis.exe'))) { throw "Build output not found: $stressBin" }

# --- Copy -------------------------------------------------------------------------------
$logDirs = @('log', 'Log', 'Logs')
function Copy-Tree([string]$From, [string]$To, [string[]]$ExcludeDirs = @()) {
    $rcArgs = @($From, $To, '/E', '/NFL', '/NDL', '/NJH', '/NJS', '/NP', '/XF', '*.pdb')
    if ($ExcludeDirs.Count) { $rcArgs += '/XD'; $rcArgs += $ExcludeDirs }
    & robocopy @rcArgs | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "robocopy failed ($LASTEXITCODE): $From -> $To" }
}
$exeData = Join-Path $stressRoot 'runtime\net48'
foreach ($t in $targets) {
    Write-Host "Updating $t"
    Copy-Tree $stressBin $t -ExcludeDirs $logDirs
    foreach ($sub in 'Resources', 'Templates') {
        $src = Join-Path $exeData $sub
        if (Test-Path -LiteralPath $src) { Copy-Tree $src (Join-Path $t $sub) }
    }
}
$help = Join-Path $stressRoot 'runtime\Help'
if (Test-Path -LiteralPath $help) { Copy-Tree $help (Join-Path $stressTarget 'Help') }

# The Stress project outputs the launcher also carries in System\ (see -IncludeSystem).
$systemUpdated = @()
if ($IncludeSystem) {
    $stressOutputs = 'HyperQAnalysis.exe', 'GUIUtils.dll', 'Persistence.dll', 'CommonUtils.dll', 'License.dll',
        'BSPResources.dll', 'DAQInterface.dll', 'PrintPlugin.dll', 'HyperQAnalysisCli.exe', 'HyperQReportCli.exe'
    foreach ($name in $stressOutputs) {
        $src = Join-Path $stressBin $name
        $dst = Join-Path $system $name
        if ((Test-Path -LiteralPath $src) -and (Test-Path -LiteralPath $dst)) {
            Copy-Item -LiteralPath $src -Destination $dst -Force
            $systemUpdated += $name
        }
    }
    Write-Host ("Updated in System\: " + ($systemUpdated -join ', '))
}

# --- Same clean-up as New-HyperQPackage.ps1, on the updated folders ----------------------
$unusedTemplates = '*_prev.xlsx', '*_old.xlsx', '*_back.xlsx', 'Sdiagnosis.xlsx', 'Rdiagnosis.xlsx'
foreach ($folder in $targets) {
    foreach ($native in 'arm64', 'x64') {
        $path = Join-Path $folder $native
        if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path -Recurse -Force }
    }
    Get-ChildItem -LiteralPath $folder -File -Filter '*.dylib' | Remove-Item -Force
    Get-ChildItem -LiteralPath $folder -File -Filter '*.xml' |
        Where-Object { Test-Path -LiteralPath (Join-Path $folder ($_.BaseName + '.dll')) } | Remove-Item -Force
    $templates = Join-Path $folder 'Templates'
    if (Test-Path -LiteralPath $templates) {
        foreach ($pattern in $unusedTemplates) {
            Get-ChildItem -LiteralPath $templates -File -Filter $pattern | Remove-Item -Force
        }
    }
}

# --- Checks -----------------------------------------------------------------------------
$required = @(
    'Analyzer Stress\bin\HyperQAnalysis.exe', 'Analyzer Stress\bin\HyperQAnalysisCli.exe',
    'Analyzer Stress\bin\BSP_Engine_Algorithm.dll', 'Analyzer Stress\bin\hasp_windows_84934.dll',
    'Analyzer Stress\bin\Resources\Resources.cn.lang', 'Analyzer Stress\bin\Templates\Sprint_template.xlsx',
    'Analyzer Stress\bin\Templates\report_logo.png', 'Analyzer Stress\bin\x86\libSkiaSharp.dll',
    'Analyzer Stress\Config\bsp.properties',
    'System\stresslib\HyperQAnalysis.exe', 'System\stresslib\Templates\Sprint_template.xlsx',
    'Analyzer Stress\bin\Templates\Sprint_WH_template.xlsx', 'System\stresslib\Templates\Sprint_WH_template.xlsx'
)
foreach ($exeDir in 'Analyzer Stress\bin', 'System\stresslib') {
    $required += "$exeDir\msvcp140.dll", "$exeDir\vcruntime140.dll", "$exeDir\Spire.XLS.dll", "$exeDir\Spire.Pdf.dll"
}
$missing = @($required | Where-Object { -not (Test-Path -LiteralPath (Join-Path $suite $_)) })
if ($missing.Count) { throw "Missing package files:`n  " + ($missing -join "`n  ") }
$leaked = @($targets | ForEach-Object { Get-ChildItem -LiteralPath $_ -Recurse -File } |
    Where-Object { $_.Name -match '^LicenseGenerator|\.pdb$' })
if ($leaked.Count) { throw "Internal files in package:`n  " + ($leaked.FullName -join "`n  ") }

# --- Optional zip -----------------------------------------------------------------------
$archive = $null
if ($Zip) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = (Split-Path -Parent $suite) + '.zip'
    if (Test-Path -LiteralPath $archive) { Remove-Item -LiteralPath $archive -Force }
    [IO.Compression.ZipFile]::CreateFromDirectory($suite, $archive, [IO.Compression.CompressionLevel]::Optimal, $true)
}

$exe = Get-Item -LiteralPath (Join-Path $stressTarget 'bin\HyperQAnalysis.exe')
[pscustomobject]@{
    Package = $suite
    StressExe = $exe.LastWriteTime.ToString('yyyy-MM-dd HH:mm:ss')
    UpdatedFolders = ($targets | ForEach-Object { $_.Substring($suite.Length + 1) }) -join ', '
    SystemUpdated = $systemUpdated -join ', '
    Archive = $archive
}
exit 0  # robocopy leaves 1 ("files copied") in $LASTEXITCODE
