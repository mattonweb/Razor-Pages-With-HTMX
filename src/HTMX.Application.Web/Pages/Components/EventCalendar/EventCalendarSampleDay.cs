namespace HTMX.Application.Web.Pages.Components.EventCalendar;

using System;
using System.Collections.Generic;

/// <summary>
/// A day of the Event calendar page's samples, with what is on at the invented hall.
/// </summary>
public sealed record EventCalendarSampleDay
{
    /// <summary>
    /// Gets the day.
    /// </summary>
    required public DateOnly Date { get; init; }

    /// <summary>
    /// Gets a value indicating whether the day is today.
    /// </summary>
    required public bool IsToday { get; init; }

    /// <summary>
    /// Gets a value indicating whether the day is in the month shown, rather than in the one before or after it.
    /// </summary>
    required public bool IsInMonth { get; init; }

    /// <summary>
    /// Gets the day's events, earliest first.
    /// </summary>
    required public IReadOnlyList<EventCalendarSample> Events { get; init; }
}
