#if NET8_0
using System.Globalization;
using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Support;

// Spectre.Console 0.57.2 repeatedly queues a grapheme that cannot fit on an
// empty line. A list's nested tables can leave just one cell for the text.
[SpectreSourceFile]
internal sealed class ListItemMarkup(string text, Style? style) : Renderable
{
    private readonly IRenderable m_markup = new Markup(text, style);

    protected override Measurement Measure(RenderOptions options, int maxWidth)
        => m_markup.Measure(options, maxWidth);

    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
    {
        if (maxWidth != 1)
        {
            return m_markup.Render(options, maxWidth);
        }

        var paragraph = new Paragraph();
        foreach (var run in AnsiMarkup.Parse(text, style))
        {
            // Measure after emoji expansion. Keep styles and links, and replace
            // only the text elements that cannot fit, as Spectre 0.58 does.
            var line = new StringBuilder();
            var elements = StringInfo.GetTextElementEnumerator(Emoji.Replace(run.Text));
            while (elements.MoveNext())
            {
                var element = elements.GetTextElement();
                line.Append(new Segment(element).CellCount() > maxWidth ? "…" : element);
            }
            paragraph.Append(line.ToString(), run.Style, run.Link);
        }
        return ((IRenderable)paragraph).Render(options, maxWidth);
    }
}
#endif
