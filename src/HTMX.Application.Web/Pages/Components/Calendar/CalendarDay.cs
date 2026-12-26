namespace HTMX.Application.Web.Pages.Components.Calendar;

using System;

/// <summary>
/// A day in a calendar's month, as the calendar draws it.
/// </summary>
public sealed record CalendarDay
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
    /// Gets a value indicating whether the day is the one chosen.
    /// </summary>
    required public bool IsChosen { get; init; }

    /// <summary>
    /// Gets a value indicating whether the day is between the first and the last day chosen, in a range of days.
    /// </summary>
    public bool IsBetween { get; init; }

    /// <summary>
    /// Gets a value indicating whether the day can be chosen.
    /// </summary>
    required public bool IsAvailable { get; init; }
}
