namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Calendar;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CalendarPlaces"/> class: which page a form or an
/// action opened from a calendar goes back to.
/// </summary>
[TestClass]
public sealed class CalendarPlacesTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a view goes back to the tab it was on, whose organization is in the route and not the
    /// query string, and to the calendar when it was on none, or names one that cannot be.
    /// </summary>
    /// <param name="tab">The organization whose tab the view was on, or <see langword="null"/>.</param>
    /// <param name="page">The page gone back to.</param>
    /// <param name="back">The values it has.</param>
    /// <param name="closed">The values it has with the side panel closed.</param>
    [TestMethod]
    [DataRow(
        10001L,
        "/Organizations/Calendar",
        "appointment=10002&id=10001&kind=call&month=2027-05",
        "id=10001&kind=call&month=2027-05",
        DisplayName = "A tab")]
    [DataRow(
        null,
        "/Calendar/Index",
        "appointment=10002&kind=call&month=2027-05&organization=Demo Dairy",
        "kind=call&month=2027-05&organization=Demo Dairy",
        DisplayName = "The calendar")]
    [DataRow(
        0L,
        "/Calendar/Index",
        "appointment=10002&kind=call&month=2027-05&organization=Demo Dairy",
        "kind=call&month=2027-05&organization=Demo Dairy",
        DisplayName = "Not an identifier")]
    public void Back_AView_NamesThePageItWasOn(long? tab, string page, string back, string closed)
    {
        // Arrange (Given)
        CalendarInput view = new CalendarInput
        {
            Month = "2027-05",
            Kind = "call",
            Organization = "Demo Dairy",
            Appointment = 10002,
            OrganizationTab = tab,
        };

        // Act (When)
        PageAddress asItWas = CalendarPlaces.Back(view);
        PageAddress without = CalendarPlaces.BackClosed(view);

        // Assert (Then)
        Assert.AreEqual(
            (page, back, page, closed),
            (asItWas.Page, Written(asItWas), without.Page, Written(without)),
            "The view should go back to the page it was on, with and without its panel.");
    }

    /// <summary>
    /// Unit test to verify that an appointment is shown on the tab it was opened from while it is with that
    /// organization, and on the calendar once it is with another.
    /// </summary>
    /// <param name="tab">The organization whose tab the view was on, or <see langword="null"/>.</param>
    /// <param name="organization">The organization the appointment is with.</param>
    /// <param name="page">The page that shows it.</param>
    /// <param name="values">The values it has.</param>
    [TestMethod]
    [DataRow(
        10001L,
        10001L,
        "/Organizations/Calendar",
        "appointment=10002&id=10001&month=2027-03",
        DisplayName = "Still theirs")]
    [DataRow(10001L, 10003L, "/Calendar/Index", "appointment=10002&month=2027-03", DisplayName = "Another's now")]
    [DataRow(null, 10001L, "/Calendar/Index", "appointment=10002&month=2027-03", DisplayName = "From the calendar")]
    public void Showing_AnAppointment_NamesAPageThatHasIt(long? tab, long organization, string page, string values)
    {
        // Arrange (Given)
        CalendarInput view = new CalendarInput { Month = "2027-05", Kind = "visit", OrganizationTab = tab };
        OfficePeriod period = SampleAppointments.Period(new DateOnly(2027, 3, 8), 9);

        // Act (When)
        PageAddress shown =
            CalendarPlaces.Showing(view, new AppointmentId(10002), period, new OrganizationId(organization));

        // Assert (Then)
        Assert.AreEqual(
            (page, values),
            (shown.Page, Written(shown)),
            "The appointment should be shown in its own month, on a page that has it.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Writes an address's values as a query string, in the order of their names.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <returns>The query string.</returns>
    private static string Written(PageAddress address)
    {
        IEnumerable<string> pairs = address.Values
            .OrderBy(static value => value.Key, StringComparer.Ordinal)
            .Select(static value => $"{value.Key}={value.Value}");
        return string.Join('&', pairs);
    }

    #endregion Private Methods
}
