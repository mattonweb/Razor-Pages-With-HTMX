namespace HTMX.Application.Web.Pages.Components.DateField;

using System;
using System.Globalization;
using HTMX.Application.Web.Pages.Components.Calendar;
using CalendarPage = HTMX.Application.Web.Pages.Components.Calendar.IndexModel;

/// <summary>
/// Works out what the Date field page's two forms show from what they sent: the day of an invented visit, and the first
/// and last day of invented time off. Days can be chosen from today to the end of the last month the Calendar page
/// shows.
/// </summary>
internal static class DateFieldForms
{
    /// <summary>
    /// The visit form's name, which begins its fields' names.
    /// </summary>
    internal const string Visit = "visit";

    /// <summary>
    /// The time off form's name, which begins its fields' names.
    /// </summary>
    internal const string TimeOff = "leave";

    /// <summary>
    /// Draws the form that chooses the day of a visit.
    /// </summary>
    /// <param name="sent">What the form sent.</param>
    /// <param name="today">Today: the first day that can be chosen.</param>
    /// <returns>The form.</returns>
    internal static DateFieldForm ForVisit(DateFieldInput sent, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(sent);
        DateOnly? pick = Choosable(sent.Pick, today);
        DateOnly? day = pick ?? sent.From;
        string? refusal = sent.Check ? RefusalOfVisit(day, today) : null;
        bool asked = sent.Check || pick is not null;
        return new DateFieldForm
        {
            From = day,
            Refusal = refusal,
            Answer = asked && refusal is null && day is DateOnly chosen
                ? $"Your visit is on {CalendarPage.DayName(chosen)}."
                : null,
            IsDone = pick is not null,
            Calendar = MonthOf(Visit, sent.Month ?? day, today, day, null),
        };
    }

    /// <summary>
    /// Draws the form that chooses the first and the last day of time off. A day pressed in the calendar is the last
    /// when there is a first on or before it and no last yet, and otherwise the first of a new range.
    /// </summary>
    /// <param name="sent">What the form sent.</param>
    /// <param name="today">Today: the first day that can be chosen.</param>
    /// <returns>The form.</returns>
    internal static DateFieldForm ForTimeOff(DateFieldInput sent, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(sent);
        DateOnly? pick = Choosable(sent.Pick, today);
        bool ends = sent.To is null && Choosable(sent.From, today) <= pick;
        DateOnly? from = pick is null || ends ? sent.From : pick;
        DateOnly? to = pick is null ? sent.To : LastOf(pick, ends);
        string? refusal = sent.Check ? RefusalOfTimeOff(from, to, today) : null;
        bool asked = sent.Check || ends;
        return new DateFieldForm
        {
            From = from,
            To = to,
            Refusal = refusal,
            Answer = asked && refusal is null ? LengthOf(from, to) : null,
            IsDone = ends,
            Calendar = MonthOf(TimeOff, sent.Month ?? pick ?? from, today, from, to) with { From = from, To = to },
        };
    }

