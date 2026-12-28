namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages;
using HTMX.Application.Web.Pages.Calendar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="DetailsModel"/> class: an appointment's own page.
/// </summary>
[TestClass]
public sealed class DetailsModelTests
{
    private static readonly DateOnly Day = new DateOnly(2026, 12, 16);

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page shows the appointment its address names, and answers 404 when there is none,
    /// with the heading focused only when HTMX asked.
    /// </summary>
    /// <param name="id">The identifier in the address.</param>
    /// <param name="kind">What sent the request.</param>
    /// <param name="status">The answer's status.</param>
    /// <param name="heading">Whether the heading should take the keyboard.</param>
    [TestMethod]
    [DataRow(10002, nameof(HtmxRequest.None), StatusCodes.Status200OK, false, DisplayName = "There, from the browser")]
    [DataRow(10002, nameof(HtmxRequest.Boosted), StatusCodes.Status200OK, true, DisplayName = "There, from a link")]
    [DataRow(99, nameof(HtmxRequest.None), StatusCodes.Status404NotFound, false, DisplayName = "Not there")]
    public async Task OnGetAsync_AnIdentifier_ShowsItOrAnswersNotFound(long id, string kind, int status, bool heading)
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(found: SampleAppointments.FullCall(10002, Day, 9));
        DetailsModel page = new DetailsModel(service);
        FormPages.Prepare(page, Enum.Parse<HtmxRequest>(kind), "/Calendar/Details");

