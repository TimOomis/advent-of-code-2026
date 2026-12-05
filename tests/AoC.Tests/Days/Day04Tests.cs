namespace AoC.Tests.Days;

/// <summary>
/// Paste the puzzle example into inputs/2026/day04.example.txt and fill in the expected answers.
/// Tests are skipped while the expected answer is empty or the part still returns Todo.
/// </summary>
public sealed class Day04Tests
{
    private const string PartOneExpected = "16";

    [Fact]
    public void PartOne_Example() => Example.Check<Day04>(1, PartOneExpected);

    [Theory]
    [InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", 16)]
    public void PartTwo_Example(string input, int expected) => Example.Check<Day04>(2, expected.ToString(), input);
}
