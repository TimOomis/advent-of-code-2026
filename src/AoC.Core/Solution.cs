using System.Text.RegularExpressions;

namespace AoC.Core;

/// <summary>
/// Base class for a single day's puzzle. Name the class <c>DayNN</c> (e.g. <c>Day07</c>) and it is
/// discovered automatically by the runner, the benchmarks and the tests.
/// </summary>
public abstract partial class Solution
{
    protected Solution()
    {
        var match = DayNameRegex().Match(GetType().Name);
        if (!match.Success)
            throw new InvalidOperationException($"Solution class '{GetType().Name}' must be named DayNN, e.g. Day01.");
        Day = int.Parse(match.Groups[1].Value);
    }

    /// <summary>The puzzle day, derived from the class name.</summary>
    public int Day { get; }

    /// <summary>Optional puzzle title, shown in the results table.</summary>
    public virtual string Title => "";

    public abstract object PartOne(PuzzleInput input);

    public abstract object PartTwo(PuzzleInput input);

    /// <summary>Return this from a part that has not been solved yet.</summary>
    protected static object Todo => Unsolved.Instance;

    [GeneratedRegex(@"^Day(\d{1,2})$")]
    private static partial Regex DayNameRegex();
}

/// <summary>Marker answer for parts that are not implemented yet.</summary>
public sealed class Unsolved
{
    public static readonly Unsolved Instance = new();
    private Unsolved() { }
    public override string ToString() => "TODO";
}
