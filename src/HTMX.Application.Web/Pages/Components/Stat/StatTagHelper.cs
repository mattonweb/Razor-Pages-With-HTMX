namespace HTMX.Application.Web.Pages.Components.Stat;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws stats as the brand gives them, a few figures that sum something up: <c>stat</c> on the description list,
/// <c>stat="tile"</c> on the element that groups each figure's term and details, <c>stat="label"</c> on the term,
/// <c>stat="figure"</c> on the detail that holds the figure, and <c>stat="change"</c> on the detail that says how it
/// changed, after its arrow.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Stat page, which shows a set of stats for each period, so that the component is one folder; the base class it
/// shares with the other components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class StatTagHelper : ComponentTagHelper
{
    private const string Name = "stat";

    private const string Stats = "m-0 grid gap-4 @xl:grid-cols-2 @3xl:grid-cols-4";

    private const string Tile = "rounded-lg border border-line p-4";

    private const string Label = "text-sm text-fg-muted";

    private const string Figure = "m-0 mt-1 text-2xl font-semibold tabular-nums";

    private const string Change =
        "m-0 mt-1 flex items-center gap-1 text-sm text-fg-muted [&>svg]:shrink-0 [&>svg]:text-icon";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Stats,
            "tile" =>
                Tile,
            "label" =>
                Label,
            "figure" =>
                Figure,
            "change" =>
                Change,
            _ =>
                throw new InvalidOperationException(
                    $"A stat's parts are tile, label, figure and change, or none for the list, not \"{part}\"."),
        };
    }
}
