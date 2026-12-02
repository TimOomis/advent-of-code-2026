using AoC.Core.Calendar;
using Microsoft.Extensions.Time.Testing;

namespace AoC.Tests.Core;

public class PuzzleCalendarTests
{
    private static PuzzleCalendar At(DateTimeOffset utc, int maxDay = 12) =>
        new(2026, maxDay, new FakeTimeProvider(utc));

    [Fact]
    public void Nothing_is_unlocked_before_december_first()
    {
        var calendar = At(new DateTimeOffset(2026, 12, 1, 4, 59, 59, TimeSpan.Zero));
        Assert.Empty(calendar.UnlockedDays());
        Assert.Equal(1, calendar.NextUnlock()!.Value.Day);
    }

    [Fact]
    public void Day_unlocks_at_midnight_eastern()
    {
        var calendar = At(new DateTimeOffset(2026, 12, 2, 5, 0, 0, TimeSpan.Zero));
        Assert.Equal([1, 2], calendar.UnlockedDays());
        Assert.False(calendar.IsUnlocked(3));
    }

    [Fact]
    public void Never_exceeds_max_day()
    {
        var calendar = At(new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero));
        Assert.Equal(12, calendar.UnlockedDays().Count);
        Assert.False(calendar.IsUnlocked(13));
        Assert.Null(calendar.NextUnlock());
    }
}
