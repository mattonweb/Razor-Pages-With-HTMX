namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// What an appointment's form holds, the same for a new appointment as for a change to one. Two that hold the same
/// values are equal, which is how a change that changes nothing is known.
/// </summary>
public sealed record AppointmentValues
{
    /// <summary>
    /// Gets what the appointment is about.
    /// </summary>
    required public AppointmentTitle Title { get; init; }

    /// <summary>
    /// Gets how the appointment is held.
    /// </summary>
    required public AppointmentKind Kind { get; init; }

    /// <summary>
    /// Gets when the appointment is, by the office's clock. It starts and ends on the same day.
    /// </summary>
    required public OfficePeriod Period { get; init; }

    /// <summary>
    /// Gets the organization the appointment is with.
    /// </summary>
    required public OrganizationId Organization { get; init; }

    /// <summary>
    /// Gets the person at the organization the appointment is with, or <see langword="null"/> for no one in
    /// particular.
    /// </summary>
    public ContactId? Contact { get; init; }

    /// <summary>
    /// Gets the user whose appointment it is.
    /// </summary>
    required public UserId Owner { get; init; }
}
