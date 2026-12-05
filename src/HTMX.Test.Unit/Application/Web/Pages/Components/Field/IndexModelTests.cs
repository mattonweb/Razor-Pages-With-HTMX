namespace HTMX.Test.Unit.Application.Web.Pages.Components.Field;

using System;
using HTMX.Application.Web.Pages.Components.Field;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Field page, whose sample
/// form starts an invented project, checks it, keeps nothing, and checks its name as it is typed.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // The day the sample project starts.
    private static readonly DateOnly FirstOfMarch = new DateOnly(2027, 3, 1);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as a boosted link or Back
    /// does, and not when the browser loaded it on its own.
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
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that a form HTMX sent that passes is answered with the form, empty again with the Name field
    /// taking the keyboard, and a toast that says nothing was saved.
    /// </summary>
    [TestMethod]
    public void OnPost_FormPassesWithHtmx_AnswersTheEmptyFormAndAToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput("Lantern Two", ends: null);
        MarkNameValid(page.ModelState, "Lantern Two");

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ReceivedPartial, "Lantern Two passed every check. Nothing was saved.", string.Empty, true),
            ((result as PartialViewResult)?.ViewName, page.Toast?.Message, page.Input.Name, page.NameFocused),
            "HTMX should get the empty form, ready for the next project, and the toast.");
    }

    /// <summary>
    /// Unit test to verify that a form sent without HTMX that passes is redirected back to the page, with the toast
    /// left in TempData for it, so that refreshing the page does not post the form again.
    /// </summary>
    [TestMethod]
    public void OnPost_FormPassesWithoutHtmx_RedirectsWithTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input = CreateInput("Lantern Two", ends: FirstOfMarch);
        MarkNameValid(page.ModelState, "Lantern Two");

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.IsInstanceOfType<RedirectToPageResult>(
            result,
            "A form sent without HTMX should be redirected back to the page.");
        Assert.AreEqual(
            "Lantern Two passed every check. Nothing was saved.",
            page.TempData["ToastMessage"],
            "The toast should wait in TempData for the page.");
    }

    /// <summary>
    /// Unit test to verify that a name another project has, however it is capitalized, refuses the form with 422 and
    /// the form alone for HTMX, the Name field marked and taking the keyboard.
    /// </summary>
    [TestMethod]
    public void OnPost_NameTaken_RefusesWithTheNameMarked()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput("atlas", ends: null);
        MarkNameValid(page.ModelState, "atlas");

        // Act (When)
        IActionResult result = page.OnPost();
        ModelStateEntry? name = page.ModelState["Input.Name"];

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, IndexModel.FormPartial, IndexModel.NameTakenMessage),
            (page.Response.StatusCode, (result as PartialViewResult)?.ViewName, name?.Errors[0].ErrorMessage),
            "HTMX should get the form alone with 422, the name marked as taken.");
        Assert.AreEqual(
            (true, false),
            (DrawnControls.TakesFocus(page, "Input.Name"), page.SummaryFocused),
            "The Name field should take the keyboard, and the summary leave it.");
    }

    /// <summary>
    /// Unit test to verify that the summary holds a message when the project ends before it starts, and only then: an
    /// end on the day it starts, or no end, passes.
    /// </summary>
    /// <param name="endsAfter">The days from the start to the end, or <see langword="null"/> for no end.</param>
    /// <param name="refused">Whether the summary should hold the message.</param>
    [TestMethod]
    [DataRow(-1, true, DisplayName = "Ends the day before it starts")]
    [DataRow(0, false, DisplayName = "Ends on the day it starts")]
    [DataRow(null, false, DisplayName = "No end yet")]
    public void OnPost_DaysGiven_RefusesOnlyAnEndBeforeTheStart(int? endsAfter, bool refused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        DateOnly? ends = endsAfter is int days ? FirstOfMarch.AddDays(days) : null;
        page.Input = CreateInput("Lantern Two", ends);
        MarkNameValid(page.ModelState, "Lantern Two");

        // Act (When)
        page.OnPost();
        ModelStateEntry? summary = page.ModelState[string.Empty];
        bool inSummary = summary is not null && summary.Errors.Count == 1
            && summary.Errors[0].ErrorMessage == IndexModel.EndsBeforeStartsMessage;

        // Assert (Then)
        Assert.AreEqual(
            refused,
            inSummary,
            "Only an end before the start should put the message in the summary.");
    }

    /// <summary>
    /// Unit test to verify that the summary takes the keyboard when it holds every error, since no invalid control
    /// takes it then, and leaves it to the first invalid control when there is one.
    /// </summary>
    /// <param name="kindMissing">Whether Kind was left empty too, as model binding would mark it.</param>
    /// <param name="focused">Whether the summary should take the keyboard.</param>
    [TestMethod]
    [DataRow(false, true, DisplayName = "The summary's error alone")]
    [DataRow(true, false, DisplayName = "An invalid control as well")]
    public void OnPost_EndsBeforeStarts_FocusesTheSummaryOnlyWhenNoControlIsInvalid(bool kindMissing, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput("Lantern Two", FirstOfMarch.AddDays(-7));
        MarkNameValid(page.ModelState, "Lantern Two");
        if (kindMissing)
        {
            page.ModelState.AddModelError("Input.Kind", "Choose a kind.");
        }

        // Act (When)
        page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, focused),
            (page.Response.StatusCode, page.SummaryFocused),
            "The summary should take the keyboard only when no control is invalid.");
    }

    /// <summary>
    /// Unit test to verify that a refused form sent without HTMX is answered with the whole page and 422.
    /// </summary>
    [TestMethod]
    public void OnPost_RefusedWithoutHtmx_AnswersTheWholePage()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input = CreateInput("Atlas", ends: null);
        MarkNameValid(page.ModelState, "Atlas");

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, true),
            (page.Response.StatusCode, result is PageResult),
            "Without HTMX the refused form should come back as the whole page.");
    }

    /// <summary>
    /// Unit test to verify that the name check answers with the Name field alone, marked when another project has the
    /// name, and gives no control the keyboard, which stays wherever the user is.
    /// </summary>
    /// <param name="name">The name typed.</param>
    /// <param name="taken">Whether the field should be marked as taken.</param>
    [TestMethod]
    [DataRow("Atlas", true, DisplayName = "Another project's name")]
    [DataRow("MEADOW", true, DisplayName = "Another project's name, in capitals")]
    [DataRow("Atlas Two", false, DisplayName = "A name nobody has")]
    public void OnPostCheckName_NameTyped_MarksItOnlyWhenTaken(string name, bool taken)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput(name, ends: null);
        MarkNameValid(page.ModelState, name);

        // Act (When)
        IActionResult result = page.OnPostCheckName();
        bool marked = page.ModelState.GetFieldValidationState("Input.Name") == ModelValidationState.Invalid;

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.NameFieldPartial, taken, false),
            ((result as PartialViewResult)?.ViewName, marked, DrawnControls.TakesFocus(page, "Input.Name")),
            "The check should answer with the Name field, marked only when taken, with no control focused.");
    }

    /// <summary>
    /// Unit test to verify that a name that failed the field's own rules keeps their message and is not looked up.
    /// </summary>
    [TestMethod]
    public void OnPostCheckName_NameFailsItsOwnRules_KeepsTheirMessageAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput(string.Empty, ends: null);
        page.ModelState.AddModelError("Input.Name", "Enter a name.");

        // Act (When)
        page.OnPostCheckName();
        ModelStateEntry? name = page.ModelState["Input.Name"];

        // Assert (Then)
        Assert.AreEqual(
            (1, "Enter a name."),
            (name?.Errors.Count, name?.Errors[0].ErrorMessage),
            "The field's own message should be the only one.");
    }

    /// <summary>
    /// Unit test to verify that the Name field posts to the page's own name check.
    /// </summary>
    [TestMethod]
    public void CheckNameAddress_Always_NamesThePagesCheckNameHandler()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        string? address = page.CheckNameAddress;

        // Assert (Then)
        Assert.AreEqual(
            "/Components/Field/Index?handler=CheckName",
            address,
            "The Name field should post to the page's CheckName handler.");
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
    /// Creates the form's values as the browser would post them: a client project that starts on 1 March 2027.
    /// </summary>
    /// <param name="name">The name typed.</param>
    /// <param name="ends">The day it ends, or <see langword="null"/> for none.</param>
    /// <returns>The form's values.</returns>
    private static FieldSampleInput CreateInput(string name, DateOnly? ends)
    {
        return new FieldSampleInput
        {
            Name = name,
            Kind = FieldSampleKind.Client,
            Starts = FirstOfMarch,
            Ends = ends,
        };
    }

    /// <summary>
    /// Creates the page as the framework would for one request: the headers HTMX 4 sends for that kind of request,
    /// TempData, a stand-in for routing, and what a partial needs to render.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Field/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
            Url = new StubUrlHelper(context),
        };
    }

    #endregion Private Methods
}
