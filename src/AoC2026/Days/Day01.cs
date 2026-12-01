using AoC2026.Core;

namespace AoC2026.Days;

// https://adventofcode.com/2026/day/1
public class Day01 : Solution
{
    public override object? Part1(string input)
    {
        List<string> stringList = input.Split('\n').ToList();

        var intList = stringList.Select(Int32.Parse).ToList();

        var groupped = intList.GroupBy(x => x)
            .Select(g => new { Value = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count);

        int count = 0;
        long result = 1;
        foreach ( var item in groupped)
        {
            result *= item.Value;
            count++;
            if (count == 3) break;
        }
        return result;
    }

    public override object? Part2(string input)
    {
        List<string> stringList = input.Split('\n').ToList();

        var intList = stringList.Select(Int32.Parse).ToList();

        var groupped = intList.GroupBy(x => x)
            .Select(g => new { Value = g.Key, Count = g.Count() })
            .OrderBy(x => x.Count);

        int count = 0;
        long result = 1;
        foreach (var item in groupped)
        {
            result *= item.Value;
            count++;
            if (count == 3) break;
        }
        return result;
    }
}
