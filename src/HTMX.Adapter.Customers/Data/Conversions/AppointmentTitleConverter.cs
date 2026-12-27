namespace HTMX.Adapter.Customers.Data.Conversions;

using HTMX.Adapter.Customers.Contracts;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
/// Stores an <see cref="AppointmentTitle"/> as text, and wraps it again when it is read.
/// </summary>
internal sealed class AppointmentTitleConverter : ValueConverter<AppointmentTitle, string>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentTitleConverter"/> class.
    /// </summary>
    public AppointmentTitleConverter()
        : base(static wrapped => wrapped.Value, static stored => new AppointmentTitle(stored))
    {
    }
}
