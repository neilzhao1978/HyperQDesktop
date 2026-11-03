# Build StressTrace.exe (x86) into tools\StressTrace\bin\ and copy the engine DLLs it
# needs from the analyzer's build output. Build the Stress solution first.
# Uses the .NET Framework 4 C# compiler, so no project file or SDK is needed.
param(
    [string]$Configuration = 'Debug'
)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$engineBin = Join-Path $here "..\..\bin\x86\$Configuration\net48"
if (-not (Test-Path (Join-Path $engineBin 'AlgorithmInterface.dll'))) {
    throw "no AlgorithmInterface.dll in $engineBin; build HyperQAnalysis.sln ($Configuration, x86) first"
}
$out = Join-Path $here 'bin'
New-Item -ItemType Directory -Force $out | Out-Null

# The engine needs its native HASP import and the VC++ runtime next to it.
$names = @('AlgorithmInterface.dll', 'BSP_Engine_Algorithm.dll', 'hasp_windows_84934.dll', 'log4net.dll')
$names += Get-ChildItem $engineBin -Filter '*.dll' |
    Where-Object { $_.Name -match '^(msvcp140|vcruntime140|concrt140)' } |
    ForEach-Object { $_.Name }
foreach ($n in $names) { Copy-Item (Join-Path $engineBin $n) $out -Force }

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
& $csc -nologo -unsafe -platform:x86 -optimize `
    "-r:$(Join-Path $out 'AlgorithmInterface.dll')" `
    "-out:$(Join-Path $out 'StressTrace.exe')" `
    (Join-Path $here 'StressTrace.cs')
if ($LASTEXITCODE -ne 0) { throw "csc failed ($LASTEXITCODE)" }
Write-Output "built $(Join-Path $out 'StressTrace.exe')"
