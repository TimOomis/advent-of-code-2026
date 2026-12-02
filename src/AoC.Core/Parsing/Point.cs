namespace AoC.Core.Parsing;

/// <summary>
/// A 2D integer point in screen coordinates: X grows to the right, Y grows downwards
/// (row 0 is the first line of the input).
/// </summary>
public readonly record struct Point(int X, int Y)
{
    public static readonly Point Zero = new(0, 0);
    public static readonly Point Up = new(0, -1);
    public static readonly Point Down = new(0, 1);
    public static readonly Point Left = new(-1, 0);
    public static readonly Point Right = new(1, 0);

    /// <summary>Up, right, down, left (clockwise).</summary>
    public static readonly Point[] Directions4 = [Up, Right, Down, Left];

    /// <summary>All eight surrounding offsets, clockwise starting at up.</summary>
    public static readonly Point[] Directions8 =
        [Up, new(1, -1), Right, new(1, 1), Down, new(-1, 1), Left, new(-1, -1)];

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
    public static Point operator -(Point a) => new(-a.X, -a.Y);
    public static Point operator *(Point a, int k) => new(a.X * k, a.Y * k);
    public static Point operator *(int k, Point a) => new(a.X * k, a.Y * k);

    /// <summary>Rotates the point as a direction 90° clockwise (Up → Right).</summary>
    public Point RotateCW() => new(-Y, X);

    /// <summary>Rotates the point as a direction 90° counter-clockwise (Up → Left).</summary>
    public Point RotateCCW() => new(Y, -X);

    public int Manhattan(Point other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);

    public int Manhattan() => Math.Abs(X) + Math.Abs(Y);

    /// <summary>The four orthogonal neighbours (unbounded).</summary>
    public IEnumerable<Point> Neighbors4()
    {
        var self = this;
        return Directions4.Select(d => self + d);
    }

    /// <summary>All eight neighbours including diagonals (unbounded).</summary>
    public IEnumerable<Point> Neighbors8()
    {
        var self = this;
        return Directions8.Select(d => self + d);
    }

    public override string ToString() => $"({X},{Y})";
}
