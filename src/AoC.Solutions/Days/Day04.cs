namespace AoC.Solutions.Days;

/// <summary>https://adventofcode.com/2026/day/4</summary>
public sealed class Day04 : Solution
{
    public override string Title => "Perilous Pier";

    private const string Colors = "roygbv";

    public override object PartOne(PuzzleInput input)
    {
        var lines = input.Lines;

        // You get input that consists of a faulty barcode.
        // Which contains a pattern which implies how many instructions you need as MINIMUM to make a legible barcode.
        // Barcode needs to contain only the characters in Colors.
        // ? implies you can replace it with any.
        // However, it must remain a pattern, i.e. ovyvo for o??v???y as you need to end up with y and v at the right spots.

        return lines.Select(CalculateLeastInstructions).Sum();
    }

    public override object PartTwo(PuzzleInput input)
    {
        return Todo;
    }

    private int CalculateLeastInstructions(string line)
    {
        // TODO.
        return 0;
    }
}
