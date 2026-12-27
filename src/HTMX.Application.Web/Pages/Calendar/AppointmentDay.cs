namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// A day on the calendar, with its appointments.
/// </summary>
public sealed record AppointmentDay
{
    /// <summary>
    /// Gets the day.
    /// </summary>
    required public DateOnly Date { get; init; }

    /// <summary>
    /// Gets a value indicating whether the day is today, by the office's clock.
    /// </summary>
    required public bool IsToday { get; init; }

    /// <summary>
    /// Gets a value indicating whether the day is in the month shown, rather than in the one before or after it.
    /// </summary>
    required public bool IsInMonth { get; init; }

    /// <summary>
    /// Gets the day's appointments, earliest first.
    /// </summary>
    required public IReadOnlyList<AppointmentSummary> Appointments { get; init; }
}
