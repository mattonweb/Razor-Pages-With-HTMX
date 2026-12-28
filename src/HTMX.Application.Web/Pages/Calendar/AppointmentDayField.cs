namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Globalization;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Calendar;
using HTMX.Application.Web.Pages.Components.DateField;
using HTMX.Application.Web.Pages.Components.EventCalendar;

/// <summary>
/// What the <c>_AppointmentDayField</c> partial shows: the day of an appointment, typed or chosen from a calendar.
/// </summary>
public sealed record AppointmentDayField
{
    /// <summary>
    /// The name that begins the names and the ids of the calendar's buttons.
    /// </summary>
    public const string CalendarName = "when";

    /// <summary>
    /// Gets the form's values. The partial names its input <c>Input.Day</c>, as the page binds it.
    /// </summary>
    required public AppointmentInput Input { get; init; }

    /// <summary>
    /// Gets the month the calendar shows.
    /// </summary>
    required public DateFieldMonth Calendar { get; init; }

    /// <summary>
    /// Gets a value indicating whether the button that opens the calendar takes the keyboard.
    /// </summary>
    public bool IsFocused { get; init; }

    /// <summary>
    /// Gets a value indicating whether the date itself takes the keyboard.
    /// </summary>
    public bool IsInputFocused { get; init; }

    /// <summary>
    /// Gets the day another save left, in words, or <see langword="null"/> when there is nothing to compare.
    /// </summary>
    public string? Saved { get; init; }

    /// <summary>
    /// Lays out a month for the field's calendar. Any day in it can be chosen, one in the past too, since an
    /// appointment can be written down after it was held.
    /// </summary>
    /// <param name="shown">A day of the month to show, which is kept to the months the application's calendar
    /// shows.</param>
    /// <param name="chosen">The day chosen, or <see langword="null"/>.</param>
    /// <param name="today">Today, by the office's clock.</param>
    /// <returns>The month.</returns>
    public static DateFieldMonth MonthOf(DateOnly shown, DateOnly? chosen, DateOnly today)
    {
        DateOnly earliest = EventCalendarAddress.FirstMonth;
        DateOnly latest = EventCalendarAddress.LastMonth;
        int asked = EventCalendarMonth.FirstOf(shown).DayNumber;
        DateOnly first = DateOnly.FromDayNumber(Math.Clamp(asked, earliest.DayNumber, latest.DayNumber));
        DateTimeFormatInfo culture = CultureInfo.CurrentCulture.DateTimeFormat;
        return new DateFieldMonth
        {
            Form = CalendarName,
            First = first,
            HasPrevious = first > earliest,
            HasNext = first < latest,
            Weekdays = CalendarWeeks.Weekdays(culture.FirstDayOfWeek),
            Weeks =
            [
                .. CalendarWeeks.For(first, culture.FirstDayOfWeek, today, chosen).Select(static week => Open(week)),
            ],
        };
    }

    /// <summary>
    /// Lets every day of a week be chosen.
    /// </summary>
    /// <param name="week">The week.</param>
    /// <returns>The week, each of its days available.</returns>
    private static CalendarWeek Open(CalendarWeek week)
    {
        return new CalendarWeek
        {
            Days = [.. week.Days.Select(static day => day is null ? null : day with { IsAvailable = true })],
        };
    }
}
