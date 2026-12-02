using System.Diagnostics;

namespace AoC.Core.Running;

public sealed record PartResult(int Part, object? Answer, TimeSpan Elapsed, Exception? Error = null)
{
    public bool Solved => Error is null && Answer is not null and not Unsolved;
    public string AnswerText => Error is not null ? Error.GetType().Name : Answer?.ToString() ?? "null";
}

public sealed record DayResult(int Day, string Title, TimeSpan Parse, PartResult One, PartResult Two)
{
    public TimeSpan Total => Parse + One.Elapsed + Two.Elapsed;
}

/// <summary>Runs a solution with simple Stopwatch timing.</summary>
public static class Runner
{
    /// <param name="iterations">
    /// Number of timed runs per part; the reported time is the mean. With more than one iteration
    /// an extra warmup run is done first so JIT time is excluded.
    /// </param>
    public static DayResult Run(Solution solution, string inputPath, int iterations = 1)
    {
        iterations = Math.Max(1, iterations);

        var start = Stopwatch.GetTimestamp();
        var input = PuzzleInput.FromFile(inputPath);
        var parse = Stopwatch.GetElapsedTime(start);

        return new DayResult(
            solution.Day,
            solution.Title,
            parse,
            RunPart(1, () => solution.PartOne(input), iterations),
            RunPart(2, () => solution.PartTwo(input), iterations));
    }

    private static PartResult RunPart(int part, Func<object> run, int iterations)
    {
        try
        {
            if (iterations > 1) run();

            object? answer = null;
            var start = Stopwatch.GetTimestamp();
            for (var i = 0; i < iterations; i++) answer = run();
            var elapsed = Stopwatch.GetElapsedTime(start) / iterations;

            return new PartResult(part, answer, elapsed);
        }
        catch (Exception ex)
        {
            return new PartResult(part, null, TimeSpan.Zero, ex);
        }
    }
}
