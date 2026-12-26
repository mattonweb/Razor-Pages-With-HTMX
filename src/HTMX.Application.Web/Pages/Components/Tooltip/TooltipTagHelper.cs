namespace HTMX.Application.Web.Pages.Components.Tooltip;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a tooltip as the brand gives it, a short label shown while the pointer or the keyboard is on its control:
/// <c>tooltip</c> on the element that holds the control and its tooltip, and <c>tooltip="tip"</c> on the tooltip,
/// above the control, or <c>tooltip="tip-below"</c>, <c>tooltip="tip-left"</c> or <c>tooltip="tip-right"</c>, on
/// another side where there is no room above. The view gives the tooltip <c>role="tooltip"</c> and an id, and the
/// control names it in <c>aria-labelledby</c> or <c>aria-describedby</c>.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Tooltip page, which shows each placement, so that the component is one folder; the base class it shares with the
/// other components stays in TagHelpers.
/// </para>
/// <para>
/// The stylesheet shows the tooltip while the holder is under the pointer or holds the keyboard's focus, so it needs
/// no script; a strip of the tooltip's own reaches across the 6px gap, so the pointer can cross onto it without
/// leaving the holder. Escape is the script's: it marks the holder <c>data-tooltip-hidden</c>, which hides the tooltip
/// until the pointer or the keyboard leaves, and the holder's <c>data-tooltip</c> is how the script finds it. A border
/// the color of nothing shows in forced colors, where the fill is taken away.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class TooltipTagHelper : ComponentTagHelper
{
    private const string Name = "tooltip";

    private const string Holder = "group/tooltip relative inline-flex";

    // What every side shares: the box, and when it shows. Escape's mark outranks the rest.
    private const string Tip =
        "invisible absolute z-10 w-max max-w-60 rounded-sm border border-transparent "
        + "bg-inverse px-2 py-1 text-center text-xs font-normal text-on-inverse opacity-0 shadow-popup "
        + "before:absolute group-hover/tooltip:visible group-hover/tooltip:opacity-100 "
        + "group-has-[:focus-visible]/tooltip:visible group-has-[:focus-visible]/tooltip:opacity-100 "
        + "group-data-[tooltip-hidden]/tooltip:invisible! group-data-[tooltip-hidden]/tooltip:opacity-0!";

    // Centered over or under the control, with the strip that crosses the gap as wide as the tooltip.
    private const string Column = Tip + " left-1/2 -translate-x-1/2 before:inset-x-0 before:h-1.5";

    // Centered beside the control, with the strip as high as the tooltip.
    private const string Row = Tip + " top-1/2 -translate-y-1/2 before:inset-y-0 before:w-1.5";

    private const string Above = Column + " bottom-full mb-1.5 before:top-full";

    private const string Below = Column + " top-full mt-1.5 before:bottom-full";

    private const string Left = Row + " right-full mr-1.5 before:left-full";

    private const string Right = Row + " left-full ml-1.5 before:right-full";

    // What marks a holder for the script that hides its tooltip on Escape.
    private const string HolderMark = "data-tooltip";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Holder,
            "tip" =>
                Above,
            "tip-below" =>
                Below,
            "tip-left" =>
                Left,
            "tip-right" =>
                Right,
            _ =>
                throw new InvalidOperationException(
                    "A tooltip's parts are tip, tip-below, tip-left and tip-right, or none for its holder, not "
                    + $"\"{part}\"."),
        };
    }

    /// <summary>
    /// Marks the holder for the script that hides its tooltip on Escape.
    /// </summary>
    /// <param name="part">The part, as the view names it, or <see langword="null"/> for the holder.</param>
    /// <param name="output">The element as it will be written.</param>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part is null)
        {
            output.Attributes.SetAttribute(new TagHelperAttribute(HolderMark));
        }
    }
}
