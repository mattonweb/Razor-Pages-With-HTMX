namespace HTMX.Adapter.Customers.Contracts;

using System;

/// <summary>
/// A contact as another record names them, such as the person an appointment is with.
/// </summary>
public sealed record ContactReference
{
    /// <summary>
    /// Gets the contact's identifier.
    /// </summary>
    required public ContactId Id { get; init; }

    /// <summary>
    /// Gets the person's name, as it is now.
    /// </summary>
    required public DisplayName Name { get; init; }

    /// <summary>
    /// Gets when the contact was archived, in UTC, or <see langword="null"/> while they are active.
    /// </summary>
    public DateTime? ArchivedOn { get; init; }
}
