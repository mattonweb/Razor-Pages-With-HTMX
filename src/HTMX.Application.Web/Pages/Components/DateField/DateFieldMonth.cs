namespace HTMX.Application.Web.Pages.Components.DateField;

using System;
using System.Collections.Generic;
using HTMX.Application.Web.Pages.Components.Calendar;

/// <summary>
/// The month a date field's calendar shows, as it is drawn.
/// </summary>
public sealed record DateFieldMonth
{
    /// <summary>
    /// Gets the name of the form the calendar is in, such as <c>visit</c>, which begins its buttons' names and ids.
    /// </summary>
    required public string Form { get; init; }

    /// <summary>
    /// Gets the month's first day.
    /// </summary>
    required public DateOnly First { get; init; }

    /// <summary>
    /// Gets the range's first day, or <see langword="null"/> when a single day is chosen or none is.
    /// </summary>
    public DateOnly? From { get; init; }

    /// <summary>
    /// Gets the range's last day, or <see langword="null"/> when none is chosen.
    /// </summary>
    public DateOnly? To { get; init; }

    /// <summary>
    /// Gets a value indicating whether there is an earlier month to show.
    /// </summary>
    required public bool HasPrevious { get; init; }

    /// <summary>
    /// Gets a value indicating whether there is a later month to show.
    /// </summary>
    required public bool HasNext { get; init; }

    /// <summary>
    /// Gets the days of the week, in the order the columns show them.
    /// </summary>
    required public IReadOnlyList<DayOfWeek> Weekdays { get; init; }

    /// <summary>
    /// Gets the month's weeks.
    /// </summary>
    required public IReadOnlyList<CalendarWeek> Weeks { get; init; }
}
