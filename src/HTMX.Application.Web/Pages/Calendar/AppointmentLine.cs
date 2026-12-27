namespace HTMX.Application.Web.Pages.Calendar;

using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// One appointment's line on the calendar or in a day's whole list, as <c>_AppointmentLine</c> draws it.
/// </summary>
public sealed record AppointmentLine
{
    /// <summary>
    /// Gets the appointment.
    /// </summary>
    required public AppointmentSummary Appointment { get; init; }

    /// <summary>
    /// Gets the line's id, unique on the page.
    /// </summary>
    required public string Id { get; init; }

    /// <summary>
    /// Gets the address of the calendar with the appointment's side panel open, which HTMX asks for.
    /// </summary>
    required public string PanelAddress { get; init; }

    /// <summary>
    /// Gets a value indicating whether the appointment's side panel is the one open.
    /// </summary>
    required public bool IsCurrent { get; init; }
}
