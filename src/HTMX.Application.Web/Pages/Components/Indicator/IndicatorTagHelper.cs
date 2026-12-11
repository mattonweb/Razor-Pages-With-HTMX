namespace HTMX.Application.Web.Pages.Components.Indicator;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws an indicator as the brand gives it, a count or a dot pinned to the corner of another element:
/// <c>indicator</c> on the holder around the element it marks, <c>indicator="badge"</c> on the element holding the
/// count, and <c>indicator="dot"</c> on an empty element for a state with no number.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Indicator page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The badge and the dot are centered 2px inside the holder's top right corner, whatever their width, and their 2px
/// border in the surface's color parts them from what they mark and keeps their shape in forced colors. Both are
/// hidden from assistive technology, which hears what they say in words that the view puts beside the element.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class IndicatorTagHelper : ComponentTagHelper
{
    private const string Name = "indicator";

    private const string Holder = "relative inline-flex shrink-0";

    private const string Corner = "pointer-events-none absolute top-0.5 right-0.5 translate-x-1/2 -translate-y-1/2 "
        + "rounded-full border-2 border-surface";

    private const string Badge = Corner + " inline-flex h-5 min-w-5 items-center justify-center bg-accent-fill px-1 "
        + "text-xs font-semibold tabular-nums text-on-accent";

    private const string Dot = Corner + " size-2.5 bg-danger-fill";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Holder,
            "badge" =>
                Badge,
            "dot" =>
                Dot,
            _ =>
                throw new InvalidOperationException(
                    $"An indicator's parts are badge and dot, or none for its holder, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The figures or the dot alone mean nothing to a screen reader, which hears the words the view gives instead.
        if (part is not null)
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
