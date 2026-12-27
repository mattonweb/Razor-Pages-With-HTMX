namespace HTMX.Test.Unit.Adapter.Customers.Data.Seed;

using HTMX.Adapter.Customers.Entities;

/// <summary>
/// What <see cref="AppointmentSeedTests"/> reads back from a seeded database: the appointments, and the records their
/// rules are checked against.
/// </summary>
internal sealed record SeededAppointments
{
    /// <summary>
    /// Gets every appointment.
    /// </summary>
    required public Appointment[] Appointments { get; init; }

    /// <summary>
    /// Gets every organization's current row.
    /// </summary>
    required public Organization[] Organizations { get; init; }

    /// <summary>
    /// Gets every contact's current row.
    /// </summary>
    required public Contact[] Contacts { get; init; }

    /// <summary>
    /// Gets every user's current row.
    /// </summary>
    required public User[] Users { get; init; }
}
