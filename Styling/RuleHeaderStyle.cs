using System.Text.Json;
using System.Text.Json.Serialization;
using BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Support;
using BoxOfYellow.ConsoleMarkdownRenderer.Support;

namespace BoxOfYellow.ConsoleMarkdownRenderer.Styling;

[SourceFile]
public sealed class RuleHeaderStyle : IHeaderStyle
{
    public RuleHeaderStyle(
        TextJustification? justification = null,
        TextColor? foreground = null,
        RuleBorder? border = null)
    {
        Justification = justification;
        Foreground = foreground;
        Border = border;
    }

    internal RuleHeaderStyle(List<JsonProperty> properties, JsonSerializerOptions options)
    {
        TextJustification? justification = null;
        TextColor? foreground = null;
        RuleBorder? border = null;

        var justificationPropertyName = JsonWriteHelpers.ConvertName(nameof(Justification), options).ToLowerInvariant();
        var foregroundPropertyName = JsonWriteHelpers.ConvertName(nameof(Foreground), options).ToLowerInvariant();
        var backgroundPropertyName = JsonWriteHelpers.ConvertName(nameof(Background), options).ToLowerInvariant();
        var decorationPropertyName = JsonWriteHelpers.ConvertName(nameof(Decoration), options).ToLowerInvariant();
        var borderPropertyName = JsonWriteHelpers.ConvertName(nameof(Border), options).ToLowerInvariant();

        foreach (var prop in properties)
        {
            var propNameLower = prop.Name.ToLowerInvariant();
            if (propNameLower == justificationPropertyName)
            {
                justification = prop.Value.ValueKind == JsonValueKind.Null
                    ? null
                    : prop.Value.Deserialize<TextJustification>(options);
            }
            else if (propNameLower == foregroundPropertyName)
            {
                foreground = prop.Value.Deserialize<TextColor?>(options);
            }
            else if (propNameLower == backgroundPropertyName)
            {
                Background = prop.Value.Deserialize<TextColor?>(options);
            }
            else if (propNameLower == decorationPropertyName)
            {
                Decoration = prop.Value.Deserialize<TextDecoration>(options);
            }
            else if (propNameLower == borderPropertyName)
            {
                border = prop.Value.ValueKind == JsonValueKind.Null
                    ? null
                    : prop.Value.Deserialize<RuleBorder?>(options);
            }
            else if (options.UnmappedMemberHandling == JsonUnmappedMemberHandling.Disallow)
            {
                throw new JsonException($"Unrecognized property on {nameof(RuleHeaderStyle)}: '{prop.Name}'.");
            }
        }
        Justification = justification;
        Foreground = foreground;
        Border = border;
    }

    internal void Write(Utf8JsonWriter writer, JsonSerializerOptions options)
    {
        JsonWriteHelpers.WriteProperty(writer, options, nameof(Justification), Justification);
        JsonWriteHelpers.WriteProperty(writer, options, nameof(Foreground), Foreground);
        JsonWriteHelpers.WriteProperty(writer, options, nameof(Border), Border);
        JsonWriteHelpers.WriteProperty(writer, options, nameof(Background), Background);
        JsonWriteHelpers.WriteProperty(writer, options, nameof(Decoration), Decoration);
    }

    public TextJustification? Justification { get; }

    public TextColor? Foreground { get; }

    public RuleBorder? Border { get; }

    public TextColor? Background { get; init; }

    public TextDecoration Decoration { get; init; }

    public override bool Equals(object? obj)
        => obj is RuleHeaderStyle other
            && Justification == other.Justification
            && Equals(Foreground, other.Foreground)
            && Equals(Background, other.Background)
            && Decoration == other.Decoration
            && Border == other.Border;

    public override int GetHashCode() => HashCode.Combine(
        Justification,
        Foreground,
        Background,
        Decoration,
        Border);
}
