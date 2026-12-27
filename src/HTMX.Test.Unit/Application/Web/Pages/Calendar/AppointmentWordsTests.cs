namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Calendar;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AppointmentKinds"/>, <see cref="AppointmentTimes"/>
/// and <see cref="CalendarQuery"/> classes: how the pages write a kind, a time and a link to the calendar.
/// </summary>
[TestClass]
public sealed class AppointmentWordsTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each kind has a name, an icon and a tone of its own.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <param name="name">Its name.</param>
    /// <param name="icon">Its icon.</param>
    /// <param name="tone">Its tone.</param>
    [TestMethod]
    [DataRow(AppointmentKind.Visit, "Visit", "building", "success", DisplayName = "A visit")]
    [DataRow(AppointmentKind.Call, "Call", "phone", "info", DisplayName = "A call")]
    [DataRow(AppointmentKind.Meeting, "Meeting", "users", "brand", DisplayName = "A meeting")]
    public void Name_EachKind_HasAnIconAndAToneToo(AppointmentKind kind, string name, string icon, string tone)
    {
        // Act (When)
        (string Name, string Icon, string Tone) written =
            (AppointmentKinds.Name(kind), AppointmentKinds.Icon(kind), AppointmentKinds.Tone(kind));

        // Assert (Then)
        Assert.AreEqual(
            (name, icon, tone),
            written,
            "The kind should be told apart by its word and its icon, not by its color alone.");
    }

    /// <summary>
    /// Unit test to verify that every kind there is can be filtered by.
    /// </summary>
    [TestMethod]
    public void All_Always_HoldsEveryKind()
    {
        // Act (When)
        IReadOnlyList<AppointmentKind> all = AppointmentKinds.All;

        // Assert (Then)
        CollectionAssert.AreEquivalent(
            Enum.GetValues<AppointmentKind>(),
            (AppointmentKind[])[.. all],
            "A kind the filter leaves out could not be found.");
    }

    /// <summary>
    /// Unit test to verify that a period is written as its day and its times, on the 24-hour clock.
    /// </summary>
    [TestMethod]
    public void InWords_APeriod_NamesTheDayAndBothTimes()
    {
        // Arrange (Given)
        OfficePeriod period = SampleAppointments.Period(new DateOnly(2026, 12, 16), 14);

        // Act (When)
        string words = AppointmentTimes.InWords(period);
        string machine = AppointmentTimes.MachineTime(period.Start);

        // Assert (Then)
        Assert.AreEqual(
            ("Wednesday 16 December 2026, 14:00 to 14:30", "2026-12-16T14:00"),
            (words, machine),
            "The period should be written for a person, and its start for a machine, with no time zone.");
    }

    /// <summary>
    /// Unit test to verify that the link a delete dialog gives leads to the appointment's month, narrowed to its
    /// organization.
    /// </summary>
    [TestMethod]
    public void Showing_AnAppointment_LeadsToItsMonthAndOrganization()
    {
        // Arrange (Given)
        AppointmentReference appointment = new AppointmentReference
        {
            Id = new AppointmentId(10002),
            StartsAt = new OfficeTime(new DateTime(2027, 1, 31, 9, 0, 0, DateTimeKind.Unspecified)),
            Organization = new OrganizationName("Demo Dairy"),
        };
        Dictionary<string, string> expected = new Dictionary<string, string>
        {
            ["month"] = "2027-01",
            ["organization"] = "Demo Dairy",
        };

        // Act (When)
        Dictionary<string, string> values = CalendarQuery.Showing(appointment);

        // Assert (Then)
        CollectionAssert.AreEquivalent(
            expected,
            values,
            "The link should name the month and the organization.");
    }

    #endregion Public Methods
}
