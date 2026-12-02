namespace AoC.Tests;

/// <summary>Helpers for checking a day against the example from the puzzle text.</summary>
public static class Example
{
    private static readonly Lazy<RepoPaths> Paths = new(() => RepoPaths.Discover(new AocOptions().Year));

    /// <summary>
    /// Runs <paramref name="part"/> of <typeparamref name="TDay"/> against <paramref name="input"/>
    /// (or inputs/&lt;year&gt;/dayNN.example.txt when null) and compares with <paramref name="expected"/>.
    /// Skips while the expected answer is empty, the example is missing, or the part returns Todo.
    /// </summary>
    public static void Check<TDay>(int part, string expected, string? input = null) where TDay : Solution, new()
    {
        var solution = new TDay();

        if (string.IsNullOrEmpty(expected))
            Assert.Skip($"Day {solution.Day:00} part {part}: fill in the expected example answer.");

        if (input is null)
        {
            var path = Paths.Value.ExampleFile(solution.Day);
            if (!File.Exists(path) || new FileInfo(path).Length == 0)
                Assert.Skip($"Day {solution.Day:00}: paste the example into {path}.");
            input = File.ReadAllText(path);
        }

        var puzzle = PuzzleInput.FromString(input);
        var actual = part == 1 ? solution.PartOne(puzzle) : solution.PartTwo(puzzle);

        if (actual is Unsolved)
            Assert.Skip($"Day {solution.Day:00} part {part} is not implemented yet.");

        Assert.Equal(expected, actual.ToString());
    }
}
