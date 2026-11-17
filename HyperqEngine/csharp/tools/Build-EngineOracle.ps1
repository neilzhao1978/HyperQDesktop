<#
.SYNOPSIS
    Builds EngineOracle.exe twice, against the Rest and the Stress engine, into folders outside the repository.

.DESCRIPTION
    Output: <OutDir>\rest\EngineOracle.exe and <OutDir>\stress\EngineOracle.exe, each beside a copy of the
    ORIGINAL native engine of that analyzer (AlgorithmInterface.dll, BSP_Engine_Algorithm.dll,
    hasp_windows_84934.dll and log4net.dll from its libs\ folder, the app-local VC++ runtime from libs\vcruntime).
    Since 2026-11-16 the analyzers themselves run on the managed AlgorithmInterface (this C# port), so their build
    output is no longer the original engine. See EngineOracle.cs for the output format and the README for its use.
#>
param([string]$OutDir = (Join-Path $env:TEMP 'hyperq-oracle'))

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$src = Join-Path $PSScriptRoot 'EngineOracle.cs'
foreach ($kind in @('rest', 'stress')) {
    $libs = Join-Path $repo $(if ($kind -eq 'rest') { 'Rest\libs' } else { 'HyperQStress\libs' })
    $dst = Join-Path $OutDir $kind
    New-Item -ItemType Directory -Force $dst | Out-Null
    foreach ($f in @('AlgorithmInterface.dll', 'BSP_Engine_Algorithm.dll', 'hasp_windows_84934.dll', 'log4net.dll')) {
        Copy-Item -Force (Join-Path $libs $f) $dst
    }
    Get-ChildItem (Join-Path $libs 'vcruntime') -Filter '*.dll' | Where-Object { $_.Name -match '^(msvcp140|vcruntime140|concrt140)' } |
        ForEach-Object { Copy-Item -Force $_.FullName $dst }
    $cscArgs = New-Object System.Collections.Generic.List[string]
    $cscArgs.AddRange([string[]]@('-nologo', '-unsafe', '-platform:x86'))
    if ($kind -eq 'rest') { $cscArgs.Add('-define:REST') }
    $cscArgs.Add("-r:$(Join-Path $dst 'AlgorithmInterface.dll')")
    $cscArgs.Add("-out:$(Join-Path $dst 'EngineOracle.exe')")
    $cscArgs.Add($src)
    & $csc $cscArgs.ToArray()
    if ($LASTEXITCODE -ne 0) { throw "csc failed for $kind" }
    Write-Host "built $dst\EngineOracle.exe"
}
