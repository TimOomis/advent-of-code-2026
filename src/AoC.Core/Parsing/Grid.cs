using System.Collections;
using System.Text;

namespace AoC.Core.Parsing;

/// <summary>Factory methods for <see cref="Grid{T}"/>.</summary>
public static class Grid
{
    /// <summary>Builds a character grid from lines (shorter lines are padded with spaces).</summary>
    public static Grid<char> FromLines(IReadOnlyList<string> lines) => FromLines(lines, c => c);

    public static Grid<T> FromLines<T>(IReadOnlyList<string> lines, Func<char, T> map)
    {
        var height = lines.Count;
        var width = height == 0 ? 0 : lines.Max(l => l.Length);
        var cells = new T[width * height];
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            cells[y * width + x] = map(x < lines[y].Length ? lines[y][x] : ' ');
        return new Grid<T>(width, height, cells);
    }
}

/// <summary>A fixed-size, row-major 2D grid. Y grows downwards.</summary>
public sealed class Grid<T> : IEnumerable<(Point Position, T Value)>
{
    private readonly T[] _cells;

    public Grid(int width, int height, T fill = default!)
    {
        Width = width;
        Height = height;
        _cells = new T[width * height];
        if (!EqualityComparer<T>.Default.Equals(fill, default!))
            Array.Fill(_cells, fill);
    }

    public Grid(int width, int height, T[] cells)
    {
        if (cells.Length != width * height)
            throw new ArgumentException("Cell count does not match the dimensions.", nameof(cells));
        Width = width;
        Height = height;
        _cells = cells;
    }

    public int Width { get; }
    public int Height { get; }

    public T this[Point p]
    {
        get => _cells[p.Y * Width + p.X];
        set => _cells[p.Y * Width + p.X] = value;
    }

    public T this[int x, int y]
    {
        get => _cells[y * Width + x];
        set => _cells[y * Width + x] = value;
    }

    public bool InBounds(Point p) => p.X >= 0 && p.Y >= 0 && p.X < Width && p.Y < Height;

    public bool TryGet(Point p, out T value)
    {
        if (InBounds(p))
        {
            value = this[p];
            return true;
        }
        value = default!;
        return false;
    }

    public T GetOrDefault(Point p, T fallback = default!) => InBounds(p) ? this[p] : fallback;

    /// <summary>All positions in reading order.</summary>
    public IEnumerable<Point> Positions
    {
        get
        {
            for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++)
                yield return new Point(x, y);
        }
    }

    /// <summary>Orthogonal neighbours that are inside the grid.</summary>
    public IEnumerable<Point> Neighbors4(Point p) => p.Neighbors4().Where(InBounds);

    /// <summary>Orthogonal and diagonal neighbours that are inside the grid.</summary>
    public IEnumerable<Point> Neighbors8(Point p) => p.Neighbors8().Where(InBounds);

    /// <summary>First position holding <paramref name="value"/>, or null.</summary>
    public Point? Find(T value)
    {
        var index = Array.IndexOf(_cells, value);
        return index < 0 ? null : new Point(index % Width, index / Width);
    }

    public IEnumerable<Point> FindAll(T value) => FindAll(v => EqualityComparer<T>.Default.Equals(v, value));

    public IEnumerable<Point> FindAll(Func<T, bool> predicate) => Positions.Where(p => predicate(this[p]));

    public int Count(Func<T, bool> predicate) => _cells.Count(predicate);

    public T[] Row(int y) => _cells.AsSpan(y * Width, Width).ToArray();

    public T[] Column(int x)
    {
        var column = new T[Height];
        for (var y = 0; y < Height; y++) column[y] = this[x, y];
        return column;
    }

    public IEnumerable<T[]> Rows => Enumerable.Range(0, Height).Select(Row);

    public IEnumerable<T[]> Columns => Enumerable.Range(0, Width).Select(Column);

    public Grid<T> Clone() => new(Width, Height, (T[])_cells.Clone());

    public Grid<TOut> Map<TOut>(Func<T, TOut> map) => new(Width, Height, _cells.Select(map).ToArray());

    public IEnumerator<(Point Position, T Value)> GetEnumerator() =>
        Positions.Select(p => (p, this[p])).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Renders the grid, one row per line (handy while debugging).</summary>
    public override string ToString() => ToString(v => v?.ToString() ?? " ");

    public string ToString(Func<T, string> render)
    {
        var sb = new StringBuilder();
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++) sb.Append(render(this[x, y]));
            if (y < Height - 1) sb.Append('\n');
        }
        return sb.ToString();
    }
}
