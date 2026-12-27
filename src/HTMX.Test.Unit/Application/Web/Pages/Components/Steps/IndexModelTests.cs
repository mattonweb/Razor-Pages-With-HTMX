namespace HTMX.Test.Unit.Application.Web.Pages.Components.Steps;

using System;
using HTMX.Application.Web.Pages.Components.Steps;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Steps page, whose sample
/// form moves back a step, on to the next, back to the step to fix, or, from the last, to the start again with a toast.
/// Model binding does not run here, so a test that needs a value refused adds the error binding would have added.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page shows the form at its first step, its heading focused only when HTMX loaded
    /// it and the step's heading left alone.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the page's heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public void OnGet_AnyRequest_ShowsTheFirstStep(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.NameStep, focused, false),
            (page.Input.Step, page.HeadingFocused, page.StepFocused),
            "The form should start at its first step, the page's heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that each step is named by where the form is: done before it, current at it, and next
    /// after it.
    /// </summary>
    /// <param name="number">The step asked about.</param>
    /// <param name="state">What it should be named.</param>
    [TestMethod]
    [DataRow(1, "done", DisplayName = "A step before the form's")]
    [DataRow(2, "current", DisplayName = "The form's own step")]
    [DataRow(3, "next", DisplayName = "A step after the form's")]
    public void StateOf_AStep_NamesItByWhereTheFormIs(int number, string state)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input.Step = IndexModel.RegionStep;

        // Act (When)
        string named = page.StateOf(number);

        // Assert (Then)
        Assert.AreEqual(
            state,
            named,
            $"Step {number} should be {state} while the form is at step 2.");
    }

    /// <summary>
    /// Unit test to verify that a first step whose name passed moves on to the second, its heading taking the
    /// keyboard, though the region, which is not asked for yet, is empty.
    /// </summary>
    [TestMethod]
    public void OnPost_NamePassesByHtmx_MovesToTheRegion()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input.Name = "Harbor Lane";
        page.ModelState.AddModelError("Input.Region", "Choose a region.");

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.FormPartial, IndexModel.RegionStep, true, StatusCodes.Status200OK),
            ((result as PartialViewResult)?.ViewName, page.Input.Step, page.StepFocused, page.Response.StatusCode),
            "HTMX should get the form at its second step, with the step's heading focused.");
    }

    /// <summary>
    /// Unit test to verify that a step sent with an earlier step's value refused goes back to that step with 422,
    /// leaving the keyboard to its invalid field.
    /// </summary>
    [TestMethod]
    public void OnPost_NameRefusedAtTheReview_GoesBackToTheNameWith422()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input.Step = IndexModel.ReviewStep;
        page.Input.Region = StepsSampleRegion.Europe;
        page.ModelState.AddModelError("Input.Name", "Enter a name for the workspace.");

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.FormPartial, IndexModel.NameStep, false, StatusCodes.Status422UnprocessableEntity),
            ((result as PartialViewResult)?.ViewName, page.Input.Step, page.StepFocused, page.Response.StatusCode),
            "The form should go back to the name with 422, and leave the keyboard to the invalid field.");
    }

    /// <summary>
    /// Unit test to verify that a finished step's button moves the form back to it, keeping no message, and that no
    /// button moves the form past where it was.
    /// </summary>
    /// <param name="returnTo">The step the button names.</param>
    /// <param name="shown">The step the form should show.</param>
    [TestMethod]
    [DataRow(1, 1, DisplayName = "To the first step")]
    [DataRow(2, 2, DisplayName = "To the second step")]
    [DataRow(9, 3, DisplayName = "To a step the form has not reached")]
    [DataRow(0, 1, DisplayName = "To a step before the first")]
    public void OnPost_AFinishedStep_MovesBackToIt(int returnTo, int shown)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input.Step = IndexModel.ReviewStep;
        page.ReturnTo = returnTo;
        page.ModelState.AddModelError("Input.Region", "Choose a region.");

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.FormPartial, shown, true, true),
            ((result as PartialViewResult)?.ViewName, page.Input.Step, page.StepFocused, page.ModelState.IsValid),
            "The form should show the finished step, its heading focused, with no message.");
    }

    /// <summary>
    /// Unit test to verify that Back moves the form back a step, keeping no message, and never before the first.
    /// </summary>
    /// <param name="from">The step Back was pressed at.</param>
    /// <param name="to">The step the form should move to.</param>
    [TestMethod]
    [DataRow(3, 2, DisplayName = "From the review")]
    [DataRow(2, 1, DisplayName = "From the region")]
    [DataRow(1, 1, DisplayName = "From the first step, which has no Back")]
    public void OnPost_Back_MovesBackAStep(int from, int to)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input.Step = from;
        page.Move = IndexModel.BackMove;
        page.ModelState.AddModelError("Input.Region", "Choose a region.");

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.FormPartial, to, true, true),
            ((result as PartialViewResult)?.ViewName, page.Input.Step, page.StepFocused, page.ModelState.IsValid),
            "Back should move the form back a step, with its heading focused and no message kept.");
    }

    /// <summary>
    /// Unit test to verify that a form that passed its last step by HTMX starts again, its first step's heading taking
    /// the keyboard, with a toast that says nothing was saved.
    /// </summary>
    [TestMethod]
    public void OnPost_ReviewPassesByHtmx_StartsAgainWithAToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = new StepsSampleInput
        {
            Step = IndexModel.ReviewStep,
            Name = " Harbor Lane ",
            Region = StepsSampleRegion.Europe,
        };

        // Act (When)
        IActionResult result = page.OnPost();
        string? partial = (result as PartialViewResult)?.ViewName;

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ReceivedPartial, "Harbor Lane in Europe passed every step. Nothing was saved."),
            (partial, page.Toast?.Message),
            "HTMX should get the received answer, with the toast.");
        Assert.AreEqual(
            (IndexModel.NameStep, string.Empty, true),
            (page.Input.Step, page.Input.Name, page.StepFocused),
            "The form should be at its first step again, empty, its heading focused.");
    }

    /// <summary>
    /// Unit test to verify that a form that passed its last step without HTMX is redirected back to the page, with
    /// the toast left in TempData for it, so that refreshing the page does not post the form again.
    /// </summary>
    [TestMethod]
    public void OnPost_ReviewPassesWithoutHtmx_RedirectsWithTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input = new StepsSampleInput
        {
            Step = IndexModel.ReviewStep,
            Name = "Harbor Lane",
            Region = StepsSampleRegion.Africa,
        };

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (true, "Harbor Lane in Africa passed every step. Nothing was saved."),
            (result is RedirectToPageResult, page.TempData["ToastMessage"]),
            "The form should redirect, leaving the toast in TempData.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with what a partial answer and TempData need.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Steps/Index");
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
