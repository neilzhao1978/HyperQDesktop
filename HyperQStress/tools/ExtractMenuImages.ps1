# Extract named Bitmap entries from a .resx into PNG files.
param(
    [Parameter(Mandatory=$true)][string]$Resx,
    [Parameter(Mandatory=$true)][string]$OutDir,
    [Parameter(Mandatory=$true)][string[]]$Names
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

# powershell.exe -File passes "a,b,c" as one string; split it back out.
$Names = @($Names | ForEach-Object { $_ -split ',' } | Where-Object { $_ })

$null = New-Item -ItemType Directory -Force -Path $OutDir
$reader = New-Object System.Resources.ResXResourceReader((Resolve-Path $Resx).Path)
try {
    foreach ($entry in $reader.GetEnumerator()) {
        if ($Names -contains $entry.Key) {
            $bmp = [System.Drawing.Bitmap]$entry.Value
            $path = Join-Path $OutDir ("{0}.png" -f $entry.Key)
            $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
            Write-Host ("{0}  {1}x{2}  {3}" -f $entry.Key, $bmp.Width, $bmp.Height, $bmp.PixelFormat)
        }
    }
} finally { $reader.Close() }
