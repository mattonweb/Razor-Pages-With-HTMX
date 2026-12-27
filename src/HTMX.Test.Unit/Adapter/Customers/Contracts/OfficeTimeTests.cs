namespace HTMX.Test.Unit.Adapter.Customers.Contracts;

using System;
using HTMX.Adapter.Customers.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="OfficeTime"/> struct.
/// </summary>
[TestClass]
public sealed class OfficeTimeTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a date and time with no time zone is kept as it was written.
    /// </summary>
    [TestMethod]
    public void Constructor_UnspecifiedKind_KeepsTheTime()
    {
        // Arrange (Given)
        DateTime nine = new DateTime(2026, 11, 7, 9, 0, 0, DateTimeKind.Unspecified);

        // Act (When)
        OfficeTime time = new OfficeTime(nine);

        // Assert (Then)
        Assert.AreEqual(
            nine,
            time.Value,
            "The office time should be the time given.");
    }

    /// <summary>
    /// Unit test to verify that a moment in a time zone is refused, so a UTC date is never shown as an office time by
    /// mistake.
    /// </summary>
    /// <param name="kind">The kind of the time given.</param>
    [TestMethod]
    [DataRow(DateTimeKind.Utc, DisplayName = "UTC")]
    [DataRow(DateTimeKind.Local, DisplayName = "The system's own zone")]
    public void Constructor_TimeWithAZone_ThrowsArgumentException(DateTimeKind kind)
    {
        // Arrange (Given)
        DateTime moment = new DateTime(2026, 11, 7, 9, 0, 0, kind);
        ArgumentException? caughtException = null;

        // Act (When)
        try
        {
            _ = new OfficeTime(moment);
        }
        catch (ArgumentException exception)
        {
            caughtException = exception;
        }

        // Assert (Then)
        Assert.AreEqual(
            "value",
            caughtException?.ParamName,
            "The exception should name the time.");
    }

    #endregion Public Methods
}
