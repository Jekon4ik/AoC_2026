using System.Diagnostics;
using AoC2026.Core;

// Usage:
//   dotnet run --project src/AoC2026            -> run every day that has an input
//   dotnet run --project src/AoC2026 -- 5       -> run day 5
//   dotnet run --project src/AoC2026 -- 3 4 7   -> run days 3, 4 and 7

var solutions = typeof(Solution).Assembly.GetTypes()
    .Where(t => t is { IsAbstract: false } && t.IsSubclassOf(typeof(Solution)))
    .Select(t => (Solution)Activator.CreateInstance(t)!)
    .OrderBy(s => s.Day)
    .ToList();

var requested = args.Select(int.Parse).ToHashSet();
var toRun = requested.Count > 0
    ? solutions.Where(s => requested.Contains(s.Day)).ToList()
    : solutions.Where(s => File.Exists(InputProvider.PathFor(s.Day))).ToList();

if (toRun.Count == 0)
{
    Console.WriteLine(requested.Count > 0
        ? $"No solution class found for day(s): {string.Join(", ", requested)}"
        : $"No inputs found in {InputProvider.InputsDir}. Run a specific day, e.g. `dotnet run --project src/AoC2026 -- 1`.");
    return;
}

foreach (var solution in toRun)
{
    var title = string.IsNullOrEmpty(solution.Title) ? "" : $": {solution.Title}";
    Console.WriteLine($"--- Day {solution.Day:D2}{title} ---");

    string input;
    try
    {
        input = await InputProvider.GetAsync(solution.Day);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  {ex.Message}\n");
        continue;
    }

    Run("Part 1", () => solution.Part1(input));
    Run("Part 2", () => solution.Part2(input));
    Console.WriteLine();
}

static void Run(string label, Func<object?> part)
{
    var sw = Stopwatch.StartNew();
    var result = part();
    sw.Stop();
    Console.WriteLine(result is null
        ? $"  {label}: (not solved yet)"
        : $"  {label}: {result,-20} [{sw.Elapsed.TotalMilliseconds:F1} ms]");
}
