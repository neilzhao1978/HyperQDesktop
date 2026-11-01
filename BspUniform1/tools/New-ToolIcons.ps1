<#
.SYNOPSIS
  Draws the application icons of the launcher's helper tools and writes them as
  multi-size .ico files (16, 20, 24, 32, 40, 48, 64, 256 px, PNG-compressed):

    HyperQBatch\HyperQBatch.ico                 blue, a stack of ECG sheets
    StressExamSplitter\StressExamSplitter.ico   teal, an ECG trace cut into three phases
    PdfMerger\PdfMerger.ico                     red, two pages merging into one PDF
    EcgDataMasker\EcgDataMasker.ico             purple, an ECG sheet with blacked-out lines and a shield
    ECGViewer\ECGViewer.ico                     slate, an ECG trace on grid paper under a magnifier

  Every size is drawn from the same vector shapes, so small sizes stay sharp. Run it
  from any folder; the icons are written next to each project file.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\New-ToolIcons.ps1
#>
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$repo = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$sizes = 16, 20, 24, 32, 40, 48, 64, 256

function Color([string]$hex, [int]$alpha = 255) {
    $c = [Drawing.ColorTranslator]::FromHtml($hex)
    [Drawing.Color]::FromArgb($alpha, $c.R, $c.G, $c.B)
}

