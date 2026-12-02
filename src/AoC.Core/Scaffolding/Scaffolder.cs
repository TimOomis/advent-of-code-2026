namespace AoC.Core.Scaffolding;

public sealed record ScaffoldResult(int Day, IReadOnlyList<string> CreatedFiles)
{
    public bool CreatedSolution { get; init; }
}

/// <summary>Creates DayNN.cs, DayNNTests.cs and an empty example file from embedded templates. Never overwrites.</summary>
public sealed class Scaffolder(RepoPaths paths, int year)
{
    public ScaffoldResult Scaffold(int day)
    {
        var created = new List<string>();
        var createdSolution = WriteIfMissing(paths.SolutionFile(day), Render("Day.cs.template", day), created);
        WriteIfMissing(paths.TestFile(day), Render("DayTests.cs.template", day), created);
        WriteIfMissing(paths.ExampleFile(day), "", created);
        return new ScaffoldResult(day, created) { CreatedSolution = createdSolution };
    }

    private string Render(string template, int day) =>
        LoadTemplate(template)
            .Replace("{{DAY}}", day.ToString("00"))
            .Replace("{{DAYNUM}}", day.ToString())
            .Replace("{{YEAR}}", year.ToString());

    private static bool WriteIfMissing(string path, string content, List<string> created)
    {
        if (File.Exists(path)) return false;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        created.Add(path);
        return true;
    }

    private static string LoadTemplate(string name)
    {
        using var stream = typeof(Scaffolder).Assembly.GetManifestResourceStream(name)
                           ?? throw new InvalidOperationException($"Embedded template '{name}' not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
