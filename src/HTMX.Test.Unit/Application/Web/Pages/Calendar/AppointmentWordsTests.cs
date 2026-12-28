namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Linq;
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

    /// <summary>
    /// Unit test to verify that a form opened from the calendar keeps the view but not the day it was opened from.
    /// </summary>
    [TestMethod]
    public void Keep_EveryValue_LeavesOutTheDay()
    {
        // Arrange (Given)
        CalendarInput sent = new CalendarInput
        {
            Month = "2027-01",
            Day = "2027-01-04",
            Kind = "call",
            Owner = 10002,
            Organization = "Demo Dairy",
            Appointment = 10003,
        };
        Dictionary<string, string> expected = new Dictionary<string, string>
        {
            ["month"] = "2027-01",
            ["kind"] = "call",
            ["owner"] = "10002",
            ["organization"] = "Demo Dairy",
            ["appointment"] = "10003",
        };

        // Act (When)
        Dictionary<string, string> values = CalendarQuery.Keep(sent);
        Dictionary<string, string> none = CalendarQuery.Keep(new CalendarInput());

        // Assert (Then)
        CollectionAssert.AreEquivalent(
            expected,
            values,
            "Everything but the day should be kept.");
        Assert.IsEmpty(
            none,
            "The usual view should keep nothing.");
    }

    /// <summary>
    /// Unit test to verify that a length is written in hours and minutes, leaving out what there is none of.
    /// </summary>
    /// <param name="minutes">The length.</param>
    /// <param name="expected">The words.</param>
    [TestMethod]
    [DataRow(1, "1 minute", DisplayName = "One minute")]
    [DataRow(30, "30 minutes", DisplayName = "Minutes")]
    [DataRow(60, "1 hour", DisplayName = "An hour")]
    [DataRow(270, "4 hours 30 minutes", DisplayName = "Both")]
    public void LengthOf_EachLength_IsWrittenInWords(int minutes, string expected)
    {
        // Arrange (Given)
        DateTime start = new DateTime(2027, 3, 8, 9, 0, 0, DateTimeKind.Unspecified);
        OfficePeriod period = new OfficePeriod(new OfficeTime(start), new OfficeTime(start.AddMinutes(minutes)));

        // Act (When)
        string words = AppointmentTimes.LengthOf(period);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            words,
            "The length should read as a person would say it.");
    }

    /// <summary>
    /// Unit test to verify that the words about an overlap name the first of the owner's other appointments and count
    /// the rest.
    /// </summary>
    /// <param name="count">How many other appointments the owner has then.</param>
    /// <param name="expected">The words.</param>
    [TestMethod]
    [DataRow(1, "Demo User also has “Read the readme” then, 09:00 to 09:30.", DisplayName = "One")]
    [DataRow(3, "Demo User also has “Read the readme” then, 09:00 to 09:30, and 2 more.", DisplayName = "Three")]
    public void Overlap_OtherAppointments_NamesTheFirst(int count, string expected)
    {
        // Arrange (Given)
        AppointmentSummary other = SampleAppointments.Call(10009, new DateOnly(2027, 3, 8), 9);
        AppointmentSummary[] others = [.. Enumerable.Repeat(other, count)];

        // Act (When)
        string words = AppointmentMessages.Overlap("Demo User", others);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            words,
            "The words should name the first and count the rest.");
    }

    #endregion Public Methods
}