function RoundRect([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $p = New-Object Drawing.Drawing2D.GraphicsPath
    $d = 2 * $r
    $p.AddArc($x, $y, $d, $d, 180, 90)
    $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    $p
}

# The tile every icon sits on: a rounded square with a top-to-bottom gradient.
function Tile($g, [string]$top, [string]$bottom) {
    $path = RoundRect 8 8 240 240 44
    $brush = New-Object Drawing.Drawing2D.LinearGradientBrush((New-Object Drawing.Point(0, 8)), (New-Object Drawing.Point(0, 248)), (Color $top), (Color $bottom))
    $g.FillPath($brush, $path)
    $brush.Dispose(); $path.Dispose()
}

# A sheet of paper with a folded corner.
function Sheet($g, [float]$x, [float]$y, [float]$w, [float]$h, $fill, $edge) {
    $fold = $w * 0.22
    $p = New-Object Drawing.Drawing2D.GraphicsPath
    $p.AddLines([Drawing.PointF[]]@(
        (New-Object Drawing.PointF($x, $y)), (New-Object Drawing.PointF(($x + $w - $fold), $y)),
        (New-Object Drawing.PointF(($x + $w), ($y + $fold))), (New-Object Drawing.PointF(($x + $w), ($y + $h))),
        (New-Object Drawing.PointF($x, ($y + $h)))))
    $p.CloseFigure()
    $g.FillPath($fill, $p)
    if ($edge) { $g.DrawPath($edge, $p) }
    $p.Dispose()
}

# An ECG beat pattern from x0 to x1 around the baseline y; amp is the R-wave height.
function EcgPoints([float]$x0, [float]$x1, [float]$y, [float]$amp, [int]$beats) {
    $pts = New-Object 'System.Collections.Generic.List[Drawing.PointF]'
    $step = ($x1 - $x0) / $beats
    $shape = @(@(0, 0), @(0.18, 0), @(0.24, -0.12), @(0.30, 0), @(0.38, 0), @(0.43, 0.22), @(0.50, -1), @(0.57, 0.38),
        @(0.62, 0), @(0.72, 0), @(0.80, -0.24), @(0.88, 0), @(1, 0))
    for ($b = 0; $b -lt $beats; $b++) {
        foreach ($s in $shape) {
            if ($b -gt 0 -and $s[0] -eq 0) { continue }
            $pts.Add((New-Object Drawing.PointF(($x0 + ($b + $s[0]) * $step), ($y + $s[1] * $amp))))
        }
    }
    $pts.ToArray()
}

function Pen([string]$hex, [float]$width, [int]$alpha = 255) {
    $pen = New-Object Drawing.Pen((Color $hex $alpha), $width)
    $pen.LineJoin = 'Round'; $pen.StartCap = 'Round'; $pen.EndCap = 'Round'
    $pen
}

function Draw-Batch($g) {
    Tile $g '#3B8AF0' '#1A55B8'
    $white = New-Object Drawing.SolidBrush((Color '#FFFFFF'))
    $back = New-Object Drawing.SolidBrush((Color '#FFFFFF' 110))
    $mid = New-Object Drawing.SolidBrush((Color '#FFFFFF' 175))
    Sheet $g 92 44 112 136 $back $null
    Sheet $g 72 62 112 136 $mid $null
    Sheet $g 52 80 112 136 $white $null
    $ecg = Pen '#1A55B8' 9
    $g.DrawLines($ecg, (EcgPoints 64 152 162 52 2))
    $lines = Pen '#9DBDEB' 7
    $g.DrawLine($lines, 68, 106, 128, 106)
    $g.DrawLine($lines, 68, 194, 112, 194)
    # A "play" badge: the batch runs by itself.
    $badge = New-Object Drawing.SolidBrush((Color '#FFB21E'))
    $g.FillEllipse($badge, 150, 150, 84, 84)
    $g.DrawEllipse((Pen '#FFFFFF' 8), 150, 150, 84, 84)
    $g.FillPolygon($white, [Drawing.PointF[]]@((New-Object Drawing.PointF(181, 172)), (New-Object Drawing.PointF(181, 212)), (New-Object Drawing.PointF(213, 192))))
}

function Draw-Splitter($g) {
    Tile $g '#22B3A0' '#0F7A6C'
    $card = RoundRect 30 64 196 128 18
    $g.FillPath((New-Object Drawing.SolidBrush((Color '#FFFFFF'))), $card)
    # The three phases in the analyzers' colours: pre-exercise, exercise, recovery.
    $g.SetClip($card)
    $g.FillRectangle((New-Object Drawing.SolidBrush((Color '#DCD3F5'))), 30, 64, 66, 128)
    $g.FillRectangle((New-Object Drawing.SolidBrush((Color '#FBEFAE'))), 96, 64, 64, 128)
    $g.FillRectangle((New-Object Drawing.SolidBrush((Color '#CDEFD2'))), 160, 64, 66, 128)
    $g.ResetClip()
    $g.DrawLines((Pen '#0F5F55' 9), (EcgPoints 38 218 144 56 3))
    # Two cut markers above and below the card.
    $cut = Pen '#FFFFFF' 10
    foreach ($x in 96, 160) {
        $g.DrawLine($cut, $x, 40, $x, 216)
        $g.FillPolygon((New-Object Drawing.SolidBrush((Color '#FFFFFF'))), [Drawing.PointF[]]@(
            (New-Object Drawing.PointF(($x - 16), 30)), (New-Object Drawing.PointF(($x + 16), 30)), (New-Object Drawing.PointF($x, 50))))
    }
    $card.Dispose()
}

function Draw-PdfMerger($g) {
    Tile $g '#EE5A43' '#B5301F'
    $back = New-Object Drawing.SolidBrush((Color '#FFFFFF' 150))
    $white = New-Object Drawing.SolidBrush((Color '#FFFFFF'))
    Sheet $g 30 40 74 92 $back $null
    Sheet $g 30 140 74 92 $back $null
    # Arrows from both pages into the merged one.
    $arrow = Pen '#FFFFFF' 12
    $g.DrawBezier($arrow, 108, 86, 128, 86, 124, 128, 138, 128)
    $g.DrawBezier($arrow, 108, 186, 128, 186, 124, 128, 138, 128)
    $g.FillPolygon($white, [Drawing.PointF[]]@((New-Object Drawing.PointF(132, 110)), (New-Object Drawing.PointF(132, 146)), (New-Object Drawing.PointF(152, 128))))
    Sheet $g 140 60 92 136 $white $null
    $band = RoundRect 132 140 92 40 8
    $g.FillPath((New-Object Drawing.SolidBrush((Color '#B5301F'))), $band)
    $font = New-Object Drawing.Font('Arial', 26, [Drawing.FontStyle]::Bold, [Drawing.GraphicsUnit]::Pixel)
    $format = New-Object Drawing.StringFormat
    $format.Alignment = 'Center'; $format.LineAlignment = 'Center'
    $g.DrawString('PDF', $font, $white, (New-Object Drawing.RectangleF(132, 141, 92, 40)), $format)
    $lines = Pen '#F3B3A8' 7
    $g.DrawLine($lines, 154, 96, 210, 96)
    $g.DrawLine($lines, 154, 118, 196, 118)
}

function Draw-Masker($g) {
    Tile $g '#8B5CF6' '#5B32B5'
    $white = New-Object Drawing.SolidBrush((Color '#FFFFFF'))
    Sheet $g 40 34 132 176 $white $null
    # Blacked-out lines where the patient's name and ID were.
    $bar = New-Object Drawing.SolidBrush((Color '#2B2140'))
    $g.FillRectangle($bar, 58, 58, 74, 16)
    $g.FillRectangle($bar, 58, 84, 52, 16)
    $g.DrawLines((Pen '#5B32B5' 9), (EcgPoints 52 162 160 46 2))
    # A shield badge: the data is protected.
    $shield = New-Object Drawing.Drawing2D.GraphicsPath
    $shield.AddLines([Drawing.PointF[]]@(
        (New-Object Drawing.PointF(190, 128)), (New-Object Drawing.PointF(230, 142)), (New-Object Drawing.PointF(230, 176)),
        (New-Object Drawing.PointF(190, 228)), (New-Object Drawing.PointF(150, 176)), (New-Object Drawing.PointF(150, 142))))
    $shield.CloseFigure()
    $g.FillPath((New-Object Drawing.SolidBrush((Color '#22B573'))), $shield)
    $g.DrawPath((Pen '#FFFFFF' 8), $shield)
    $g.DrawLines((Pen '#FFFFFF' 11), [Drawing.PointF[]]@((New-Object Drawing.PointF(171, 175)), (New-Object Drawing.PointF(185, 190)), (New-Object Drawing.PointF(211, 160))))
}

function Draw-Viewer($g) {
    Tile $g '#3E5675' '#1C2B40'
    # A strip of ECG paper with its pink grid.
    $paper = RoundRect 26 50 204 136 14
    $g.FillPath((New-Object Drawing.SolidBrush((Color '#FFF4F4'))), $paper)
    $g.SetClip($paper)
    $grid = Pen '#F4B6B6' 3
    for ($x = 26; $x -le 230; $x += 34) { $g.DrawLine($grid, $x, 50, $x, 186) }
    for ($y = 50; $y -le 186; $y += 34) { $g.DrawLine($grid, 26, $y, 230, $y) }
    $g.ResetClip()
    $g.DrawLines((Pen '#1C2B40' 9), (EcgPoints 34 222 136 64 2))
    # A magnifier badge: the recording is looked at, not changed.
    $g.DrawLine((Pen '#FFFFFF' 24), 196, 196, 230, 230)
    $g.DrawLine((Pen '#F0A531' 14), 196, 196, 228, 228)
    $g.FillEllipse((New-Object Drawing.SolidBrush((Color '#FFFFFF' 190))), 132, 132, 76, 76)
    $g.DrawEllipse((Pen '#FFFFFF' 20), 132, 132, 76, 76)
    $g.DrawEllipse((Pen '#F0A531' 11), 132, 132, 76, 76)
    $paper.Dispose()
}

# One icon image: PNG for 256 px, a 32-bit DIB below that. .NET's System.Drawing.Icon (used
# by WinForms) cannot read PNG entries of the small sizes.
function Encode-Entry([Drawing.Bitmap]$bmp) {
    $size = $bmp.Width
    $ms = New-Object IO.MemoryStream
    if ($size -ge 256) {
        $bmp.Save($ms, [Drawing.Imaging.ImageFormat]::Png)
        return , $ms.ToArray()
    }
    $data = $bmp.LockBits((New-Object Drawing.Rectangle(0, 0, $size, $size)), 'ReadOnly', [Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $pixels = New-Object byte[] ($data.Stride * $size)
    [Runtime.InteropServices.Marshal]::Copy($data.Scan0, $pixels, 0, $pixels.Length)
    $bmp.UnlockBits($data)
    $maskStride = [int]([Math]::Ceiling($size / 32.0) * 4)
    $w = New-Object IO.BinaryWriter($ms)
    # BITMAPINFOHEADER; the height counts the colour rows and the AND mask rows.
    $w.Write([uint32]40); $w.Write([int32]$size); $w.Write([int32](2 * $size))
    $w.Write([uint16]1); $w.Write([uint16]32); $w.Write([uint32]0)
    $w.Write([uint32]($size * $size * 4 + $maskStride * $size))
    $w.Write([int32]0); $w.Write([int32]0); $w.Write([uint32]0); $w.Write([uint32]0)
    for ($row = $size - 1; $row -ge 0; $row--) { $w.Write($pixels, $row * $data.Stride, $size * 4) }
    $w.Write((New-Object byte[] ($maskStride * $size)))
    $w.Flush()
    , $ms.ToArray()
}

function Write-Icon([string]$file, [scriptblock]$draw) {
    $images = foreach ($size in $sizes) {
        $bmp = New-Object Drawing.Bitmap($size, $size, [Drawing.Imaging.PixelFormat]::Format32bppArgb)
        $g = [Drawing.Graphics]::FromImage($bmp)
        $g.SmoothingMode = 'AntiAlias'; $g.PixelOffsetMode = 'HighQuality'; $g.TextRenderingHint = 'AntiAliasGridFit'
        $g.ScaleTransform($size / 256.0, $size / 256.0)
        & $draw $g
        $g.Dispose()
        , (Encode-Entry $bmp)
        $bmp.Dispose()
    }
    # ICO: header, one 16-byte directory entry per image, then the PNG data.
    $out = New-Object IO.MemoryStream
    $w = New-Object IO.BinaryWriter($out)
    $w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$sizes.Count)
    $offset = 6 + 16 * $sizes.Count
    for ($i = 0; $i -lt $sizes.Count; $i++) {
        $s = if ($sizes[$i] -ge 256) { 0 } else { $sizes[$i] }
        $w.Write([byte]$s); $w.Write([byte]$s); $w.Write([byte]0); $w.Write([byte]0)
        $w.Write([uint16]1); $w.Write([uint16]32)
        $w.Write([uint32]$images[$i].Length); $w.Write([uint32]$offset)
        $offset += $images[$i].Length
    }
    foreach ($img in $images) { $w.Write($img) }
    $w.Flush()
    [IO.File]::WriteAllBytes($file, $out.ToArray())
    Write-Host "Wrote $file"
}

Write-Icon (Join-Path $repo 'HyperQBatch\HyperQBatch.ico') ${function:Draw-Batch}
Write-Icon (Join-Path $repo 'StressExamSplitter\StressExamSplitter.ico') ${function:Draw-Splitter}
Write-Icon (Join-Path $repo 'PdfMerger\PdfMerger.ico') ${function:Draw-PdfMerger}
Write-Icon (Join-Path $repo 'EcgDataMasker\EcgDataMasker.ico') ${function:Draw-Masker}
Write-Icon (Join-Path $repo 'ECGViewer\ECGViewer.ico') ${function:Draw-Viewer}
