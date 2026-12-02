using System.Text.Json;

namespace AoC.Core.Running;

/// <summary>
/// Remembers the last answer of each part for the real input (stored next to the inputs, so it is
/// git-ignored). Drives the gold/silver stars in the calendar and flags answers that changed.
/// </summary>
public sealed class AnswerStore(string path)
{
    private Dictionary<int, string?[]> _answers = Load(path);

    /// <summary>0, 1 or 2 stars for the day.</summary>
    public int Stars(int day) =>
        _answers.TryGetValue(day, out var a) ? a.Count(v => v is not null) : 0;

    public string? Get(int day, int part) =>
        _answers.TryGetValue(day, out var a) ? a[part - 1] : null;

    public void Record(DayResult result)
    {
        _answers[result.Day] =
        [
            result.One.Solved ? result.One.AnswerText : null,
            result.Two.Solved ? result.Two.AnswerText : null,
        ];
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(_answers, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static Dictionary<int, string?[]> Load(string path)
    {
        try
        {
            return File.Exists(path)
                ? JsonSerializer.Deserialize<Dictionary<int, string?[]>>(File.ReadAllText(path)) ?? []
                : [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
