using AoC2026.Days;

namespace AoC2026.Tests;

public class Day01Tests
{
    // Paste the example from the puzzle text, then remove the Skip and set the expected answers.
    private const string Example = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    private readonly Day01 _day = new();

    [Fact]
    public void Part1_Example() => Assert.Equal("186276", _day.Part1(Example.ReplaceLineEndings("\n"))?.ToString());

    [Fact]
    public void Part2_Example() => Assert.Equal("193050", _day.Part2(Example.ReplaceLineEndings("\n"))?.ToString());
}
