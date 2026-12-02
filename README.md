# 🎄 Advent of Code 2026 — C# / .NET 11

**Full disclosure, the bootstrapping of the application and README is done using Claude 🤖**

A small framework that does the boring parts for you:

- **Auto-scaffolding:** every unlocked day gets `DayNN.cs`, `DayNNTests.cs` and an example file. Unlocked means midnight EST, days 1–12; locked days are never generated.
- **Auto-fetching:** your puzzle inputs are downloaded once and cached in `inputs/2026/`, which is git-ignored.
- **Timing:** every run shows Stopwatch timing. `--bench` gives you full BenchmarkDotNet statistics.
- **Parsing helpers:** `Lines`, `Paragraphs`, `Ints()`, `Grid()`, `Columns<T>()`, `Extract<…>(regex)`, `Point`, `Direction` and more.
- **Tests:** xUnit tests for each day that check against the puzzle's example.
- **A festive CLI:** built with Spectre.Console. It has a banner, a star calendar, a results table and a timing chart.

## Setup (once)

1. Get your `session` cookie from adventofcode.com: open your browser dev tools, go to Application → Cookies, and copy its value.
2. Store it in user-secrets. It is never committed:

   ```powershell
   dotnet user-secrets set Aoc:Session <cookie> --project src/AoC.Solutions
   ```

   Optionally add contact info to the User-Agent. The AoC maintainer asks automated tools to include it:

   ```powershell
   dotnet user-secrets set Aoc:Contact "you@example.com" --project src/AoC.Solutions
   ```

   The environment variable `AOC_SESSION` works as well.

## Daily workflow

```powershell
dotnet watch --project src/AoC.Solutions run
```

On start, the app does three things:
1. Scaffolds files for any unlocked day that has none.
2. Downloads any missing inputs.
3. Runs the **latest** day.

A newly scaffolded `DayNN.cs` needs a rebuild. `dotnet watch` notices the new file and restarts on its own, and it reruns every time you save.

1. Open `src/AoC.Solutions/Days/DayNN.cs` and replace `return Todo;` with your answer.
2. Paste the example into `inputs/2026/dayNN.example.txt`. Put the expected answers in `tests/AoC.Tests/Days/DayNNTests.cs`.
3. Check with `--example` or `dotnet test`.

## Commands

```powershell
dotnet run --project src/AoC.Solutions                     # scaffold + fetch, run latest day
dotnet run --project src/AoC.Solutions -- 3                # run day 3 (also: 3 5 7 / all)
dotnet run --project src/AoC.Solutions -- 3 --example      # use the example input
dotnet run --project src/AoC.Solutions -- all -i 20        # mean of 20 timed iterations (+ warmup)
dotnet run --project src/AoC.Solutions -c Release -- 3 --bench   # BenchmarkDotNet
dotnet run --project src/AoC.Solutions -- fetch            # only download inputs
dotnet run --project src/AoC.Solutions -- scaffold         # only create files
dotnet run --project src/AoC.Solutions -- --help
dotnet test
```

Other flags:
- `--offline` skips downloading.
- `--no-banner` hides the ASCII art.

## Writing a solution

```csharp
public sealed class Day01 : Solution
{
    public override string Title => "Two Lists";

    public override object PartOne(PuzzleInput input)
    {
        var columns = input.Columns<int>();
        return columns[0].Order().Zip(columns[1].Order(), (a, b) => Math.Abs(a - b)).Sum();
    }

    public override object PartTwo(PuzzleInput input) => Todo;
}
```

### Parsing cheat sheet

| Helper | Gives you |
|---|---|
| `input.Raw` / `Lines` / `NonEmptyLines` | text, with `\n` line endings and no trailing newline |
| `input.Paragraphs` | groups of lines separated by blank lines |
| `input.Ints()` / `Longs()` / `IntLines()` | every number, either flat or per line (`allowNegative: false` for ranges such as `3-7`) |
| `input.ParseLines<T>()` / `ParseLines(selector)` | each line parsed |
| `input.Columns<int>()` | side-by-side lists, transposed |
| `input.Grid()` / `Grid(c => c - '0')` | `Grid<T>`, with `Find`, `FindAll`, `Neighbors4/8`, `InBounds`, `Row`, `Column`, `Clone`, `Map` |
| `"…".Extract<int,int,int>(@"(\d+)…(\d+)…(\d+)")` | typed tuples from regex groups |
| `"…".SplitTrim(',')`, `.Parse<T>()`, `.Digits()` | small string utilities |
| `Point`, `Direction` | `+ - *`, `RotateCW/CCW`, `Manhattan`, `TurnLeft/Right`, `ParseDirection('^')` |
| `MathUtil.Gcd/Lcm/Mod`, `.Product()`, `.Pairs()`, `.Windows(n)` | number and sequence helpers |

## Layout

```
src/AoC.Core        framework: base class, parsing, calendar, fetcher, scaffolder, runner, CLI
src/AoC.Solutions   your DayNN.cs files (exe: aoc)
tests/AoC.Tests     DayNNTests.cs + framework tests
inputs/2026         inputs, examples and remembered answers (git-ignored)
```

Configuration lives under the `Aoc:` keys in user-secrets or environment variables:
- `Session` and `Contact`
- `Year` (default 2026)
- `MaxDay` (default 12)

The fetcher never requests a locked puzzle or re-downloads an input it already has.
