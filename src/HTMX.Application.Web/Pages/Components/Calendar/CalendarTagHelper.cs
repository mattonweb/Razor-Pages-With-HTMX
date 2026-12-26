namespace HTMX.Application.Web.Pages.Components.Calendar;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a calendar as the brand gives it, a day chosen from a month laid out in weeks: <c>calendar</c> on the element
/// that holds it; <c>calendar="head"</c> on the row of the month's name between Previous month and Next month, and
/// <c>calendar="month"</c> on the name; <c>calendar="days"</c> on the table of days, <c>calendar="weekday"</c> on each
/// column header and <c>calendar="cell"</c> on each cell; and in a cell <c>calendar="day"</c> on a day's link,
/// <c>calendar="today"</c> on today's, <c>calendar="between"</c> on a day inside a range of days, and
/// <c>calendar="unavailable"</c> on a day that cannot be chosen. The chosen day's link says
/// <c>aria-current="date"</c>, which draws it. In a form a day is a submit button instead, drawn the same.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Calendar page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The table of days gets <c>data-calendar-days</c> and today's link <c>data-today</c>, which the application's script
/// finds them by: it makes the days one stop for Tab and moves along them with the arrow keys.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class CalendarTagHelper : ComponentTagHelper
{
    private const string Name = "calendar";

    // A calendar is as wide as its seven columns of 36px, 252px, or the width it has where that is less, as in a card
    // beside the rail at 320px, where the columns share it.
    private const string Holder = "grid w-full max-w-63 gap-2";

    private const string Head = "flex items-center justify-between gap-2";

    private const string Month = "min-w-0 text-center text-base font-semibold";

    // Seven columns of the same width.
    private const string Days = "w-full table-fixed border-collapse";

    private const string Weekday = "h-8 p-0 text-center text-xs font-semibold text-fg-muted";

    private const string Cell = "p-0.5 text-center align-middle";

    // Every day, whether it can be chosen or not: a square 2px inside its cell, 32px at most.
    private const string Shape =
        "mx-auto flex aspect-square w-full max-w-8 items-center justify-center rounded-sm tabular-nums";

    // The chosen day's face is gone in forced colors, so it takes the theme's highlight, by name, and adjusts no
    // colors, so that the browser draws no plate in the window's color behind its number.
    private const string Day =
        Shape + " cursor-pointer text-fg hover:bg-surface-hover hover:no-underline "
        + "aria-[current=date]:bg-accent-fill aria-[current=date]:text-on-accent "
        + "aria-[current=date]:hover:bg-accent-fill-hover "
        + "forced-colors:aria-[current=date]:bg-[color:Highlight] "
        + "forced-colors:aria-[current=date]:text-[color:HighlightText] "
        + "forced-colors:aria-[current=date]:forced-color-adjust-none";

    private const string Today = Day + " border border-accent";

    // A day between a range's first and last: the accent's wash or, in forced colors, a border in the highlight.
    private const string Between =
        Shape + " cursor-pointer bg-accent-subtle text-fg hover:bg-surface-hover hover:no-underline "
        + "forced-colors:border forced-colors:border-[color:Highlight]";

    // In forced colors a day that cannot be chosen is the theme's gray, as a disabled button is.
    private const string Unavailable = Shape + " text-fg-disabled forced-colors:text-[color:GrayText]";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Holder,
            "head" =>
                Head,
            "month" =>
                Month,
            "days" =>
                Days,
            "weekday" =>
                Weekday,
            "cell" =>
                Cell,
            "day" =>
                Day,
            "today" =>
                Today,
            "between" =>
                Between,
            "unavailable" =>
                Unavailable,
            _ =>
                throw new InvalidOperationException(
                    "A calendar's parts are head, month, days, weekday, cell, day, today, between and unavailable, "
                    + $"or none for its holder, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The script finds the days, and today among them, by these; a class is for looks only.
        if (part == "days")
        {
            output.Attributes.SetAttribute("data-calendar-days", string.Empty);
        }
        else if (part == "today")
        {
            output.Attributes.SetAttribute("data-today", string.Empty);
        }
    }
}
