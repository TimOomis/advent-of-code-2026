namespace AoC.Solutions.Days;

/// <summary>https://adventofcode.com/2026/day/3</summary>
public sealed class Day03 : Solution
{
    public override string Title => "Foggy Forest";

    private const char Tree = '#';

    public override object PartOne(PuzzleInput input)
    {
        var grid = input.Grid();
        var trees = grid.FindAll(Tree);

        var allSquares = new List<Square>();

        foreach ( var tree in trees )
        {
            var foundSquares = FindSquares(grid, tree);
            allSquares.AddRange(foundSquares);
        }

        return allSquares.Count;
    }

    public override object PartTwo(PuzzleInput input)
    {
        var grid = input.Grid();
        var trees = grid.FindAll(Tree);

        var allSquares = new List<Square>();

        foreach (var tree in trees)
        {
            var foundSquares = FindSquaresAtAllRotations(grid, tree);
            allSquares.AddRange(foundSquares);
        }

        return allSquares.Count;
    }

    private static List<Square> FindSquares(Grid<char> grid, Point topLeft)
    {
        var squares = new List<Square>();

        // The largest square that still fits to the right of and below this corner.
        var spaceRight = grid.Width - 1 - topLeft.X;
        var spaceBelow = grid.Height - 1 - topLeft.Y;
        var maxSize = Math.Min(spaceRight, spaceBelow);

        for (var size = 1; size <= maxSize; size++)
        {
            var topRight = topLeft with { X = topLeft.X + size };
            
            // If there's no tree, we cannot make a square, skip.
            if (grid[topRight] != Tree)
            {
                continue;
            }

            // Squares are exact sizes, so we should always set coordinates we need.
            var bottomLeft = topLeft with { Y = topLeft.Y + size };
            var bottomRight = new Point(topRight.X, bottomLeft.Y);

            // If both match we found a square with the given tree as top left. 
            if (grid[bottomLeft] == Tree && grid[bottomRight] == Tree)
            {
                squares.Add(new Square(topLeft, topRight, bottomLeft, bottomRight));
            }
        }

        return squares;
    }

    private static List<Square> FindSquaresAtAllRotations(Grid<char> grid, Point a)
    {
        var squares = new List<Square>();

        // One side of the square is the arrow (dx, dy) from A to B.
        // Every square has four side arrows (one per side, all turning the same way),
        for (var dx = 1; dx < grid.Width; dx++)
        for (var dy = 0; dy < grid.Height; dy++)
        {
            var side = new Point(dx, dy);

            // B is one side-length away from A.
            var b = a + side;
            if (!grid.InBounds(b) || grid[b] != Tree)
            {
                continue;
            }

            // Turning the side arrow 90° gives the perpendicular side.
            var across = side.RotateCW();

            // The other two corners are now fixed. D can sit left of A (X - dy), which is why the bounds check is needed instead of a maxSize.
            var c = b + across;
            var d = a + across;

            if (grid.InBounds(c) && grid.InBounds(d) && grid[c] == Tree && grid[d] == Tree)
            {
                squares.Add(new Square(a, b, d, c));
            }
        }

        return squares;
    }

    record Square(Point A, Point B, Point C, Point D);
}
