namespace AoC.Tests.Days;

/// <summary>
/// Paste the puzzle example into inputs/2026/day04.example.txt and fill in the expected answers.
/// Tests are skipped while the expected answer is empty or the part still returns Todo.
/// </summary>
public sealed class Day04Tests
{
    private const string PartOneExpected = "16";
    private const string PartTwoExpected = "";

    [Fact]
    public void PartOne_Example() => Example.Check<Day04>(1, PartOneExpected);

    [Fact]
    public void PartTwo_Example() => Example.Check<Day04>(2, PartTwoExpected);
}
