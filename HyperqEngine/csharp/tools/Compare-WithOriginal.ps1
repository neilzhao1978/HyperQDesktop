<#
.SYNOPSIS
    Comparison test: HyperqAnalyze.exe against the original HyperQ analyzers on real recordings.

.DESCRIPTION
    For every recording (Edan XML, or Schiller XML with its .ful) the original analyzer's command-line
    tool (Rest\...\HyperQAnalysisRestCli.exe or HyperQStress\...\HyperQAnalysisCli.exe, Release x64 builds)
    writes the reference _bsp, HyperqAnalyze.exe writes its own, and HyperqCompare.exe compares the two
    (UniqueId, Created and Modified ignored; everything else byte for byte and field by field).

    Nothing is written inside the repository. Under -WorkDir the script keeps:
      analyzers\  copies of the two original analyzers' Release folders, each with its own Config\bsp.properties
      <config>\   per configuration: ref\<name>_bsp from the original analyzer, new\<name>_bsp from HyperqAnalyze,
                  and compare.txt; each recording is copied to in\r01.XML / s01.XML ... (rest / stress) only while
                  it is analysed (copies are deleted afterwards: the drive may be small)
      names.csv   which recording each copy came from (patient data stays outside the repo)

    Configurations:
      Default  the Python tool's defaults (analyze/config.py) written into both analyzers' bsp.properties;
               HyperqAnalyze runs without options.
      Site     the analyzers' own bin\x64\Release\Config\bsp.properties as they are on this PC;
               HyperqAnalyze gets the same values through --set / --protocol.

.PARAMETER Recordings
    Folders and/or files. Folders are searched (not recursively) for *.xml without "_vis" in the name.
.PARAMETER Config
    Default, Site or Both (default Both).
.PARAMETER Limit
    Use at most this many recordings of each kind (rest / stress); 0 = all.
.EXAMPLE
    .\Compare-WithOriginal.ps1 -Recordings $env:USERPROFILE\Desktop\TestData -Limit 10
#>
param(
    [Parameter(Mandatory = $true)][string[]]$Recordings,
    [string]$WorkDir = (Join-Path $env:TEMP 'hyperq-compare'),
    [ValidateSet('Default', 'Site', 'Both')][string]$Config = 'Both',
    [int]$Limit = 0
)

$ErrorActionPreference = 'Stop'
$csharp = Split-Path -Parent $PSScriptRoot
$repo = Split-Path -Parent (Split-Path -Parent $csharp)
$exe = Join-Path $csharp 'HyperqAnalyze\bin\x64\Release\net48\HyperqAnalyze.exe'
$cmp = Join-Path $csharp 'HyperqCompare\bin\x64\Release\net48\HyperqCompare.exe'
foreach ($p in @($exe, $cmp)) { if (-not (Test-Path $p)) { throw "Build HyperqEngine.sln (Release|x64) first: $p is missing" } }
$origin = @{
    Rest   = Join-Path $repo 'Rest\bin\x64\Release'
    Stress = Join-Path $repo 'HyperQStress\bin\x64\Release'
}
$cliName = @{ Rest = 'HyperQAnalysisRestCli.exe'; Stress = 'HyperQAnalysisCli.exe' }
foreach ($k in $origin.Keys) {
    if (-not (Test-Path (Join-Path $origin[$k] "net48\$($cliName[$k])"))) { throw "Build the original $k analyzer (Release|x64) first" }
}

# ---- recordings ---------------------------------------------------------------------------------------
function Get-Kind([string]$path) {
    # Edan: exerciseTime "onset recovery" with onset > 0 = stress; Schiller: <rectype>EXERCISE_ECG = stress
    $fs = [IO.File]::OpenRead($path)
    try {
        $buf = New-Object byte[] 262144
        $n = $fs.Read($buf, 0, $buf.Length)
        $head = [Text.Encoding]::UTF8.GetString($buf, 0, $n)
    } finally { $fs.Close() }
    if ($head -match '<exerciseTime[^>]*value="\s*(-?\d+)\s') { if ([int]$Matches[1] -gt 0) { return 'Stress' } else { return 'Rest' } }
    if ($head -match '(?i)<rectype>\s*EXERCISE_ECG') { return 'Stress' }
    return 'Rest'
}

