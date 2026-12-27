namespace HTMX.Test.Unit.Adapter.Customers.Contracts;

using System;
using HTMX.Adapter.Customers.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="OfficePeriod"/> struct.
/// </summary>
[TestClass]
public sealed class OfficePeriodTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a period that ends after it starts keeps both times.
    /// </summary>
    [TestMethod]
    public void Constructor_EndAfterStart_KeepsBoth()
    {
        // Arrange (Given)
        OfficeTime nine = At(9);
        OfficeTime ten = At(10);

        // Act (When)
        OfficePeriod period = new OfficePeriod(nine, ten);

        // Assert (Then)
        Assert.AreEqual(
            (nine, ten),
            (period.Start, period.End),
            "The period should hold the times given.");
    }

    /// <summary>
    /// Unit test to verify that a period of no length, or one that runs backwards, is refused.
    /// </summary>
    /// <param name="end">The hour the period would end.</param>
    [TestMethod]
    [DataRow(9, DisplayName = "Ends as it starts")]
    [DataRow(8, DisplayName = "Ends before it starts")]
    public void Constructor_EndNotAfterStart_ThrowsArgumentOutOfRangeException(int end)
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            _ = new OfficePeriod(At(9), At(end));
        }
        catch (ArgumentOutOfRangeException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A period should be refused unless it ends after it starts.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the office time of an hour on one day.
    /// </summary>
    /// <param name="hour">The hour.</param>
    /// <returns>The office time.</returns>
    private static OfficeTime At(int hour)
    {
        return new OfficeTime(new DateTime(2026, 11, 7, hour, 0, 0, DateTimeKind.Unspecified));
    }

    #endregion Private Methods
}
