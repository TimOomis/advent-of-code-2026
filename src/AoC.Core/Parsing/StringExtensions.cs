using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AoC.Core.Parsing;

/// <summary>Parsing helpers for strings that show up in nearly every puzzle.</summary>
public static partial class StringExtensions
{
    [GeneratedRegex(@"-?\d+")]
    private static partial Regex SignedNumber();

    [GeneratedRegex(@"\d+")]
    private static partial Regex UnsignedNumber();

    private static Regex NumberRegex(bool allowNegative) => allowNegative ? SignedNumber() : UnsignedNumber();

    /// <summary>
    /// Every integer in the string. Set <paramref name="allowNegative"/> to false for inputs like
    /// ranges ("3-7"), where '-' is a separator and not a sign.
    /// </summary>
    public static int[] Ints(this string s, bool allowNegative = true) =>
        NumberRegex(allowNegative).Matches(s).Select(m => int.Parse(m.ValueSpan, CultureInfo.InvariantCulture)).ToArray();

    /// <inheritdoc cref="Ints"/>
    public static long[] Longs(this string s, bool allowNegative = true) =>
        NumberRegex(allowNegative).Matches(s).Select(m => long.Parse(m.ValueSpan, CultureInfo.InvariantCulture)).ToArray();

    /// <summary>Every digit character as its numeric value, e.g. "a1b23" gives [1, 2, 3].</summary>
    public static int[] Digits(this string s) => s.Where(char.IsAsciiDigit).Select(c => c - '0').ToArray();

    /// <summary>
    /// Splits on the given separators (or on any whitespace when none are given),
    /// trimming entries and dropping empty ones.
    /// </summary>
    public static string[] SplitTrim(this string s, params char[] separators) =>
        s.Split(separators.Length == 0 ? null : separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Splits on a string separator, trimming entries and dropping empty ones.</summary>
    public static string[] SplitTrim(this string s, string separator) =>
        s.Split(separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Parses a (trimmed) string into any <see cref="IParsable{TSelf}"/> type using the invariant culture.</summary>
    public static T Parse<T>(this string s) where T : IParsable<T> =>
        T.Parse(s.Trim(), CultureInfo.InvariantCulture);

    /// <summary>Returns the regex capture groups (1..n) of the first match as strings.</summary>
    public static string[] Groups(this string s, [StringSyntax(StringSyntaxAttribute.Regex)] string pattern)
    {
        var match = Regex.Match(s, pattern);
        if (!match.Success)
            throw new FormatException($"'{s}' does not match /{pattern}/");
        return match.Groups.Cast<Group>().Skip(1).Select(g => g.Value).ToArray();
    }

    /// <summary>
    /// Extracts typed values from the regex capture groups, e.g.
    /// <c>"move 3 from 1 to 2".Extract&lt;int, int, int&gt;(@"move (\d+) from (\d+) to (\d+)")</c>.
    /// </summary>
    public static T1 Extract<T1>(this string s, [StringSyntax(StringSyntaxAttribute.Regex)] string pattern)
        where T1 : IParsable<T1>
    {
        var g = s.Groups(pattern);
        return g[0].Parse<T1>();
    }

    /// <inheritdoc cref="Extract{T1}"/>
    public static (T1, T2) Extract<T1, T2>(this string s, [StringSyntax(StringSyntaxAttribute.Regex)] string pattern)
        where T1 : IParsable<T1> where T2 : IParsable<T2>
    {
        var g = s.Groups(pattern);
        return (g[0].Parse<T1>(), g[1].Parse<T2>());
    }

    /// <inheritdoc cref="Extract{T1}"/>
    public static (T1, T2, T3) Extract<T1, T2, T3>(this string s, [StringSyntax(StringSyntaxAttribute.Regex)] string pattern)
        where T1 : IParsable<T1> where T2 : IParsable<T2> where T3 : IParsable<T3>
    {
        var g = s.Groups(pattern);
        return (g[0].Parse<T1>(), g[1].Parse<T2>(), g[2].Parse<T3>());
    }

    /// <inheritdoc cref="Extract{T1}"/>
    public static (T1, T2, T3, T4) Extract<T1, T2, T3, T4>(this string s, [StringSyntax(StringSyntaxAttribute.Regex)] string pattern)
        where T1 : IParsable<T1> where T2 : IParsable<T2> where T3 : IParsable<T3> where T4 : IParsable<T4>
    {
        var g = s.Groups(pattern);
        return (g[0].Parse<T1>(), g[1].Parse<T2>(), g[2].Parse<T3>(), g[3].Parse<T4>());
    }

    /// <inheritdoc cref="Extract{T1}"/>
    public static (T1, T2, T3, T4, T5) Extract<T1, T2, T3, T4, T5>(this string s, [StringSyntax(StringSyntaxAttribute.Regex)] string pattern)
        where T1 : IParsable<T1> where T2 : IParsable<T2> where T3 : IParsable<T3> where T4 : IParsable<T4> where T5 : IParsable<T5>
    {
        var g = s.Groups(pattern);
        return (g[0].Parse<T1>(), g[1].Parse<T2>(), g[2].Parse<T3>(), g[3].Parse<T4>(), g[4].Parse<T5>());
    }
}
