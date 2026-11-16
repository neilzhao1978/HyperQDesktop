<#
.SYNOPSIS
    Builds EngineOracle.exe twice, against the Rest and the Stress engine, into folders outside the repository.

.DESCRIPTION
    Output: <OutDir>\rest\EngineOracle.exe and <OutDir>\stress\EngineOracle.exe, each beside a copy of its engine
    (AlgorithmInterface.dll, BSP_Engine_Algorithm.dll, hasp_windows_84934.dll, log4net.dll and the app-local VC++
    runtime) from that analyzer's Release x86 build output. See EngineOracle.cs for the output format and the
    README for its use.
#>
param([string]$OutDir = (Join-Path $env:TEMP 'hyperq-oracle'))

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$src = Join-Path $PSScriptRoot 'EngineOracle.cs'
foreach ($kind in @('rest', 'stress')) {
    $bin = Join-Path $repo $(if ($kind -eq 'rest') { 'Rest\bin\x86\Release\net48' } else { 'HyperQStress\bin\x86\Release\net48' })
    if (-not (Test-Path (Join-Path $bin 'AlgorithmInterface.dll'))) { throw "Build the $kind analyzer (Release|x86) first: $bin" }
    $dst = Join-Path $OutDir $kind
    New-Item -ItemType Directory -Force $dst | Out-Null
    $names = @('AlgorithmInterface.dll', 'BSP_Engine_Algorithm.dll', 'hasp_windows_84934.dll', 'log4net.dll')
    $names += Get-ChildItem $bin -Filter '*.dll' | Where-Object { $_.Name -match '^(msvcp140|vcruntime140|concrt140)' } | ForEach-Object { $_.Name }
    foreach ($f in $names) { Copy-Item -Force (Join-Path $bin $f) $dst }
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
