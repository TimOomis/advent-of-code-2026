using System.Reflection;
using AoC.Core.Calendar;
using AoC.Core.Fetching;
using AoC.Core.Running;
using AoC.Core.Scaffolding;
using Spectre.Console;

namespace AoC.Core.Cli;

/// <summary>Everything the commands need, built once at startup.</summary>
public sealed class AocContext
{
    public AocContext(Assembly solutionsAssembly)
    {
        SolutionsAssembly = solutionsAssembly;
        Options = AocOptions.Load(solutionsAssembly);
        Paths = RepoPaths.Discover(Options.Year);
        Calendar = new PuzzleCalendar(Options.Year, Options.MaxDay);
        Catalog = new SolutionCatalog(solutionsAssembly);
        Client = new AocClient(Options, Paths, Calendar);
        Scaffolder = new Scaffolder(Paths, Options.Year);
        Answers = new AnswerStore(Paths.AnswersFile);
    }

    public static AocContext Current { get; internal set; } = null!;

    public Assembly SolutionsAssembly { get; }
    public AocOptions Options { get; }
    public RepoPaths Paths { get; }
    public PuzzleCalendar Calendar { get; }
    public SolutionCatalog Catalog { get; }
    public AocClient Client { get; }
    public Scaffolder Scaffolder { get; }
    public AnswerStore Answers { get; }

    /// <summary>
    /// Scaffolds missing files and downloads missing inputs for every unlocked day.
    /// Returns the days whose solution class was newly created (and therefore needs a rebuild).
    /// </summary>
    public async Task<IReadOnlyList<int>> PrepareAsync(bool fetch, CancellationToken cancellationToken)
    {
        var newSolutions = new List<int>();
        var lines = new List<string>();

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Christmas)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync("Checking the calendar…", async status =>
            {
                foreach (var day in Calendar.UnlockedDays())
                {
                    status.Status($"Preparing day {day:00}…");
                    var scaffold = Scaffolder.Scaffold(day);
                    if (scaffold.CreatedSolution)
                    {
                        newSolutions.Add(day);
                        lines.Add($"[green]✚[/] day {day:00} scaffolded [grey]({scaffold.CreatedFiles.Count} files)[/]");
                    }

                    if (!fetch) continue;
                    status.Status($"Fetching input for day {day:00}…");
                    var result = await Client.EnsureInputAsync(day, cancellationToken);
                    if (result.Status != FetchStatus.Cached) lines.Add(ConsoleUi.FetchLine(result));
                }
            });

        foreach (var line in lines) AnsiConsole.MarkupLine(line);

        if (newSolutions.Count > 0)
        {
            AnsiConsole.Write(new Panel(
                    new Markup($"New solution files: [bold]{string.Join(", ", newSolutions.Select(d => $"Day{d:00}.cs"))}[/]\n" +
                               "[grey]Rebuild to include them — with[/] [aqua]dotnet watch[/] [grey]this happens automatically.[/]"))
                .Header("[green bold] 🎄 New puzzle! [/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Green));
        }

        return newSolutions;
    }
}
