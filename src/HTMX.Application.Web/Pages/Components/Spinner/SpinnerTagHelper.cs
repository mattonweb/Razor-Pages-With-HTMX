namespace HTMX.Application.Web.Pages.Components.Spinner;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a spinner as the brand gives it, a ring that turns while something small is waited for: <c>spinner</c> on an
/// empty <c>&lt;span&gt;</c>, or <c>spinner="small"</c> or <c>"large"</c> for a size other than 16px.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Spinner page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers. A button draws its own spinner while it is busy, over its hidden label. In forced colors the ring and its
/// arc name the theme's own colors, which the browser leaves as they are.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class SpinnerTagHelper : ComponentTagHelper
{
    private const string Name = "spinner";

    private const string Shared =
        "inline-block shrink-0 animate-spin rounded-[50%] border-line border-t-accent "
        + "motion-reduce:[animation-duration:2s] "
        + "forced-colors:border-[color:GrayText] forced-colors:border-t-[color:Highlight]";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null or "medium" =>
                Shared + " size-4 border-2",
            "small" =>
                Shared + " size-3 border-2",
            "large" =>
                Shared + " size-8 border-3",
            _ =>
                throw new InvalidOperationException(
                    $"A spinner's size is small, medium or large, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Has a screen reader skip the element, whose words stand beside it, or, when the view named it because it stands
    /// alone, read it as a picture with that name.
    /// </summary>
    /// <param name="part">The value of the attribute, or <see langword="null"/> for none.</param>
    /// <param name="output">The element as it will be written.</param>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        TagHelperAttributeList attributes = output.Attributes;
        if (attributes.ContainsName("aria-label"))
        {
            attributes.SetAttribute("role", "img");
            return;
        }

        attributes.SetAttribute("aria-hidden", "true");
    }
}
