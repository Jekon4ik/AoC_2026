namespace AoC2026.Core;

/// <summary>
/// Base class for a single day's puzzle. Name the class <c>DayNN</c> (e.g. <c>Day01</c>)
/// and the runner will pick it up automatically.
/// </summary>
public abstract class Solution
{
    /// <summary>Day number, parsed from the class name (Day01 → 1).</summary>
    public int Day => int.Parse(GetType().Name.AsSpan(3));

    /// <summary>Optional puzzle title, shown by the runner.</summary>
    public virtual string Title => "";

    /// <summary>Solve part 1. Return null while not implemented.</summary>
    public abstract object? Part1(string input);

    /// <summary>Solve part 2. Return null while not implemented.</summary>
    public abstract object? Part2(string input);
}
