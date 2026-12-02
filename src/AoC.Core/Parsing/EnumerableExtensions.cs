namespace AoC.Core.Parsing;

public static class EnumerableExtensions
{
    /// <summary>Swaps rows and columns of a rectangular jagged array.</summary>
    public static T[][] Transpose<T>(this T[][] rows)
    {
        if (rows.Length == 0) return [];
        var width = rows[0].Length;
        var result = new T[width][];
        for (var x = 0; x < width; x++)
        {
            result[x] = new T[rows.Length];
            for (var y = 0; y < rows.Length; y++) result[x][y] = rows[y][x];
        }
        return result;
    }

    public static long Product(this IEnumerable<int> source) => source.Aggregate(1L, (acc, v) => acc * v);

    public static long Product(this IEnumerable<long> source) => source.Aggregate(1L, (acc, v) => acc * v);

    /// <summary>Every unordered pair (a, b) with a appearing before b.</summary>
    public static IEnumerable<(T A, T B)> Pairs<T>(this IReadOnlyList<T> source)
    {
        for (var i = 0; i < source.Count; i++)
        for (var j = i + 1; j < source.Count; j++)
            yield return (source[i], source[j]);
    }

    /// <summary>Sliding windows of <paramref name="size"/> consecutive items.</summary>
    public static IEnumerable<T[]> Windows<T>(this IReadOnlyList<T> source, int size)
    {
        for (var i = 0; i + size <= source.Count; i++)
        {
            var window = new T[size];
            for (var j = 0; j < size; j++) window[j] = source[i + j];
            yield return window;
        }
    }
}

public static class MathUtil
{
    public static long Gcd(long a, long b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0) (a, b) = (b, a % b);
        return a;
    }

    public static long Lcm(long a, long b) => a / Gcd(a, b) * b;

    public static long Lcm(IEnumerable<long> values) => values.Aggregate(1L, Lcm);

    /// <summary>Modulo that is always non-negative, e.g. Mod(-1, 5) == 4.</summary>
    public static int Mod(int a, int m) => ((a % m) + m) % m;

    /// <inheritdoc cref="Mod(int,int)"/>
    public static long Mod(long a, long m) => ((a % m) + m) % m;
}
