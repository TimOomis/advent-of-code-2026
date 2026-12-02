namespace AoC.Core.Parsing;

/// <summary>Compass direction, ordered clockwise so that +1 turns right.</summary>
public enum Direction
{
    Up = 0,
    Right = 1,
    Down = 2,
    Left = 3,
}

public static class DirectionExtensions
{
    public static Point ToPoint(this Direction d) => Point.Directions4[(int)d];

    public static Direction TurnRight(this Direction d) => (Direction)(((int)d + 1) % 4);

    public static Direction TurnLeft(this Direction d) => (Direction)(((int)d + 3) % 4);

    public static Direction Opposite(this Direction d) => (Direction)(((int)d + 2) % 4);

    /// <summary>Parses <c>^ &gt; v &lt;</c>, <c>U R D L</c> and <c>N E S W</c> (case-insensitive).</summary>
    public static Direction ParseDirection(this char c) => char.ToUpperInvariant(c) switch
    {
        '^' or 'U' or 'N' => Direction.Up,
        '>' or 'R' or 'E' => Direction.Right,
        'V' or 'D' or 'S' => Direction.Down,
        '<' or 'L' or 'W' => Direction.Left,
        _ => throw new FormatException($"'{c}' is not a direction"),
    };

    public static char ToArrow(this Direction d) => "^>v<"[(int)d];
}