    /// <summary>
    /// Gives the keyboard to the button that opens the calendar when a press in the calendar closed it: the last day
    /// chosen or, without HTMX, any press, since the page loads again with the calendar closed.
    /// </summary>
    /// <param name="form">The form.</param>
    /// <param name="sent">What it sent.</param>
    /// <param name="closed">Whether the calendar is closed whatever was pressed, as without HTMX.</param>
    /// <returns>The form, its button marked when it takes the keyboard.</returns>
    internal static DateFieldForm WithFocus(DateFieldForm form, DateFieldInput sent, bool closed)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentNullException.ThrowIfNull(sent);
        bool pressed = sent.Pick is not null || sent.Month is not null;
        return form with { OpenFocused = form.IsDone || (closed && pressed) };
    }

    /// <summary>
    /// Says which part of the calendar draws a day that can be chosen.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The part, as the Calendar's tag helper names it.</returns>
    internal static string PartOf(CalendarDay day)
    {
        ArgumentNullException.ThrowIfNull(day);
        if (day.IsToday)
        {
            return "today";
        }

        return day.IsBetween ? "between" : "day";
    }

    /// <summary>
    /// Names a day in a date field's calendar, as a screen reader reads it: the whole date, and what the day is in the
    /// range chosen.
    /// </summary>
    /// <param name="month">The month the calendar shows.</param>
    /// <param name="day">The day to name.</param>
    /// <returns>The name, such as "Tuesday 15 December 2026, first day".</returns>
    internal static string DayLabel(DateFieldMonth month, CalendarDay day)
    {
        ArgumentNullException.ThrowIfNull(month);
        ArgumentNullException.ThrowIfNull(day);
        string name = CalendarPage.DayLabel(day);
        if (day.IsBetween)
        {
            return name + ", chosen";
        }

        string first = day.Date == month.From ? ", first day" : string.Empty;
        string last = day.Date == month.To ? ", last day" : string.Empty;
        return name + first + last;
    }

    /// <summary>
    /// Gives a range's last day once a day was pressed: that day when it ends the range, and none when it starts one.
    /// </summary>
    /// <param name="pick">The day pressed.</param>
    /// <param name="ends">Whether it ends the range.</param>
    /// <returns>The last day, or <see langword="null"/>.</returns>
    private static DateOnly? LastOf(DateOnly? pick, bool ends)
    {
        return ends ? pick : null;
    }

    /// <summary>
    /// Keeps a day only when it can be chosen.
    /// </summary>
    /// <param name="day">The day to keep, or <see langword="null"/>.</param>
    /// <param name="today">The first day that can be chosen.</param>
    /// <returns>That day, or <see langword="null"/>.</returns>
    private static DateOnly? Choosable(DateOnly? day, DateOnly today)
    {
        DateOnly end = FirstOfMonth(today).AddMonths(CalendarPage.MonthsAhead + 1);
        return day >= today && day < end ? day : null;
    }

    /// <summary>
    /// Says why a visit cannot be on a day.
    /// </summary>
    /// <param name="day">The day, or <see langword="null"/> when none was given.</param>
    /// <param name="today">Today.</param>
    /// <returns>The message, or <see langword="null"/> when it can.</returns>
    private static string? RefusalOfVisit(DateOnly? day, DateOnly today)
    {
        if (day is null)
        {
            return "Choose a day.";
        }

        return Choosable(day, today) is null ? "Choose a day from today to eleven months ahead." : null;
    }

    /// <summary>
    /// Says why time off cannot run between two days.
    /// </summary>
    /// <param name="from">The first day, or <see langword="null"/>.</param>
    /// <param name="to">The last day, or <see langword="null"/>.</param>
    /// <param name="today">Today.</param>
    /// <returns>The message, or <see langword="null"/> when it can.</returns>
    private static string? RefusalOfTimeOff(DateOnly? from, DateOnly? to, DateOnly today)
    {
        if (from is null || to is null)
        {
            return "Choose the first day and the last.";
        }

        if (to < from)
        {
            return "The last day is before the first.";
        }

        return Choosable(from, today) is null || Choosable(to, today) is null
            ? "Choose days from today to eleven months ahead."
            : null;
    }

    /// <summary>
    /// Says how long time off is, its first and last day counted.
    /// </summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The length in words, or <see langword="null"/> when a day is missing.</returns>
    private static string? LengthOf(DateOnly? from, DateOnly? to)
    {
        if (from is not DateOnly first || to is not DateOnly last)
        {
            return null;
        }

        int days = last.DayNumber - first.DayNumber + 1;
        return days == 1
            ? $"1 day off, {CalendarPage.DayName(first)}."
            : string.Create(CultureInfo.CurrentCulture, $"{days} days off, until {CalendarPage.DayName(last)}.");
    }

    /// <summary>
    /// Lays out the month a calendar shows, the nearest that can be shown to the one asked for.
    /// </summary>
    /// <param name="form">The form's name.</param>
    /// <param name="shown">A day of the month asked for, or <see langword="null"/> for this month.</param>
    /// <param name="today">Today: the first day that can be chosen.</param>
    /// <param name="from">The day chosen, or a range's first.</param>
    /// <param name="to">A range's last day.</param>
    /// <returns>The month.</returns>
    private static DateFieldMonth MonthOf(
        string form,
        DateOnly? shown,
        DateOnly today,
        DateOnly? from,
        DateOnly? to)
    {
        DateOnly earliest = FirstOfMonth(today);
        DateOnly latest = earliest.AddMonths(CalendarPage.MonthsAhead);
        int asked = FirstOfMonth(shown ?? today).DayNumber;
        DateOnly first = DateOnly.FromDayNumber(Math.Clamp(asked, earliest.DayNumber, latest.DayNumber));
        DateTimeFormatInfo culture = CultureInfo.CurrentCulture.DateTimeFormat;
        return new DateFieldMonth
        {
            Form = form,
            First = first,
            HasPrevious = first > earliest,
            HasNext = first < latest,
            Weekdays = CalendarWeeks.Weekdays(culture.FirstDayOfWeek),
            Weeks = CalendarWeeks.For(first, culture.FirstDayOfWeek, today, from, to),
        };
    }

    /// <summary>
    /// Gives the first day of a day's month.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The first of its month.</returns>
    private static DateOnly FirstOfMonth(DateOnly day)
    {
        return new DateOnly(day.Year, day.Month, 1);
    }
}
