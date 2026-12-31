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
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the calendar's <see cref="CreateModel"/> class: what the form
/// starts from, whether it answers as a dialog or a page, what a save sends and answers, and the presses that change the
/// form without saving it.
/// </summary>
[TestClass]
public sealed class CreateModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the form starts on the day pressed, else today when the calendar shows this month, else
    /// the first of the month it shows.
    /// </summary>
    /// <param name="month">The calendar's month, or <see langword="null"/>.</param>
    /// <param name="day">The day pressed, or <see langword="null"/>.</param>
    /// <param name="expected">The day the form starts on.</param>
    [TestMethod]
    [DataRow(null, null, "2026-12-27", DisplayName = "This month, today")]
    [DataRow("2027-02", null, "2027-02-01", DisplayName = "Another month, its first day")]
    [DataRow("2026-12", "2026-12-30", "2026-12-30", DisplayName = "A day pressed")]
    [DataRow("nonsense", "nonsense", "2026-12-27", DisplayName = "Neither is a date, today")]
    public async Task OnGetAsync_EachView_StartsOnItsDay(string? month, string? day, string expected)
    {
        // Arrange (Given)
        CreateModel page = CreatePage(CreateService());
        page.View = new CalendarInput { Month = month, Day = day };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        AppointmentInput input = page.Input;

        // Assert (Then)
        Assert.AreEqual(
            (DateOnly.Parse(expected, CultureInfo.InvariantCulture), new TimeOnly(9, 0), new TimeOnly(10, 0)),
            (input.Day, input.StartsAt, input.EndsAt),
            "The form should start with an hour on the day the calendar points at.");
    }

    /// <summary>
    /// Unit test to verify that the form takes what the calendar is narrowed to, where it names a record that can still
    /// be chosen, and is the signed-in user's otherwise.
    /// </summary>
    /// <param name="owner">The owner the calendar is narrowed to.</param>
    /// <param name="organization">The organization the calendar is narrowed to.</param>
    /// <param name="chosen">The organization the form starts with, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow(10001L, "Demo Dairy", 10001L, DisplayName = "Both can be chosen")]
    [DataRow(99L, "Nobody Ltd", null, DisplayName = "Neither can")]
    public async Task OnGetAsync_NarrowedCalendar_FillsTheForm(long owner, string organization, long? chosen)
    {
        // Arrange (Given)
        CreateModel page = CreatePage(CreateService());
        page.View = new CalendarInput { Kind = "meeting", Owner = owner, Organization = organization };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        AppointmentInput input = page.Input;

        // Assert (Then)
        Assert.AreEqual(
            (AppointmentKind.Meeting, 10001L, chosen),
            (input.Kind, input.OwnerId, input.OrganizationId),
            "The form should start from the filters it can use.");
    }

    /// <summary>
    /// Unit test to verify that the form opened from an organization's Calendar tab starts with that organization, or
    /// with none when it can no longer be chosen, and that Cancel leads back to the tab.
    /// </summary>
    /// <param name="tab">The organization whose tab it was opened from.</param>
    /// <param name="chosen">The organization the form starts with, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow(10001L, 10001L, DisplayName = "It can be chosen")]
    [DataRow(10009L, null, DisplayName = "It is archived")]
    public async Task OnGetAsync_FromAnOrganizationsTab_StartsWithIt(long tab, long? chosen)
    {
        // Arrange (Given)
        CreateModel page = CreatePage(CreateService());
        page.View = new CalendarInput { Month = "2027-02", OrganizationTab = tab };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (chosen, $"/Organizations/Calendar/{tab}?month=2027-02"),
            (page.Input.OrganizationId, page.CancelAction),
            "The form should start with the tab's organization and lead back to the tab.");
    }

    /// <summary>
    /// Unit test to verify that the form opened from a contact's Calendar tab starts with them and their organization, or
    /// with neither when the organization can no longer be chosen, and that Cancel leads back to the tab.
    /// </summary>
    /// <param name="organization">The organization the tab named.</param>
    /// <param name="chosen">The organization the form starts with, or <see langword="null"/>.</param>
    /// <param name="contact">The contact it starts with, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow("Demo Dairy", 10001L, 10006L, DisplayName = "It can be chosen")]
    [DataRow("Mockup Media", null, null, DisplayName = "It is archived")]
    public async Task OnGetAsync_FromAContactsTab_StartsWithThem(string organization, long? chosen, long? contact)
    {
        // Arrange (Given)
        CreateModel page = CreatePage(CreateService());
        page.View = new CalendarInput { Month = "2027-02", Organization = organization, ContactTab = 10006 };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (chosen, contact, "/Contacts/Calendar/10006?month=2027-02"),
            (page.Input.OrganizationId, page.Input.ContactId, page.CancelAction),
            "The form should start with the contact and lead back to their tab.");
    }

    /// <summary>
    /// Unit test to verify that HTMX gets the form as a dialog that starts in the title, and everything else a page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="view">The partial view answered, or <see langword="null"/> for the page.</param>
    /// <param name="heading">Whether the page's heading takes the keyboard.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), AppointmentFieldsModel.DialogPartial, false, DisplayName = "HTMX")]
    [DataRow(nameof(HtmxRequest.Boosted), null, true, DisplayName = "A boosted link")]
    [DataRow(nameof(HtmxRequest.None), null, false, DisplayName = "The browser")]
    public async Task OnGetAsync_EachRequest_AnswersTheDialogOrThePage(string kind, string? view, bool heading)
    {
        // Arrange (Given)
        CreateModel page = CreatePage(CreateService(), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        string vary = page.Response.Headers.Vary.ToString();

        // Assert (Then)
        Assert.AreEqual(
            (view, "HX-Request-Type", heading),
            ((result as PartialViewResult)?.ViewName, vary, page.HeadingFocused),
            "The answer should follow the request, and say what it varies by.");
    }

    /// <summary>
    /// Unit test to verify that a save sends the values as records, goes back to the calendar as it was, and leaves a
    /// toast that links to the appointment.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_FilledForm_AddsItAndGoesBackToTheCalendar()
    {
        // Arrange (Given)
        StubAppointmentService service = CreateService();
        CreateModel page = CreatePage(service);
        page.View = new CalendarInput { Month = "2026-12", Kind = "call", Day = "2026-12-30" };
        page.Input = FormPages.CreateInput();

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        RedirectToPageResult? next = result as RedirectToPageResult;
        AppointmentValues? values = service.LastCreated()?.Values;
        Toast? toast = TempDataToasts.Take(page.TempData, "#calendar");
        string kept = string.Join('&', (next?.RouteValues ?? []).Select(static value => $"{value.Key}={value.Value}"));

        // Assert (Then)
        Assert.AreEqual(
            ("Count the chairs", 10001L, 10001L, new DateTime(2027, 3, 8, 10, 0, 0, DateTimeKind.Unspecified)),
            (values?.Title.Value, values?.Organization.Value, values?.Owner.Value, values?.Period.End.Value),
            "The save should send what the form holds, its title trimmed.");
        Assert.AreEqual(
            ("/Calendar/Index", "month=2026-12&kind=call"),
            (next?.PageName, kept),
            "The calendar should come back as it was, without the day.");
        Assert.AreEqual(
            (ToastTone.Neutral, "Show it", "/Calendar/Index?appointment=10300&month=2027-03"),
            (toast?.Tone, toast?.LinkText, toast?.LinkAddress),
            "The toast should lead to the appointment, which another month holds.");
    }

    /// <summary>
    /// Unit test to verify that an appointment at the time of another of its owner's is saved, with a warning that names
    /// the other.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_OwnerBusyThen_SavesWithAWarning()
    {
        // Arrange (Given)
        AppointmentSummary other = SampleAppointments.Call(10009, new DateOnly(2027, 3, 8), 9);
        StubAppointmentService service = CreateService(others: [other]);
        CreateModel page = CreatePage(service);
        page.Input = FormPages.CreateInput();

        // Act (When)
        await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        Toast? toast = TempDataToasts.Take(page.TempData, "#calendar");
        AppointmentCollectionRequest? asked = service.LastRequest();

        // Assert (Then)
        Assert.AreEqual(
            (ToastTone.Warning, true, service.LastCreated()?.Values.Period),
            (toast?.Tone, toast?.Message.Contains("Read the readme", StringComparison.Ordinal), asked?.Period),
            "The toast should warn of the other appointment at the same time.");
    }

    /// <summary>
    /// Unit test to verify that a form with something to correct saves nothing and answers 422 with the fields alone,
    /// each message on its field.
    /// </summary>
    /// <param name="organization">The organization's text.</param>
    /// <param name="end">The time it ends.</param>
    /// <param name="year">The year of its day.</param>
    /// <param name="field">The field with the message.</param>
    [TestMethod]
    [DataRow("Nobody Ltd", "10:00", 2027, "Input.Organization", DisplayName = "An organization nobody has")]
    [DataRow("Demo Dairy", "09:00", 2027, "Input.EndsAt", DisplayName = "An end at the start")]
    [DataRow("Demo Dairy", "10:00", 2150, "Input.Day", DisplayName = "A day past the calendar's last")]
    public async Task OnPostAsync_SomethingToCorrect_SaysWhichField(
        string organization,
        string end,
        int year,
        string field)
    {
        // Arrange (Given)
        StubAppointmentService service = CreateService();
        CreateModel page = CreatePage(service, HtmxRequest.Partial);
        page.Input = FormPages.CreateInput();
        page.Input.Organization = organization;
        page.Input.EndsAt = TimeOnly.Parse(end, CultureInfo.InvariantCulture);
        page.Input.Day = new DateOnly(year, 3, 8);

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        string fields = string.Join(',', page.ModelState.Keys);

        // Assert (Then)
        Assert.AreEqual(
            (422, AppointmentFieldsModel.FieldsPartial, field),
            (page.Response.StatusCode, (result as PartialViewResult)?.ViewName, fields),
            "The fields should come back with the message on the one to correct.");
        Assert.IsNull(
            service.LastCreated(),
            "Nothing should be saved.");
    }

    /// <summary>
    /// Unit test to verify that a record archived while the form was open is named on its own field.
    /// </summary>
    /// <param name="outcome">What the save answers, by its name in <see cref="AppointmentOutcome"/>.</param>
    /// <param name="field">The field with the message.</param>
    [TestMethod]
    [DataRow(nameof(AppointmentOutcome.OrganizationUnavailable), "Input.Organization", DisplayName = "Organization")]
    [DataRow(nameof(AppointmentOutcome.ContactUnavailable), "Input.ContactId", DisplayName = "Contact")]
    [DataRow(nameof(AppointmentOutcome.OwnerUnavailable), "Input.OwnerId", DisplayName = "Owner")]
    public async Task OnPostAsync_ARecordGoneSince_MarksItsField(string outcome, string field)
    {
        // Arrange (Given)
        CreateModel page = CreatePage(CreateService(outcome: Enum.Parse<AppointmentOutcome>(outcome)));
        page.Input = FormPages.CreateInput();

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (422, true, field),
            (page.Response.StatusCode, result is PageResult, string.Join(',', page.ModelState.Keys)),
            "Without HTMX the page should come back with the message on the record's field.");
    }

    /// <summary>
    /// Unit test to verify that a press in the date field's calendar saves nothing: another month keeps the calendar
    /// open by a morph, and a day chosen closes it and takes the keyboard to its button.
    /// </summary>
    /// <param name="month">The month asked for, or <see langword="null"/>.</param>
    /// <param name="pick">The day chosen, or <see langword="null"/>.</param>
    /// <param name="swap">How HTMX is asked to swap the field.</param>
    /// <param name="shown">The first day of the month shown.</param>
    [TestMethod]
    [DataRow("2027-05-01", null, "outerMorph", "2027-05-01", DisplayName = "Another month")]
    [DataRow(null, "2027-04-02", "outerHTML", "2027-04-01", DisplayName = "A day")]
    public async Task OnPostAsync_CalendarPress_AnswersTheDayField(
        string? month,
        string? pick,
        string swap,
        string shown)
    {
        // Arrange (Given)
        StubAppointmentService service = CreateService();
        CreateModel page = CreatePage(service, HtmxRequest.Partial);
        page.Input = FormPages.CreateInput();
        page.When = new DateFieldInput
        {
            Month = month is null ? null : DateOnly.Parse(month, CultureInfo.InvariantCulture),
            Pick = pick is null ? null : DateOnly.Parse(pick, CultureInfo.InvariantCulture),
        };

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        AppointmentDayField? field = (result as PartialViewResult)?.Model as AppointmentDayField;
        string target = page.Response.Headers["HX-Retarget"].ToString();
        string way = page.Response.Headers["HX-Reswap"].ToString();

        // Assert (Then)
        Assert.AreEqual(
            ("#appointment-day-field", swap, DateOnly.Parse(shown, CultureInfo.InvariantCulture), pick is not null),
            (target, way, field?.Calendar.First, field?.IsFocused),
            "The answer should be the day's field alone, on the month asked for.");
        Assert.IsNull(
            service.LastCreated(),
            "Nothing should be saved.");
    }

    /// <summary>
    /// Unit test to verify that the buttons that stand in for HTMX draw the form again with what they chose, and save
    /// nothing.
    /// </summary>
    /// <param name="picks">Whether an organization is picked rather than its contacts shown.</param>
    /// <param name="focused">The field that takes the keyboard.</param>
    [TestMethod]
    [DataRow(true, "Organization", DisplayName = "An organization picked")]
    [DataRow(false, "ContactId", DisplayName = "Its contacts shown")]
    public async Task OnPostAsync_FormButton_DrawsTheFormAgain(bool picks, string focused)
    {
        // Arrange (Given)
        StubAppointmentService service = CreateService();
        CreateModel page = CreatePage(service);
        page.Input = FormPages.CreateInput();
        page.PickOrganization = picks ? 10001 : null;
        page.ShowContacts = !picks;

        // Act (When)
        await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        AppointmentForm? form = page.Form;

        // Assert (Then)
        Assert.AreEqual(
            (focused, "Demo Dairy", 1),
            (form?.Focused, form?.Organization.Chosen?.Name, form?.Contact.Contacts.Count),
            "The form should come back with the organization and its contacts.");
        Assert.IsNull(
            service.LastCreated(),
            "Nothing should be saved.");
    }

    /// <summary>
    /// Unit test to verify that the contact's field follows the organization's text.
    /// </summary>
    /// <param name="organization">The text.</param>
    /// <param name="named">The organization the field names, or <see langword="null"/>.</param>
    /// <param name="count">How many contacts it offers.</param>
    [TestMethod]
    [DataRow("Demo Dairy", "Demo Dairy", 1, DisplayName = "An organization")]
    [DataRow("Nobody Ltd", null, 0, DisplayName = "No organization")]
    public async Task OnGetContactsAsync_EachText_OffersItsContacts(string organization, string? named, int count)
    {
        // Arrange (Given)
        CreateModel page = CreatePage(CreateService(), HtmxRequest.Partial);

        // Act (When)
        IActionResult result = await page
            .OnGetContactsAsync(null, organization, null, null, CancellationToken.None)
            .ConfigureAwait(false);
        AppointmentContactField? field = (result as PartialViewResult)?.Model as AppointmentContactField;

        // Assert (Then)
        Assert.AreEqual(
            (named, count),
            (field?.Organization, field?.Contacts.Count),
            "The field should offer the contacts of the organization the text names.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the appointment service, with one organization, its one contact and one owner to choose.
    /// </summary>
    /// <param name="outcome">What every save answers.</param>
    /// <param name="others">The appointments every list answers with.</param>
    /// <returns>The service.</returns>
    private static StubAppointmentService CreateService(
        AppointmentOutcome outcome = AppointmentOutcome.Saved,
        AppointmentSummary[]? others = null)
    {
        return new StubAppointmentService(others)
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
    private static CreateModel CreatePage(StubAppointmentService service, HtmxRequest kind = HtmxRequest.None)
    {
        CreateModel page = new CreateModel(service, FormPages.CreateClock());
        FormPages.Prepare(page, kind, "/Calendar/Create");
        return page;
    }

    #endregion Private Methods
}