$files = @()
foreach ($r in $Recordings) {
    if (Test-Path $r -PathType Container) {
        $files += Get-ChildItem -Path $r -File | Where-Object { $_.Extension -ieq '.xml' -and $_.Name -notmatch '_vis' } | ForEach-Object { $_.FullName }
    } else { $files += (Resolve-Path $r).Path }
}
$byKind = @{ Rest = @(); Stress = @() }
foreach ($f in ($files | Sort-Object)) { $byKind[(Get-Kind $f)] += $f }
foreach ($k in @('Rest', 'Stress')) {
    if ($Limit -gt 0 -and $byKind[$k].Count -gt $Limit) { $byKind[$k] = $byKind[$k][0..($Limit - 1)] }
}
Write-Host ("Recordings: {0} rest, {1} stress" -f $byKind.Rest.Count, $byKind.Stress.Count)

New-Item -ItemType Directory -Force $WorkDir | Out-Null
$names = @()
$plan = @()
foreach ($k in @('Rest', 'Stress')) {
    $i = 0
    foreach ($f in $byKind[$k]) {
        $i++
        $short = ('{0}{1:D2}' -f ($(if ($k -eq 'Rest') { 'r' } else { 's' }), $i))
        $plan += [pscustomobject]@{ Kind = $k; Name = $short; Source = $f }
        $names += [pscustomobject]@{ Copy = $short; Kind = $k; Source = $f }
    }
}
$names | Export-Csv -NoTypeInformation -Encoding UTF8 (Join-Path $WorkDir 'names.csv')

# ---- analyzer copies and configurations ---------------------------------------------------------------
function Read-Properties([string]$path) {
    $h = @{}
    foreach ($line in [IO.File]::ReadAllLines($path)) {
        $t = $line.Trim()
        if ($t -eq '' -or $t.StartsWith('#')) { continue }
        $parts = $t -split '\s+', 2
        $h[$parts[0].ToUpperInvariant()] = $(if ($parts.Count -gt 1) { $parts[1].Trim() } else { '' })
    }
    return $h
}

$defaults = @{
    Rest   = "HQ_RAZ_THRESHOLD 8`r`nHQ_MIN_POS_LEADS 4`r`nHQ_MAX_QRS 200`r`nFILTER_POWERLINE 50`r`n"
    Stress = "HQ_ABS_REDUCTION 1`r`nHQ_REL_REDUCTION 50`r`nHQ_MAX_QRS 119`r`nHQ_MIN_POS_LEADS 3`r`nHQ_MIN_VALID_LEADS 9`r`nHQ_ONSET -100`r`nHQ_OFFSET 20`r`nFILTER_POWERLINE 50`r`nPROTOCOL`r`n"
}

