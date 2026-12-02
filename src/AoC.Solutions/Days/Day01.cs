namespace AoC.Solutions.Days;

/// <summary>https://adventofcode.com/2026/day/1</summary>
public sealed class Day01 : Solution
{
    public override string Title => "Dusty Shed";

    public override object PartOne(PuzzleInput input)
    {
        var numbers = input.ParseLines<int>();

        return numbers.GroupBy(n => n)
            .OrderByDescending(n => n.Count())
            .Take(3)
            .Aggregate(1, (x, y) => x * y.Key);
    }

    public override object PartTwo(PuzzleInput input)
    {
        var numbers = input.ParseLines<int>();

        return numbers.GroupBy(n => n)
                   .OrderBy(n => n.Count())
                   .Take(3)
                   .Aggregate(1, (x, y) => x * y.Key);
    }
}
