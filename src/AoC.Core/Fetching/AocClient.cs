using System.Net;
using System.Net.Http.Headers;
using AoC.Core.Calendar;

namespace AoC.Core.Fetching;

public enum FetchStatus
{
    Cached,
    Downloaded,
    Locked,
    MissingSession,
    SessionExpired,
    Failed,
}

public sealed record FetchResult(int Day, FetchStatus Status, string? Message = null)
{
    public bool HasInput => Status is FetchStatus.Cached or FetchStatus.Downloaded;
}

/// <summary>
/// Downloads puzzle inputs and caches them on disk. Each input is requested at most once,
/// and never before the puzzle has unlocked.
/// </summary>
public sealed class AocClient(AocOptions options, RepoPaths paths, PuzzleCalendar calendar, HttpClient? http = null)
{
    private const string BaseUrl = "https://adventofcode.com";
    private const string UserAgentBase = "github.com/TimOomis/advent-of-code-2026 (C# input fetcher)";

    private readonly HttpClient _http = http ?? CreateHttpClient(options);

    public async Task<FetchResult> EnsureInputAsync(int day, CancellationToken cancellationToken = default)
    {
        var path = paths.InputFile(day);
        if (File.Exists(path) && new FileInfo(path).Length > 0)
            return new FetchResult(day, FetchStatus.Cached);

        if (!calendar.IsUnlocked(day))
            return new FetchResult(day, FetchStatus.Locked, $"unlocks {calendar.UnlockTime(day).ToLocalTime():ddd d MMM HH:mm}");

        if (options.Session is null)
            return new FetchResult(day, FetchStatus.MissingSession,
                "no session cookie — run: dotnet user-secrets set Aoc:Session <cookie> --project src/AoC.Solutions");

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/{options.Year}/day/{day}/input");
            request.Headers.Add("Cookie", $"session={options.Session}");
            using var response = await _http.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var expired = response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.InternalServerError
                              || body.Contains("log in", StringComparison.OrdinalIgnoreCase);
                return expired
                    ? new FetchResult(day, FetchStatus.SessionExpired, "session cookie is invalid or expired")
                    : new FetchResult(day, FetchStatus.Failed, $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}");
            }

            Directory.CreateDirectory(paths.Inputs);
            await File.WriteAllTextAsync(path, body, cancellationToken);
            return new FetchResult(day, FetchStatus.Downloaded);
        }
        catch (HttpRequestException ex)
        {
            return new FetchResult(day, FetchStatus.Failed, ex.Message);
        }
    }

    private static HttpClient CreateHttpClient(AocOptions options)
    {
        var client = new HttpClient(new HttpClientHandler { UseCookies = false }) { Timeout = TimeSpan.FromSeconds(30) };
        var agent = options.Contact is null ? UserAgentBase : $"{UserAgentBase} contact: {options.Contact}";
        client.DefaultRequestHeaders.UserAgent.Clear();
        client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", agent);
        return client;
    }
}
