# Advent of Code 2026 — C#

My solutions to [Advent of Code 2026](https://adventofcode.com/2026), written in C# / .NET 10.

## Progress

| Day | Part 1 | Part 2 |
|----:|:------:|:------:|
| [01](src/AoC2026/Days/Day01.cs) | ⭐ | ⭐ |
| [02](src/AoC2026/Days/Day02.cs) | ⭐ | ⭐ |
| [03](src/AoC2026/Days/Day03.cs) | ⭐ | ⭐ |
| [04](src/AoC2026/Days/Day04.cs) | | |
| [05](src/AoC2026/Days/Day05.cs) | | |
| [06](src/AoC2026/Days/Day06.cs) | | |
| [07](src/AoC2026/Days/Day07.cs) | | |
| [08](src/AoC2026/Days/Day08.cs) | | |
| [09](src/AoC2026/Days/Day09.cs) | | |
| [10](src/AoC2026/Days/Day10.cs) | | |
| [11](src/AoC2026/Days/Day11.cs) | | |
| [12](src/AoC2026/Days/Day12.cs) | | |

## Layout

```
AoC2026.slnx
src/AoC2026/
  Program.cs            runner: finds every DayNN class, loads input, times both parts
  Core/Solution.cs      base class each day inherits from
  Core/InputProvider.cs reads inputs/dayNN.txt (auto-downloads if AOC_SESSION is set)
  Core/Extensions.cs    parsing helpers: Lines(), Blocks(), Ints(), Longs(), Grid()
  Days/DayNN.cs         one file per puzzle
tests/AoC2026.Tests/
  DayNNTests.cs         example-input tests (xUnit)
inputs/                 your puzzle inputs (git-ignored)
new-day.ps1             scaffolds a new day + test
update-readme.ps1       runs all days and ticks off solved parts in the table above
```

## Daily workflow

1. Get your input — either:
   - paste it into `inputs/dayNN.txt`, or
   - set your session cookie once and let the runner download it:
     ```powershell
     [Environment]::SetEnvironmentVariable("AOC_SESSION", "<cookie value>", "User")
     ```
2. Put the puzzle's example into `tests/AoC2026.Tests/DayNNTests.cs`, remove `Skip`, set the expected answer.
3. Implement `Part1` / `Part2` in `src/AoC2026/Days/DayNN.cs` (return `null` until done).
4. Run:
   ```powershell
   dotnet test                                # example tests
   dotnet run --project src/AoC2026 -- 1      # one day against the real input
   dotnet run --project src/AoC2026           # every day that has an input
   ```
5. Update the progress table and commit:
   ```powershell
   ./update-readme.ps1
   git add -A; git commit -m "Day NN"; git push
   ```

Puzzle inputs are not committed, as [requested by the AoC author](https://adventofcode.com/2026/about).
