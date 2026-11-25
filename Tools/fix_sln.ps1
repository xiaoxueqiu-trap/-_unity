# Strip duplicate ".Player.csproj" projects from the .sln (VS cannot load duplicate names).
param([string]$sln)
if (-not $sln -or -not (Test-Path $sln)) {
    $root = Split-Path $PSScriptRoot
    $sln = (Get-ChildItem $root -Filter *.sln | Select-Object -First 1).FullName
}
if (-not $sln -or -not (Test-Path $sln)) { exit 0 }
$lines = [System.IO.File]::ReadAllLines($sln, [System.Text.Encoding]::UTF8)
$drop = New-Object 'System.Collections.Generic.HashSet[string]'
$out = New-Object 'System.Collections.Generic.List[string]'
$i = 0
while ($i -lt $lines.Length) {
    $l = $lines[$i]
    if ($l -match '^Project\("\{[^}]+\}"\)\s*=\s*"([^"]+)",\s*"([^"]+)",\s*"\{([^}]+)\}"') {
        if ($matches[2].ToLower().EndsWith('.player.csproj')) {
            [void]$drop.Add($matches[3])
            $j = $i + 1
            while ($j -lt $lines.Length -and -not $lines[$j].StartsWith('EndProject')) { $j++ }
            $i = $j + 1
            continue
        }
    }
    $out.Add($l) | Out-Null
    $i++
}
if ($drop.Count -gt 0) {
    $final = New-Object 'System.Collections.Generic.List[string]'
    foreach ($l in $out) {
        if ($l -match '^\s*\{([^}]+)\}\.' -and $drop.Contains($matches[1])) { continue }
        $final.Add($l) | Out-Null
    }
    [System.IO.File]::WriteAllLines($sln, $final, (New-Object System.Text.UTF8Encoding($true)))
    Write-Host ("[open_cs] removed " + $drop.Count + " duplicate Player projects")
} else {
    Write-Host "[open_cs] no duplicate projects"
}