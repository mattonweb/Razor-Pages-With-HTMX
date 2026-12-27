namespace HTMX.Adapter.Customers.Data.Conversions;

using System;
using HTMX.Adapter.Customers.Contracts;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
/// Stores an <see cref="OfficeTime"/> as its date and time, exactly as the office's clock shows it, and wraps it again
/// when it is read. Unlike <see cref="UtcDateTimeConverter"/>, it leaves the time's kind unspecified.
/// </summary>
internal sealed class OfficeTimeConverter : ValueConverter<OfficeTime, DateTime>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OfficeTimeConverter"/> class.
    /// </summary>
    public OfficeTimeConverter()
        : base(static wrapped => wrapped.Value, static stored => new OfficeTime(stored))
    {
    }
}
