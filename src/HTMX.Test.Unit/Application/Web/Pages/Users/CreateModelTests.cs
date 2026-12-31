namespace HTMX.Test.Unit.Application.Web.Pages.Users;

using System;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages;
using HTMX.Application.Web.Pages.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the users' <see cref="CreateModel"/> class: what a save sends,
/// and what each outcome answers, with HTMX and without it.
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
        CreateModel page = CreatePage(new StubUserService(), Enum.Parse<HtmxRequest>(kind));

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
        CreateModel page = CreatePage(new StubUserService(), HtmxRequest.Partial);
        page.View = new ListInput { Filter = "co", After = 10017 };

        // Act (When)
        IActionResult result = page.OnGet();

        // Assert (Then)
        PartialViewResult partial = Assert.IsInstanceOfType<PartialViewResult>(
            result,
            "HTMX should get a dialog, not a page.");
        Assert.AreEqual(
            ("_UserCreateDialog", false),
            (partial.ViewName, page.HeadingFocused),
            "The dialog should come alone, with no heading taking the keyboard.");
        Assert.AreEqual(
            "/Users/Create?after=10017&filter=co",
            page.FormAction,
            "The form should post to an address that keeps the list's view.");
    }

    /// <summary>
    /// Unit test to verify that a new user the browser sent without HTMX is redirected to the list, in the view the form was
    /// opened from, with a toast that links to them, and that
    /// what is sent is the form's values, trimmed, from the signed-in user.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_CreatedWithoutHtmx_RedirectsToTheList()
    {
        // Arrange (Given)
        StubUserService service = new StubUserService();
        CreateModel page = CreatePage(service, HtmxRequest.None);
        page.View = new ListInput { Sort = "email" };
        page.Input = CreateInput("  Newcomer User  ", " newcomer.user ", " newcomer@example.com ");

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        UserCreateRequest? sent = service.LastCreation();

        // Assert (Then)
        RedirectToPageResult redirect = Assert.IsInstanceOfType<RedirectToPageResult>(
            result,
            "A new user sent without HTMX should be redirected.");
        Assert.AreEqual(
            ("./Index", (object?)"email"),
            (redirect.PageName, redirect.RouteValues?["sort"]),
            "The save should go back to the list as it was.");
        Assert.AreEqual(
            ("Newcomer User added.", "/Users/Details/10050"),
            (page.TempData["ToastMessage"], page.TempData["ToastLinkAddress"]),
            "The toast should say who or what was added, and link to it.");
        Assert.AreEqual(
            ("Newcomer User", "newcomer.user", "newcomer@example.com"),
            (sent?.DisplayName.Value, sent?.Username.Value, sent?.Email.Value),
            "Every value should be sent without the spaces around it.");
        Assert.AreEqual(
            new UserId(10001),
            sent?.CreatedBy,
            "The new user should be the signed-in user's.");
    }

    /// <summary>
    /// Unit test to verify that a new user HTMX sent answers 204 with HX-Location naming the list, in the view
    /// the form was opened from, which HTMX then loads.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_CreatedByHtmx_AsksHtmxToLoadTheList()
    {
        // Arrange (Given)
        CreateModel page = CreatePage(new StubUserService(), HtmxRequest.Partial);
        page.View = new ListInput { Sort = "email" };
        page.Input = CreateInput("Newcomer User", "newcomer.user", "newcomer@example.com");

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        StatusCodeResult status = Assert.IsInstanceOfType<StatusCodeResult>(
            result,
            "A new user HTMX sent should be answered with a status alone.");
        Assert.AreEqual(
            (StatusCodes.Status204NoContent, "/Users/Index?sort=email"),
            (status.StatusCode, page.Response.Headers["HX-Location"].ToString()),
            "The answer should have no content to swap, and HX-Location should name the list.");
    }

    /// <summary>
    /// Unit test to verify that a form that fails validation is not sent, and comes back with 422: only the form when
    /// HTMX sent it, and the whole page otherwise.
    /// </summary>
    /// <param name="sentByHtmx">Whether HTMX sent the save.</param>
    /// <param name="expected">The kind of result that should answer it.</param>
    [TestMethod]
    [DataRow(true, typeof(PartialViewResult), DisplayName = "Sent by HTMX")]
    [DataRow(false, typeof(PageResult), DisplayName = "Sent without HTMX")]
    public async Task OnPostAsync_InvalidForm_AnswersTheFormWith422(bool sentByHtmx, Type expected)
    {
        // Arrange (Given)
        StubUserService service = new StubUserService();
        CreateModel page = CreatePage(service, sentByHtmx ? HtmxRequest.Partial : HtmxRequest.None);
        page.Input = CreateInput("Newcomer User", string.Empty, "newcomer@example.com");
        page.ModelState.AddModelError("Input.Username", "Enter a username.");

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
    /// Unit test to verify that a username or an email address another user has is marked on its own field, with 422,
    /// and the form alone comes back to swap in place.
    /// </summary>
    /// <param name="outcome">What the service answers.</param>
    /// <param name="field">The field that should carry the message.</param>
    /// <param name="message">The message it should carry.</param>
    [TestMethod]
    [DataRow(CreateOutcome.NameTaken, "Input.Username", "Another user already has this username.")]
    [DataRow(CreateOutcome.EmailTaken, "Input.Email", "Another user already has this email address.")]
    public async Task OnPostAsync_ValueTaken_MarksItsField(CreateOutcome outcome, string field, string message)
    {
        // Arrange (Given)
        CreateModel page = CreatePage(new StubUserService(creation: outcome), HtmxRequest.Partial);
        page.Input = CreateInput("Newcomer User", "pat.example", "pat@example.com");

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        ModelStateEntry? entry = page.ModelState[field];

        // Assert (Then)
        PartialViewResult partial = Assert.IsInstanceOfType<PartialViewResult>(
            result,
            "The form should come back to swap in place.");
        Assert.AreEqual(
            ("_UserFields", StatusCodes.Status422UnprocessableEntity),
            (partial.ViewName, page.Response.StatusCode),
            "The form alone should come back, with 422.");
        Assert.AreEqual(
            message,
            entry?.Errors[0].ErrorMessage,
            "The field whose value is taken should say so.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the form's values as the browser would post them.
    /// </summary>
    /// <param name="name">The name typed.</param>
    /// <param name="username">The username typed.</param>
    /// <param name="email">The email address typed.</param>
    /// <returns>The form's values.</returns>
    private static UserInput CreateInput(string name, string username, string email)
    {
        return new UserInput
        {
            Name = name,
            Username = username,
            Email = email,
        };
    }

    /// <summary>
    /// Creates the page as the framework would for one request: Demo User signed in, the headers HTMX 4 sends for that
    /// kind of request, and a stand-in for routing.
    /// </summary>
    /// <param name="service">The user service the page creates through.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static CreateModel CreatePage(StubUserService service, HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Users/Create");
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
