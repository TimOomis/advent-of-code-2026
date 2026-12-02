namespace AoC.Tests.Days;

/// <remarks>
/// Went with separate inputs on day 2 given different examples across parts.
/// </remarks>
public sealed class Day02Tests
{
    [Theory]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void PartOne_Examples(string program, string expected) =>
        Example.Check<Day02>(1, expected, program);

    [Theory]
    [InlineData("rybryb", "32")]
    [InlineData("vrvbvg", "33")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    public void PartTwo_Examples(string program, string expected) =>
        Example.Check<Day02>(2, expected, program);
}
