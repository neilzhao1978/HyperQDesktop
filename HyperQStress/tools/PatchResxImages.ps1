# Replace the payload of named Bitmap entries in a .resx, in place.
#
# The shipped entries are mimetype="application/x-microsoft.net.object.binary.base64",
# i.e. a BinaryFormatter-serialized System.Drawing.Bitmap, so the replacements are
# produced the same way (ResXResourceWriter would instead emit the bytearray.base64
# form, which does not match the mimetype already on the entry). Only the <value>
# text of the named entries is rewritten, so the rest of the file is untouched.
param(
    [Parameter(Mandatory=$true)][string]$Resx,
    [Parameter(Mandatory=$true)][string]$ImageDir,   # <name>.png per entry to replace
    [Parameter(Mandatory=$true)][string[]]$Names
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

$Names = @($Names | ForEach-Object { $_ -split ',' } | Where-Object { $_ })
$resxPath = (Resolve-Path $Resx).Path

# 1. BinaryFormatter-serialize each replacement bitmap.
$bf = New-Object System.Runtime.Serialization.Formatters.Binary.BinaryFormatter
$payload = @{}
$bmps = @{}
foreach ($n in $Names) {
    $png = Join-Path $ImageDir "$n.png"
    if (-not (Test-Path $png)) { throw "missing replacement image: $png" }
    $bmp = New-Object System.Drawing.Bitmap((Resolve-Path $png).Path)
    $bmps[$n] = $bmp
    $ms = New-Object System.IO.MemoryStream
    $bf.Serialize($ms, $bmp)
    $payload[$n] = [Convert]::ToBase64String($ms.ToArray())
    $ms.Close()
}

# 2. Surgical text replace in the real .resx.
$text = [System.IO.File]::ReadAllText($resxPath)
foreach ($n in $Names) {
    $pattern = '(?s)(<data name="' + [regex]::Escape($n) + '"[^>]*><value>)(.*?)(</value>)'
    $m = [regex]::Matches($text, $pattern)
    if ($m.Count -ne 1) { throw "expected exactly 1 <data name=`"$n`"> entry, found $($m.Count)" }
    $old = $m[0].Groups[2].Value
    $new = $payload[$n]
    $text = $text.Remove($m[0].Groups[2].Index, $old.Length).Insert($m[0].Groups[2].Index, $new)
    Write-Output ("{0}: {1} -> {2} base64 chars ({3}x{4})" -f $n, $old.Length, $new.Length, $bmps[$n].Width, $bmps[$n].Height)
}
[System.IO.File]::WriteAllText($resxPath, $text)
$bmps.Values | ForEach-Object { $_.Dispose() }
Write-Output ("patched {0}" -f $resxPath)
