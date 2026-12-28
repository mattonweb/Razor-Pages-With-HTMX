namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Calendar;
using HTMX.Application.Web.Pages.Components.ComboBox;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AppointmentChoices"/> class: an appointment being
/// edited keeps the records it names, archived or moved since, among the active ones.
/// </summary>
[TestClass]
public sealed class AppointmentChoicesTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that an organization and an owner archived since stay among the choices of the appointment
    /// that names them, and that a new appointment is offered neither.
    /// </summary>
    [TestMethod]
    public void OrganizationsAndOwners_ArchivedSince_AreKeptForTheirAppointment()
    {
        // Arrange (Given)
        AppointmentSingleResponse edited = SampleAppointments.FullCall(10042, new DateOnly(2027, 3, 8), 9);

        // Act (When)
        ComboList organizations = AppointmentChoices.Organizations([], edited);
        IReadOnlyList<SelectListItem> owners = AppointmentChoices.Owners([], edited);
        ComboList none = AppointmentChoices.Organizations([], current: null);
        IReadOnlyList<SelectListItem> nobody = AppointmentChoices.Owners([], current: null);

        // Assert (Then)
        Assert.AreEqual(
            ("Archived", "Demo User (archived)"),
            (organizations.All.Single().Detail, owners.Single().Text),
            "Both should be offered, marked as archived.");
        Assert.AreEqual(
            (0, 0),
            (none.All.Count, nobody.Count),
            "A new appointment should be offered neither.");
    }

    /// <summary>
    /// Unit test to verify that a contact archived or moved since is kept only while the appointment is with the same
    /// organization, and says why it is not among the others.
    /// </summary>
    /// <param name="archived">Whether the contact was archived, rather than moved.</param>
    /// <param name="organization">The organization chosen.</param>
    /// <param name="expected">What the choices say, or an empty string for none.</param>
    [TestMethod]
    [DataRow(true, 10001L, "Fern O'Footnote (archived)", DisplayName = "Archived")]
    [DataRow(false, 10001L, "Fern O'Footnote (moved)", DisplayName = "Moved")]
    [DataRow(true, 10002L, "", DisplayName = "Another organization")]
    public void Contacts_GoneSince_AreKeptWithTheirOrganization(bool archived, long organization, string expected)
    {
        // Arrange (Given)
        DateTime on = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        ContactReference kept = new ContactReference
        {
            Id = new ContactId(10006),
            Name = new DisplayName("Fern O'Footnote"),
            ArchivedOn = archived ? on : null,
        };
        AppointmentSingleResponse edited = SampleAppointments.FullCall(10042, new DateOnly(2027, 3, 8), 9, kept);

        // Act (When)
        IReadOnlyList<SelectListItem> contacts = AppointmentChoices.Contacts([], organization, edited);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            string.Join(',', contacts.Select(static contact => contact.Text)),
            "The contact should be kept with their organization alone.");
    }

    #endregion Public Methods
}
