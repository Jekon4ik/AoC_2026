# Creates the solution + test stub for one or more days. Existing files are never overwritten.
#   ./new-day.ps1 13
#   ./new-day.ps1 1 2 3
param([Parameter(Mandatory)][int[]]$Day)

$root = $PSScriptRoot

foreach ($d in $Day) {
    $dd = '{0:D2}' -f $d

    $solution = Join-Path $root "src/AoC2026/Days/Day$dd.cs"
    if (-not (Test-Path $solution)) {
        New-Item -ItemType Directory -Force (Split-Path $solution) | Out-Null
        Set-Content -Encoding utf8NoBOM $solution @"
using AoC2026.Core;

namespace AoC2026.Days;

// https://adventofcode.com/2026/day/$d
public class Day$dd : Solution
{
    public override object? Part1(string input)
    {
        return null;
    }

    public override object? Part2(string input)
    {
        return null;
    }
}
"@
        Write-Host "Created $solution"
    }

    $test = Join-Path $root "tests/AoC2026.Tests/Day${dd}Tests.cs"
    if (-not (Test-Path $test)) {
        Set-Content -Encoding utf8NoBOM $test @"
using AoC2026.Days;

namespace AoC2026.Tests;

public class Day${dd}Tests
{
    // Paste the example from the puzzle text, then remove the Skip and set the expected answers.
    private const string Example = """
        paste example here
        """;

    private readonly Day$dd _day = new();

    [Fact(Skip = "Day $d not solved yet")]
    public void Part1_Example() => Assert.Equal("?", _day.Part1(Example.ReplaceLineEndings("\n"))?.ToString());

    [Fact(Skip = "Day $d not solved yet")]
    public void Part2_Example() => Assert.Equal("?", _day.Part2(Example.ReplaceLineEndings("\n"))?.ToString());
}
"@
        Write-Host "Created $test"
    }
}
