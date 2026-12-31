using BoxOfYellow.ConsoleMarkdownRenderer.Support;

namespace BoxOfYellow.ConsoleMarkdownRenderer.Styling;

/// <summary>
/// Capability interface implemented by every style that can be assigned to a Markdown
/// heading level via <see cref="DisplayOptions.Headers"/> or
/// <see cref="DisplayOptions.Header"/>.
/// </summary>
/// <remarks>
/// Three implementations ship with this library:
/// <list type="bullet">
/// <item><see cref="TextStyle"/> – renders the heading as inline styled markup.</item>
/// <item><see cref="FigletTextStyle"/> – renders the heading as large ASCII art using
/// Spectre.Console's <c>FigletText</c> widget.</item>
/// <item><see cref="RuleHeaderStyle"/> – renders the heading text as the title of a
/// Spectre.Console <c>Rule</c> widget (e.g. <c>──── Overview ────</c>).</item>
/// </list>
/// Some members are only meaningful for a subset of implementations; in that case the
/// implementation explicitly returns a hard-coded value. For example, FIGlet headings
/// have neither background color nor decoration.
/// </remarks>
[SourceFile]
public interface IHeaderStyle
{
    /// <summary>
    /// The foreground color used when rendering the heading.
    /// </summary>
    TextColor? Foreground { get; }

    /// <summary>
    /// The background color of the heading text or rule title. Always
    /// <see langword="null"/> for <see cref="FigletTextStyle"/>.
    /// </summary>
    TextColor? Background { get; }

    /// <summary>
    /// Text decoration of the heading text or rule title. Always
    /// <see cref="TextDecoration.None"/> for <see cref="FigletTextStyle"/>.
    /// </summary>
    TextDecoration Decoration { get; }
}
