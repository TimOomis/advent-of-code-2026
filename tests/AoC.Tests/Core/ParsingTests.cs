namespace AoC.Tests.Core;

public class ParsingTests
{
    [Fact]
    public void Input_normalizes_line_endings_and_trailing_newlines()
    {
        var input = PuzzleInput.FromString("a\r\nb\r\n\r\n");
        Assert.Equal("a\nb", input.Raw);
        Assert.Equal(["a", "b"], input.Lines);
    }

    [Fact]
    public void Paragraphs_split_on_blank_lines()
    {
        var input = PuzzleInput.FromString("1\n2\n\n3");
        Assert.Equal(2, input.Paragraphs.Length);
        Assert.Equal(["3"], input.Paragraphs[1]);
    }

    [Fact]
    public void Ints_handle_signs_and_ranges()
    {
        Assert.Equal([3, -7, 12], "x=3, y=-7 z:12".Ints());
        Assert.Equal([3, 7], "3-7".Ints(allowNegative: false));
        Assert.Equal([10_000_000_000L], "big 10000000000".Longs());
    }

    [Fact]
    public void Columns_transpose_whitespace_separated_lists()
    {
        var columns = PuzzleInput.FromString("3   4\n4   3\n2   5").Columns<int>();
        Assert.Equal([3, 4, 2], columns[0]);
        Assert.Equal([4, 3, 5], columns[1]);
    }

    [Fact]
    public void Extract_parses_regex_groups()
    {
        var (count, from, to) = "move 3 from 1 to 2".Extract<int, int, int>(@"move (\d+) from (\d+) to (\d+)");
        Assert.Equal((3, 1, 2), (count, from, to));
    }

    [Fact]
    public void SplitTrim_and_digits()
    {
        Assert.Equal(["a", "b", "c"], " a , b,,c ".SplitTrim(','));
        Assert.Equal(["x", "y"], "x   y".SplitTrim());
        Assert.Equal([1, 2, 3], "a1b23".Digits());
    }

    [Fact]
    public void Grid_lookup_neighbours_and_find()
    {
        var grid = PuzzleInput.FromString("#.S\n...\n..#").Grid();
        Assert.Equal(3, grid.Width);
        Assert.Equal(3, grid.Height);
        Assert.Equal(new Point(2, 0), grid.Find('S'));
        Assert.Equal(2, grid.FindAll('#').Count());
        Assert.Equal(2, grid.Neighbors4(new Point(0, 0)).Count());
        Assert.Equal(8, grid.Neighbors8(new Point(1, 1)).Count());
        Assert.Equal("#.S\n...\n..#", grid.ToString());
    }

    [Fact]
    public void Grid_with_mapping()
    {
        var grid = PuzzleInput.FromString("12\n34").Grid(c => c - '0');
        Assert.Equal(4, grid[1, 1]);
        Assert.Equal([2, 4], grid.Column(1));
    }

    [Fact]
    public void Point_and_direction_rotation()
    {
        Assert.Equal(Point.Right, Point.Up.RotateCW());
        Assert.Equal(Point.Left, Point.Up.RotateCCW());
        Assert.Equal(Direction.Right, Direction.Up.TurnRight());
        Assert.Equal(Direction.Left, Direction.Up.TurnLeft());
        Assert.Equal(Direction.Down, 'v'.ParseDirection());
        Assert.Equal(7, new Point(1, 2).Manhattan(new Point(4, -2)));
    }

    [Fact]
    public void Math_helpers()
    {
        Assert.Equal(4, MathUtil.Mod(-1, 5));
        Assert.Equal(12, MathUtil.Lcm(4, 6));
        Assert.Equal(24, new[] { 2, 3, 4 }.Product());
    }
}
