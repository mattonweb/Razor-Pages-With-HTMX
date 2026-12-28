namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages;
using HTMX.Application.Web.Pages.Calendar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the calendar's <see cref="EditModel"/> class: how the form is
/// filled, where a save goes on to, and what a save answers when another reached the appointment first or it is gone.
/// </summary>
[TestClass]
public sealed class EditModelTests
{
    #region Private Fields

    private const long Id = 10042;

    private static readonly DateOnly Day = new DateOnly(2027, 3, 8);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the form starts with the appointment as it is saved, its version included.
    /// </summary>
    [TestMethod]
    public async Task OnGetAsync_AnAppointment_FillsTheForm()
    {
        // Arrange (Given)
        EditModel page = CreatePage(CreateService());

        // Act (When)
        await page.OnGetAsync(Id, CancellationToken.None).ConfigureAwait(false);
        AppointmentInput input = page.Input;

        // Assert (Then)
        Assert.AreEqual(
            ("Read the readme", Day, new TimeOnly(9, 30), "Demo Dairy", 1),
            (input.Title, input.Day, input.EndsAt, input.Organization, input.Version),
            "The form should hold what is saved.");
        Assert.AreEqual(
            "/Calendar/Edit/10042",
            page.FormAction,
            "The form should post to the appointment's own address.");
    }

