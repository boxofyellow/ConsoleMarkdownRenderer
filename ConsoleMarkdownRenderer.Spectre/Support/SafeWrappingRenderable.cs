#if NET8_0
using System.Globalization;
using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Support;

// Spectre.Console 0.57.2 requeues a grapheme forever if it can't fit on an
// empty line. Markup, Text and JsonText all wrap via the same Paragraph.
[SpectreSourceFile]
internal sealed class SafeWrappingRenderable(IRenderable content) : Renderable
{
    protected override Measurement Measure(RenderOptions options, int maxWidth)
        => content.Measure(options, maxWidth);

    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
    {
        // Paragraph's minimum is the widest segment, not the widest character.
        // Even a single text element can exceed two cells (e.g. consecutive Hangul Jamo).
        if (maxWidth <= 0 || content.Measure(options, maxWidth).Min <= maxWidth)
        {
            return content.Render(options, maxWidth);
        }

        // Read the styled runs before wrapping or alignment, after markup and
        // emoji expansion. Leave literal code and JSON as text, not markup.
        var runs = content.Render(options with { Justification = Justify.Left }, int.MaxValue).ToList();
        var changed = false;
        for (int i = 0; i < runs.Count; i++)
        {
            var run = runs[i];
            if (Ascii.IsValid(run.Text) || run.CellCount() <= maxWidth)
            {
                continue;
            }

            var text = Fit(run.Text, maxWidth);
            if (text != run.Text)
            {
                runs[i] = new Segment(text, run.Style, run.Link);
                changed = true;
            }
        }

        if (!changed)
        {
            return content.Render(options, maxWidth);
        }

        var paragraph = new Paragraph();
        if (content is Text)
        {
            // Text is a single styled string. Appending each newline separately
            // would introduce additional empty segments in a filled block.
            var text = string.Concat(runs.Select(run => run.Text));
            var style = runs.First(run => !run.IsLineBreak && run.Text.Length > 0).Style;
            paragraph.Append(text, style);
        }
        else
        {
            foreach (var run in runs)
            {
                paragraph.Append(run.Text, run.Style, run.Link);
            }
        }
        return ((IRenderable)paragraph).Render(options, maxWidth);
    }

    private static string Fit(string value, int maxWidth)
    {
        var text = new StringBuilder();
        var elements = StringInfo.GetTextElementEnumerator(value);
        while (elements.MoveNext())
        {
            var element = elements.GetTextElement();
            text.Append(new Segment(element).CellCount() > maxWidth ? "…" : element);
        }
        return text.ToString();
    }
}
#endif
