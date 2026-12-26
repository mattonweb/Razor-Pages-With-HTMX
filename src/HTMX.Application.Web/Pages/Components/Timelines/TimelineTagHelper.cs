namespace HTMX.Application.Web.Pages.Components.Timelines;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a timeline as the brand gives it, a record's versions newest first: <c>timeline</c> on the ordered list,
/// <c>timeline="entry"</c> on each version's item, or <c>timeline="current"</c> on the current version's, and within
/// an entry <c>timeline="details"</c>, <c>timeline="summary"</c>, <c>timeline="when"</c>, <c>timeline="body"</c>,
/// <c>timeline="actions"</c> and <c>timeline="note"</c>. An activity log is drawn from the same list, one for each
/// day under a heading, <c>timeline="day"</c>: <c>timeline="event"</c> on each item, <c>timeline="icon"</c> on the
/// circle that holds its icon, and <c>timeline="what"</c> on the line that says what happened, with
/// <c>timeline="when"</c> at its end.
/// </summary>
/// <remarks>
/// Each entry draws its part of the line down the left in its <c>::before</c>, from the first dot to the last, so an
/// entry alone has none, and its dot in its <c>::after</c>, filled with the brand for the current version. An entry is
/// a <c>details</c> that opens on its summary, whose first icon, the chevron, turns a quarter right while it is open.
/// In forced colors the line and the dots would take the window's color and vanish, so they are drawn in the theme's
/// text color, the current dot in its highlight, each kept as it is.
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Timeline page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class TimelineTagHelper : ComponentTagHelper
{
    private const string Name = "timeline";

    private const string List = "list-none";

    // The line runs from the first dot, 20px down the first entry, to the last, 20px down the last entry.
    private const string Entry = "relative pl-8 before:absolute before:top-0 before:bottom-0 before:left-[11px] "
        + "before:w-0.5 before:bg-line first:before:top-5 last:before:bottom-auto last:before:h-5 only:before:hidden "
        + "after:absolute after:top-3.5 after:left-[5px] after:size-3.5 after:rounded-[50%] after:border-2 "
        + "forced-colors:before:bg-[color:CanvasText] forced-colors:before:forced-color-adjust-none "
        + "forced-colors:after:forced-color-adjust-none";

    // In forced colors a dot keeps its ring in the theme's text color, and the current one is filled with the theme's
    // highlight, since the brand's fills would take the window's color.
    private const string OtherDot = "after:border-line-input after:bg-surface "
        + "forced-colors:after:border-[color:CanvasText] forced-colors:after:bg-[color:Canvas]";

    private const string CurrentDot = "after:border-brand after:bg-brand "
        + "forced-colors:after:border-[color:Highlight] forced-colors:after:bg-[color:Highlight]";

    // The first event's line starts at its circle's center, 12px down, and the last one's ends at its own.
    private const string Event = "relative pb-4 pl-9 last:pb-0 before:absolute before:top-0 before:bottom-0 "
        + "before:left-[11px] before:w-0.5 before:bg-line first:before:top-3 last:before:bottom-auto last:before:h-3 "
        + "only:before:hidden forced-colors:before:bg-[color:CanvasText] "
        + "forced-colors:before:forced-color-adjust-none";

    private const string Icon = "absolute top-0 left-0 grid size-6 place-items-center rounded-full border "
        + "border-line-input bg-surface text-icon [&>svg]:size-3.5";

    private const string What = "flex min-h-6 flex-wrap items-center gap-x-3 wrap-anywhere";

    private const string Day = "mb-2 text-sm text-fg-muted not-first:mt-4";

    private const string Details = "group";

    private const string Summary = "flex cursor-pointer list-none flex-wrap items-center gap-x-3 gap-y-2 rounded-sm "
        + "px-3 py-2 hover:bg-surface-hover [&::-webkit-details-marker]:hidden [&>svg:first-child]:text-icon "
        + "[&>svg:first-child]:transition-[rotate] [&>svg:first-child]:duration-150 [&>svg:first-child]:ease-[ease] "
        + "group-open:[&>svg:first-child]:rotate-90";

    private const string When = "ml-auto text-sm text-fg-muted";

    private const string Body = "grid gap-3 px-3 pt-2 pb-5";

    private const string Actions = "flex flex-wrap gap-2";

    private const string Note = "text-fg-muted";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                List,
            "entry" =>
                Entry + " " + OtherDot,
            "current" =>
                Entry + " " + CurrentDot,
            "event" =>
                Event,
            "icon" =>
                Icon,
            "what" =>
                What,
            "day" =>
                Day,
            "details" =>
                Details,
            "summary" =>
                Summary,
            "when" =>
                When,
            "body" =>
                Body,
            "actions" =>
                Actions,
            "note" =>
                Note,
            _ =>
                throw new InvalidOperationException(
                    "A timeline's parts are entry, current, details, summary, when, body, actions and note, and an "
                    + "activity log's day, event, icon, what and when, or none for the list itself, not "
                    + $"\"{part}\"."),
        };
    }
}
