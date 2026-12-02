namespace AoC.Solutions.Days;

/// <summary>https://adventofcode.com/2026/day/2</summary>
public sealed class Day02 : Solution
{
    public override string Title => "Fulminating Farmland";

    private const string Colors = "roygbv";

    /// <summary>The robot always starts at a red waypoint.</summary>
    private const char StartColor = 'r';

    public override object PartOne(PuzzleInput input)
    {
        var current = StartColor;
        long totalDistance = 0;

        foreach (var next in ReadRobotProgram(input))
        {
            totalDistance += DistanceBetween(current, next);
            current = next;
        }

        return totalDistance;
    }

    public override object PartTwo(PuzzleInput input)
    {
        var remaining = ReadRobotProgram(input).CountBy(color => color).ToDictionary();
        var current = StartColor;
        long totalDistance = 0;

        while (remaining.Count > 0)
        {
            var next = remaining.Keys.MaxBy(color => DistanceBetween(current, color));

            totalDistance += DistanceBetween(current, next);
            current = next;

            remaining[next]--;
            if (remaining[next] == 0)
            {
                remaining.Remove(next);
            }
        }

        return totalDistance;
    }

    private static char[] ReadRobotProgram(PuzzleInput input) => [.. input.Raw.Where(Colors.Contains)];

    /// <summary>
    /// How far the robot travels from a <paramref name="from"/> waypoint to the next <paramref name="to"/> waypoint.
    /// Always between 1 and 6: going to the same colour means a full lap of 6.
    /// </summary>
    private static int DistanceBetween(char from, char to)
    {
        var distance = Colors.IndexOf(to) - Colors.IndexOf(from);

        // The target is behind us (or where we are), so we wrap around to the next repetition.
        if (distance <= 0)
        {
            distance += Colors.Length;
        }

        return distance;
    }
}
