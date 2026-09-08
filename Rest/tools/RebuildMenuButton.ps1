# Re-label a HyperQ main-menu button image.
#
# The main-menu captions are not strings: MainMenu.cs loads PictureBox images by
# name (BSPResources ButtonImages -> the resourceName in Resources.*.lang), and
# the caption is painted into the PNG stored in HyperQAnalysis\Properties\Resources.resx.
# This rebuilds such a PNG: it keeps the original background and icon pixels,
# repaints the caption, and re-centres the icon+caption group the way the shipped
# buttons are centred.
param(
    [Parameter(Mandatory=$true)][string]$In,
    [Parameter(Mandatory=$true)][string]$Out,
    [Parameter(Mandatory=$true)][string]$Text,
    [string]$FontFamily = 'SimSun',
    [single]$FontSizePx = 13,
    [int]$Gap = 10,                 # px between icon and caption, as shipped
    [int]$TextDy = 0,               # fine vertical nudge for the caption
    [switch]$AntiAlias
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$src = New-Object System.Drawing.Bitmap((Resolve-Path $In).Path)

# The "_white" flavour is a 145x36 button on a 151x42 canvas with a soft drop
# shadow; the hover/click flavours are the bare button. Find the drawable box by
# looking for the fully opaque region.
$boxX0 = 0; $boxX1 = $src.Width - 1; $boxY0 = 0; $boxY1 = $src.Height - 1
while ($boxX0 -lt $src.Width -and $src.GetPixel($boxX0, [int]($src.Height / 2)).A -lt 255) { $boxX0++ }
while ($boxX1 -gt 0 -and $src.GetPixel($boxX1, [int]($src.Height / 2)).A -lt 255) { $boxX1-- }
while ($boxY0 -lt $src.Height -and $src.GetPixel([int]($src.Width / 2), $boxY0).A -lt 255) { $boxY0++ }
while ($boxY1 -gt 0 -and $src.GetPixel([int]($src.Width / 2), $boxY1).A -lt 255) { $boxY1-- }
$bg = $src.GetPixel($boxX0 + 1, $boxY0 + 1)
Write-Output ("content box x {0}..{1} y {2}..{3}, bg {4:X2}{5:X2}{6:X2}{7:X2}" -f `
    $boxX0, $boxX1, $boxY0, $boxY1, $bg.A, $bg.R, $bg.G, $bg.B)

function Test-Ink([System.Drawing.Color]$c, [System.Drawing.Color]$bg) {
    return ([Math]::Abs($c.R - $bg.R) + [Math]::Abs($c.G - $bg.G) + [Math]::Abs($c.B - $bg.B)) -gt 40
}

# Column ink profile inside the content box -> first run is the icon, the rest is the caption.
$ink = New-Object 'bool[]' ($boxX1 - $boxX0 + 1)
for ($x = $boxX0; $x -le $boxX1; $x++) {
    for ($y = $boxY0; $y -le $boxY1; $y++) {
        if (Test-Ink $src.GetPixel($x, $y) $bg) { $ink[$x - $boxX0] = $true; break }
    }
}
$iconX0 = -1; $iconX1 = -1
for ($i = 0; $i -lt $ink.Length; $i++) {
    if ($ink[$i]) {
        if ($iconX0 -lt 0) { $iconX0 = $i }
        $iconX1 = $i
        $gapRun = 0
        for ($j = $i + 1; $j -lt $ink.Length -and -not $ink[$j]; $j++) { $gapRun++ }
        if ($gapRun -ge 4) { break }   # end of the icon run
    }
}
$iconX0 += $boxX0; $iconX1 += $boxX0
$iconY0 = $boxY1; $iconY1 = $boxY0
for ($x = $iconX0; $x -le $iconX1; $x++) {
    for ($y = $boxY0; $y -le $boxY1; $y++) {
        if (Test-Ink $src.GetPixel($x, $y) $bg) {
            if ($y -lt $iconY0) { $iconY0 = $y }
            if ($y -gt $iconY1) { $iconY1 = $y }
        }
    }
}
$iconW = $iconX1 - $iconX0 + 1; $iconH = $iconY1 - $iconY0 + 1
Write-Output ("icon x {0}..{1} y {2}..{3} ({4}x{5})" -f $iconX0, $iconX1, $iconY0, $iconY1, $iconW, $iconH)

# Lift the icon out before the caption area is wiped.
$icon = New-Object System.Drawing.Bitmap($iconW, $iconH, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
for ($x = 0; $x -lt $iconW; $x++) {
    for ($y = 0; $y -lt $iconH; $y++) { $icon.SetPixel($x, $y, $src.GetPixel($iconX0 + $x, $iconY0 + $y)) }
}

# Render the caption on its own so its ink box can be measured and placed exactly.
$hint = if ($AntiAlias) { [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit }
        else { [System.Drawing.Text.TextRenderingHint]::SingleBitPerPixelGridFit }
$font = New-Object System.Drawing.Font($FontFamily, $FontSizePx, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)
if ($font.FontFamily.Name -ne $FontFamily) { throw "font '$FontFamily' not installed (got '$($font.FontFamily.Name)')" }

$pad = New-Object System.Drawing.Bitmap(400, 60, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$pg = [System.Drawing.Graphics]::FromImage($pad)
$pg.Clear($bg)
$pg.TextRenderingHint = $hint
# Caption colour: the darkest (white bg) or lightest (magenta bg) ink in the shipped caption.
$capColor = $null; $bestScore = -1
for ($x = $iconX1 + 2; $x -le $boxX1; $x++) {
    for ($y = $boxY0; $y -le $boxY1; $y++) {
        $c = $src.GetPixel($x, $y)
        if (-not (Test-Ink $c $bg)) { continue }
        $score = [Math]::Abs($c.R - $bg.R) + [Math]::Abs($c.G - $bg.G) + [Math]::Abs($c.B - $bg.B)
        if ($score -gt $bestScore) { $bestScore = $score; $capColor = $c }
    }
}
if ($null -eq $capColor) { throw 'could not sample the caption colour' }
Write-Output ("caption colour {0:X2}{1:X2}{2:X2}{3:X2}" -f $capColor.A, $capColor.R, $capColor.G, $capColor.B)
$brush = New-Object System.Drawing.SolidBrush($capColor)
$pg.DrawString($Text, $font, $brush, 20.0, 15.0, (New-Object System.Drawing.StringFormat))
$pg.Dispose()

$tx0 = 9999; $tx1 = -1; $ty0 = 9999; $ty1 = -1
for ($x = 0; $x -lt $pad.Width; $x++) {
    for ($y = 0; $y -lt $pad.Height; $y++) {
        if (Test-Ink $pad.GetPixel($x, $y) $bg) {
            if ($x -lt $tx0) { $tx0 = $x }; if ($x -gt $tx1) { $tx1 = $x }
            if ($y -lt $ty0) { $ty0 = $y }; if ($y -gt $ty1) { $ty1 = $y }
        }
    }
}
$textW = $tx1 - $tx0 + 1; $textH = $ty1 - $ty0 + 1
Write-Output ("caption '{0}' renders {1}x{2}" -f $Text, $textW, $textH)

# Lay the group out centred in the content box, as the shipped buttons are.
$groupW = $iconW + $Gap + $textW
$newIconX = $boxX0 + [int][Math]::Round((($boxX1 - $boxX0 + 1) - $groupW) / 2.0)
$newTextX = $newIconX + $iconW + $Gap
$iconCenterY = ($iconY0 + $iconY1) / 2.0
$newTextY = [int][Math]::Round($iconCenterY - $textH / 2.0) + $TextDy
Write-Output ("layout icon x {0}, caption x {1} y {2} (group {3}px)" -f $newIconX, $newTextX, $newTextY, $groupW)

$dst = New-Object System.Drawing.Bitmap($src)
$g = [System.Drawing.Graphics]::FromImage($dst)
$g.CompositingMode = [System.Drawing.Drawing2D.CompositingMode]::SourceCopy
$g.FillRectangle((New-Object System.Drawing.SolidBrush($bg)),
                 $boxX0, $boxY0, ($boxX1 - $boxX0 + 1), ($boxY1 - $boxY0 + 1))
$g.Dispose()

for ($x = 0; $x -lt $iconW; $x++) {
    for ($y = 0; $y -lt $iconH; $y++) { $dst.SetPixel($newIconX + $x, $iconY0 + $y, $icon.GetPixel($x, $y)) }
}
for ($x = 0; $x -lt $textW; $x++) {
    for ($y = 0; $y -lt $textH; $y++) {
        $c = $pad.GetPixel($tx0 + $x, $ty0 + $y)
        $px = $newTextX + $x; $py = $newTextY + $y
        if ($px -ge $boxX0 -and $px -le $boxX1 -and $py -ge $boxY0 -and $py -le $boxY1) { $dst.SetPixel($px, $py, $c) }
    }
}

$dst.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
Write-Output ("wrote {0}" -f $Out)
$src.Dispose(); $dst.Dispose(); $pad.Dispose(); $icon.Dispose(); $font.Dispose()
