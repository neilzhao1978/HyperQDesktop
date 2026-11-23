<#
.SYNOPSIS
  Packs the three HyperQ solutions into the shipped "HyperBio HyperQ Analyzer" layout:

    HyperBio HyperQ Analyzer\
      Analyzer Rest\    bin\ (Rest exe folder, Log\, report\)  Config\  Help\  reports\
      Analyzer Stress\  bin\ (Stress exe folder, log\)         Config\  Help\  reports\
      System\           BspUniform1 launcher with HyperQBatch, StressExamSplitter, PdfMerger,
                        EcgDataMasker and ECGViewer beside it, + Stress runtime (in-process analysis),
                        stresslib\ restlib\ (analyzer copies the launcher starts),
                        DongShengHisConnector\ ZoeHisConnector\ (dev branch tools,
                        appsettings passwords blanked), Log\ Logs\ Reports\

.DESCRIPTION
  Build order is Stress, Rest, BspUniform1, Stress again: BspUniform1's .sln builds the
  Stress libraries as AnyCPU over the Stress x64 output, the last build puts them back.
  Everything is x64 since 2026-11-16 (Release|x64, bin\x64\<Config>\net48).
  Config/Help/reports come from each analyzer's tracked runtime\ template, never from a
  live bin folder, and so do the exe folders' Resources\ (.lang) and Templates\ (report
  templates, logo), which a build does not refresh once they exist. Debug symbols and local logs are left out; the log folders are
  created empty. Every exe is x64 and needs no VC++ runtime (their natives link it statically).
  Not built from this source: DongShengHisConnector\ and image\ (ecgview1.exe is replaced by
  ECGViewer.exe); pass -ExtrasFrom <an existing package's System folder> to copy them in.

.EXAMPLE
  .\tools\New-HyperQPackage.ps1
  .\tools\New-HyperQPackage.ps1 -SkipBuild -ExtrasFrom 'E:\HyperBio\HyperBio HyperQ Analyzer\System'
#>
[CmdletBinding()]
param(
    [string]$OutputDirectory,
    [ValidateSet('Release', 'Debug')]
    [string]$Configuration = 'Release',
    [string]$ExtrasFrom,
    [switch]$SkipBuild,
    [switch]$NoZip,
    [switch]$NoObfuscate
)

$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
if (-not $OutputDirectory) { $OutputDirectory = Join-Path $root 'package' }
$OutputDirectory = [IO.Path]::GetFullPath($OutputDirectory)

$stressRoot = Join-Path $root 'HyperQStress'
$restRoot = Join-Path $root 'Rest'
$stressBin = Join-Path $stressRoot "bin\x64\$Configuration\net48"
$restBin = Join-Path $restRoot "bin\x64\$Configuration\net48"
$launcherBin = Join-Path $root "BspUniform1\BspUniform1\bin\x64\$Configuration\net48"

if (-not $SkipBuild) {
    $msbuild = Join-Path ${env:ProgramFiles} 'Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe'
    if (-not (Test-Path -LiteralPath $msbuild)) { $msbuild = (Get-Command MSBuild.exe -ErrorAction Stop).Source }
    $solutions = @(
        (Join-Path $stressRoot 'HyperQAnalysis.sln'),
        (Join-Path $restRoot 'HyperQAnalysisRest.sln'),
        (Join-Path $root 'BspUniform1\BspUniform1.sln'),
        (Join-Path $stressRoot 'HyperQAnalysis.sln')
    )
    foreach ($sln in $solutions) {
        Write-Host "Building $sln ($Configuration|x64)"
        & $msbuild $sln -restore -p:RestorePackagesConfig=true "-p:Configuration=$Configuration" -p:Platform=x64 -m -v:minimal -nologo
        if ($LASTEXITCODE -ne 0) { throw "Build failed: $sln" }
    }
}
foreach ($dir in $stressBin, $restBin, $launcherBin) {
    if (-not (Test-Path -LiteralPath $dir)) { throw "Build output not found: $dir" }
}

