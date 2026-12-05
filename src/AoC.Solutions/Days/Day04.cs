namespace AoC.Solutions.Days;

/// <summary>https://adventofcode.com/2026/day/4</summary>
public sealed class Day04 : Solution
{
	public override string Title => "Perilous Pier";

	private const string Colors = "roygbv";

	public override object PartOne(PuzzleInput input)
	{
		var lines = input.NonEmptyLines;
		return lines.Select(CalculateLeastInstructions).Sum();
	}

	public override object PartTwo(PuzzleInput input)
	{
		// Lucky me, could just re-use ╰(*°▽°*)╯
		var line = string.Join("", input.NonEmptyLines);
		return CalculateLeastInstructions(line);
	}

	private static int CalculateLeastInstructions(string line)
	{
		var desiredLength = line.Length;

		for (var patternLength = 1; patternLength < desiredLength; patternLength++)
		{
			if (FitsPattern(line, patternLength))
			{
				return patternLength;
			}
		}

		// Printing the whole barcode always works (and an empty line still needs one instruction).
		return Math.Max(desiredLength, 1);
	}

	private static bool FitsPattern(string line, int patternLength)
	{
		for (var column = 0; column < patternLength; column++)
		{
			var expected = '?';

			for (var i = column; i < line.Length; i += patternLength)
			{
				var color = line[i];
				if (color == '?')
				{
					continue;
				}

				if (expected == '?')
				{
					expected = color;
				}
				else if (expected != color)
				{
					return false;
				}
			}
		}

		return true;
	}
}
