namespace HTMX.Application.Web.Pages.Components.HoverGallery;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a hover gallery as the brand gives it, two to four pictures in one frame, the one shown chosen by where the
/// pointer is across it: <c>hover-gallery</c> on the frame, a <c>div</c>; <c>hover-gallery="picture"</c> on each
/// picture, a <c>div</c> of its own; and after the pictures, one empty <c>span</c> for each, the zones the pointer
/// moves over.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Hover gallery page, so that the component is one folder; the base class it shares with the other components stays
/// in TagHelpers.
/// </para>
/// <para>
/// The frame is a grid whose zones take a column each, as many as there are, while the pictures lie over the whole of
/// it, hidden; the zones lie above them. CSS's <c>:has()</c> shows the picture whose place among the pictures is the
/// hovered zone's among the zones, or the first when no zone is hovered. The frame is one image to assistive
/// technology, which the view names for all its pictures.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class HoverGalleryTagHelper : ComponentTagHelper
{
    private const string Name = "hover-gallery";

    // As wide as its place, 16:9 and 256px high at most, drawn by its border; a column for each zone, above the
    // pictures, which are positioned and would paint on top.
    private const string Frame =
        "relative grid aspect-video max-h-64 w-full grid-flow-col auto-cols-fr overflow-hidden rounded-lg border "
        + "border-line [&>span]:relative [&>span]:z-1";

    // The picture whose place matches the hovered zone's shows, or the first when none is hovered.
    private const string Choice =
        "[&:not(:has(>span:hover))>div:first-of-type]:visible "
        + "[&:has(>span:nth-of-type(1):hover)>div:nth-of-type(1)]:visible "
        + "[&:has(>span:nth-of-type(2):hover)>div:nth-of-type(2)]:visible "
        + "[&:has(>span:nth-of-type(3):hover)>div:nth-of-type(3)]:visible "
        + "[&:has(>span:nth-of-type(4):hover)>div:nth-of-type(4)]:visible";

    // Over the whole frame, hidden until chosen, with the icon it is drawn from at 64px.
    private const string Picture =
        "invisible absolute inset-0 flex items-center justify-center bg-accent-subtle text-accent [&_svg]:size-16";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Frame + " " + Choice,
            "picture" =>
                Picture,
            _ =>
                throw new InvalidOperationException(
                    $"A hover gallery's part is picture, or none for its frame, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The frame is one image, which the view names; the pictures inside it are decoration.
        if (part is null)
        {
            output.Attributes.SetAttribute("role", "img");
        }
    }
}
