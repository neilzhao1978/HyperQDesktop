<#
.SYNOPSIS
    Clears the 32-bit-only flags of pure-IL .NET assemblies, so an x64 process can load them.

.DESCRIPTION
    What `corflags <file> /32BITREQ- /32BITPREF-` does, without needing the Windows SDK: it clears
    COMIMAGE_FLAGS_32BITREQUIRED (0x2) and COMIMAGE_FLAGS_32BITPREFERRED (0x20000) in the CLI header.
    The code is not touched. Refused for a mixed-mode assembly (ILONLY not set: it holds native x86
    code), a strong-named one (the signature would no longer match) and a file that is not a
    managed PE.

    Used on 2026-11-16 for Rest's prebuilt libs\CommonUtils.dll, GUIUtils.dll and Persistence.dll
    when the suite moved to x64. Run it again on any replacement of those files.

.EXAMPLE
    .\tools\Clear-32BitFlag.ps1 Rest\libs\CommonUtils.dll, Rest\libs\GUIUtils.dll
#>
param([Parameter(Mandatory)][string[]]$Path)
$ErrorActionPreference = 'Stop'

foreach ($p in $Path) {
    $file = (Resolve-Path -LiteralPath $p).Path
    $bytes = [IO.File]::ReadAllBytes($file)
    $pe = [BitConverter]::ToInt32($bytes, 0x3C)
    if ([BitConverter]::ToUInt32($bytes, $pe) -ne 0x4550) { throw "$file is not a PE file" }
    $sections = [BitConverter]::ToUInt16($bytes, $pe + 6)
    $optSize = [BitConverter]::ToUInt16($bytes, $pe + 20)
    $opt = $pe + 24
    $magic = [BitConverter]::ToUInt16($bytes, $opt)
    $dirs = $opt + $(if ($magic -eq 0x20b) { 112 } else { 96 })
    $cliRva = [BitConverter]::ToUInt32($bytes, $dirs + 14 * 8)
    if ($cliRva -eq 0) { throw "$file is not a .NET assembly" }

    $cli = -1
    $sec = $opt + $optSize
    for ($i = 0; $i -lt $sections; $i++) {
        if ($i -gt 0) { $sec += 40 }
        $vsize = [BitConverter]::ToUInt32($bytes, $sec + 8)
        $va = [BitConverter]::ToUInt32($bytes, $sec + 12)
        $rsize = [BitConverter]::ToUInt32($bytes, $sec + 16)
        $raw = [BitConverter]::ToUInt32($bytes, $sec + 20)
        if ($cliRva -ge $va -and $cliRva -lt $va + [Math]::Max($vsize, $rsize)) { $cli = $raw + ($cliRva - $va); break }
    }
    if ($cli -lt 0) { throw "$file has no section holding its CLI header" }

    $flagsAt = $cli + 16
    $flags = [BitConverter]::ToUInt32($bytes, $flagsAt)
    if (($flags -band 0x1) -eq 0) { throw "$file is mixed-mode (native code inside); it cannot run as x64" }
    if (($flags -band 0x8) -ne 0) { throw "$file is strong-named; clearing the flag would break its signature" }
    $new = $flags -band (-bnot [uint32]0x20002)
    if ($new -eq $flags) { Write-Output "unchanged (already AnyCPU): $file"; continue }

    [BitConverter]::GetBytes([uint32]$new).CopyTo($bytes, $flagsAt)
    [IO.File]::WriteAllBytes($file, $bytes)
    Write-Output ("cleared 32-bit flag (0x{0:X} -> 0x{1:X}): {2}" -f $flags, $new, $file)
}
