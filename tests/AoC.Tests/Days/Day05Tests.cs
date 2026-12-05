namespace AoC.Tests.Days;

/// <summary>
/// Paste the puzzle example into inputs/2026/day05.example.txt and fill in the expected answers.
/// Tests are skipped while the expected answer is empty or the part still returns Todo.
/// </summary>
public sealed class Day05Tests
{
	private const string PartOneExpected = "4268";
	private const string PartTwoExpected = "35332647";

	[Fact]
	public void PartOne_Example() => Example.Check<Day05>(1, PartOneExpected);

	[Fact]
	public void PartTwo_Example() => Example.Check<Day05>(2, PartTwoExpected);
}