# robocopy: /E subfolders, /XF /XD exclusions; "-OnlyNew" keeps files already in the
# destination (/XC /XN /XO), so the launcher's own DLLs and configs win over the Stress ones.
function Copy-Tree([string]$From, [string]$To, [string[]]$ExcludeDirs = @(), [switch]$OnlyNew) {
    $rcArgs = @($From, $To, '/E', '/NFL', '/NDL', '/NJH', '/NJS', '/NP', '/XF', '*.pdb')
    if ($ExcludeDirs.Count) { $rcArgs += '/XD'; $rcArgs += $ExcludeDirs }
    if ($OnlyNew) { $rcArgs += '/XC', '/XN', '/XO' }
    & robocopy @rcArgs | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "robocopy failed ($LASTEXITCODE): $From -> $To" }
}

$packageName = 'HyperQ-' + (Get-Date).ToString('yyyyMMdd-HHmmss') + "-$Configuration-x64"
$packageRoot = Join-Path $OutputDirectory $packageName
$suite = Join-Path $packageRoot 'HyperBio HyperQ Analyzer'
$logDirs = @('log', 'Log', 'Logs')

# The data folders the runtime template seeds into an exe folder. The build copies them only
# when a file is missing (EnsureRuntimeFolders), so a bin folder keeps an old copy after the
# tracked file changed (a report template, a .lang file); the package takes them from the
# template. DLLs are not overlaid: the rebuilt ones in bin must win over the seeded copies.
$exeDataDirs = @('Resources', 'Templates')
function Copy-RuntimeData([string]$ExeData, [string]$ExeFolder) {
    foreach ($sub in $exeDataDirs) {
        $src = Join-Path $ExeData $sub
        if (Test-Path -LiteralPath $src) { Copy-Tree $src (Join-Path $ExeFolder $sub) }
    }
}

# Obfuscation (Obfuscar). Only the two first-party "crown jewel" assemblies are renamed: the
# managed engine AlgorithmInterface.dll (the HF-QRS algorithm, HyperqEngine\csharp port) and
# License.dll (the soft-license logic). Every third-party DLL is left untouched, and public API
# is kept (KeepPublicApi) so the analyzer exes/CLIs, DAQInterface and PrintPlugin that call the
# engine's public types (HyperQEngineAdaptor, ECGData, ...) still bind - only the internal
# HyperqEngine.* implementation and private members are renamed, with string literals hidden.
# Neither assembly is strong-named or has InternalsVisibleTo, so nothing needs re-signing.
# Both DLLs appear in five exe folders; each copy is obfuscated in place (Stress and Rest build
# their own License.dll). Pass -NoObfuscate for a readable diagnostic package.
$crownJewels = @('AlgorithmInterface.dll', 'License.dll')
$script:obfuscar = $null
function Resolve-Obfuscar {
    if ($script:obfuscar) { return $script:obfuscar }
    $cmd = Get-Command 'obfuscar.console' -ErrorAction SilentlyContinue
    if (-not $cmd) {
        $probe = Join-Path $env:USERPROFILE '.dotnet\tools\obfuscar.console.exe'
        if (Test-Path -LiteralPath $probe) { $cmd = [pscustomobject]@{ Source = $probe } }
    }
    if (-not $cmd) {
        Write-Host 'Obfuscar not found; installing Obfuscar.GlobalTool...'
        & dotnet tool install --global Obfuscar.GlobalTool | Write-Host
        $probe = Join-Path $env:USERPROFILE '.dotnet\tools\obfuscar.console.exe'
        if (Test-Path -LiteralPath $probe) {
            $cmd = [pscustomobject]@{ Source = $probe }
        } else {
            $cmd = Get-Command 'obfuscar.console' -ErrorAction SilentlyContinue
        }
    }
    if (-not $cmd) { throw "Obfuscar.console not found. Install it with: dotnet tool install --global Obfuscar.GlobalTool (or pass -NoObfuscate)." }
    $script:obfuscar = $cmd.Source
    return $script:obfuscar
}
function Protect-Assemblies([string]$Folder) {
    $targets = @($crownJewels | Where-Object { Test-Path -LiteralPath (Join-Path $Folder $_) })
    if (-not $targets.Count) { return }
    $exe = Resolve-Obfuscar
    $outDir = Join-Path ([IO.Path]::GetTempPath()) ('obf-' + [Guid]::NewGuid().ToString('N'))
    $null = New-Item -ItemType Directory -Path $outDir -Force
    try {
        # KeepPublicApi: rename only non-public members, so external callers keep binding.
        # HidePrivateApi + HideStrings: rename internals and move string literals into a decoder.
        # AssemblySearchPath = the exe folder so Cecil resolves the suite's other assemblies.
        $modules = ($targets | ForEach-Object { "  <Module file=`"`$(InPath)\$_`" />" }) -join "`n"
        $cfg = @"
<?xml version="1.0" encoding="utf-8"?>
<Obfuscator>
  <Var name="InPath" value="$Folder" />
  <Var name="OutPath" value="$outDir" />
  <Var name="KeepPublicApi" value="true" />
  <Var name="HidePrivateApi" value="true" />
  <Var name="HideStrings" value="true" />
  <Var name="RenameProperties" value="false" />
  <Var name="RenameEvents" value="false" />
  <Var name="ReuseNames" value="true" />
  <Var name="SuppressIldasm" value="true" />
  <AssemblySearchPath path="$Folder" />
$modules
</Obfuscator>
"@
        $cfgPath = Join-Path $outDir 'obfuscar.xml'
        [IO.File]::WriteAllText($cfgPath, $cfg, (New-Object Text.UTF8Encoding($false)))
        & $exe $cfgPath | Out-Null
        if ($LASTEXITCODE -ne 0) { throw "Obfuscar failed ($LASTEXITCODE) on $Folder" }
        foreach ($dll in $targets) {
            $obf = Join-Path $outDir $dll
            if (-not (Test-Path -LiteralPath $obf)) { throw "Obfuscar produced no $dll for $Folder" }
            Copy-Item -LiteralPath $obf -Destination (Join-Path $Folder $dll) -Force
        }
        Write-Host ("Obfuscated " + ($targets -join ', ') + " in " + $Folder.Substring($suite.Length + 1))
    } finally {
        Remove-Item -LiteralPath $outDir -Recurse -Force -ErrorAction SilentlyContinue
    }
}

