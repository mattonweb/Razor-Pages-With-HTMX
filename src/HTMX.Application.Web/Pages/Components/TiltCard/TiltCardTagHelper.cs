namespace HTMX.Application.Web.Pages.Components.TiltCard;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a tilt card as the brand gives it, a card that is one link and leans away from the pointer:
/// <c>tilt-card</c> on the <c>a</c>, and <c>tilt-card="card"</c> on its first child, the card itself, followed by nine
/// empty <c>span</c> elements, the zones the pointer moves over.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Tilt card page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The link is a grid of three by three cells: the card fills all nine, and each zone lies over one. The zone under
/// the pointer sets <c>--tilt-x</c> and <c>--tilt-y</c> on the link, which the card turns by, so the side under the
/// pointer sinks away; the middle zone sets neither, and the card lies flat. Only the <c>tilt</c> variant sets them:
/// a pointer that can hover, with no reduced motion asked for.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class TiltCardTagHelper : ComponentTagHelper
{
    private const string Name = "tilt-card";

    // The link: its text never underlined, its focus ring following the card's corners, in a perspective for the card.
    private const string Link =
        "grid grid-cols-3 grid-rows-3 rounded-lg text-fg hover:no-underline focus-visible:rounded-lg "
        + "[perspective:800px]";

    // Each zone lies over one cell of the three by three grid, above the card, whose transform would paint it on top.
    private const string Zones =
        "[&>:not(:first-child)]:relative [&>:not(:first-child)]:z-1 "
        + "[&>:nth-child(2)]:[grid-area:1/1] [&>:nth-child(3)]:[grid-area:1/2] "
        + "[&>:nth-child(4)]:[grid-area:1/3] [&>:nth-child(5)]:[grid-area:2/1] "
        + "[&>:nth-child(6)]:[grid-area:2/2] [&>:nth-child(7)]:[grid-area:2/3] "
        + "[&>:nth-child(8)]:[grid-area:3/1] [&>:nth-child(9)]:[grid-area:3/2] "
        + "[&>:nth-child(10)]:[grid-area:3/3]";

    // The zone under the pointer turns the card about its middle, up to 8 degrees each way.
    private const string Tilts =
        "tilt:[&:has(>:nth-child(2):hover)]:[--tilt-x:8deg] "
        + "tilt:[&:has(>:nth-child(2):hover)]:[--tilt-y:-8deg] "
        + "tilt:[&:has(>:nth-child(3):hover)]:[--tilt-x:8deg] "
        + "tilt:[&:has(>:nth-child(4):hover)]:[--tilt-x:8deg] "
        + "tilt:[&:has(>:nth-child(4):hover)]:[--tilt-y:8deg] "
        + "tilt:[&:has(>:nth-child(5):hover)]:[--tilt-y:-8deg] "
        + "tilt:[&:has(>:nth-child(7):hover)]:[--tilt-y:8deg] "
        + "tilt:[&:has(>:nth-child(8):hover)]:[--tilt-x:-8deg] "
        + "tilt:[&:has(>:nth-child(8):hover)]:[--tilt-y:-8deg] "
        + "tilt:[&:has(>:nth-child(9):hover)]:[--tilt-x:-8deg] "
        + "tilt:[&:has(>:nth-child(10):hover)]:[--tilt-x:-8deg] "
        + "tilt:[&:has(>:nth-child(10):hover)]:[--tilt-y:8deg]";

    private const string Card =
        "col-start-1 col-end-4 row-start-1 row-end-4 rounded-lg border border-line bg-surface p-4 shadow-card "
        + "transition-transform duration-200 ease-out "
        + "[transform:rotateX(var(--tilt-x,0deg))_rotateY(var(--tilt-y,0deg))]";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Link + " " + Zones + " " + Tilts,
            "card" =>
                Card,
            _ =>
                throw new InvalidOperationException(
                    $"A tilt card's part is card, or none for the link itself, not \"{part}\"."),
        };
    }
}
