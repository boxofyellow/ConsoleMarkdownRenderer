using Spectre.Console;
using Spectre.Console.Rendering;

namespace BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Support;

[SpectreSourceFile]
public static class Extensions
{
    public static bool IsDefault(this Color color) => color == Color.Default;

    internal static IRenderable WithSafeWrapping(this IRenderable paragraph)
#if NET8_0
        => new SafeWrappingRenderable(paragraph);
#else
        => paragraph;
#endif
}