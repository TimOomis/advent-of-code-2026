namespace AoC.Core.Calendar;

/// <summary>
/// Knows which puzzles are live. Puzzles unlock at midnight EST (05:00 UTC) on December 1..MaxDay.
/// </summary>
public sealed class PuzzleCalendar(int year, int maxDay, TimeProvider? time = null)
{
    private readonly TimeProvider _time = time ?? TimeProvider.System;

    public int Year => year;
    public int MaxDay => maxDay;

    public static DateTimeOffset UnlockTime(int year, int day) => new(year, 12, day, 5, 0, 0, TimeSpan.Zero);

    public DateTimeOffset UnlockTime(int day) => UnlockTime(year, day);

    public bool IsUnlocked(int day) =>
        day >= 1 && day <= maxDay && _time.GetUtcNow() >= UnlockTime(day);

    public IReadOnlyList<int> UnlockedDays() =>
        Enumerable.Range(1, maxDay).Where(IsUnlocked).ToArray();

    /// <summary>The next day to unlock and how long until it does, or null when all puzzles are out.</summary>
    public (int Day, TimeSpan Remaining)? NextUnlock()
    {
        var now = _time.GetUtcNow();
        for (var day = 1; day <= maxDay; day++)
        {
            var unlock = UnlockTime(day);
            if (unlock > now) return (day, unlock - now);
        }
        return null;
    }
}
