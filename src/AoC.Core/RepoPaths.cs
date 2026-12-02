namespace AoC.Core;

/// <summary>Well-known locations inside the repository.</summary>
public sealed class RepoPaths
{
    public const string SolutionFileName = "AdventOfCode2026.slnx";

    public RepoPaths(string root, int year)
    {
        Root = root;
        Inputs = Path.Combine(root, "inputs", year.ToString());
        SolutionDays = Path.Combine(root, "src", "AoC.Solutions", "Days");
        TestDays = Path.Combine(root, "tests", "AoC.Tests", "Days");
    }

    public string Root { get; }
    public string Inputs { get; }
    public string SolutionDays { get; }
    public string TestDays { get; }

    public string InputFile(int day) => Path.Combine(Inputs, $"day{day:00}.txt");
    public string ExampleFile(int day) => Path.Combine(Inputs, $"day{day:00}.example.txt");
    public string SolutionFile(int day) => Path.Combine(SolutionDays, $"Day{day:00}.cs");
    public string TestFile(int day) => Path.Combine(TestDays, $"Day{day:00}Tests.cs");
    public string AnswersFile => Path.Combine(Inputs, "answers.json");

    /// <summary>Walks up from the executable (and the current directory) until the solution file is found.</summary>
    public static RepoPaths Discover(int year)
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, SolutionFileName)))
                    return new RepoPaths(dir.FullName, year);
            }
        }
        throw new DirectoryNotFoundException($"Could not find {SolutionFileName} above '{AppContext.BaseDirectory}'.");
    }
}
