#if NET8_0
using Spectre.Console;
using Spectre.Console.Rendering;

namespace BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Support;

[SpectreSourceFile]
internal sealed class NarrowPanelRenderable(Panel panel) : Renderable
{
    protected override Measurement Measure(RenderOptions options, int maxWidth)
        => ((IRenderable)panel).Measure(options, maxWidth);

    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
    {
        // Spectre.Console 0.57.2 keeps splitting the same segment when the
        // borders leave no space. Let Panel draw its edges without a body.
        int borderWidth = panel.Border is NoBoxBorder ? 0 : 2;
        IRenderable target = maxWidth > borderWidth ? panel : new Panel(new Rows())
        {
            Border = panel.Border,
            BorderStyle = panel.BorderStyle,
            Header = panel.Header,
        };
        return target.Render(options, maxWidth);
    }
}
#endif