# Analyzer folders: exe folder -> bin\, tracked runtime template -> Config\ Help\ reports\,
# and ExeData (what the template puts next to the exe) over bin\Resources and bin\Templates.
$analyzers = @(
    @{ Name = 'Analyzer Stress'; Bin = $stressBin; Runtime = Join-Path $stressRoot 'runtime'; ExeData = Join-Path $stressRoot 'runtime\net48'; LogDir = 'log' },
    @{ Name = 'Analyzer Rest'; Bin = $restBin; Runtime = Join-Path $restRoot 'runtime'; ExeData = Join-Path $restRoot 'runtime'; LogDir = 'Log' }
)
foreach ($a in $analyzers) {
    $target = Join-Path $suite $a.Name
    Copy-Tree $a.Bin (Join-Path $target 'bin') -ExcludeDirs $logDirs
    Copy-RuntimeData $a.ExeData (Join-Path $target 'bin')
    foreach ($sub in 'Config', 'Help', 'reports') {
        $src = Join-Path $a.Runtime $sub
        $dst = Join-Path $target $sub
        if (Test-Path -LiteralPath $src) { Copy-Tree $src $dst } else { $null = New-Item -ItemType Directory -Path $dst -Force }
    }
    $null = New-Item -ItemType Directory -Path (Join-Path $target ('bin\' + $a.LogDir)) -Force
}
$null = New-Item -ItemType Directory -Path (Join-Path $suite 'Analyzer Rest\bin\report') -Force

# System: launcher, then the Stress runtime it needs for in-process analysis, then the
# analyzer copies the launcher starts (.\stresslib\HyperQAnalysis.exe, .\restlib\HyperQAnalysisRest.exe).
$system = Join-Path $suite 'System'
Copy-Tree $launcherBin $system -ExcludeDirs $logDirs
Copy-Tree $stressBin $system -ExcludeDirs $logDirs -OnlyNew
# The launcher has no Resources\ or Templates\ of its own; they come from the Stress side.
Copy-RuntimeData (Join-Path $stressRoot 'runtime\net48') $system
Copy-Tree (Join-Path $suite 'Analyzer Stress\bin') (Join-Path $system 'stresslib') -ExcludeDirs $logDirs
Copy-Tree (Join-Path $suite 'Analyzer Rest\bin') (Join-Path $system 'restlib') -ExcludeDirs ($logDirs + 'report')
foreach ($sub in 'Log', 'Logs', 'Reports', 'stresslib\Log', 'restlib\Log') {
    $null = New-Item -ItemType Directory -Path (Join-Path $system $sub) -Force
}

# Helper programs of the BspUniform1 dev branch, each in its own folder under System
# (the launcher's HisConnectorPath default is .\DongShengHisConnector\DongshengHisConnector.exe).
$helpers = @(
    @{ Folder = 'DongShengHisConnector'; Project = 'BspUniform1\EcgDongshengWinForms'; Exe = 'DongshengHisConnector.exe' },
    @{ Folder = 'ZoeHisConnector'; Project = 'BspUniform1\ZoeHisConnector'; Exe = 'ZoeHisConnector.exe' }
)
# HyperQBatch, StressExamSplitter, PdfMerger (with its PdfMergerLib\), EcgDataMasker (with
# its DataMaskerLib\) and ECGViewer (with the launcher's ECGCpluginaECG.dll) need no entry here:
# their builds copy them next to BspUniform1.exe (BspUniform1\CopyToLauncher.targets), so
# they arrive in System\ with the launcher.
foreach ($h in $helpers) {
    $src = Join-Path $root ($h.Project + "\bin\$Configuration\net48")
    if (-not (Test-Path -LiteralPath (Join-Path $src $h.Exe))) { throw "Build output not found: $src\$($h.Exe)" }
    Copy-Tree $src (Join-Path $system $h.Folder) -ExcludeDirs ($logDirs + 'logs')
}
$null = New-Item -ItemType Directory -Path (Join-Path $system 'DongShengHisConnector\logs') -Force

# The connectors' appsettings.json in the repo carry real database / storage passwords.
# They must never reach a customer: the packaged copies get every password blanked, and
# each site enters its own. The repo files are left as they are.
$scrubbed = @()
Get-ChildItem -LiteralPath $system -Recurse -File -Filter 'appsettings*.json' | ForEach-Object {
    $text = [IO.File]::ReadAllText($_.FullName)
    $clean = [regex]::Replace($text, '(?i)\b(Password|Pwd)=[^;"]*', '$1=')
    $clean = [regex]::Replace($clean, '(?i)("(Password|Pwd)"\s*:\s*")[^"]*(")', '$1$3')
    if ($clean -ne $text) {
        [IO.File]::WriteAllText($_.FullName, $clean, (New-Object Text.UTF8Encoding($false)))
        $scrubbed += $_.FullName.Substring($suite.Length + 1)
    }
}

if ($ExtrasFrom) {
    if (-not (Test-Path -LiteralPath $ExtrasFrom)) { throw "ExtrasFrom not found: $ExtrasFrom" }
    # Only what the build did not produce; never the license clone, logs or old reports.
    Copy-Tree $ExtrasFrom $system -ExcludeDirs ($logDirs + 'License', '.git', 'Reports', 'back', 'model') -OnlyNew
}

# Files a released product has no use for, left in the exe folders by NuGet packages and the
# runtime templates. The repo keeps them for development; only the package goes without.
#  - arm64\ x86\: native DLLs for other processes; every exe that loads them is x64.
#  - *.dylib: macOS libraries.
#  - <name>.xml beside <name>.dll: API documentation of a library.
#  - Templates: replaced report layouts, and the Excel suggestion lists. The launcher's user.db
#    holds the suggestions and fills them from its own list when there is no file to import.
#  - Removed 2026-11-16, which an old bin or -ExtrasFrom may still carry: the native engine
#    BSP_Engine_Algorithm.dll (replaced by the managed AlgorithmInterface.dll, HyperqEngine), its
#    HASP runtime hasp_windows_84934.dll / haspds_windows.dll / hdinst_windows.dll, the 32-bit
#    HASP interop hasp_net_windows.dll (Rest's dongle went with the move to x64; Rest\License is
#    built from source without it), and the acquisition drivers MortaraAccess.dll /
#    BSPAccess.dll / BSPCardDriver.dll (no analyzer selects such a device).
#  - Removed 2026-11-18: the side tools bsp.exe (wave .json), bsp_mi.exe (AI _mi.json) with its
#    model\ folder, and rest_data_wave_recog.exe, which the launcher no longer starts, and the
#    x86 VC++ runtime that was there for them (a bin built before may still hold it).
$unusedTemplates = '*_prev.xlsx', '*_old.xlsx', '*_back.xlsx', 'Sdiagnosis.xlsx', 'Rdiagnosis.xlsx'
foreach ($exeDir in 'Analyzer Stress\bin', 'Analyzer Rest\bin', 'System', 'System\stresslib', 'System\restlib') {
    $folder = Join-Path $suite $exeDir
    foreach ($native in 'arm64', 'x86', 'model') {
        $path = Join-Path $folder $native
        if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path -Recurse -Force }
    }
    Get-ChildItem -LiteralPath $folder -File -Filter '*.dylib' | Remove-Item -Force
    $engineLeftovers = @('BSP_Engine_Algorithm.dll', 'hasp_windows_84934.dll', 'haspds_windows.dll',
        'hdinst_windows.dll', 'hasp_net_windows.dll', 'MortaraAccess.dll', 'BSPAccess.dll', 'BSPCardDriver.dll',
        'bsp.exe', 'bsp_mi.exe', 'rest_data_wave_recog.exe',
        'concrt140.dll', 'msvcp140.dll', 'msvcp140_1.dll', 'msvcp140_2.dll', 'msvcp140_atomic_wait.dll',
        'msvcp140_codecvt_ids.dll', 'vcomp140.dll', 'vcruntime140.dll', 'vcruntime140_threads.dll')
    foreach ($old in $engineLeftovers) {
        $path = Join-Path $folder $old
        if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path -Force }
    }
    Get-ChildItem -LiteralPath $folder -File -Filter '*.xml' |
        Where-Object { Test-Path -LiteralPath (Join-Path $folder ($_.BaseName + '.dll')) } | Remove-Item -Force
    $templates = Join-Path $folder 'Templates'
    if (Test-Path -LiteralPath $templates) {
        foreach ($pattern in $unusedTemplates) {
            Get-ChildItem -LiteralPath $templates -File -Filter $pattern | Remove-Item -Force
        }
    }
}

