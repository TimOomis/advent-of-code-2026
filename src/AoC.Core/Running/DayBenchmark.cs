using System.Diagnostics;
using System.Reflection;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;

namespace AoC.Core.Running;

/// <summary>
/// BenchmarkDotNet benchmark over the selected days. Runs in-process so no extra project has to be
/// generated and built, which keeps it quick and independent of the target framework.
/// </summary>
public class DayBenchmark
{
    private static IReadOnlyList<int> _days = [];
    private static Func<int, (Solution Solution, PuzzleInput Input)> _factory = _ => throw new InvalidOperationException();

    private Solution _solution = null!;
    private PuzzleInput _input = null!;

    public static IEnumerable<int> DaySource() => _days;

    [ParamsSource(nameof(DaySource))]
    public int Day { get; set; }

    [GlobalSetup]
    public void Setup() => (_solution, _input) = _factory(Day);

    [Benchmark]
    public object PartOne() => _solution.PartOne(_input);

    [Benchmark]
    public object PartTwo() => _solution.PartTwo(_input);

    public static void Run(IReadOnlyList<int> days, Func<int, (Solution, PuzzleInput)> factory)
    {
        _days = days;
        _factory = factory;

        var config = ManualConfig.Create(DefaultConfig.Instance)
            .AddJob(Job.Default.WithToolchain(InProcessEmitToolchain.Instance))
            .AddDiagnoser(MemoryDiagnoser.Default)
            .WithOrderer(new BenchmarkDotNet.Order.DefaultOrderer(BenchmarkDotNet.Order.SummaryOrderPolicy.Declared))
            .WithOption(ConfigOptions.JoinSummary, true);

        BenchmarkRunner.Run<DayBenchmark>(config);
    }

    /// <summary>True when the given assembly was compiled without optimizations (Debug).</summary>
    public static bool IsDebugBuild(Assembly assembly) =>
        assembly.GetCustomAttribute<DebuggableAttribute>()?.IsJITOptimizerDisabled ?? false;
}
