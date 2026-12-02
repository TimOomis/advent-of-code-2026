namespace AoC.Tests.Days;

/// <summary>
/// Paste the puzzle example into inputs/2026/day01.example.txt and fill in the expected answers.
/// Tests are skipped while the expected answer is empty or the part still returns Todo.
/// </summary>
public sealed class Day01Tests
{
    private const string PartOneExpected = "186276";
    private const string PartTwoExpected = "193050";

    [Fact]
    public void PartOne_Example() => Example.Check<Day01>(1, PartOneExpected);

    [Fact]
    public void PartTwo_Example() => Example.Check<Day01>(2, PartTwoExpected);
}
