using AoC.Core.Parsing;

namespace AoC.Core;

/// <summary>
/// A puzzle input with line endings normalized to <c>\n</c> and trailing newlines removed.
/// Exposes the most common ways of slicing an Advent of Code input.
/// </summary>
public sealed class PuzzleInput
{
    private PuzzleInput(string raw) => Raw = raw;

    /// <summary>The full input text (LF line endings, no trailing newline).</summary>
    public string Raw { get; }

    public static PuzzleInput FromString(string text) =>
        new(text.ReplaceLineEndings("\n").TrimEnd('\n'));

    public static PuzzleInput FromFile(string path) => FromString(File.ReadAllText(path));

    /// <summary>All lines of the input.</summary>
    public string[] Lines => Raw.Split('\n');

    /// <summary>Lines with empty lines removed and whitespace trimmed.</summary>
    public string[] NonEmptyLines => Raw.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Blocks of lines separated by blank lines.</summary>
    public string[][] Paragraphs =>
        Raw.Split("\n\n").Select(block => block.Split('\n')).ToArray();

    /// <summary>Every integer in the input (a leading '-' is treated as a sign).</summary>
    public int[] Ints(bool allowNegative = true) => Raw.Ints(allowNegative);

    /// <summary>Every 64-bit integer in the input (a leading '-' is treated as a sign).</summary>
    public long[] Longs(bool allowNegative = true) => Raw.Longs(allowNegative);

    /// <summary>The integers on each line.</summary>
    public int[][] IntLines(bool allowNegative = true) =>
        Lines.Select(line => line.Ints(allowNegative)).ToArray();

    /// <summary>The 64-bit integers on each line.</summary>
    public long[][] LongLines(bool allowNegative = true) =>
        Lines.Select(line => line.Longs(allowNegative)).ToArray();

    /// <summary>Parses each line into <typeparamref name="T"/>.</summary>
    public T[] ParseLines<T>() where T : IParsable<T> =>
        Lines.Select(line => line.Parse<T>()).ToArray();

    /// <summary>Maps each line with <paramref name="selector"/>.</summary>
    public T[] ParseLines<T>(Func<string, T> selector) => Lines.Select(selector).ToArray();

    /// <summary>The input as a character grid.</summary>
    public Grid<char> Grid() => Parsing.Grid.FromLines(Lines);

    /// <summary>The input as a grid, mapping each character with <paramref name="map"/>.</summary>
    public Grid<T> Grid<T>(Func<char, T> map) => Parsing.Grid.FromLines(Lines, map);

    /// <summary>
    /// Splits each line on whitespace and returns the columns, e.g. the classic
    /// "two lists side by side" input becomes <c>[[left...], [right...]]</c>.
    /// </summary>
    public T[][] Columns<T>() where T : IParsable<T>
    {
        var rows = NonEmptyLines.Select(line => line.SplitTrim().Select(v => v.Parse<T>()).ToArray()).ToArray();
        return rows.Transpose();
    }

    public override string ToString() => Raw;
}
