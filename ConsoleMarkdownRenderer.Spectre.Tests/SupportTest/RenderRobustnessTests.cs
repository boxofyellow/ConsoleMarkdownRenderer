using BoxOfYellow.ConsoleMarkdownRenderer.Spectre.ObjectRenderers;
using Markdig.Syntax.Inlines;

namespace BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Tests;

[TestClass]
public class RenderRobustnessTests : ConsoleTestBase
{
    [Timeout(TestTimeouts.Render)]
    [TestMethod]
    [DataRow(RenderRobustness.WideWidth,   "hello",                             "plain text"        )]
    [DataRow(RenderRobustness.NarrowWidth, "hello",                             "plain text narrow" )]
    [DataRow(RenderRobustness.WideWidth,   "# Heading\n\nSome *emphasis* text.", "heading + emphasis")]
    [DataRow(RenderRobustness.NarrowWidth, "# Heading\n\nSome *emphasis* text.", "heading + emphasis narrow")]
    public void RenderRobustness_PassesForKnownGoodInput(int width, string markdown, string caseLabel)
        => this.AssertRendersRobustly(markdown, options: null, width, caseLabel);

    // Two leading Hangul Jamo form a single text element that Spectre measures as four cells.
    private const string Jamo = "\u1100\u1100";
    private const string Table = "| X |\n|---:|\n| 中 |";
    private const string Code = "```\n中\n```";
    private const string Json = "```json\n{\"a\":\"中\"}\n```";

    [Timeout(TestTimeouts.Render)]
    [TestMethod]
    [DataRow( 3, "中",        "…")]
    [DataRow( 4, "中",        "中")]
    [DataRow( 4, Jamo,        "…")]
    [DataRow( 5, Jamo,        "…")]
    [DataRow( 6, Jamo,        Jamo)]
    [DataRow( 9, Table,       "…")]
    [DataRow(10, Table,       "中")]
    [DataRow( 5, Code,        "…")]
    [DataRow( 6, Code,        "中")]
    [DataRow( 5, Json,        "…")]
    [DataRow( 6, Json,        "中")]
    [DataRow(10, "- :smile:", "…")]
    [DataRow(11, "- :smile:", "😄")]
    public void RenderRobustness_WideGlyphsOnlyReplacedWhenTheyCannotFit(int width, string markdown, string expected)
    {
        var options = new SpectreDisplayOptions { ShowFencedCodeBlockInfo = false };
        this.AssertRendersRobustly(markdown, options, width, nameof(RenderRobustness_WideGlyphsOnlyReplacedWhenTheyCannotFit));
        Assert.Contains(expected, ConsoleUnderTest.Output);
    }

    [Timeout(TestTimeouts.Render)]
    [TestMethod]
    public void RenderRobustness_NarrowCodeRetainsLiteralTextAndPadding()
    {
        this.AssertRendersRobustly(
            "```\n:smile:中\n```",
            options: null,
            width: 5,
            caseLabel: nameof(RenderRobustness_NarrowCodeRetainsLiteralTextAndPadding));
        AssertCrossPlatStringMatch("   \n   \n:  \ns  \nm  \ni  \nl  \ne  \n:  \n…  \n   \n", ConsoleUnderTest.Output);
    }

    // Regression coverage for #300: an unclosed, empty fenced code block used to throw a
    // NullReferenceException while rendering. Exercise both shared widths so a future regression
    // that only surfaces during wrapping/truncation is also caught.
    [Timeout(TestTimeouts.Render)]
    [TestMethod]
    [DataRow(RenderRobustness.WideWidth)]
    [DataRow(RenderRobustness.NarrowWidth)]
    public void RenderRobustness_PassesForUnclosedEmptyFencedCodeBlock(int width)
        => this.AssertRendersRobustly(
            GetResourceContent("unclosedEmptyFencedCodeBlock"),
            options: null,
            width,
            caseLabel: nameof(RenderRobustness_PassesForUnclosedEmptyFencedCodeBlock));

    [Timeout(TestTimeouts.Render)]
    [TestMethod]
    [DataRow(RenderRobustness.WideWidth)]
    [DataRow(RenderRobustness.NarrowWidth)]
    public void RenderRobustness_PassesForUnclosedEmptyFencedCodeBlockWithInfo(int width)
        => this.AssertRendersRobustly(
            GetResourceContent("unclosedEmptyFencedCodeBlockWithInfo"),
            options: null,
            width,
            caseLabel: nameof(RenderRobustness_PassesForUnclosedEmptyFencedCodeBlockWithInfo));

