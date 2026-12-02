using AoC.Core.Calendar;
using AoC.Core.Fetching;
using Spectre.Console;

namespace AoC.Core.Running;

/// <summary>All the festive Spectre.Console rendering lives here.</summary>
public static class ConsoleUi
{
    private static readonly string[] Tree =
    [
        "[yellow bold]    ★    [/]",
        "[green]   /[red]o[/]\\   [/]",
        "[green]  /[blue]o[/]  \\  [/]",
        "[green] /  [yellow]o[/] \\ [/]",
        "[green]/[red]o[/]  [blue]o[/]  \\[/]",
        "[green]‾‾‾[maroon]||[/]‾‾‾[/]",
    ];

    public static void Banner(int year)
    {
        var title = new Rows(
            new FigletText("Advent of Code").Color(Color.Green),
            new Markup($"[red bold]   ~ {year} ~[/]  [grey]// C# .NET {Environment.Version.Major}[/]"));

        var tree = new Rows(Tree.Select(line => new Markup(line)));

        AnsiConsole.Write(new Columns(tree, title) { Expand = false });
        AnsiConsole.WriteLine();
    }

    /// <summary>The calendar strip: ★ gold = both parts, ☆ silver = one part, · open, 🔒 locked.</summary>
    public static void Calendar(PuzzleCalendar calendar, SolutionCatalog catalog, AnswerStore answers)
    {
        var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey23);
        var cells = new List<Markup>();

        for (var day = 1; day <= calendar.MaxDay; day++)
        {
            table.AddColumn(new TableColumn($"[bold]{day}[/]").Centered());
            cells.Add(new Markup(!calendar.IsUnlocked(day) ? "[grey35]🔒[/]"
                : answers.Stars(day) switch
                {
                    2 => "[gold1 bold]★[/]",
                    1 => "[silver]☆[/]",
                    _ when catalog.Contains(day) => "[green]·[/]",
                    _ => "[grey]·[/]",
                }));
        }

        table.AddRow(cells);

        var stars = Enumerable.Range(1, calendar.MaxDay).Sum(answers.Stars);
        var caption = $"[gold1]{stars}★[/] [grey]of {calendar.MaxDay * 2}[/]";
        if (calendar.NextUnlock() is { } next)
            caption += $"  [grey]· day {next.Day} unlocks in[/] [aqua]{FormatCountdown(next.Remaining)}[/]";
        table.Caption(caption);

        AnsiConsole.Write(table);
    }

    public static void Results(IReadOnlyList<DayResult> results, bool example)
    {
        if (results.Count == 0) return;

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Green)
            .Title(example ? "[yellow bold]Example results[/]" : "[green bold]Results[/]")
            .AddColumn(new TableColumn("[bold]Day[/]").Centered())
            .AddColumn("[bold]Title[/]")
            .AddColumn(new TableColumn("[bold]Part[/]").Centered())
            .AddColumn("[bold]Answer[/]")
            .AddColumn(new TableColumn("[bold]Parse[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]Time[/]").RightAligned());

        foreach (var result in results)
        {
            foreach (var part in new[] { result.One, result.Two })
            {
                var first = part.Part == 1;
                table.AddRow(
                    first ? $"[bold]{result.Day:00}[/]" : "",
                    first ? Markup.Escape(result.Title) : "",
                    part.Part == 1 ? "[silver]1[/]" : "[gold1]2[/]",
                    AnswerMarkup(part),
                    first ? Time(result.Parse) : "",
                    part.Error is null ? Time(part.Elapsed) : "");
            }
            if (result != results[^1]) table.AddEmptyRow();
        }

        var total = results.Aggregate(TimeSpan.Zero, (acc, r) => acc + r.Total);
        table.AddRow(new Text(""), new Text(""), new Text(""), new Markup("[grey]total[/]"), new Text(""), new Markup(Time(total)));

        AnsiConsole.Write(table);

        foreach (var error in results.SelectMany(r => new[] { r.One, r.Two }).Where(p => p.Error is not null))
            AnsiConsole.WriteException(error.Error!, ExceptionFormats.ShortenEverything);
    }

    public static void TimingChart(IReadOnlyList<DayResult> results)
    {
        if (results.Count < 2) return;

        var chart = new BarChart()
            .Label("[green bold]Runtime per day (ms)[/]")
            .Width(Math.Min(80, AnsiConsole.Profile.Width));

        foreach (var r in results)
        {
            var ms = Math.Round(r.Total.TotalMilliseconds, 2);
            chart.AddItem($"Day {r.Day:00}", ms, TimeColor(r.Total));
        }

        AnsiConsole.WriteLine();
        AnsiConsole.Write(chart);
    }

    public static string FetchLine(FetchResult r) => r.Status switch
    {
        FetchStatus.Cached => $"[green]✔[/] day {r.Day:00} input [grey](cached)[/]",
        FetchStatus.Downloaded => $"[green]✔[/] day {r.Day:00} input [aqua]downloaded[/]",
        FetchStatus.Locked => $"[grey]🔒 day {r.Day:00} {Markup.Escape(r.Message ?? "")}[/]",
        _ => $"[red]✖[/] day {r.Day:00} input: [red]{Markup.Escape(r.Message ?? r.Status.ToString())}[/]",
    };

    public static void Info(string markup) => AnsiConsole.MarkupLine(markup);

    public static void Warn(string text) => AnsiConsole.MarkupLine($"[yellow]⚠ {Markup.Escape(text)}[/]");

    public static void Error(string text) => AnsiConsole.MarkupLine($"[red]✖ {Markup.Escape(text)}[/]");

    private static string AnswerMarkup(PartResult part) => part switch
    {
        { Error: not null } => $"[red]💥 {Markup.Escape(part.Error.GetType().Name)}[/]",
        { Answer: Unsolved } => "[grey italic]TODO[/]",
        _ => $"[bold white]{Markup.Escape(part.AnswerText)}[/]",
    };

    private static Color TimeColor(TimeSpan t) =>
        t.TotalMilliseconds < 1 ? Color.Green : t.TotalMilliseconds < 100 ? Color.Yellow : Color.Red;

    public static string Time(TimeSpan t) => $"[{TimeColor(t).ToMarkup()}]{FormatTime(t)}[/]";

    public static string FormatTime(TimeSpan t) => t.TotalMicroseconds switch
    {
        < 1 => $"{t.TotalNanoseconds:0} ns",
        < 1_000 => $"{t.TotalMicroseconds:0.0} µs",
        < 1_000_000 => $"{t.TotalMilliseconds:0.00} ms",
        _ => $"{t.TotalSeconds:0.00} s",
    };

    private static string FormatCountdown(TimeSpan t) =>
        t.TotalDays >= 1 ? $"{(int)t.TotalDays}d {t.Hours}h {t.Minutes}m" : $"{t.Hours}h {t.Minutes}m {t.Seconds}s";
}
