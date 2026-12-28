namespace HTMX.Application.Web.Pages.Calendar;

using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The fields of the form that moves an appointment, as <c>_MoveFields</c> draws them.
/// </summary>
public sealed record MoveForm
{
    /// <summary>
    /// Gets the form's values.
    /// </summary>
    required public MoveInput Input { get; init; }

    /// <summary>
    /// Gets the appointment as it is saved now.
    /// </summary>
    required public AppointmentSingleResponse Appointment { get; init; }

    /// <summary>
    /// Gets the day's field.
    /// </summary>
    required public AppointmentDayField Day { get; init; }

    /// <summary>
    /// Gets a value indicating whether someone else saved the appointment first, so that the reason takes the keyboard.
    /// </summary>
    public bool IsOvertaken { get; init; }
}