    // Sanity check that the assertions inside AssertRendersRobustly are actually wired up: a
    // renderer that throws must fail the test (not be silently swallowed), and the failure message
    // must carry the caller-supplied case label back to whoever is looking at the failure.
    [Timeout(TestTimeouts.Render)]
    [TestMethod]
    public void RenderRobustness_FailsWhenRendererThrows()
    {
        const string caseLabel = "throwing-renderer";

        var failure = Assert.Throws<AssertFailedException>(() =>
            this.AssertRendersRobustly(
                "hello",
                options: null,
                RenderRobustness.WideWidth,
                caseLabel,
                renderer: new ThrowingRenderer()));

        Assert.Contains(caseLabel, failure.Message, "Failure message should echo the caller-supplied case label");
        Assert.Contains("Render(...) threw", failure.Message, "Failure message should explain that the renderer threw");
    }

    [Timeout(TestTimeouts.Render)]
    [TestMethod]
    public void RenderRobustness_FailureMessageDescribesDefaultOptions()
    {
        var failure = Assert.Throws<AssertFailedException>(() =>
            this.AssertRendersRobustly(
                "hello",
                options: null,
                RenderRobustness.WideWidth,
                caseLabel: "default-options",
                renderer: new ThrowingRenderer()));

        Assert.Contains("[options: <default>]", failure.Message, "Null options should be described as <default>");
    }

    [Timeout(TestTimeouts.Render)]
    [TestMethod]
    public void RenderRobustness_FailureMessageDescribesCustomizedOptionsAsDiffFromDefault()
    {
        // Only the properties that differ from `new SpectreDisplayOptions()` should show up, not
        // the whole options object - keeps the message short even when generated/mutated suites
        // (see #302) start feeding this harness large, oddly-configured options.
        var options = new SpectreDisplayOptions { TableExpand = true };

        var failure = Assert.Throws<AssertFailedException>(() =>
            this.AssertRendersRobustly(
                "hello",
                options,
                RenderRobustness.WideWidth,
                caseLabel: "customized-options",
                renderer: new ThrowingRenderer()));

        Assert.Contains($"{nameof(SpectreDisplayOptions.TableExpand)}=True", failure.Message, "Failure message should call out the customized property and its value");
        Assert.DoesNotContain(nameof(SpectreDisplayOptions.CodeBlock), failure.Message, "Failure message should not list properties that still match the default");
    }

    // Runs the real Markdig parse + ConsoleRenderer object-renderer dispatch with a single
    // renderer swapped out to throw, rather than a fake that throws for any input regardless of
    // what it's asked to render. Real rendering failures come from one ObjectRenderer choking on
    // one node type deep in the tree - not from the top-level renderer contract itself - so this
    // exercises the same kind of failure AssertRendersRobustly needs to catch in production.
    private sealed class ThrowingRenderer : ISpectreMarkdownRenderer
    {
        public MarkdownRenderResult Render(string text, SpectreDisplayOptions? options = null)
        {
            options ??= new SpectreDisplayOptions();
            var consoleRenderer = new ConsoleRenderer(options);
            // Insert (rather than add) so this wins first-match dispatch ahead of the real
            // ConsoleLiteralInlineRenderer for LiteralInline - the node every plain-text
            // markdown input used by these tests (e.g. "hello") produces.
            consoleRenderer.ObjectRenderers.Insert(0, new ThrowingObjectRenderer());
            return new MarkdownRenderer().Render(text, options, consoleRenderer);
        }
    }

    private sealed class ThrowingObjectRenderer : ConsoleObjectRendererBase<LiteralInline>
    {
        protected override void WriteImplementation(ConsoleRenderer renderer, LiteralInline obj)
            => throw new InvalidOperationException("Simulated renderer failure for RenderRobustness tests.");
    }

    private static string GetResourceContent(string name)
    {
        var path = Path.Combine("resources", Path.ChangeExtension(name, "md"));
        using var markdownStream = typeof(RenderRobustnessTests).Assembly.GetManifestResourceStream(path);
        Assert.IsNotNull(markdownStream, $"Failed to find resource for {path}");
        using var reader = new StreamReader(markdownStream);
        return reader.ReadToEnd();
    }
}
