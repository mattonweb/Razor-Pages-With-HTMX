namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages;
using HTMX.Application.Web.Pages.Calendar;
using HTMX.Application.Web.Pages.Components.DateField;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the calendar's <see cref="MoveModel"/> class: a move changes when
/// an appointment is and nothing else, keeps its length, and goes back to where the form was opened.
/// </summary>
[TestClass]
public sealed class MoveModelTests
{
    #region Private Fields

    private const long Id = 10042;

    private static readonly DateOnly Day = new DateOnly(2027, 3, 8);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that HTMX gets the form as a dialog, that everything else gets a page, and that the form
    /// starts with when the appointment is.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="view">The partial view answered, or <see langword="null"/> for the page.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), AppointmentFieldsModel.DialogPartial, DisplayName = "HTMX")]
    [DataRow(nameof(HtmxRequest.None), null, DisplayName = "The browser")]
    public async Task OnGetAsync_EachRequest_StartsWithWhenItIs(string kind, string? view)
    {
        // Arrange (Given)
        MoveModel page = CreatePage(CreateService(), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = await page.OnGetAsync(Id, CancellationToken.None).ConfigureAwait(false);
        MoveInput input = page.Input;

        // Assert (Then)
        Assert.AreEqual(
            (view, Day, new TimeOnly(9, 0), 1),
            ((result as PartialViewResult)?.ViewName, input.Day, input.StartsAt, input.Version),
            "The form should hold the appointment's day, its start and its version.");
    }

    /// <summary>
    /// Unit test to verify that a move keeps the appointment's length and everything else it holds, goes back to the
    /// view it was opened from, and says where the appointment went.
    /// </summary>
    /// <param name="panel">The appointment open in the calendar's side panel, or <see langword="null"/>.</param>
    /// <param name="next">The page the move goes on to.</param>
    /// <param name="kept">The values it keeps.</param>
    /// <param name="link">Where the toast's link leads, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow(
        Id,
        "/Calendar/Index",
        "month=2027-03&appointment=10042",
        "/Calendar/Index?appointment=10042&month=2027-04",
        DisplayName = "From the side panel")]
    [DataRow(null, "./Details", "id=10042", null, DisplayName = "From its own page")]
    public async Task OnPostAsync_AnotherDay_ChangesTheTimeAlone(long? panel, string next, string kept, string? link)
    {
        // Arrange (Given)
        StubAppointmentService service = CreateService();
        MoveModel page = CreatePage(service);
        page.View = new CalendarInput { Month = "2027-03", Appointment = panel };
        page.Input = new MoveInput { Day = new DateOnly(2027, 4, 2), StartsAt = new TimeOnly(14, 15), Version = 1 };
        AppointmentValues expected = new AppointmentValues
        {
            Title = new AppointmentTitle("Read the readme"),
            Kind = AppointmentKind.Call,
            Period = new OfficePeriod(At(14, 15), At(14, 45)),
            Organization = SampleAppointments.DemoDairy.Id,
            Owner = SampleAppointments.DemoUser.Id,
        };

        // Act (When)
        IActionResult result = await page.OnPostAsync(Id, CancellationToken.None).ConfigureAwait(false);
        RedirectToPageResult? redirect = result as RedirectToPageResult;
        string values = string.Join(
            '&',
            (redirect?.RouteValues ?? []).Select(static value => $"{value.Key}={value.Value}"));
        Toast? toast = TempDataToasts.Take(page.TempData, "#calendar");

        // Assert (Then)
        Assert.AreEqual(
            expected,
            service.LastUpdated()?.Values,
            "Half an hour should still be half an hour, and nothing else should change.");
        Assert.AreEqual(
            (next, kept, link, true),
            (redirect?.PageName, values, toast?.LinkAddress, toast?.Message.Contains("moved to", StringComparison.Ordinal)),
            "The move should go back to where it was opened, and the toast say where it went.");
    }

    /// <summary>
    /// Unit test to verify that a move that cannot be made is refused with 422, the message on its field, and saves
    /// nothing.
    /// </summary>
    /// <param name="year">The year of the day.</param>
    /// <param name="start">The time it would start.</param>
    /// <param name="field">The field with the message, or an empty string when the move is made.</param>
    [TestMethod]
    [DataRow(2027, "23:30", "Input.StartsAt", DisplayName = "Ending at midnight, the next day")]
    [DataRow(2150, "09:00", "Input.Day", DisplayName = "Past the calendar's last day")]
    [DataRow(2027, "23:29", "", DisplayName = "Ending a minute before midnight")]
    public async Task OnPostAsync_TheDaysEnds_AreKept(int year, string start, string field)
    {
        // Arrange (Given)
        StubAppointmentService service = CreateService();
        MoveModel page = CreatePage(service, HtmxRequest.Partial);
        page.Input = new MoveInput
        {
            Day = new DateOnly(year, 3, 9),
            StartsAt = TimeOnly.Parse(start, CultureInfo.InvariantCulture),
            Version = 1,
        };

        // Act (When)
        IActionResult result = await page.OnPostAsync(Id, CancellationToken.None).ConfigureAwait(false);
        string? view = (result as PartialViewResult)?.ViewName;
        bool refused = field.Length > 0;

        // Assert (Then)
        Assert.AreEqual(
            (refused ? MoveModel.FieldsPartial : null, field, !refused),
            (view, string.Join(',', page.ModelState.Keys), service.LastUpdated() is not null),
            "An appointment should end on the day it starts, on a day the calendar shows.");
    }

    /// <summary>
    /// Unit test to verify that a move another save overtook answers 409 with the version saved since, and keeps the
    /// day asked for.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_Overtaken_StartsFromTheSavedVersion()
    {
        // Arrange (Given)
        MoveModel page = CreatePage(CreateService(AppointmentOutcome.Overtaken, version: 4), HtmxRequest.Partial);
        page.Input = new MoveInput { Day = new DateOnly(2027, 4, 2), StartsAt = new TimeOnly(9, 0), Version = 1 };

        // Act (When)
        IActionResult result = await page.OnPostAsync(Id, CancellationToken.None).ConfigureAwait(false);
        MoveForm? form = (result as PartialViewResult)?.Model as MoveForm;

        // Assert (Then)
        Assert.AreEqual(
            (409, true, 4, new DateOnly(2027, 4, 2)),
            (page.Response.StatusCode, form?.IsOvertaken, form?.Input.Version, form?.Input.Day),
            "Moving again should replace the saved version on purpose.");
    }

    /// <summary>
    /// Unit test to verify that a press in the day's calendar saves nothing and answers with the day's field.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_ADayPressed_AnswersTheDayField()
    {
        // Arrange (Given)
        StubAppointmentService service = CreateService();
        MoveModel page = CreatePage(service, HtmxRequest.Partial);
        page.Input = new MoveInput { Day = Day, StartsAt = new TimeOnly(9, 0), Version = 1 };
        page.When = new DateFieldInput { Pick = new DateOnly(2027, 4, 2) };

        // Act (When)
        IActionResult result = await page.OnPostAsync(Id, CancellationToken.None).ConfigureAwait(false);
        AppointmentDayField? field = (result as PartialViewResult)?.Model as AppointmentDayField;
        string target = page.Response.Headers["HX-Retarget"].ToString();

        // Assert (Then)
        Assert.AreEqual(
            ("#appointment-day-field", new DateOnly(2027, 4, 2), true, null),
            (target, field?.Input.Day, field?.IsFocused, service.LastUpdated()),
            "The field should hold the day pressed, and nothing be saved.");
    }

    /// <summary>
    /// Unit test to verify that an appointment that is gone leads to the page that says so, whichever way it is asked
    /// for, and that a version number that cannot be one is refused.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_GoneOrNoVersion_MovesNothing()
    {
        // Arrange (Given)
        StubAppointmentService service = CreateService();
        MoveModel gone = CreatePage(service);
        gone.Input = new MoveInput { Day = Day, StartsAt = new TimeOnly(9, 0), Version = 1 };
        MoveModel unversioned = CreatePage(service);
        MoveModel missing = CreatePage(service);

        // Act (When)
        IActionResult posted = await gone.OnPostAsync(99, CancellationToken.None).ConfigureAwait(false);
        IActionResult refused = await unversioned.OnPostAsync(Id, CancellationToken.None).ConfigureAwait(false);
        await missing.OnGetAsync(99, CancellationToken.None).ConfigureAwait(false);
        bool isRefused = refused is BadRequestResult;

        // Assert (Then)
        Assert.AreEqual(
            ("./Details", true, 404, null),
            ((posted as RedirectToPageResult)?.PageName, isRefused, missing.Response.StatusCode, service.LastUpdated()),
            "Nothing should be moved.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gives a time on 2 April 2027.
    /// </summary>
    /// <param name="hour">The hour.</param>
    /// <param name="minute">The minute.</param>
    /// <returns>The time.</returns>
    private static OfficeTime At(int hour, int minute)
    {
        return new OfficeTime(new DateTime(2027, 4, 2, hour, minute, 0, DateTimeKind.Unspecified));
    }

    /// <summary>
    /// Creates the appointment service, which finds one appointment, half an hour from 09:00.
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
        return new StubAppointmentService(found: found) { Outcome = outcome };
    }

    /// <summary>
    /// Creates the page as the framework would for one request.
    /// </summary>
    /// <param name="service">The appointment service.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static MoveModel CreatePage(StubAppointmentService service, HtmxRequest kind = HtmxRequest.None)
    {
        MoveModel page = new MoveModel(service, FormPages.CreateClock());
        FormPages.Prepare(page, kind, "/Calendar/Move");
        return page;
    }

    #endregion Private Methods
}
