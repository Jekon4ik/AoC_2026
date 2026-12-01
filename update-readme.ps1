# Runs every day that has an input and updates the README progress table:
# a part that returns an answer (not null) gets a star.
# Days without an input file are left as they are.
#   ./update-readme.ps1

$root = $PSScriptRoot
$readme = Join-Path $root 'README.md'
$star = [char]::ConvertFromUtf32(0x2B50)  # ⭐

$output = dotnet run --project (Join-Path $root 'src/AoC2026') 2>&1
if ($LASTEXITCODE -ne 0) {
    $output | Write-Host
    throw 'Runner failed, README not updated.'
}

# Parse runner output: "--- Day 01 ---" then "  Part 1: <answer>" / "  Part 1: (not solved yet)"
$stars = @{}
$day = $null
foreach ($line in $output) {
    if ($line -match '^--- Day (\d+)') {
        $day = [int]$Matches[1]
        $stars[$day] = @('', '')
    }
    elseif ($day -and $line -match '^\s+Part ([12]): (.*)$') {
        $solved = $Matches[2] -notmatch '^\(not solved yet\)'
        $stars[$day][[int]$Matches[1] - 1] = if ($solved) { $star } else { '' }
    }
}

$text = Get-Content $readme -Raw -Encoding utf8
foreach ($d in $stars.Keys) {
    $dd = '{0:D2}' -f $d
    $p1, $p2 = $stars[$d]
    $text = $text -replace "(?m)^\| \[$dd\]\((.*?)\) \|.*\|.*\|\s*$", "| [$dd](`$1) | $p1 | $p2 |"
}
Set-Content $readme $text -Encoding utf8NoBOM -NoNewline

foreach ($d in ($stars.Keys | Sort-Object)) {
    Write-Host ("Day {0:D2}: {1}" -f $d, (($stars[$d] | ForEach-Object { if ($_) { '*' } else { '-' } }) -join ' '))
}
