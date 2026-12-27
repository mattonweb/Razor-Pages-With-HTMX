namespace HTMX.Application.Web.Pages.Components.Segmented;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a segmented control as the brand gives it, a few views of the same content: <c>segmented</c> on the labelled
/// navigation landmark, the track; <c>segmented="segment"</c> on each link, the current one saying
/// <c>aria-current="page"</c>; and <c>segmented="count"</c> on an optional count after a segment's label. An
/// <c>&lt;icon&gt;</c> before the label is drawn 18px.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Segmented control page, which shows a status filter that switches its list, so that the component is one folder;
/// the base class it shares with the other components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class SegmentedTagHelper : ComponentTagHelper
{
    private const string Name = "segmented";

    // On a space too narrow for it, the segments wrap onto more lines rather than make the window scroll sideways, and
    // the segments on each line share its width, their label and count centered. Where the control fits, it is as
    // wide as its segments, so they have no width to share.
    private const string Track = "inline-flex flex-wrap gap-0.5 rounded-sm bg-neutral-subtle p-0.5";

    // The current segment's face and shadow are gone in forced colors, so it takes the theme's highlight, by name. The
    // browser would draw a plate in the window's color behind its text, hiding it, unless the segment adjusts no
    // colors, which would bring its shadow back, so that goes.
    private const string Segment =
        "inline-flex h-7 grow items-center justify-center gap-2 rounded-[3px] px-3 font-semibold text-fg-muted "
        + "[&>svg]:size-[18px] hover:text-fg hover:no-underline aria-[current=page]:bg-surface "
        + "aria-[current=page]:text-fg "
        + "aria-[current=page]:shadow-card forced-colors:aria-[current=page]:bg-[color:Highlight] "
        + "forced-colors:aria-[current=page]:text-[color:HighlightText] "
        + "forced-colors:aria-[current=page]:forced-color-adjust-none forced-colors:aria-[current=page]:shadow-none";

    private const string Count = "text-xs font-normal tabular-nums";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Track,
            "segment" =>
                Segment,
            "count" =>
                Count,
            _ =>
                throw new InvalidOperationException(
                    "A segmented control's parts are segment and count, or none for the track itself, "
                    + $"not \"{part}\"."),
        };
    }
}