        // Act (When)
        await page.OnGetAsync(id, CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (status, status == StatusCodes.Status200OK, heading, id),
            (page.Response.StatusCode, page.Appointment is not null, page.HeadingFocused, page.Missing.Id),
            "The page should show the appointment, or say with 404 that there is none.");
    }

    /// <summary>
    /// Unit test to verify that the link to the calendar leads to the appointment's month, with it open.
    /// </summary>
    [TestMethod]
    public void CalendarRouteValues_AnAppointment_LeadToItsMonthWithItOpen()
    {
        // Arrange (Given)
        Dictionary<string, string> expected = new Dictionary<string, string>
        {
            ["month"] = "2026-12",
            ["appointment"] = "10002",
        };

        // Act (When)
        Dictionary<string, string> values =
            DetailsModel.CalendarRouteValues(SampleAppointments.FullCall(10002, Day, 9));

        // Assert (Then)
        CollectionAssert.AreEquivalent(
            expected,
            values,
            "The link should name the month and the appointment.");
    }

    /// <summary>
    /// Unit test to verify that a delete goes on to the calendar: in the view it was sent from, without the panel, or in
    /// the appointment's month from its own page; and that the toast's Undo keeps the same view.
    /// </summary>
    /// <param name="panel">The appointment open in the calendar's side panel, or <see langword="null"/>.</param>
    /// <param name="kept">The view gone on to.</param>
    /// <param name="undo">Where Undo posts to.</param>
    [TestMethod]
    [DataRow(
        10002L,
        "month=2027-05&kind=call",
        "/Calendar/Details/10002?handler=Restore&kind=call&month=2027-05",
        DisplayName = "From the side panel")]
    [DataRow(null, "month=2026-12", "/Calendar/Details/10002?handler=Restore&month=2026-12", DisplayName = "From its page")]
    public async Task OnPostDeleteAsync_CurrentVersion_LeavesUndo(long? panel, string kept, string undo)
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(
            found: SampleAppointments.FullCall(10002, new DateOnly(2026, 12, 28), 9));
        DetailsModel page = CreatePage(service);
        page.View = panel is null
            ? new CalendarInput()
            : new CalendarInput { Month = "2027-05", Kind = "call", Appointment = panel };

        // Act (When)
        IActionResult result = await page.OnPostDeleteAsync(10002, 1, CancellationToken.None).ConfigureAwait(false);
        Toast? toast = TempDataToasts.Take(page.TempData, "#elsewhere");

        // Assert (Then)
        Assert.AreEqual(
            ("/Calendar/Index", kept, undo, "#calendar"),
            ((result as RedirectToPageResult)?.PageName, Written(result), toast?.UndoAction, toast?.UndoTarget),
            "The calendar should come back without the appointment, with Undo.");
        Assert.AreEqual(
            (new AppointmentId(10002), new UserId(10001)),
            (service.LastDeleted()?.Id, service.LastDeleted()?.DeletedBy),
            "The signed-in user should delete the appointment.");
    }

    /// <summary>
    /// Unit test to verify that a delete from an organization's Calendar tab, and its Undo, both go back to the tab, and
    /// that the restored appointment is shown there.
    /// </summary>
    [TestMethod]
    public async Task OnPostDeleteAsync_FromAnOrganizationsTab_GoesBackToTheTab()
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(found: SampleAppointments.FullCall(10002, Day, 9));
        DetailsModel page = CreatePage(service);
        page.View = new CalendarInput { Month = "2027-05", Appointment = 10002, OrganizationTab = 10001 };
        DetailsModel undone = CreatePage(service);
        undone.View = new CalendarInput { Month = "2027-05", OrganizationTab = 10001 };

        // Act (When)
        IActionResult deleted = await page.OnPostDeleteAsync(10002, 1, CancellationToken.None).ConfigureAwait(false);
        Toast? toast = TempDataToasts.Take(page.TempData, "#organization");
        IActionResult restored = await undone.OnPostRestoreAsync(10002, CancellationToken.None).ConfigureAwait(false);
        Toast? back = TempDataToasts.Take(undone.TempData, "#organization");

        // Assert (Then)
        Assert.AreEqual(
            (
                "/Organizations/Calendar",
                "month=2027-05&id=10001",
                "/Calendar/Details/10002?handler=Restore&month=2027-05&organizationTab=10001"),
            ((deleted as RedirectToPageResult)?.PageName, Written(deleted), toast?.UndoAction),
            "The tab should come back, and Undo know of it.");
        Assert.AreEqual(
            (
                "/Organizations/Calendar",
                "month=2027-05&id=10001",
                "/Organizations/Calendar/10001?appointment=10002&month=2026-12"),
            ((restored as RedirectToPageResult)?.PageName, Written(restored), back?.LinkAddress),
            "Undo should come back to the tab, with a link to the appointment there.");
    }

    /// <summary>
    /// Unit test to verify that a delete that cannot be made offers no Undo: a changed appointment is shown again where
    /// it was, and one already gone leaves the calendar.
    /// </summary>
    /// <param name="id">The appointment asked for.</param>
    /// <param name="panel">The appointment open in the calendar's side panel, or <see langword="null"/>.</param>
    /// <param name="next">The page gone on to.</param>
    /// <param name="kept">The values it keeps.</param>
    /// <param name="tone">The toast's tone, by its name in <see cref="ToastTone"/>.</param>
    [TestMethod]
    [DataRow(10002L, null, "./Details", "id=10002", nameof(ToastTone.Danger), DisplayName = "Changed, on its page")]
    [DataRow(10002L, 10002L, "/Calendar/Index", "appointment=10002", nameof(ToastTone.Danger), DisplayName = "Changed, in the panel")]
    [DataRow(99L, 99L, "/Calendar/Index", "", nameof(ToastTone.Neutral), DisplayName = "Already gone")]
    public async Task OnPostDeleteAsync_ChangedOrGone_OffersNoUndo(
        long id,
        long? panel,
        string next,
        string kept,
        string tone)
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(found: SampleAppointments.FullCall(10002, Day, 9))
        {
            Outcome = AppointmentOutcome.Overtaken,
        };
        DetailsModel page = CreatePage(service);
        page.View = new CalendarInput { Appointment = panel };

        // Act (When)
        IActionResult result = await page.OnPostDeleteAsync(id, 1, CancellationToken.None).ConfigureAwait(false);
        Toast? toast = TempDataToasts.Take(page.TempData, "#calendar");

        // Assert (Then)
        Assert.AreEqual(
            (next, kept, null, Enum.Parse<ToastTone>(tone)),
            ((result as RedirectToPageResult)?.PageName, Written(result), toast?.UndoAction, toast?.Tone),
            "The toast should say why, with nothing to undo.");
    }

    /// <summary>
    /// Unit test to verify that a delete with a version number that cannot be one is refused.
    /// </summary>
    [TestMethod]
    public async Task OnPostDeleteAsync_NoVersion_IsRefused()
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(found: SampleAppointments.FullCall(10002, Day, 9));
        DetailsModel page = CreatePage(service);

        // Act (When)
        IActionResult result = await page.OnPostDeleteAsync(10002, 0, CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (true, null),
            (result is BadRequestResult, service.LastDeleted()),
            "Nothing should be deleted.");
    }

    /// <summary>
    /// Unit test to verify that Undo brings the appointment back to the view it keeps, with a link to it, and says so
    /// when it cannot.
    /// </summary>
    /// <param name="id">The appointment asked for.</param>
    /// <param name="link">What the toast's link says, or <see langword="null"/> for none.</param>
    /// <param name="tone">The toast's tone, by its name in <see cref="ToastTone"/>.</param>
    [TestMethod]
    [DataRow(10002L, "Show it", nameof(ToastTone.Neutral), DisplayName = "Brought back")]
    [DataRow(99L, null, nameof(ToastTone.Danger), DisplayName = "Gone for good")]
    public async Task OnPostRestoreAsync_Undo_GoesBackToTheView(long id, string? link, string tone)
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(found: SampleAppointments.FullCall(10002, Day, 9));
        DetailsModel page = CreatePage(service);
        page.View = new CalendarInput { Month = "2027-05", Kind = "call" };

        // Act (When)
        IActionResult result = await page.OnPostRestoreAsync(id, CancellationToken.None).ConfigureAwait(false);
        Toast? toast = TempDataToasts.Take(page.TempData, "#calendar");

        // Assert (Then)
        Assert.AreEqual(
            (new AppointmentId(id), "month=2027-05&kind=call", link, Enum.Parse<ToastTone>(tone)),
            (service.LastRestored()?.Id, Written(result), toast?.LinkText, toast?.Tone),
            "The calendar should come back in the view Undo kept.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for a request the browser sends.
    /// </summary>
    /// <param name="service">The appointment service.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static DetailsModel CreatePage(StubAppointmentService service)
    {
        DetailsModel page = new DetailsModel(service);
        FormPages.Prepare(page, HtmxRequest.None, "/Calendar/Details");
        return page;
    }

    /// <summary>
    /// Writes the values a redirect keeps.
    /// </summary>
    /// <param name="result">The redirect.</param>
    /// <returns>The values, as a query string.</returns>
    private static string Written(IActionResult result)
    {
        return string.Join(
            '&',
            ((result as RedirectToPageResult)?.RouteValues ?? []).Select(static value => $"{value.Key}={value.Value}"));
    }

    #endregion Private Methods
}
