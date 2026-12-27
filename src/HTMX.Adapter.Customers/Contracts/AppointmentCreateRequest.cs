namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// A new appointment, as its create form sends it.
/// </summary>
public sealed record AppointmentCreateRequest
{
    /// <summary>
    /// Gets the new appointment's values. The organization, the contact and the owner must all be active.
    /// </summary>
    required public AppointmentValues Values { get; init; }

    /// <summary>
    /// Gets who is creating the appointment: the signed-in user, who need not be its owner.
    /// </summary>
    required public UserId CreatedBy { get; init; }
}
