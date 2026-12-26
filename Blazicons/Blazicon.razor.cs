using Blazicons.Base;
using BlazorComponentUtilities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Blazicons;

/// <summary>
/// A component that renders an SVG icon.
/// </summary>
public class Blazicon : BlaziconBase
{
    private Dictionary<string, (object Value, string? Text)> lastKnownAttributes = [];
    private string? lastSvgContent;
    private int? lastSvgHash;

    /// <summary>
    /// Gets or sets the attributes specified but not explicitly mapped to a property.
    /// </summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object> Attributes { get; set; } = new Dictionary<string, object>();

    /// <summary>
    /// Gets or sets the SVG icon to render.
    /// </summary>
    [Parameter]
    public SvgIcon? Svg { get; set; }

    /// <summary>
    /// Gets the HTML attributes specified, but without the style attribute.
    /// </summary>
    protected IReadOnlyDictionary<string, object> AttributesNoStyle => Attributes.Where(x => x.Key != "style").ToDictionary(x => x.Key, x => x.Value);

    /// <summary>
    /// Gets the value to be used for the style attribute.
    /// </summary>
    protected string? StyleAttribute
    {
        get
        {
            var result = default(StyleBuilder);

            result.AddStyleFromAttributes(Attributes);
            result.AddStyle("color", Svg?.Color, !string.IsNullOrEmpty(Svg?.Color));
            result.AddStyle("font-size", Svg?.Size, !string.IsNullOrEmpty(Svg?.Size));

            var transform = Svg?.TransformStyle;
            result.AddStyle("transform", transform, !string.IsNullOrEmpty(transform));

            foreach (var prop in Svg?.Animation?.ToCssCustomProperties() ?? new Dictionary<string, string>())
            {
                result.AddStyle(prop.Key, prop.Value);
            }

            return result.NullIfEmpty();
        }
    }

    /// <inheritdoc/>
    protected override void BuildRenderTree(RenderTreeBuilder __builder)
    {
        // Capture what is being rendered so that ShouldRender can detect later changes, even to mutated instances.
        lastSvgContent = Svg?.Content;
        lastSvgHash = Svg?.GetHashCodeWithoutContent();
        lastKnownAttributes = Attributes.ToDictionary(x => x.Key, x => (x.Value, x.Value?.ToString()));

        if (Svg is not null)
        {
            __builder.OpenElement(0, "svg");
            __builder.AddMultipleAttributes(1, Svg.Attributes.Select(x => new KeyValuePair<string, object>(x.Key, x.Value ?? string.Empty)));

            var style = StyleAttribute;
            if (!string.IsNullOrEmpty(style))
            {
                __builder.AddAttribute(101, "style", style);
            }

            __builder.AddMultipleAttributes(102, AttributesNoStyle);
            __builder.AddAttribute(103, "blazicon");
            if (Svg.Animation?.AttributeName is string animAttr)
            {
                __builder.AddAttribute(104, animAttr);
            }

            __builder.AddContent(105, new MarkupString(Svg.Content));
            __builder.CloseElement();
        }
    }

    /// <inheritdoc/>
    protected override bool ShouldRender()
    {
        // The content is compared rather than hashed since it is typically the same string instance.
        return lastSvgContent != Svg?.Content
            || lastSvgHash != Svg?.GetHashCodeWithoutContent()
            || HasAttributesChanged();
    }

    private static bool AreSameValue(object? value, object? other)
    {
#if NET8_0
        // .NET 8 compares the delegates of event callbacks by reference, so callbacks created separately from the same
        // method are never equal. Compare what would be rendered instead, which exposes the underlying delegates.
        return Equals(value, other)
            || (value is not string && other is not string && Equals(GetRenderedValue(value), GetRenderedValue(other)));
#else
        return Equals(value, other);
#endif
    }

#if NET8_0
#pragma warning disable BL0006 // Render tree types are only read here to unwrap event callbacks.
    private static object? GetRenderedValue(object? value)
    {
        using var builder = new RenderTreeBuilder();
        builder.OpenElement(0, "svg");
        builder.AddAttribute(1, "value", value);
        var frames = builder.GetFrames();
        return frames.Count > 1 ? frames.Array[1].AttributeValue : null;
    }
#pragma warning restore BL0006
#endif

    private bool HasAttributesChanged()
    {
        if (Attributes.Count != lastKnownAttributes.Count)
        {
            return true;
        }

        foreach (var attribute in Attributes)
        {
            // Values are compared directly since event handlers all share the same string representation. The text is
            // compared as well to detect objects that were modified in place.
            if (!lastKnownAttributes.TryGetValue(attribute.Key, out var last)
                || !AreSameValue(attribute.Value, last.Value)
                || attribute.Value?.ToString() != last.Text)
            {
                return true;
            }
        }

        return false;
    }
}