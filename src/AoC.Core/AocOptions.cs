using System.Reflection;
using Microsoft.Extensions.Configuration;

namespace AoC.Core;

/// <summary>Settings, read from user-secrets and environment variables.</summary>
public sealed record AocOptions
{
    public int Year { get; init; } = 2026;

    /// <summary>Number of puzzles this year (12 since 2025).</summary>
    public int MaxDay { get; init; } = 12;

    /// <summary>The adventofcode.com <c>session</c> cookie value.</summary>
    public string? Session { get; init; }

    /// <summary>Optional contact info added to the User-Agent, as requested by the AoC maintainer.</summary>
    public string? Contact { get; init; }

    /// <summary>
    /// Loads <c>Aoc:*</c> keys from the user-secrets of <paramref name="secretsAssembly"/>, then from
    /// environment variables (<c>Aoc__Session</c>, or the shorthand <c>AOC_SESSION</c>).
    /// </summary>
    public static AocOptions Load(Assembly secretsAssembly)
    {
        var config = new ConfigurationBuilder()
            .AddUserSecrets(secretsAssembly, optional: true)
            .AddEnvironmentVariables()
            .Build();

        var section = config.GetSection("Aoc");
        var defaults = new AocOptions();
        return new AocOptions
        {
            Year = int.TryParse(section["Year"], out var year) ? year : defaults.Year,
            MaxDay = int.TryParse(section["MaxDay"], out var maxDay) ? maxDay : defaults.MaxDay,
            Session = NullIfEmpty(section["Session"]) ?? NullIfEmpty(config["AOC_SESSION"]),
            Contact = NullIfEmpty(section["Contact"]),
        };
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
