namespace AoC.Solutions.Days;

/// <summary>https://adventofcode.com/2026/day/5</summary>
public sealed class Day05 : Solution
{
	public override string Title => "Rhythmic Factory";

	public override object PartOne(PuzzleInput input)
	{
		var buttons = ParseButtons(input.Raw);
		return ReachableNumbersByPresses(buttons, presses: 3).Sum();
	}

	public override object PartTwo(PuzzleInput input)
	{
		var buttons = ParseButtons(input.Raw);
		return AllReachableNumbersWithLimit(buttons, limit: 9999).Sum();
	}

	private static HashSet<long> ReachableNumbersByPresses(List<Func<long, long?>> buttons, int presses)
	{
		var current = new HashSet<long> { 0L };

		for (var round = 1; round <= presses; round++)
		{
			var next = new HashSet<long>();

			foreach (var value in current)
			{
				foreach (var button in buttons)
				{
					if (button(value) is long result)
					{
						next.Add(result);
					}
				}
			}

			current = next;
		}

		return current;
	}
	private static HashSet<long> AllReachableNumbersWithLimit(List<Func<long, long?>> buttons, int limit)
	{
		var seen = new HashSet<long> { 0L };
		var newNumbers = new HashSet<long> { 0L };

		// Exit when we run out of new numbers otherwise we keep going indefinitely.
		while (newNumbers.Count > 0)
		{
			var next = new HashSet<long>();

			foreach (var value in newNumbers)
			{
				foreach (var button in buttons)
				{
					// If we hit ouir limit or the calculated is already seen, stop calculating past this number.
					// As recalculating a previous number just means we're going to press buttons we don't need.
					if (button(value) is long result
						&& !seen.Contains(result)
						&& result <= limit)
					{
						seen.Add(result);
						next.Add(result);
					}
				}
			}

			newNumbers = next;
		}

		return seen;
	}


	private static List<Func<long, long?>> ParseButtons(string line) =>
		line
			.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
			.Select(ParseMicrowaveButton)
			.ToList();

	private static Func<long, long?> ParseMicrowaveButton(string button)
	{
		var label = button.Trim().TrimStart('[').TrimEnd(']');

		return label switch
		{
			// [oct]: show the octal digits
			"oct" => i => ParseDisplay(Convert.ToString(i, 8)),
			// [bksp]: drop the rightmost digit
			"bksp" => i => i / 10,
			// [*A]: multiply by A.
			['*', .. var number] when long.TryParse(number, out var a) => i => Multiply(i, a),
			// [/A]: divide by A, rounded down.
			['/', .. var number] when long.TryParse(number, out var a) => i => a == 0 ? null : i / a,
			// [A->B]: replace every A in the display with B, so [1->8] turns 101 into 808.
			_ when label.Split("->") is [var from, var to] => i => ParseDisplay(i.ToString().Replace(from, to)),
			// [A]: type A after the display, so 0 then [1] is 1, then 11.
			_ when label.All(char.IsAsciiDigit) && label.Length > 0 => i => ParseDisplay($"{i}{label}"),
			_ => throw new ArgumentException($"Unknown button '{button}'.", nameof(button)),
		};
	}

	private static long? ParseDisplay(string digits) => long.TryParse(digits, out var value) ? value : null;

	private static long? Multiply(long value, long factor)
	{
		try
		{
			return checked(value * factor);
		}
		catch (OverflowException)
		{
			return null;
		}
	}
}
