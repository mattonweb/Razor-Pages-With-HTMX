namespace HTMX.Test.Unit.Application.Web.Pages.Organizations;

using System;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages;
using HTMX.Application.Web.Pages.Organizations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CreateModel"/> class: what a save sends, and what
/// each outcome answers, with HTMX and without it.
/// </summary>
[TestClass]
public sealed class CreateModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the form's heading takes the focus when HTMX loaded the page, as a boosted link or Back
    /// does, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_LoadedByHtmx_FocusesTheHeading(string kind, bool focused)
    {
        // Arrange (Given)
        CreateModel page = CreatePage(new StubOrganizationService(), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "Only a page that HTMX loaded should put the keyboard on its heading.");
    }

    /// <summary>
    /// Unit test to verify that HTMX gets the form as a dialog to open over the list, its name taking the keyboard
    /// rather than a heading, and posting to an address that keeps the list's view.
    /// </summary>
    [TestMethod]
    public void OnGet_AskedByHtmx_AnswersTheDialogWithTheListsView()
    {
        // Arrange (Given)
        CreateModel page = CreatePage(new StubOrganizationService(), HtmxRequest.Partial);
        page.View = new ListInput { Filter = "co", After = 10017 };

        // Act (When)
        IActionResult result = page.OnGet();

        // Assert (Then)
        PartialViewResult partial = Assert.IsInstanceOfType<PartialViewResult>(
            result,
            "HTMX should get a dialog, not a page.");
        Assert.AreEqual(
            ("_OrganizationCreateDialog", false),
            (partial.ViewName, page.HeadingFocused),
            "The dialog should come alone, with no heading taking the keyboard.");
        Assert.AreEqual(
            "/Organizations/Create?after=10017&filter=co",
            page.FormAction,
            "The form should post to an address that keeps the list's view.");
    }

    /// <summary>
    /// Unit test to verify that a new organization the browser sent without HTMX is redirected to the list, in the
    /// view the form was opened from, with a toast that links to it, and that what is sent is the form's values, trimmed, from the signed-in user.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_CreatedWithoutHtmx_RedirectsToTheList()
    {
        // Arrange (Given)
        StubOrganizationService service = new StubOrganizationService();
        CreateModel page = CreatePage(service, HtmxRequest.None);
        page.View = new ListInput { Sort = "industry" };
        page.Input = CreateInput("  Newcomer Networks  ", website: "  https://newcomer.example  ");

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        OrganizationCreateRequest? sent = service.LastCreation();

        // Assert (Then)
        RedirectToPageResult redirect = Assert.IsInstanceOfType<RedirectToPageResult>(
            result,
            "A new organization sent without HTMX should be redirected.");
        Assert.AreEqual(
            ("./Index", (object?)"industry"),
            (redirect.PageName, redirect.RouteValues?["sort"]),
            "The save should go back to the list as it was.");
        Assert.AreEqual(
            ("Newcomer Networks added.", "/Organizations/Details/11001"),
            (page.TempData["ToastMessage"], page.TempData["ToastLinkAddress"]),
            "The toast should say who or what was added, and link to it.");
        Assert.IsNotNull(
            sent,
            "The page should send the new organization.");
        Assert.AreEqual(
            "Newcomer Networks",
            sent.Name.Value,
            "The name should be sent without the spaces around it.");
        Assert.AreEqual(
            new WebAddress("https://newcomer.example"),
            sent.Website,
            "The website should be sent without the spaces around it.");
        Assert.AreEqual(
            new UserId(10001),
            sent.CreatedBy,
            "The new organization should be the signed-in user's.");
    }

    /// <summary>
    /// Unit test to verify that a new organization HTMX sent answers 204 with HX-Location naming the list, in
    /// the view the form was opened from, which HTMX then loads.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_CreatedByHtmx_AsksHtmxToLoadTheList()
    {
        // Arrange (Given)
        CreateModel page = CreatePage(new StubOrganizationService(), HtmxRequest.Partial);
        page.View = new ListInput { Sort = "industry" };
        page.Input = CreateInput("Newcomer Networks");

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        IHeaderDictionary headers = page.Response.Headers;

        // Assert (Then)
        StatusCodeResult status = Assert.IsInstanceOfType<StatusCodeResult>(
            result,
            "A new organization HTMX sent should be answered with a status alone.");
        Assert.AreEqual(
            StatusCodes.Status204NoContent,
            status.StatusCode,
            "The answer should have no content to swap.");
        Assert.AreEqual(
            "/Organizations/Index?sort=industry",
            headers["HX-Location"].ToString(),
            "HX-Location should name the list.");
    }

    /// <summary>
    /// Unit test to verify that a form that fails validation is not sent, and comes back with 422: only the form when
    /// HTMX sent it, to swap in place, and the whole page otherwise.
    /// </summary>
    /// <param name="sentByHtmx">Whether HTMX sent the save.</param>
    /// <param name="expected">The kind of result that should answer it.</param>
    [TestMethod]
    [DataRow(true, typeof(PartialViewResult), DisplayName = "Sent by HTMX")]
    [DataRow(false, typeof(PageResult), DisplayName = "Sent without HTMX")]
    public async Task OnPostAsync_InvalidForm_AnswersTheFormWith422(bool sentByHtmx, Type expected)
    {
        // Arrange (Given)
        StubOrganizationService service = new StubOrganizationService();
        CreateModel page = CreatePage(service, sentByHtmx ? HtmxRequest.Partial : HtmxRequest.None);
        page.Input = CreateInput(string.Empty);
        page.ModelState.AddModelError("Input.Name", "Enter a name.");

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.IsInstanceOfType(
            result,
            expected,
            "The form should come back as the page or as the form alone, by what sent it.");
        Assert.AreEqual(
            StatusCodes.Status422UnprocessableEntity,
            page.Response.StatusCode,
            "A form that fails validation should be answered with 422.");
        Assert.IsNull(
            service.LastCreation(),
            "A form that fails validation should not be sent.");
    }

    /// <summary>
    /// Unit test to verify that a name another organization has is marked on the Name field, with 422, and the form
    /// alone comes back to swap in place.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_NameTaken_MarksTheNameField()
    {
        // Arrange (Given)
        StubOrganizationService service = new StubOrganizationService(creation: CreateOutcome.NameTaken);
        CreateModel page = CreatePage(service, HtmxRequest.Partial);
        page.Input = CreateInput("placeholder logistics");

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        ModelValidationState nameState = page.ModelState.GetFieldValidationState("Input.Name");

        // Assert (Then)
        PartialViewResult partial = Assert.IsInstanceOfType<PartialViewResult>(
            result,
            "The form should come back to swap in place.");
        Assert.AreEqual(
            "_OrganizationFields",
            partial.ViewName,
            "The form alone should come back.");
        Assert.AreEqual(
            ModelValidationState.Invalid,
            nameState,
            "The Name field should carry the message.");
        Assert.AreEqual(
            StatusCodes.Status422UnprocessableEntity,
            page.Response.StatusCode,
            "A name that must change should be answered with 422.");
        Assert.IsTrue(
            DrawnControls.TakesFocus(page, "Input.Name"),
            "After the save the user pressed, the Name field should take the keyboard.");
    }

    /// <summary>
    /// Unit test to verify that the name check asks about the name typed, without the spaces around it and with no
    /// organization left out, marks the Name field only when another organization has it, and answers with the Name
    /// field alone, with 200, still checked at the same address.
    /// </summary>
    /// <param name="taken">Whether another organization has the name.</param>
    /// <param name="expected">What the Name field should be marked.</param>
    [TestMethod]
    [DataRow(true, ModelValidationState.Invalid, DisplayName = "A name another organization has")]
    [DataRow(false, ModelValidationState.Valid, DisplayName = "A name no other organization has")]
    public async Task OnPostCheckNameAsync_ValidName_MarksItOnlyWhenTaken(bool taken, ModelValidationState expected)
    {
        // Arrange (Given)
        StubOrganizationService service = new StubOrganizationService(nameTaken: taken);
        CreateModel page = CreatePage(service, HtmxRequest.Partial);
        page.Input = CreateInput("  Sample & Sons  ");
        MarkNameValid(page.ModelState, page.Input.Name);

        // Act (When)
        IActionResult result = await page.OnPostCheckNameAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        PartialViewResult partial = Assert.IsInstanceOfType<PartialViewResult>(
            result,
            "The check should answer with part of the page.");
        Assert.AreEqual(
            "_OrganizationNameField",
            partial.ViewName,
            "The Name field alone should come back.");
        OrganizationFields field = Assert.IsInstanceOfType<OrganizationFields>(
            partial.Model,
            "The Name field should be drawn from the form's values.");
        Assert.AreEqual(
            "/Organizations/Create?handler=CheckName",
            field.CheckNameAddress,
            "The field should still be checked at the same address.");
        Assert.AreEqual<(OrganizationName Name, OrganizationId? Except)?>(
            (new OrganizationName("Sample & Sons"), null),
            service.LastNameCheck(),
            "The name should be asked about without the spaces around it, with no organization left out.");
        Assert.AreEqual(
            expected,
            page.ModelState.GetFieldValidationState("Input.Name"),
            "The Name field should be marked only when another organization has the name.");
        Assert.AreEqual(
            StatusCodes.Status200OK,
            page.Response.StatusCode,
            "A check saves nothing, so it should be answered with 200 whatever it finds.");
    }

    /// <summary>
    /// Unit test to verify that a name that fails the field's own rules, such as an empty one, keeps their message and
    /// is not looked up.
    /// </summary>
    [TestMethod]
    public async Task OnPostCheckNameAsync_NameFailsItsOwnRules_LooksNothingUp()
    {
        // Arrange (Given)
        StubOrganizationService service = new StubOrganizationService(nameTaken: true);
        CreateModel page = CreatePage(service, HtmxRequest.Partial);
        page.Input = CreateInput(string.Empty);
        page.ModelState.AddModelError("Input.Name", "Enter a name.");

        // Act (When)
        IActionResult result = await page.OnPostCheckNameAsync(CancellationToken.None).ConfigureAwait(false);
        ModelStateEntry? name = page.ModelState["Input.Name"];

        // Assert (Then)
        Assert.IsInstanceOfType<PartialViewResult>(
            result,
            "The Name field should come back with its message.");
        Assert.IsNull(
            service.LastNameCheck(),
            "A name that fails the field's own rules should not be looked up.");
        Assert.HasCount(
            1,
            name?.Errors ?? [],
            "The field should keep its own message, and only that.");
    }

    /// <summary>
    /// Unit test to verify that the check's answer gives no control the keyboard, even a Name field it marks: by the
    /// time it arrives the user may have moved to another field.
    /// </summary>
    [TestMethod]
    public async Task OnPostCheckNameAsync_NameTaken_GivesNoControlTheFocus()
    {
        // Arrange (Given)
        StubOrganizationService service = new StubOrganizationService(nameTaken: true);
        CreateModel page = CreatePage(service, HtmxRequest.Partial);
        page.Input = CreateInput("Sample & Sons");
        MarkNameValid(page.ModelState, page.Input.Name);

        // Act (When)
        await page.OnPostCheckNameAsync(CancellationToken.None).ConfigureAwait(false);
        bool focused = DrawnControls.TakesFocus(page, "Input.Name");

        // Assert (Then)
        Assert.AreEqual(
            ModelValidationState.Invalid,
            page.ModelState.GetFieldValidationState("Input.Name"),
            "The Name field should carry the message.");
        Assert.IsFalse(
            focused,
            "The Name field should not take the keyboard from wherever the user is.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Marks the Name field as posted and valid, as model binding leaves a name that passes the field's own rules.
    /// </summary>
    /// <param name="modelState">The page's ModelState.</param>
    /// <param name="name">The name posted.</param>
    private static void MarkNameValid(ModelStateDictionary modelState, string name)
    {
        modelState.SetModelValue("Input.Name", name, name);
        modelState.MarkFieldValid("Input.Name");
    }

    /// <summary>
    /// Creates the form's values as the browser would post them, in shipping.
    /// </summary>
    /// <param name="name">The name typed.</param>
    /// <param name="website">The website typed, if any.</param>
    /// <returns>The form's values.</returns>
    private static OrganizationInput CreateInput(string name, string? website = null)
    {
        return new OrganizationInput
        {
            Name = name,
            Industry = Industry.Shipping,
            Website = website,
        };
    }

    /// <summary>
    /// Creates the page as the framework would for one request: Demo User signed in, the headers HTMX 4 sends for that
    /// kind of request, and a stand-in for routing.
    /// </summary>
    /// <param name="service">The organization service the page creates through.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static CreateModel CreatePage(StubOrganizationService service, HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Organizations/Create");
        return new CreateModel(service)
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            Url = new StubUrlHelper(context),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