    /// <summary>
    /// Unit test to verify that an identifier no appointment has answers the page that says so: with 404 for the
    /// browser, and by asking HTMX, which would put it in a dialog, to load it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="status">The answer's status.</param>
    /// <param name="location">Where HTMX is asked to go.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), 404, "", DisplayName = "The browser")]
    [DataRow(nameof(HtmxRequest.Partial), 204, "/Calendar/Details/99", DisplayName = "HTMX")]
    public async Task OnGetAsync_NoSuchAppointment_LeadsToThePageThatSaysSo(string kind, int status, string location)
    {
        // Arrange (Given)
        EditModel page = CreatePage(CreateService(), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = await page.OnGetAsync(99, CancellationToken.None).ConfigureAwait(false);
        int answered = (result as StatusCodeResult)?.StatusCode ?? page.Response.StatusCode;
        string asked = page.Response.Headers["HX-Location"].ToString();

        // Assert (Then)
        Assert.AreEqual(
            (status, true),
            (answered, asked.Contains(location, StringComparison.Ordinal)),
            "The answer should lead to the page that says there is no such appointment.");
    }

    /// <summary>
    /// Unit test to verify that a save goes back to the calendar when the form was opened from its side panel, with a
    /// link in the toast, and to the appointment's page otherwise, where it needs none.
    /// </summary>
    /// <param name="panel">The appointment open in the calendar's side panel, or <see langword="null"/>.</param>
    /// <param name="next">The page a save goes on to.</param>
    /// <param name="kept">The values it keeps.</param>
    /// <param name="link">What the toast's link says.</param>
    [TestMethod]
    [DataRow(Id, "/Calendar/Index", "month=2027-03&appointment=10042", "Show it", DisplayName = "From the side panel")]
    [DataRow(null, "./Details", "id=10042", null, DisplayName = "From its own page")]
    public async Task OnPostAsync_Saved_GoesBackToWhereItCameFrom(long? panel, string next, string kept, string? link)
    {
        // Arrange (Given)
        StubAppointmentService service = CreateService();
        EditModel page = CreatePage(service);
        page.View = new CalendarInput { Month = "2027-03", Appointment = panel };
        page.Input = FormPages.CreateInput();

        // Act (When)
        IActionResult result = await page.OnPostAsync(Id, CancellationToken.None).ConfigureAwait(false);
        RedirectToPageResult? redirect = result as RedirectToPageResult;
        string values = string.Join(
            '&',
            (redirect?.RouteValues ?? []).Select(static value => $"{value.Key}={value.Value}"));
        Toast? toast = TempDataToasts.Take(page.TempData, "#calendar");

        // Assert (Then)
        Assert.AreEqual(
            (next, kept, link),
            (redirect?.PageName, values, toast?.LinkText),
            "The save should go back to where the form was opened.");
        Assert.AreEqual(
            (new AppointmentId(Id), new VersionNumber(1)),
            (service.LastUpdated()?.Id, service.LastUpdated()?.Version),
            "The save should name the version the form was filled from.");
    }

    /// <summary>
    /// Unit test to verify that a save that changes nothing leaves no toast.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_NothingChanged_LeavesNoToast()
    {
        // Arrange (Given)
        EditModel page = CreatePage(CreateService(AppointmentOutcome.Unchanged));
        page.Input = FormPages.CreateInput();

        // Act (When)
        IActionResult result = await page.OnPostAsync(Id, CancellationToken.None).ConfigureAwait(false);
        Toast? toast = TempDataToasts.Take(page.TempData, "#calendar");

        // Assert (Then)
        Assert.AreEqual(
            ("./Details", null),
            ((result as RedirectToPageResult)?.PageName, toast),
            "The save should go on with nothing to say.");
    }

    /// <summary>
    /// Unit test to verify that a save another overtook answers 409 with the fields: the values being edited, the saved
    /// ones beside them, and the saved version, so that saving again replaces it.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_Overtaken_ShowsTheSavedValues()
    {
        // Arrange (Given)
        EditModel page = CreatePage(CreateService(AppointmentOutcome.Overtaken, version: 4), HtmxRequest.Partial);
        page.Input = FormPages.CreateInput();

        // Act (When)
        IActionResult result = await page.OnPostAsync(Id, CancellationToken.None).ConfigureAwait(false);
        AppointmentForm? form = (result as PartialViewResult)?.Model as AppointmentForm;
        AppointmentInput input = page.Input;

        // Assert (Then)
        Assert.AreEqual(
            (409, "Read the readme", "  Count the chairs ", 4),
            (page.Response.StatusCode, form?.Saved?.Title.Value, input.Title, input.Version),
            "Both titles should be there, and the form should now start from the saved version.");
    }

    /// <summary>
    /// Unit test to verify that a save of an appointment deleted while the form was open leads to the page that says it
    /// is not there, and that a version number that cannot be one is refused.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_GoneOrNoVersion_SavesNothing()
    {
        // Arrange (Given)
        StubAppointmentService service = CreateService();
        EditModel gone = CreatePage(service);
        gone.Input = FormPages.CreateInput();
        EditModel unversioned = CreatePage(service);
        unversioned.Input = FormPages.CreateInput();
        unversioned.Input.Version = 0;

        // Act (When)
        IActionResult missing = await gone.OnPostAsync(99, CancellationToken.None).ConfigureAwait(false);
        IActionResult refused = await unversioned.OnPostAsync(Id, CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            ("./Details", true),
            ((missing as RedirectToPageResult)?.PageName, refused is BadRequestResult),
            "One should lead to the page that says so, the other be refused.");
        Assert.IsNull(
            service.LastUpdated(),
            "Nothing should be saved.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the appointment service, which finds one appointment.
    /// </summary>
    /// <param name="outcome">What every save answers.</param>
    /// <param name="version">The appointment's version.</param>
    /// <returns>The service.</returns>
    private static StubAppointmentService CreateService(
        AppointmentOutcome outcome = AppointmentOutcome.Saved,
        int version = 1)
    {
        AppointmentSingleResponse found = SampleAppointments.FullCall(Id, Day, 9) with
        {
            Version = new VersionNumber(version),
        };
        return new StubAppointmentService(found: found)
        {
            Parties = FormPages.Parties,
            Contacts = [FormPages.Fern],
            Outcome = outcome,
        };
    }

    /// <summary>
    /// Creates the page as the framework would for one request.
    /// </summary>
    /// <param name="service">The appointment service.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static EditModel CreatePage(StubAppointmentService service, HtmxRequest kind = HtmxRequest.None)
    {
        EditModel page = new EditModel(service, FormPages.CreateClock());
        FormPages.Prepare(page, kind, "/Calendar/Edit");
        return page;
    }

    #endregion Private Methods
}
