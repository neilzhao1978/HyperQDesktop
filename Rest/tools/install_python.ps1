<#
.SYNOPSIS
    Install Python on Windows, non-interactively, and add it to PATH.

.DESCRIPTION
    Tries winget first (built into Windows 11). If winget is unavailable,
    falls back to downloading the official python.org installer and running
    a silent install. Verifies the result at the end.

.PARAMETER Version
    Python version to install via the python.org fallback (e.g. 3.12.7).
    Ignored when winget is used (winget installs its latest packaged build).

.PARAMETER AllUsers
    Install for all users (requires running as Administrator). Default is
    a per-user install, which does not need admin rights.

.EXAMPLE
    .\install_python.ps1
    .\install_python.ps1 -Version 3.12.7
    .\install_python.ps1 -AllUsers        # run from an elevated PowerShell
#>

[CmdletBinding()]
param(
    [string]$Version = "3.12.7",
    [switch]$AllUsers
)

$ErrorActionPreference = "Stop"

function Test-Python {
    foreach ($cmd in @("python", "py")) {
        $exe = Get-Command $cmd -ErrorAction SilentlyContinue
        if ($exe) {
            try {
                $v = & $exe.Source --version 2>&1
                if ($LASTEXITCODE -eq 0 -and $v -match "Python") {
                    return $v.ToString().Trim()
                }
            } catch { }
        }
    }
    return $null
}

# --- 0. Already installed? --------------------------------------------------
$existing = Test-Python
if ($existing) {
    Write-Host "Python already installed: $existing" -ForegroundColor Green
    Write-Host "Nothing to do. (Delete/upgrade manually if you want a different version.)"
    return
}

# --- 1. Prefer winget -------------------------------------------------------
$winget = Get-Command winget -ErrorAction SilentlyContinue
if ($winget) {
    Write-Host "Installing Python via winget..." -ForegroundColor Cyan
    $scopeArgs = @()
    if ($AllUsers) { $scopeArgs = @("--scope", "machine") } else { $scopeArgs = @("--scope", "user") }
    # Python.Python.3.12 is the winget package id for the 3.12 line.
    & winget install --id Python.Python.3.12 --exact --silent `
        --accept-package-agreements --accept-source-agreements @scopeArgs
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "winget install returned exit code $LASTEXITCODE; falling back to direct download."
    } else {
        # Refresh PATH for the current session so verification below can find it.
        $env:Path = [System.Environment]::GetEnvironmentVariable("Path", "Machine") + ";" +
                    [System.Environment]::GetEnvironmentVariable("Path", "User")
        $ok = Test-Python
        if ($ok) {
            Write-Host "Installed: $ok" -ForegroundColor Green
            return
        }
        Write-Warning "winget reported success but python not found on PATH yet; trying direct download."
    }
}

# --- 2. Fallback: download official installer -------------------------------
$arch = if ([Environment]::Is64BitOperatingSystem) { "amd64" } else { "win32" }
$file = "python-$Version-$arch.exe"
$url  = "https://www.python.org/ftp/python/$Version/$file"
$dest = Join-Path $env:TEMP $file

Write-Host "Downloading $url ..." -ForegroundColor Cyan
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
Invoke-WebRequest -Uri $url -OutFile $dest -UseBasicParsing

Write-Host "Running silent install..." -ForegroundColor Cyan
# https://docs.python.org/3/using/windows.html#installing-without-ui
$installArgs = @(
    "/quiet",
    "PrependPath=1",          # add python + Scripts to PATH
    "Include_pip=1",
    "Include_launcher=1"
)
if ($AllUsers) {
    $installArgs += "InstallAllUsers=1"
} else {
    $installArgs += "InstallAllUsers=0"
}

$proc = Start-Process -FilePath $dest -ArgumentList $installArgs -Wait -PassThru
if ($proc.ExitCode -ne 0) {
    throw "Python installer failed with exit code $($proc.ExitCode)."
}

Remove-Item $dest -ErrorAction SilentlyContinue

# Refresh PATH for the current session.
$env:Path = [System.Environment]::GetEnvironmentVariable("Path", "Machine") + ";" +
            [System.Environment]::GetEnvironmentVariable("Path", "User")

# --- 3. Verify --------------------------------------------------------------
$final = Test-Python
if ($final) {
    Write-Host "Installed: $final" -ForegroundColor Green
    & python -m pip --version
} else {
    Write-Warning "Install finished but python is not visible in this session."
    Write-Warning "Open a NEW terminal and run 'python --version' to confirm."
}
