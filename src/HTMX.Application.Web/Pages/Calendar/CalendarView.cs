namespace HTMX.Application.Web.Pages.Calendar;

using System;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// One view of the calendar: the month it shows and what it is narrowed to.
/// </summary>
public sealed record CalendarView
{
    /// <summary>
    /// Gets the first day of the month shown.
    /// </summary>
    required public DateOnly Month { get; init; }

    /// <summary>
    /// Gets the kind kept, or <see langword="null"/> for every kind.
    /// </summary>
    public AppointmentKind? Kind { get; init; }

    /// <summary>
    /// Gets the owner whose appointments are kept, or <see langword="null"/> for everyone's.
    /// </summary>
    public UserReference? Owner { get; init; }

    /// <summary>
    /// Gets the organization kept, or <see langword="null"/> for every organization.
    /// </summary>
    public OrganizationReference? Organization { get; init; }
}
