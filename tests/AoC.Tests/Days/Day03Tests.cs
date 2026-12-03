namespace AoC.Tests.Days;

/// <summary>
/// Paste the puzzle example into inputs/2026/day03.example.txt and fill in the expected answers.
/// Tests are skipped while the expected answer is empty or the part still returns Todo.
/// </summary>
public sealed class Day03Tests
{
    [Theory, MemberData(nameof(PartOneExamples))]
    public void PartOne_Example(string map, int expectedSquareCount) => Example.Check<Day03>(1, expectedSquareCount.ToString(), map);

    [Theory, MemberData(nameof(PartTwoExamples))]
    public void PartTwo_Example(string map, int expectedSquareCount) => Example.Check<Day03>(2, expectedSquareCount.ToString(), map);

    public static TheoryData<string, int> PartTwoExamples() => new()
    {
        // One square each
        {
            """
            #...#
            .....
            .....
            .....
            #...#
            """, 1
        },
        {
            """
            .#...
            ....#
            .....
            #....
            ...#.
            """, 1
        },
        {
            """
            ..#..
            .....
            #...#
            .....
            ..#..
            """, 1
        },
        {
            """
            ....#..
            .......
            #......
            .......
            ......#
            .......
            ..#....
            """, 1
        },

        // Six squares each (four small, one medium, one large)
        {
            """
            #..#..#
            .......
            .......
            #..#..#
            .......
            .......
            #..#..#
            """, 6
        },
        {
            """
            ..#....
            ....#..
            .#....#
            ...#...
            #....#.
            ..#....
            ....#..
            """, 6
        },

        // Five squares
        {
            """
            #.###
            .##.#
            ##.##
            .#.#.
            .##.#
            """, 5
        },

        // Full 7x7 grid
        {
            """
            #######
            #######
            #######
            #######
            #######
            #######
            #######
            """, 196
        },
    };

    public static TheoryData<string, int> PartOneExamples() => new()
    {
        // One square each
        {
            """
            #...#
            .....
            .....
            .....
            #...#
            """, 1
        },
        {
            """
            .#..#
            .....
            .....
            .#..#
            .....
            """, 1
        },
        {
            """
            .....
            .....
            .##..
            .##..
            .....
            """, 1
        },
        {
            """
            #.###
            .##.#
            ##.##
            .#.#.
            .##.#
            """, 1
        },

        // Two squares each
        {
            """
            #..#
            .##.
            .##.
            #..#
            """, 2
        },
        {
            """
            #...#
            .....
            ..#.#
            .....
            #.#.#
            """, 2
        },
        {
            """
            #...#..
            .......
            ..#...#
            .......
            #...#..
            .......
            ..#...#
            """, 2
        },
        {
            """
            .##..
            .##.#
            .....
            #.##.
            ..##.
            """, 2
        },

        // Four small, one large
        {
            """
            #.#.#
            .....
            #.#.#
            .....
            #.#.#
            """, 5
        },

        // Full 5x5 grid
        {
            """
            #####
            #####
            #####
            #####
            #####
            """, 30
        },
    };
}
