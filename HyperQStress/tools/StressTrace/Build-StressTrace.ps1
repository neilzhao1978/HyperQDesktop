# Build StressTrace.exe (x86) into tools\StressTrace\bin\ beside a copy of the ORIGINAL native
# Stress engine from ..\..\libs (AlgorithmInterface.dll, BSP_Engine_Algorithm.dll, its native
# HASP import, log4net) and the VC++ runtime from ..\..\libs\vcruntime. Since 2026-11-16 the
# analyzer itself runs on the managed AlgorithmInterface (HyperqEngine), so its build output is
# no longer the original engine; -Configuration is kept for old command lines and not used.
# Uses the .NET Framework 4 C# compiler, so no project file or SDK is needed.
param(
    [string]$Configuration = 'Debug'
)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$libs = Join-Path $here '..\..\libs'
$out = Join-Path $here 'bin'
New-Item -ItemType Directory -Force $out | Out-Null

# The engine needs its native HASP import and the VC++ runtime next to it.
foreach ($n in @('AlgorithmInterface.dll', 'BSP_Engine_Algorithm.dll', 'hasp_windows_84934.dll', 'log4net.dll')) {
    Copy-Item (Join-Path $libs $n) $out -Force
}
Get-ChildItem (Join-Path $libs 'vcruntime') -Filter '*.dll' |
    Where-Object { $_.Name -match '^(msvcp140|vcruntime140|concrt140)' } |
    ForEach-Object { Copy-Item $_.FullName $out -Force }

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
& $csc -nologo -unsafe -platform:x86 -optimize `
    "-r:$(Join-Path $out 'AlgorithmInterface.dll')" `
    "-out:$(Join-Path $out 'StressTrace.exe')" `
    (Join-Path $here 'StressTrace.cs')
if ($LASTEXITCODE -ne 0) { throw "csc failed ($LASTEXITCODE)" }
Write-Output "built $(Join-Path $out 'StressTrace.exe')"
