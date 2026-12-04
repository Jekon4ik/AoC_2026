using AoC2026.Days;

namespace AoC2026.Tests;

public class Day04Tests
{
    // Paste the example from the puzzle text, then remove the Skip and set the expected answers.
    private const string Example = """
        rro??
        ?g
        ?g???
        ??r?????
        ??g?
        ??
        yy?v?o
        ???v
        b?g??
        ?y??v?or
        ????r?o
        ??
        ?????
        ?r??v?r
        """;

    private readonly Day04 _day = new();

    [Fact]
    public void Part1_Example() => Assert.Equal("31", _day.Part1(Example.ReplaceLineEndings("\n"))?.ToString());

    [Fact]
    public void Part2_Example() => Assert.Equal("16", _day.Part2(Example.ReplaceLineEndings("\n"))?.ToString());
}
