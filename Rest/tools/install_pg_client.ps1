<#
.SYNOPSIS
    Install the PostgreSQL client tools (pg_dump, pg_restore, psql) on Windows
    and add them to PATH.

.DESCRIPTION
    Method 'winget' (default): installs the PostgreSQL package via winget
        (Windows 11 built-in). This includes the full server, but pg_dump &
        friends come with it. Then locates the newest
        C:\Program Files\PostgreSQL\<ver>\bin and persists it to your PATH.

    Method 'zip': downloads the official EnterpriseDB "binaries" zip (client +
        server binaries, NO installer, NO admin, NO service), extracts it to
        -InstallDir, and adds its bin folder to PATH. Best if you only want the
        command-line tools without installing a database service.

.PARAMETER Method
    winget | zip | auto   (auto = try winget, fall back to zip). Default: auto.

.PARAMETER ZipUrl
    Direct URL to the PostgreSQL Windows x64 *binaries* zip, used by the zip
    method. Get the current link from:
        https://www.enterprisedb.com/download-postgresql-binaries
    (pick "Windows x86-64", the "zip archive"). Example filename:
        postgresql-16.4-1-windows-x64-binaries.zip

.PARAMETER InstallDir
    Where the zip method extracts to. Default: C:\pgsql

.EXAMPLE
    .\install_pg_client.ps1
    .\install_pg_client.ps1 -Method zip -ZipUrl "https://.../postgresql-16.4-1-windows-x64-binaries.zip"
#>

[CmdletBinding()]
param(
    [ValidateSet("auto", "winget", "zip")]
    [string]$Method = "auto",
    [string]$ZipUrl = "",
    [string]$InstallDir = "C:\pgsql"
)

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

function Test-PgDump {
    $c = Get-Command pg_dump -ErrorAction SilentlyContinue
    if ($c) {
        try {
            $v = & $c.Source --version 2>&1
            if ($LASTEXITCODE -eq 0) { return $v.ToString().Trim() }
        } catch { }
    }
    return $null
}

function Add-ToUserPath([string]$dir) {
    if (-not (Test-Path $dir)) { throw "Directory to add to PATH does not exist: $dir" }
    $userPath = [Environment]::GetEnvironmentVariable("Path", "User")
    if ($null -eq $userPath) { $userPath = "" }
    $parts = $userPath.Split(';') | Where-Object { $_ -ne "" }
    if ($parts -notcontains $dir) {
        $newPath = ($parts + $dir) -join ';'
        [Environment]::SetEnvironmentVariable("Path", $newPath, "User")
        Write-Host "Added to user PATH: $dir" -ForegroundColor Green
    } else {
        Write-Host "Already on user PATH: $dir"
    }
    # Refresh current session.
    $env:Path = [Environment]::GetEnvironmentVariable("Path", "Machine") + ";" +
                [Environment]::GetEnvironmentVariable("Path", "User")
}

function Find-PgBin {
    # Newest C:\Program Files*\PostgreSQL\<ver>\bin containing pg_dump.exe
    $roots = @("$env:ProgramFiles\PostgreSQL", "${env:ProgramFiles(x86)}\PostgreSQL")
    $candidates = foreach ($r in $roots) {
        if (Test-Path $r) {
            Get-ChildItem $r -Directory -ErrorAction SilentlyContinue |
                Where-Object { Test-Path (Join-Path $_.FullName "bin\pg_dump.exe") } |
                ForEach-Object { Join-Path $_.FullName "bin" }
        }
    }
    if (-not $candidates) { return $null }
    # Sort by version number in the folder name, take the highest.
    $candidates | Sort-Object {
        $n = ($_ -replace '.*\\PostgreSQL\\', '') -replace '\\bin$', ''
        try { [version]("$n.0.0".Split('.')[0..1] -join '.') } catch { [version]"0.0" }
    } | Select-Object -Last 1
}

# --- 0. Already available? --------------------------------------------------
$have = Test-PgDump
if ($have) {
    Write-Host "pg_dump already available: $have" -ForegroundColor Green
    return
}

function Install-Winget {
    $winget = Get-Command winget -ErrorAction SilentlyContinue
    if (-not $winget) { Write-Warning "winget not found."; return $false }

    Write-Host "Installing PostgreSQL via winget (includes client tools)..." -ForegroundColor Cyan
    & winget install --id PostgreSQL.PostgreSQL.16 --exact --silent `
        --accept-package-agreements --accept-source-agreements
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "winget exited with code $LASTEXITCODE."
        return $false
    }
    $bin = Find-PgBin
    if (-not $bin) { Write-Warning "Installed, but could not locate pg_dump.exe."; return $false }
    Add-ToUserPath $bin
    return [bool](Test-PgDump)
}

function Install-Zip {
    if ([string]::IsNullOrWhiteSpace($ZipUrl)) {
        Write-Warning @"
Zip method needs -ZipUrl. Get the current 'Windows x86-64 zip archive' link from:
    https://www.enterprisedb.com/download-postgresql-binaries
then run:
    .\install_pg_client.ps1 -Method zip -ZipUrl "<that url>"
"@
        return $false
    }
    New-Item -ItemType Directory -Force -Path $InstallDir | Out-Null
    $zip = Join-Path $env:TEMP "pg_binaries.zip"
    Write-Host "Downloading $ZipUrl ..." -ForegroundColor Cyan
    Invoke-WebRequest -Uri $ZipUrl -OutFile $zip -UseBasicParsing
    Write-Host "Extracting to $InstallDir ..." -ForegroundColor Cyan
    Expand-Archive -Path $zip -DestinationPath $InstallDir -Force
    Remove-Item $zip -ErrorAction SilentlyContinue

    # The zip typically extracts to <InstallDir>\pgsql\bin
    $bin = Get-ChildItem $InstallDir -Recurse -Filter pg_dump.exe -ErrorAction SilentlyContinue |
           Select-Object -First 1 -ExpandProperty DirectoryName
    if (-not $bin) { Write-Warning "pg_dump.exe not found after extraction."; return $false }
    Add-ToUserPath $bin
    return [bool](Test-PgDump)
}

# --- Dispatch ---------------------------------------------------------------
$ok = $false
switch ($Method) {
    "winget" { $ok = Install-Winget }
    "zip"    { $ok = Install-Zip }
    "auto"   {
        $ok = Install-Winget
        if (-not $ok) {
            Write-Host "Falling back to zip method..." -ForegroundColor Yellow
            $ok = Install-Zip
        }
    }
}

# --- Verify -----------------------------------------------------------------
$final = Test-PgDump
if ($final) {
    Write-Host "Success: $final" -ForegroundColor Green
    Write-Host "Open a NEW terminal (so PATH refreshes), then run your export script."
} else {
    Write-Warning "pg_dump still not on PATH in this session."
    Write-Warning "If install succeeded, open a NEW terminal and run 'pg_dump --version'."
    exit 1
}
