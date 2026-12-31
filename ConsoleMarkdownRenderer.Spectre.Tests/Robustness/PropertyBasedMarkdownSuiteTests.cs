namespace BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Tests;

/// <summary>
/// Bounded property-based Markdown coverage. Each run picks one run seed (random on net10.0, fixed on
/// net8.0) or uses <c>CONSOLE_MARKDOWN_RENDERER_PROPERTY_TEST_SEED</c>, and derives its generator seeds
/// from it. By default this runs two derived seeds; set
/// <c>CONSOLE_MARKDOWN_RENDERER_PROPERTY_TEST_BUDGET=scheduled</c> to run more. Failures report the run
/// seed so the whole run can be replayed, and each case remains replayable by its generator seed and
/// index through <see cref="MarkdownGenerator.GetCase"/>.
/// </summary>
[TestClass]
public class PropertyBasedMarkdownSuiteTests : ConsoleTestBase
{
    [Timeout(TestTimeouts.Suite)]
    [TestMethod]
    [DynamicData(nameof(PropertyBasedMarkdownTestCases.GetGeneratedCases), typeof(PropertyBasedMarkdownTestCases), DynamicDataDisplayName = nameof(GetCaseDisplayName))]
    public void GeneratedMarkdown_RendersRobustly(int width, string markdown, string caseLabel)
        => AssertGeneratedMarkdownRendersRobustly(width, markdown, caseLabel);

    public static string GetCaseDisplayName(System.Reflection.MethodInfo methodInfo, object?[] data)
        => PropertyBasedMarkdownTestCases.GetCaseDisplayName(methodInfo, data);

    private void AssertGeneratedMarkdownRendersRobustly(int width, string markdown, string caseLabel)
    {
        try
        {
            this.AssertRendersRobustly(markdown, options: null, width, caseLabel);
        }
        catch (Exception exception)
        {
            var smallestFailure = MarkdownCaseShrinker.Shrink(
                markdown,
                candidate => CandidateFails(candidate, width, caseLabel));

            Assert.Fail(
                $"Generated Markdown failed [case: {caseLabel}] [width: {width}] "
                + $"[replay: {PropertyBasedMarkdownTestCases.SeedEnvironmentVariable}={PropertyBasedMarkdownTestCases.RunSeed}] "
                + $"[shrunk input: {Escape(smallestFailure)}]{Environment.NewLine}{exception}");
            throw;
        }
    }

    private bool CandidateFails(string markdown, int width, string caseLabel)
    {
        try
        {
            this.AssertRendersRobustly(markdown, options: null, width, caseLabel);
            return false;
        }
        catch (Exception)
        {
            return true;
        }
    }

    private static string Escape(string markdown)
        => markdown
            .Replace("\\", "\\\\")
            .Replace("\r", "\\r")
            .Replace("\n", "\\n");
}