# Obfuscate the crown-jewel assemblies in every exe folder of the package (see Protect-Assemblies).
if (-not $NoObfuscate) {
    foreach ($exeDir in 'Analyzer Stress\bin', 'Analyzer Rest\bin', 'System', 'System\stresslib', 'System\restlib') {
        Protect-Assemblies (Join-Path $suite $exeDir)
    }
}

$required = @(
    'Analyzer Stress\bin\Templates\Sprint_template.xlsx', 'Analyzer Stress\bin\Templates\report_logo.png',
    'Analyzer Rest\bin\Templates\Rprint_template.xlsx', 'Analyzer Rest\bin\Templates\report_logo.png',
    'System\stresslib\Templates\Sprint_template.xlsx', 'System\restlib\Templates\Rprint_template.xlsx',
    'Analyzer Stress\bin\Templates\Sprint_WH_template.xlsx', 'System\stresslib\Templates\Sprint_WH_template.xlsx',
    'Analyzer Rest\bin\Templates\Rprint_WH_template.xlsx', 'System\restlib\Templates\Rprint_WH_template.xlsx',
    'System\x64\SQLite.Interop.dll', 'Analyzer Stress\bin\x64\libSkiaSharp.dll', 'Analyzer Rest\bin\x64\libSkiaSharp.dll',
    'Analyzer Stress\bin\x64\SQLite.Interop.dll', 'Analyzer Rest\bin\x64\SQLite.Interop.dll',
    'Analyzer Stress\bin\HyperQAnalysis.exe', 'Analyzer Stress\bin\HyperQAnalysisCli.exe',
    'Analyzer Stress\bin\AlgorithmInterface.dll',
    'Analyzer Stress\bin\Resources\Resources.cn.lang', 'Analyzer Stress\Config\bsp.properties',
    'Analyzer Rest\bin\HyperQAnalysisRest.exe', 'Analyzer Rest\bin\HyperQAnalysisRestCli.exe',
    'Analyzer Rest\bin\AlgorithmInterface.dll', 'Analyzer Rest\bin\License.dll',
    'Analyzer Rest\bin\Resources\Resources.cn.lang', 'Analyzer Rest\Config\bsp.properties',
    'System\BspUniform1.exe', 'System\BspUniform1.exe.config',
    'System\Resources\Resources.cn.lang', 'System\AlgorithmInterface.dll',
    'System\stresslib\HyperQAnalysis.exe', 'System\restlib\HyperQAnalysisRest.exe',
    'System\DongShengHisConnector\DongshengHisConnector.exe', 'System\DongShengHisConnector\appsettings.json',
    'System\ZoeHisConnector\ZoeHisConnector.exe',
    'System\HyperQBatch.exe', 'System\StressExamSplitter.exe',
    'System\PdfMerger.exe', 'System\PdfMerger.exe.config', 'System\PdfMergerLib\PdfSharp.dll',
    'System\EcgDataMasker.exe', 'System\EcgDataMasker.exe.config', 'System\DataMaskerLib\PdfSharp.dll',
    'System\ECGViewer.exe', 'System\ECGViewer.exe.config', 'System\ECGCpluginaECG.dll'
)
# Free Spire.XLS draws the print plugin's report pages (each analyzer's libs\spire\).
foreach ($exeDir in 'Analyzer Stress\bin', 'Analyzer Rest\bin', 'System\stresslib', 'System\restlib') {
    $required += "$exeDir\Spire.XLS.dll", "$exeDir\Spire.Pdf.dll"
}
$missing = @($required | Where-Object { -not (Test-Path -LiteralPath (Join-Path $suite $_)) })
if ($missing.Count) { throw "Missing package files:`n  " + ($missing -join "`n  ") }
# ECGViewer was a library before 2026-10-31; the CLR would load a leftover ECGViewer.dll
# instead of ECGViewer.exe when the launcher shows the viewer in-process.
if (Test-Path -LiteralPath (Join-Path $system 'ECGViewer.dll')) { throw "Stale System\ECGViewer.dll in package (rebuild ECGViewer)" }
$leaked = @(Get-ChildItem -LiteralPath $suite -Recurse -File | Where-Object { $_.Name -match '^LicenseGenerator|\.pdb$' })
if ($leaked.Count) { throw "Internal files in package:`n  " + ($leaked.FullName -join "`n  ") }
$secrets = @(Get-ChildItem -LiteralPath $suite -Recurse -File -Filter 'appsettings*.json' | Where-Object {
    Select-String -LiteralPath $_.FullName -Pattern '(?i)\b(Password|Pwd)=[^;"]+|"(Password|Pwd)"\s*:\s*"[^"]+"' -Quiet })
if ($secrets.Count) { throw "Passwords left in package:`n  " + ($secrets.FullName -join "`n  ") }

$archive = $null
if (-not $NoZip) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = Join-Path $OutputDirectory ($packageName + '.zip')
    [IO.Compression.ZipFile]::CreateFromDirectory($suite, $archive, [IO.Compression.CompressionLevel]::Optimal, $true)
}

[pscustomobject]@{
    Package = $suite
    Archive = $archive
    Files = (Get-ChildItem -LiteralPath $suite -Recurse -File).Count
    PasswordsBlanked = $scrubbed -join ', '
}
exit 0  # robocopy leaves 1 ("files copied") in $LASTEXITCODE
