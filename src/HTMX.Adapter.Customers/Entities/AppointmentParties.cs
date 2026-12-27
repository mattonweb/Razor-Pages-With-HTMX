namespace HTMX.Adapter.Customers.Entities;

/// <summary>
/// An appointment's row beside the rows of the records it names, as one query joins them.
/// </summary>
internal sealed record AppointmentParties
{
    /// <summary>
    /// Gets the appointment.
    /// </summary>
    required public Appointment Appointment { get; init; }

    /// <summary>
    /// Gets the organization the appointment is with.
    /// </summary>
    required public Organization Organization { get; init; }

    /// <summary>
    /// Gets the user whose appointment it is.
    /// </summary>
    required public User Owner { get; init; }

    /// <summary>
    /// Gets the person the appointment is with, or <see langword="null"/> for no one in particular.
    /// </summary>
    public Contact? Contact { get; init; }
}
