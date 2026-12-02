using System.ComponentModel;
using AoC.Core.Running;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AoC.Core.Cli;

public class BaseSettings : CommandSettings
{
    [CommandOption("--no-banner")]
    [Description("Skip the ASCII-art banner.")]
    public bool NoBanner { get; init; }

    public void ShowBanner()
    {
        if (!NoBanner && !Console.IsOutputRedirected)
            ConsoleUi.Banner(AocContext.Current.Options.Year);
    }
}

public sealed class RunSettings : BaseSettings
{
    [CommandArgument(0, "[days]")]
    [Description("Days to run (e.g. 3 or 3 5 7), or 'all'. Defaults to the latest day with a solution.")]
    public string[] Days { get; init; } = [];

    [CommandOption("-e|--example")]
    [Description("Use inputs/<year>/dayNN.example.txt instead of the real input.")]
    public bool Example { get; init; }

    [CommandOption("-i|--iterations <N>")]
    [Description("Timed iterations per part (mean is reported; a warmup run is added when N > 1).")]
    [DefaultValue(1)]
    public int Iterations { get; init; } = 1;

    [CommandOption("-b|--bench")]
    [Description("Run BenchmarkDotNet for the selected days (requires -c Release).")]
    public bool Bench { get; init; }

    [CommandOption("--offline")]
    [Description("Don't download inputs (still scaffolds new days).")]
    public bool Offline { get; init; }
}

public sealed class RunCommand : AsyncCommand<RunSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, RunSettings settings, CancellationToken cancellationToken)
    {
        var ctx = AocContext.Current;
        settings.ShowBanner();

        await ctx.PrepareAsync(fetch: !settings.Offline, cancellationToken);

        var days = SelectDays(ctx, settings.Days);
        if (days.Count == 0)
        {
            ConsoleUi.Warn("No solutions to run yet.");
            ConsoleUi.Calendar(ctx.Calendar, ctx.Catalog, ctx.Answers);
            return 0;
        }

        return settings.Bench ? Bench(ctx, days, settings.Example) : Run(ctx, days, settings);
    }

    private static int Run(AocContext ctx, IReadOnlyList<int> days, RunSettings settings)
    {
        var results = new List<DayResult>();

        foreach (var day in days)
        {
            var inputPath = settings.Example ? ctx.Paths.ExampleFile(day) : ctx.Paths.InputFile(day);
            if (!HasContent(inputPath))
            {
                ConsoleUi.Warn($"Day {day:00}: no {(settings.Example ? "example" : "input")} at {Path.GetRelativePath(ctx.Paths.Root, inputPath)}");
                continue;
            }

            DayResult result = null!;
            AnsiConsole.Status()
                .Spinner(Spinner.Known.Star)
                .SpinnerStyle(Style.Parse("gold1"))
                .Start($"Solving day {day:00}…", _ => result = Runner.Run(ctx.Catalog.Create(day), inputPath, settings.Iterations));

            if (!settings.Example)
            {
                WarnIfChanged(ctx, result);
                ctx.Answers.Record(result);
            }
            results.Add(result);
        }

        AnsiConsole.WriteLine();
        ConsoleUi.Calendar(ctx.Calendar, ctx.Catalog, ctx.Answers);
        ConsoleUi.Results(results, settings.Example);
        ConsoleUi.TimingChart(results);

        return results.Any(r => r.One.Error is not null || r.Two.Error is not null) ? 1 : 0;
    }

    private static int Bench(AocContext ctx, IReadOnlyList<int> days, bool example)
    {
        if (DayBenchmark.IsDebugBuild(ctx.SolutionsAssembly))
        {
            ConsoleUi.Error("Benchmarks need an optimized build: dotnet run -c Release --project src/AoC.Solutions -- <days> --bench");
            return 1;
        }

        var runnable = days.Where(d => HasContent(example ? ctx.Paths.ExampleFile(d) : ctx.Paths.InputFile(d))).ToArray();
        if (runnable.Length == 0)
        {
            ConsoleUi.Warn("None of the selected days has an input to benchmark.");
            return 1;
        }

        AnsiConsole.Write(new Rule($"[gold1]BenchmarkDotNet · day {string.Join(", ", runnable)}[/]").RuleStyle("green"));
        DayBenchmark.Run(runnable, day =>
            (ctx.Catalog.Create(day), PuzzleInput.FromFile(example ? ctx.Paths.ExampleFile(day) : ctx.Paths.InputFile(day))));
        AnsiConsole.Write(new Rule("[gold1]done[/]").RuleStyle("green"));
        return 0;
    }

    private static IReadOnlyList<int> SelectDays(AocContext ctx, string[] args)
    {
        if (args.Length == 0)
            return ctx.Catalog.Days.Count == 0 ? [] : [ctx.Catalog.Days.Max()];

        if (args.Any(a => a.Equals("all", StringComparison.OrdinalIgnoreCase)))
            return ctx.Catalog.Days.ToArray();

        var days = new List<int>();
        foreach (var arg in args)
        {
            if (!int.TryParse(arg, out var day))
                ConsoleUi.Warn($"'{arg}' is not a day number.");
            else if (!ctx.Catalog.Contains(day))
                ConsoleUi.Warn($"Day {day:00} has no solution class{(ctx.Calendar.IsUnlocked(day) ? " yet — rebuild after scaffolding" : " (puzzle is still locked)")}.");
            else
                days.Add(day);
        }
        return days;
    }

    private static void WarnIfChanged(AocContext ctx, DayResult result)
    {
        foreach (var part in new[] { result.One, result.Two })
        {
            var previous = ctx.Answers.Get(result.Day, part.Part);
            if (part.Solved && previous is not null && previous != part.AnswerText)
                ConsoleUi.Warn($"Day {result.Day:00} part {part.Part} changed: {previous} → {part.AnswerText}");
        }
    }

    private static bool HasContent(string path) => File.Exists(path) && new FileInfo(path).Length > 0;
}

public sealed class FetchCommand : AsyncCommand<BaseSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, BaseSettings settings, CancellationToken cancellationToken)
    {
        var ctx = AocContext.Current;
        settings.ShowBanner();

        foreach (var day in ctx.Calendar.UnlockedDays())
            AnsiConsole.MarkupLine(ConsoleUi.FetchLine(await ctx.Client.EnsureInputAsync(day, cancellationToken)));

        ConsoleUi.Calendar(ctx.Calendar, ctx.Catalog, ctx.Answers);
        return 0;
    }
}

public sealed class ScaffoldCommand : AsyncCommand<BaseSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, BaseSettings settings, CancellationToken cancellationToken)
    {
        var ctx = AocContext.Current;
        settings.ShowBanner();

        var created = await ctx.PrepareAsync(fetch: false, cancellationToken);
        if (created.Count == 0) ConsoleUi.Info("[grey]Every unlocked day already has its files.[/]");
        return 0;
    }
}
