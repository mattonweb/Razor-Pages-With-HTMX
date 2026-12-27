namespace HTMX.Adapter.Customers.Data.Conversions;

using HTMX.Adapter.Customers.Contracts;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
/// Stores an <see cref="AppointmentId"/> as an integer, and wraps it again when it is read.
/// </summary>
internal sealed class AppointmentIdConverter : ValueConverter<AppointmentId, long>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentIdConverter"/> class.
    /// </summary>
    public AppointmentIdConverter()
        : base(static wrapped => wrapped.Value, static stored => new AppointmentId(stored))
    {
    }
}
