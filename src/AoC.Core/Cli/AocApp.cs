using System.Reflection;
using System.Text;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AoC.Core.Cli;

public static class AocApp
{
    /// <summary>Entry point: <c>return await AocApp.RunAsync(args, typeof(Program).Assembly);</c></summary>
    public static async Task<int> RunAsync(string[] args, Assembly solutionsAssembly)
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            AocContext.Current = new AocContext(solutionsAssembly);
        }
        catch (Exception ex)
        {
            AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything);
            return 1;
        }

        var app = new CommandApp<RunCommand>();
        app.Configure(config =>
        {
            config.SetApplicationName("aoc");
            config.AddCommand<RunCommand>("run")
                .WithDescription("Scaffold + fetch unlocked days, then run solutions (default).")
                .WithExample("run", "3", "--example")
                .WithExample("run", "all", "-i", "10");
            config.AddCommand<FetchCommand>("fetch").WithDescription("Download inputs for every unlocked day.");
            config.AddCommand<ScaffoldCommand>("scaffold").WithDescription("Create DayNN.cs / tests / example files for unlocked days.");
        });

        return await app.RunAsync(args);
    }
}
