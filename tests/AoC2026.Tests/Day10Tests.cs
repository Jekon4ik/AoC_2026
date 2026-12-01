using AoC2026.Days;

namespace AoC2026.Tests;

public class Day10Tests
{
    // Paste the example from the puzzle text, then remove the Skip and set the expected answers.
    private const string Example = """
        paste example here
        """;

    private readonly Day10 _day = new();

    [Fact(Skip = "Day 10 not solved yet")]
    public void Part1_Example() => Assert.Equal("?", _day.Part1(Example.ReplaceLineEndings("\n"))?.ToString());

    [Fact(Skip = "Day 10 not solved yet")]
    public void Part2_Example() => Assert.Equal("?", _day.Part2(Example.ReplaceLineEndings("\n"))?.ToString());
}
