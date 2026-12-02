using System.Reflection;

namespace AoC.Core.Running;

/// <summary>Finds every <see cref="Solution"/> subclass in the solutions assembly.</summary>
public sealed class SolutionCatalog
{
    private readonly SortedDictionary<int, Type> _types = new();

    public SolutionCatalog(Assembly assembly)
    {
        foreach (var type in assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && t.IsSubclassOf(typeof(Solution))))
        {
            var solution = (Solution)Activator.CreateInstance(type)!;
            _types[solution.Day] = type;
        }
    }

    public IReadOnlyCollection<int> Days => _types.Keys;

    public bool Contains(int day) => _types.ContainsKey(day);

    public Solution Create(int day) =>
        _types.TryGetValue(day, out var type)
            ? (Solution)Activator.CreateInstance(type)!
            : throw new KeyNotFoundException($"No solution class found for day {day}.");
}
