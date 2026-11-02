# Pull a named image out of the built exe's embedded Properties.Resources, the
# same way ResourcesUtils.GetImageByName does at runtime. Run under 32-bit
# PowerShell (C:\Windows\SysWOW64\WindowsPowerShell\v1.0\powershell.exe).
param(
    [Parameter(Mandatory=$true)][string]$Exe,
    [Parameter(Mandatory=$true)][string]$Name,
    [Parameter(Mandatory=$true)][string]$Out
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$asm = [System.Reflection.Assembly]::LoadFrom((Resolve-Path $Exe).Path)
$rm = New-Object System.Resources.ResourceManager(($asm.GetName().Name + '.Properties.Resources'), $asm)
$bmp = [System.Drawing.Bitmap]$rm.GetObject($Name)
if ($null -eq $bmp) { throw "no image named $Name in the exe" }
$bmp.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
Write-Output ("{0}: {1}x{2} -> {3}" -f $Name, $bmp.Width, $bmp.Height, $Out)
