namespace BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Tests;

/// <summary>
/// Pure generator invariants that protect deterministic seed/index replay, run-seed resolution, and budget selection.
/// </summary>
[TestClass]
public class PropertyBasedMarkdownGeneratorTests
{
    // Fixed seeds keep these invariants stable; the run's derived seeds add fresh coverage each run.
    private static readonly IReadOnlyList<int> s_sampleSeeds =
    [
        104_729,
        1_618_033,
        .. PropertyBasedMarkdownTestCases.GetSeeds(PropertyBasedMarkdownTestCases.RunSeed, budget: null),
    ];

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Generator_IsDeterministicForFixedSeeds()
    {
        foreach (var seed in s_sampleSeeds)
        {
            var first = MarkdownGenerator.Generate(seed);
            var second = MarkdownGenerator.Generate(seed);

            CollectionAssert.AreEqual(
                first.Select(generated => generated.Markdown).ToList(),
                second.Select(generated => generated.Markdown).ToList(),
                $"Generator output changed for seed {seed}.");
        }
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Generator_StaysWithinConfiguredBounds()
    {
        foreach (var generated in s_sampleSeeds.SelectMany(MarkdownGenerator.Generate))
        {
            Assert.IsTrue(
                generated.Markdown.Length <= MarkdownGenerator.MaximumDocumentLength,
                $"{generated.Label} exceeded the {MarkdownGenerator.MaximumDocumentLength}-character limit.");
            Assert.IsTrue(
                generated.MaximumNestingDepth <= MarkdownGenerator.MaximumNestingDepth,
                $"{generated.Label} exceeded the nesting depth limit.");
        }
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Generator_ProducesStructurallyUsableReplayCases()
    {
        foreach (var generated in s_sampleSeeds.SelectMany(MarkdownGenerator.Generate))
        {
            Assert.IsFalse(string.IsNullOrEmpty(generated.Markdown), $"{generated.Label} generated an empty document.");
            Assert.IsFalse(generated.Markdown.Contains('\0'), $"{generated.Label} generated a null character.");
            Assert.IsTrue(IsValidUtf16(generated.Markdown), $"{generated.Label} generated invalid UTF-16.");
            Assert.AreEqual(
                generated.Markdown,
                MarkdownGenerator.GetCase(generated.Seed, generated.Index).Markdown,
                $"{generated.Label} cannot be replayed from its seed and index.");
        }
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Budget_SelectsDefaultAndScheduledSeedCounts()
    {
        const int runSeed = 42;
        var defaultSeeds = PropertyBasedMarkdownTestCases.GetSeeds(runSeed, budget: null);
        var scheduledSeeds = PropertyBasedMarkdownTestCases.GetSeeds(runSeed, PropertyBasedMarkdownTestCases.ScheduledBudget);

        Assert.HasCount(
            PropertyBasedMarkdownTestCases.DefaultSeedCount,
            defaultSeeds,
            "The default budget must keep all workflows and local runs small.");
        Assert.HasCount(PropertyBasedMarkdownTestCases.ScheduledSeedCount, scheduledSeeds);
        CollectionAssert.AreEqual(
            defaultSeeds.ToArray(),
            scheduledSeeds.Take(defaultSeeds.Count).ToArray(),
            "The scheduled budget must include every seed the default budget runs.");
        Assert.Throws<InvalidOperationException>(
            () => PropertyBasedMarkdownTestCases.GetSeeds(runSeed, "unrecognized"),
            "An invalid budget must fail rather than silently selecting an unexpected case set.");
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void DerivedSeeds_AreReplayableFromRunSeed()
    {
        var first = PropertyBasedMarkdownTestCases.GetSeeds(42, PropertyBasedMarkdownTestCases.ScheduledBudget);
        var second = PropertyBasedMarkdownTestCases.GetSeeds(42, PropertyBasedMarkdownTestCases.ScheduledBudget);
        var other = PropertyBasedMarkdownTestCases.GetSeeds(43, PropertyBasedMarkdownTestCases.ScheduledBudget);

        CollectionAssert.AreEqual(first.ToArray(), second.ToArray(), "The same run seed must derive the same seeds.");
        CollectionAssert.AreNotEqual(first.ToArray(), other.ToArray(), "Different run seeds must derive different seeds.");
        Assert.IsGreaterThan(
            PropertyBasedMarkdownTestCases.ScheduledSeedCount * 99 / 100,
            first.Distinct().Count(),
            "Derived seeds must not collapse into a small repeated set.");
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    [DataRow("12345",      12345       )]
    [DataRow(" -7 ",       -7          )]
    [DataRow("2147483647", int.MaxValue)]
    public void RunSeed_UsesOverride(string seedOverride, int expected)
        => Assert.AreEqual(expected, PropertyBasedMarkdownTestCases.ResolveRunSeed(seedOverride));

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    [DataRow("abc"       )]
    [DataRow("1.5"       )]
    [DataRow("2147483648")]
    public void RunSeed_RejectsInvalidOverride(string seedOverride)
        => Assert.Throws<InvalidOperationException>(
            () => PropertyBasedMarkdownTestCases.ResolveRunSeed(seedOverride),
            "An invalid seed must fail rather than silently running unreplayable cases.");

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    [DataRow(null)]
    [DataRow("  ")]
    public void RunSeed_FallsBackWithoutOverride(string? seedOverride)
    {
#if NET10_0_OR_GREATER
        var seeds = Enumerable.Range(0, 8)
            .Select(_ => PropertyBasedMarkdownTestCases.ResolveRunSeed(seedOverride))
            .ToHashSet();
        Assert.IsGreaterThan(1, seeds.Count, "net10.0 must pick a fresh random run seed when none is provided.");
#else
        Assert.AreEqual(
            PropertyBasedMarkdownTestCases.Net8DefaultRunSeed,
            PropertyBasedMarkdownTestCases.ResolveRunSeed(seedOverride),
            "net8.0 must stay on its fixed run seed (#316).");
#endif
    }

    private static bool IsValidUtf16(string text)
    {
        for (var index = 0; index < text.Length; index++)
        {
            if (char.IsHighSurrogate(text[index]))
            {
                if (index + 1 >= text.Length || !char.IsLowSurrogate(text[++index]))
                {
                    return false;
                }
            }
            else if (char.IsLowSurrogate(text[index]))
            {
                return false;
            }
        }

        return true;
    }
}