$configs = $(if ($Config -eq 'Both') { @('Default', 'Site') } else { @($Config) })
$results = @()
foreach ($cfg in $configs) {
    $cfgDir = Join-Path $WorkDir $cfg
    foreach ($sub in @('ref', 'new', 'in')) { New-Item -ItemType Directory -Force (Join-Path $cfgDir $sub) | Out-Null }
    $cli = @{}
    $opts = @{}
    foreach ($k in @('Rest', 'Stress')) {
        $dst = Join-Path $WorkDir "analyzers\$cfg\$k"
        if (-not (Test-Path (Join-Path $dst "net48\$($cliName[$k])"))) {
            New-Item -ItemType Directory -Force $dst | Out-Null
            Copy-Item -Recurse -Force (Join-Path $origin[$k] 'net48') $dst
            Copy-Item -Recurse -Force (Join-Path $origin[$k] 'Config') $dst
        }
        $props = Join-Path $dst 'Config\bsp.properties'
        if ($cfg -eq 'Default') {
            [IO.File]::WriteAllText($props, $defaults[$k], (New-Object Text.UTF8Encoding($false)))
            $opts[$k] = @()
        } else {
            Copy-Item -Force (Join-Path $origin[$k] 'Config\bsp.properties') $props
            $p = Read-Properties $props
            if ($k -eq 'Rest') {
                $map = @{ HQ_RAZ_THRESHOLD = 'RazThreshlod'; HQ_MIN_POS_LEADS = 'minPositiveLeads'; HQ_MAX_QRS = 'maxQRS'; FILTER_POWERLINE = 'PowerLine' }
            } else {
                $map = @{ HQ_ABS_REDUCTION = 'AbsReduction'; HQ_REL_REDUCTION = 'RelReduction'; HQ_MAX_QRS = 'MaxQRS'; HQ_MIN_POS_LEADS = 'MinPosLeads';
                          HQ_MIN_VALID_LEADS = 'MinValidLeads'; HQ_ONSET = 'OnSet'; HQ_OFFSET = 'OffSet'; FILTER_POWERLINE = 'PowerLineFilter' }
            }
            $o = @()
            foreach ($key in $map.Keys) { if ($p.ContainsKey($key) -and $p[$key] -ne '') { $o += @('--set', "$($map[$key])=$($p[$key])") } }
            if ($k -eq 'Rest' -and $p.ContainsKey('HQ_AGE_THRESHOLD') -and $p['HQ_AGE_THRESHOLD'] -ne '') {
                # BSPAppSettings: on unless "0" or "false"; HyperqAnalyze takes it as 1 / 0
                $age = $(if ($p['HQ_AGE_THRESHOLD'].Trim() -eq '0' -or $p['HQ_AGE_THRESHOLD'].Trim() -ieq 'false') { 0 } else { 1 })
                $o += @('--set', "HQ_AGE_THRESHOLD=$age")
            }
            if ($k -eq 'Stress') {
                if ($p.ContainsKey('HQ_REL_REDUCTION')) { $o += @('--set', "RelReductionThr=$($p['HQ_REL_REDUCTION'])") }
                if ($p.ContainsKey('HQ_ABS_REDUCTION')) { $o += @('--set', "AbsReductionThr=$($p['HQ_ABS_REDUCTION'])") }
                if ($p.ContainsKey('PROTOCOL')) { $o += @('--protocol', $p['PROTOCOL']) }
            }
            $opts[$k] = $o
        }
        $cli[$k] = Join-Path $dst "net48\$($cliName[$k])"
    }

    $report = @()
    foreach ($item in $plan) {
        $in = Join-Path $cfgDir "in\$($item.Name).XML"
        Copy-Item -Force $item.Source $in
        $ful = [IO.Path]::ChangeExtension($item.Source, '.ful')
        if (Test-Path $ful) { Copy-Item -Force $ful ([IO.Path]::ChangeExtension($in, '.ful')) }
        $refBsp = Join-Path $cfgDir "ref\$($item.Name)_bsp"
        $newBsp = Join-Path $cfgDir "new\$($item.Name)_bsp"
        Remove-Item -Force -ErrorAction SilentlyContinue $refBsp, $newBsp, ([IO.Path]::ChangeExtension($in, $null).TrimEnd('.') + '_bsp')

        # PowerShell 5.1 turns a native program's stderr into an error record; with 'Stop' that would end the script
        $ErrorActionPreference = 'Continue'
        $t0 = Get-Date
        $null = & $cli[$item.Kind] -hqlab -force -lang en $in 2>&1
        $tRef = ((Get-Date) - $t0).TotalSeconds
        $produced = Join-Path (Split-Path $in) "$($item.Name)_bsp"
        if (Test-Path $produced) { Move-Item -Force $produced $refBsp }

        $t0 = Get-Date
        $null = & $exe $in $newBsp @($opts[$item.Kind]) 2>&1
        $tNew = ((Get-Date) - $t0).TotalSeconds
        $ErrorActionPreference = 'Stop'

        if (-not (Test-Path $refBsp) -and -not (Test-Path $newBsp)) { $verdict = 'BOTH REJECTED'; $detail = @('neither tool wrote a _bsp (not an analysable recording)') }
        elseif (-not (Test-Path $refBsp)) { $verdict = 'NO REFERENCE'; $detail = @('the original analyzer wrote no _bsp') }
        elseif (-not (Test-Path $newBsp)) { $verdict = 'NO OUTPUT'; $detail = @('HyperqAnalyze wrote no _bsp') }
        else {
            $detail = @(& $cmp $newBsp $refBsp)
            $verdict = $(if ($LASTEXITCODE -eq 0) { 'IDENTICAL' } else { 'DIFFERENT' })
            if ($verdict -eq 'DIFFERENT') {
                # The original Stress engine reads past a buffer (UB-6, GetLeadROI), so its QRS window can change from run
                # to run. Rerun it: if its own runs disagree, the file is reported as ORIGINAL VARIES (and which run matched).
                $ErrorActionPreference = 'Continue'
                $runs = @()
                for ($k = 1; $k -le 3; $k++) {
                    $null = & $cli[$item.Kind] -hqlab -force -lang en $in 2>&1
                    $again = Join-Path $cfgDir "ref\$($item.Name)_bsp.run$k"
                    if (Test-Path $produced) { Move-Item -Force $produced $again; $runs += $again }
                }
                $ErrorActionPreference = 'Stop'
                $varies = $false
                $matchRun = 0
                for ($k = 0; $k -lt $runs.Count; $k++) {
                    $null = & $cmp $runs[$k] $refBsp
                    if ($LASTEXITCODE -ne 0) { $varies = $true }
                    $null = & $cmp $newBsp $runs[$k]
                    if ($LASTEXITCODE -eq 0 -and $matchRun -eq 0) { $matchRun = $k + 1 }
                }
                if ($varies) {
                    $verdict = 'ORIGINAL VARIES'
                    $detail = @("the original analyzer's own reruns differ from its first run; HyperqAnalyze matches rerun " +
                                $(if ($matchRun -gt 0) { $matchRun } else { 'none' }) + ' (first run differences below)') + $detail
                    if ($matchRun -eq 0) { $verdict = 'DIFFERENT' }
                }
            }
        }
        # recordings are 15-50 MB each: drop the copy once both tools have run (the _bsp files stay)
        Remove-Item -Force -ErrorAction SilentlyContinue $in, ([IO.Path]::ChangeExtension($in, '.ful')),
            (Join-Path (Split-Path $in) "$($item.Name)_vis.xml")
        $line = '{0,-8} {1,-4} {2,-6} {3,-12} original {4,5:F1} s, HyperqAnalyze {5,5:F1} s' -f $cfg, $item.Name, $item.Kind, $verdict, $tRef, $tNew
        Write-Host $line
        $report += $line
        if ($verdict -ne 'IDENTICAL') { $report += ($detail | ForEach-Object { '    ' + $_ }) }
        $results += [pscustomobject]@{ Config = $cfg; Name = $item.Name; Kind = $item.Kind; Verdict = $verdict }
    }
    $report | Set-Content -Encoding UTF8 (Join-Path $cfgDir 'compare.txt')
}

Write-Host ''
Write-Host 'Summary'
$results | Group-Object Config, Kind, Verdict | Sort-Object Name | ForEach-Object { Write-Host ('  {0,-34} {1,3}' -f $_.Name, $_.Count) }
Write-Host "Details: $WorkDir\<config>\compare.txt; copy names: $WorkDir\names.csv"
if (@($results | Where-Object { $_.Verdict -notin @('IDENTICAL', 'BOTH REJECTED', 'ORIGINAL VARIES') }).Count -gt 0) { exit 1 }
exit 0
