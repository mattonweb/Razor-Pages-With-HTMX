namespace HTMX.Application.Web.Pages.Calendar;

using System;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.ComboBox;

/// <summary>
/// What the calendar's card is to show, for <see cref="CalendarCardReader"/> to read.
/// </summary>
public sealed record CalendarCardRequest
{
    /// <summary>
    /// Gets the query string, as the browser sent it.
    /// </summary>
    required public CalendarInput Input { get; init; }

    /// <summary>
    /// Gets what the calendar can be narrowed to.
    /// </summary>
    required public AppointmentChoicesResponse Choices { get; init; }

    /// <summary>
    /// Gets today, by the office's clock.
    /// </summary>
    required public DateOnly Today { get; init; }

    /// <summary>
    /// Gets the organization whose Calendar tab holds the card, or <see langword="null"/> on the calendar's own page.
    /// </summary>
    public OrganizationReference? Tab { get; init; }

    /// <summary>
    /// Gets what the organization filter's text came to, on the calendar's own page.
    /// </summary>
    public ComboMatch OrganizationMatch { get; init; } = new ComboMatch();

    /// <summary>
    /// Gets a value indicating whether the first filter takes the focus.
    /// </summary>
    public bool FilterFocused { get; init; }
}
