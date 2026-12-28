namespace HTMX.Application.Web.Pages.Components.EventCalendar;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws an event calendar as the brand gives it, a month of days with a line for each event, or the same days as a
/// list on a narrow card: <c>event-calendar</c> on the element that holds it; <c>event-calendar="head"</c> on the row
/// of the month's name, with <c>event-calendar="month"</c> on the name, <c>event-calendar="note"</c> on the line after
/// it and <c>event-calendar="moves"</c> on the links to other months; <c>event-calendar="filters"</c> on a row of
/// filters; <c>event-calendar="weekdays"</c> on the days' short names; and <c>event-calendar="days"</c> on the list of
/// days, each item a <c>day</c>, an <c>empty</c> one with no events, or one <c>outside</c> the month.
/// </summary>
/// <remarks>
/// <para>
/// In a day, <c>event-calendar="date"</c>, or <c>today</c>, goes on its date, which holds a <c>number</c> for the month
/// and a <c>name</c> for the list; <c>lines</c> on its list of events, each an <c>item</c>, or <c>extra</c> past the
/// ones a month shows; <c>line</c> on an event, with <c>event-calendar-tone</c> for its kind, holding a <c>time</c> and
/// a <c>title</c>; <c>more</c> on the link to the rest; and <c>add</c> on the link that adds an event on the day.
/// </para>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Event calendar page, so that the component is one folder; the base class it shares with the other components stays
/// in TagHelpers.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class EventCalendarTagHelper : ComponentTagHelper
{
    private const string Name = "event-calendar";
    private const string ToneAttributeName = "event-calendar-tone";

    // The width that decides between the month and the list is the holder's own, not the window's.
    private const string Holder = "@container";

    private const string Head = "flex flex-wrap items-center gap-2 px-4 py-3";

    private const string Month = "text-lg leading-tight";

    private const string Note = "text-fg-muted";

    private const string Moves = "ml-auto flex items-center gap-2";

    private const string Filters =
        "flex flex-wrap items-center justify-between gap-3 border-t border-line px-4 py-3";

    private const string Weekdays =
        "hidden grid-cols-7 text-xs font-semibold text-fg-muted @xl:grid [&>span]:flex [&>span]:h-8 "
        + "[&>span]:items-center [&>span]:px-2.5";

    private const string Days = "m-0 list-none p-0 @xl:grid @xl:grid-cols-7";

    // A day as a list has it, then as a cell of the month: a line above each week, and one between the days.
    private const string AnyDay =
        "relative min-w-0 border-t border-line px-4 py-3 @xl:min-h-30 @xl:border-l @xl:p-1 @xl:nth-[7n+1]:border-l-0";

    private const string Day = AnyDay;

    private const string Empty = AnyDay + " hidden @xl:block";

    private const string Outside = AnyDay + " hidden bg-page text-fg-muted @xl:block";

    private const string Date = "flex min-h-6 items-center font-semibold @xl:text-xs @xl:font-normal";

    private const string Today = "flex min-h-6 items-center font-semibold text-accent @xl:text-xs @xl:text-on-accent";

    // The day's number, whose place is above its lines' icons. Today's is on a round of the accent, which forced colors
    // would take away, so it takes the theme's highlight by name and adjusts no colors.
    private const string Number =
        "hidden size-6 items-center justify-center rounded-full tabular-nums @xl:inline-flex";

    private const string TodayNumber =
        Number + " bg-accent-fill forced-colors:bg-[color:Highlight] forced-colors:text-[color:HighlightText] "
        + "forced-colors:forced-color-adjust-none";

    private const string DayName = "@xl:hidden";

    private const string Lines = "m-0 mt-1 grid list-none gap-1 p-0 @xl:mt-0.5 @xl:gap-0.5";

    private const string Item = "min-w-0";

    // An event past the ones a month has room for: the list shows it, and the month's "more" link stands for it.
    private const string Extra = Item + " @xl:hidden";

    // A line is as high as a control in the list, for a finger, and 24px in the month. The one whose panel is open has
    // the accent's border, and is told apart in forced colors by the theme's highlight.
    private const string Line =
        "flex min-h-control w-full items-center gap-1 rounded-sm border px-1.5 py-1 text-sm no-underline "
        + "hover:no-underline [&[href]]:hover:border-current @xl:h-6 @xl:min-h-0 @xl:py-0 @xl:text-xs "
        + "[&>svg]:size-3.5 [&>svg]:text-current aria-[current=true]:border-accent aria-[current=true]:font-semibold "
        + "forced-colors:aria-[current=true]:border-[color:Highlight]";

    // Out of sight in a month too narrow for it, and still read out.
    private const string Time = "flex-none tabular-nums @xl:@max-3xl:sr-only";

    private const string Title = "min-w-0 flex-1 wrap-anywhere @xl:truncate";

    private const string More =
        "hidden h-6 items-center rounded-sm px-1.5 text-xs font-semibold text-fg-muted no-underline "
        + "hover:bg-surface-hover hover:text-fg hover:no-underline @xl:flex";

    // At the day's top right. In the month, a pointer that can hover sees it only over the day, so that a month is not
    // full of buttons; it always shows to a finger, and once the keyboard is on it.
    private const string Add =
        "absolute top-3 right-4 grid size-6 place-items-center rounded-sm text-fg-muted no-underline "
        + "hover:bg-surface-hover hover:text-fg hover:no-underline [&>svg]:size-4 @xl:top-1 @xl:right-1 "
        + "@xl:pointer-fine:not-focus-visible:[:not(:hover)>&]:opacity-0";

    /// <summary>
    /// Gets or sets a line's tone, for what kind of event it is: <c>info</c>, <c>success</c>, <c>warning</c>,
    /// <c>danger</c> or <c>brand</c>; <c>neutral</c>, the default, for none in particular.
    /// </summary>
    [HtmlAttributeName(ToneAttributeName)]
    public string? Tone { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        if (part != "line" && this.Tone is not null)
        {
            throw new InvalidOperationException($"Only an event calendar's line has a tone, not its \"{part}\".");
        }

        return part switch
        {
            null =>
                Holder,
            "head" =>
                Head,
            "month" =>
                Month,
            "note" =>
                Note,
            "moves" =>
                Moves,
            "filters" =>
                Filters,
            "weekdays" =>
                Weekdays,
            "days" =>
                Days,
            "day" =>
                Day,
            "empty" =>
                Empty,
            "outside" =>
                Outside,
            _ =>
                this.ClassesInADay(part),
        };
    }

    /// <summary>
    /// Gives the utilities of a tone, a soft chip's.
    /// </summary>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <returns>The utilities.</returns>
    private static string ToneClasses(string? tone)
    {
        return tone switch
        {
            null or "neutral" =>
                "border-neutral-line bg-neutral-subtle text-neutral",
            "info" =>
                "border-info-line bg-info-subtle text-info",
            "success" =>
                "border-success-line bg-success-subtle text-success",
            "warning" =>
                "border-warning-line bg-warning-subtle text-warning",
            "danger" =>
                "border-danger-line bg-danger-subtle text-danger",
            "brand" =>
                "border-brand-subtle bg-brand-subtle text-brand-text",
            _ =>
                throw new InvalidOperationException(
                    $"A line's tone is info, success, warning, danger, brand or neutral, not \"{tone}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities of a part that sits in a day.
    /// </summary>
    /// <param name="part">The part, as the view names it.</param>
    /// <returns>The part's utilities.</returns>
    private string ClassesInADay(string part)
    {
        return part switch
        {
            "date" =>
                Date,
            "today" =>
                Today,
            "number" =>
                Number,
            "today-number" =>
                TodayNumber,
            "name" =>
                DayName,
            "lines" =>
                Lines,
            "item" =>
                Item,
            "extra" =>
                Extra,
            "line" =>
                $"{Line} {ToneClasses(this.Tone)}",
            "time" =>
                Time,
            "title" =>
                Title,
            "more" =>
                More,
            "add" =>
                Add,
            _ =>
                throw new InvalidOperationException(
                    "An event calendar's parts are head, month, note, moves, filters, weekdays and days; day, empty and "
                    + "outside; and date, today, number, today-number, name, lines, item, extra, line, time, "
                    + "title, more and add; "
                    + $"or none for its holder, not \"{part}\"."),
        };
    }
}
