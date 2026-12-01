using System.Text.RegularExpressions;

namespace AoC2026.Core;

/// <summary>Small parsing helpers that come up almost every day.</summary>
public static partial class Extensions
{
    /// <summary>Split into lines (input is already \n-normalized).</summary>
    public static string[] Lines(this string input) => input.Split('\n');

    /// <summary>Split into blank-line separated blocks.</summary>
    public static string[] Blocks(this string input) => input.Split("\n\n");

    /// <summary>All integers (including negatives) found in the text.</summary>
    public static long[] Longs(this string text) =>
        NumberRegex().Matches(text).Select(m => long.Parse(m.Value)).ToArray();

    /// <summary>All integers (including negatives) found in the text.</summary>
    public static int[] Ints(this string text) =>
        NumberRegex().Matches(text).Select(m => int.Parse(m.Value)).ToArray();

    /// <summary>Parse a rectangular character grid as [row, col].</summary>
    public static char[,] Grid(this string input)
    {
        var lines = input.Lines();
        var grid = new char[lines.Length, lines[0].Length];
        for (var r = 0; r < lines.Length; r++)
            for (var c = 0; c < lines[r].Length; c++)
                grid[r, c] = lines[r][c];
        return grid;
    }

    [GeneratedRegex(@"-?\d+")]
    private static partial Regex NumberRegex();
}
