namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Globalization;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.EventCalendar;

/// <summary>
/// How the pages write when an appointment is. It is planned by the office's clock, so it is shown as stored, and never
/// turned into the server's or the reader's time.
/// </summary>
public static class AppointmentTimes
{
    /// <summary>
    /// Gives the day an appointment starts.
    /// </summary>
    /// <param name="period">When the appointment is.</param>
    /// <returns>The day.</returns>
    public static DateOnly DayOf(OfficePeriod period)
    {
        return DateOnly.FromDateTime(period.Start.Value);
    }

    /// <summary>
    /// Writes a time of day, such as "09:30".
    /// </summary>
    /// <param name="time">The time.</param>
    /// <returns>The hour and the minute.</returns>
    public static string TimeOf(OfficeTime time)
    {
        return time.Value.ToString("HH:mm", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Writes a time for a <c>datetime</c> attribute, with no time zone, as the office's clock has none.
    /// </summary>
    /// <param name="time">The time.</param>
    /// <returns>The date and time, such as <c>2026-12-28T09:30</c>.</returns>
    public static string MachineTime(OfficeTime time)
    {
        return time.Value.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Writes when an appointment is, such as "Monday 28 December 2026, 09:30 to 10:00".
    /// </summary>
    /// <param name="period">When the appointment is.</param>
    /// <returns>The day and the times.</returns>
    public static string InWords(OfficePeriod period)
    {
        string day = EventCalendarMonth.DayName(DayOf(period));
        return $"{day}, {TimeOf(period.Start)} to {TimeOf(period.End)}";
    }
}
