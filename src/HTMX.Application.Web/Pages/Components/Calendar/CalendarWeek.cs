namespace HTMX.Application.Web.Pages.Components.Calendar;

using System.Collections.Generic;

/// <summary>
/// A week in a calendar's month: a row of seven cells, each a day of the month or, before its first day or after its
/// last, empty.
/// </summary>
public sealed record CalendarWeek
{
    /// <summary>
    /// Gets the week's seven cells, in order, each a day or <see langword="null"/> for an empty cell.
    /// </summary>
    required public IReadOnlyList<CalendarDay?> Days { get; init; }
}
