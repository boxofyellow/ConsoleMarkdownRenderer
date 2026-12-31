using System.Globalization;
using System.Reflection;

namespace BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Tests;

internal static class PropertyBasedMarkdownTestCases
{
    public const string BudgetEnvironmentVariable = "CONSOLE_MARKDOWN_RENDERER_PROPERTY_TEST_BUDGET";
    public const string SeedEnvironmentVariable = "CONSOLE_MARKDOWN_RENDERER_PROPERTY_TEST_SEED";
    public const string ScheduledBudget = "scheduled";
    public const int DefaultSeedCount = 2;
    public const int ScheduledSeedCount = 2_400;

#if !NET10_0_OR_GREATER
    // The Spectre.Console version pinned for net8.0 still hangs on some generated inputs (#316),
    // so net8.0 stays on a fixed run seed unless one is explicitly provided.
    public const int Net8DefaultRunSeed = 104_729;
#endif

    // Resolved once per process so test discovery and every data-driven case share the same seed.
    private static readonly Lazy<int> s_runSeed =
        new(() => ResolveRunSeed(Environment.GetEnvironmentVariable(SeedEnvironmentVariable)));

    public static int RunSeed => s_runSeed.Value;

    public static string GetCaseDisplayName(MethodInfo methodInfo, object?[] data)
    {
        Assert.IsTrue(data.Length >= 3, "Expected (width, markdown, caseLabel) test data");
        return $"{methodInfo.Name} ({data[2]}, width={data[0]})";
    }

    public static IEnumerable<object[]> GetGeneratedCases()
        => GetCases(RunSeed, GetSeeds(RunSeed, Environment.GetEnvironmentVariable(BudgetEnvironmentVariable)));

    public static int ResolveRunSeed(string? seedOverride)
    {
        if (string.IsNullOrWhiteSpace(seedOverride))
        {
#if NET10_0_OR_GREATER
            return Random.Shared.Next();
#else
            return Net8DefaultRunSeed;
#endif
        }

        if (int.TryParse(seedOverride.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var seed))
        {
            return seed;
        }

        throw new InvalidOperationException(
            $"Unsupported {SeedEnvironmentVariable} value '{seedOverride}'. "
            + "Use a 32-bit integer or leave the variable unset to pick a random run seed.");
    }

    public static IReadOnlyList<int> GetSeeds(int runSeed, string? budget)
        => MarkdownGenerator.DeriveSeeds(runSeed, GetSeedCount(budget));

    public static int GetSeedCount(string? budget)
    {
        if (string.IsNullOrWhiteSpace(budget))
        {
            return DefaultSeedCount;
        }

        if (string.Equals(budget, ScheduledBudget, StringComparison.OrdinalIgnoreCase))
        {
            return ScheduledSeedCount;
        }

        throw new InvalidOperationException(
            $"Unsupported {BudgetEnvironmentVariable} value '{budget}'. "
            + $"Use '{ScheduledBudget}' or leave the variable unset for the default {DefaultSeedCount}-seed budget.");
    }

    private static IEnumerable<object[]> GetCases(int runSeed, IEnumerable<int> seeds)
    {
        foreach (var seed in seeds)
        {
            for (var caseIndex = 0; caseIndex < MarkdownGenerator.CasesPerSeed; caseIndex++)
            {
                var generated = MarkdownGenerator.GetCase(seed, caseIndex);

                foreach (var width in RenderRobustness.Widths)
                {
                    yield return [width, generated.Markdown, $"run={runSeed}, {generated.Label}"];
                }
            }
        }
    }
}
