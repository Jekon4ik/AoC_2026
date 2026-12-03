using AoC2026.Days;

namespace AoC2026.Tests;

public class Day03Tests
{
    // Paste the example from the puzzle text, then remove the Skip and set the expected answers.
    private const string Example = """
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """;

    private readonly Day03 _day = new();

    [Fact(Skip = "Day 3 not solved yet")]
    public void Part1_Example() => Assert.Equal("30", _day.Part1(Example.ReplaceLineEndings("\n"))?.ToString());

    [Fact]
    public void Part2_Example() => Assert.Equal("196", _day.Part2(Example.ReplaceLineEndings("\n"))?.ToString());
}
