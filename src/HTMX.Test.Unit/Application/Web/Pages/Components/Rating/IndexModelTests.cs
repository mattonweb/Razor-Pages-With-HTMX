namespace HTMX.Test.Unit.Application.Web.Pages.Components.Rating;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Rating;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Rating page, whose form
/// records a score, answering HTMX with the form and a toast and redirecting without it, and refuses a missing one
/// with 422. Model binding does not run here, so a test that needs a score refused adds the error binding would have.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a score is said in words, as its radio is named.
    /// </summary>
    [TestMethod]
    public void Words_AScore_SaysItOutOfFive()
    {
        // Arrange (Given)
        const int score = 4;

        // Act (When)
        string words = IndexModel.Words(score);

        // Assert (Then)
        Assert.AreEqual(
            "4 out of 5",
            words,
            "A score should be said out of five.");
    }

    /// <summary>
    /// Unit test to verify that the page shows the score and the toast a form sent without HTMX left.
    /// </summary>
    [TestMethod]
    public void OnGet_AfterARedirect_ShowsTheScoreAndTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.TempData["RatingScore"] = 3;
        page.TempData["ToastMessage"] = "Recorded 3 out of 5. Nothing was saved.";

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (3, "Recorded 3 out of 5. Nothing was saved.", false),
            (page.Input.Score, page.Toast?.Message, page.HeadingFocused),
            "The page should show the score and the toast left for it, its heading unfocused.");
    }

    /// <summary>
    /// Unit test to verify that a score sent by HTMX gets the form and a toast, keeping the score.
    /// </summary>
    [TestMethod]
    public void OnPost_ScoreByHtmx_AnswersTheFormAndAToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input.Score = 4;

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ReceivedPartial, "Recorded 4 out of 5. Nothing was saved.", 4, false),
            ((result as PartialViewResult)?.ViewName, page.Toast?.Message, page.Input.Score, page.ScoreFocused),
            "HTMX should get the form, its score kept, and the toast.");
    }

    /// <summary>
    /// Unit test to verify that a score sent without HTMX is redirected back to the page, with the score and the toast
    /// left in TempData for it, so that refreshing the page does not post the form again.
    /// </summary>
    [TestMethod]
    public void OnPost_ScoreWithoutHtmx_RedirectsWithTheScoreAndTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input.Score = 2;

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (true, 2, "Recorded 2 out of 5. Nothing was saved."),
            (result is RedirectToPageResult, page.TempData["RatingScore"], page.TempData["ToastMessage"]),
            "The form should redirect, leaving the score and the toast in TempData.");
    }

    /// <summary>
    /// Unit test to verify that a form sent with no score, or one binding refused, answers 422 with the form, its first
    /// star taking the keyboard.
    /// </summary>
    /// <param name="refused">Whether binding refused the score, rather than none being sent.</param>
    [TestMethod]
    [DataRow(false, DisplayName = "No score")]
    [DataRow(true, DisplayName = "A score out of range")]
    public void OnPost_NoValidScore_Answers422(bool refused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        if (refused)
        {
            page.Input.Score = 9;
            page.ModelState.AddModelError("Input.Score", "Choose from one to five stars.");
        }

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.FormPartial, StatusCodes.Status422UnprocessableEntity, true, null),
            ((result as PartialViewResult)?.ViewName, page.Response.StatusCode, page.ScoreFocused, page.Toast),
            "The form should come back with 422, its first star focused, and no toast.");
        Assert.AreEqual(
            1,
            page.ModelState["Input.Score"]?.Errors.Count,
            "The score should carry one message, whether binding refused it or none was sent.");
    }

    /// <summary>
    /// Unit test to verify that Clear rating takes back the score sent with it: HTMX gets the form with no star chosen,
    /// the first taking the keyboard, and the toast.
    /// </summary>
    [TestMethod]
    public void OnPost_ClearByHtmx_AnswersTheFormWithNoStarChosen()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input.Score = 4;
        page.Clear = true;

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ReceivedPartial, "Rating cleared. Nothing was saved.", null, true),
            ((result as PartialViewResult)?.ViewName, page.Toast?.Message, page.Input.Score, page.ScoreFocused),
            "HTMX should get the form with no star chosen, its first star focused, and the toast.");
    }

    /// <summary>
    /// Unit test to verify that Clear rating sent without HTMX redirects, leaving the toast and no score.
    /// </summary>
    [TestMethod]
    public void OnPost_ClearWithoutHtmx_RedirectsWithNoScore()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input.Score = 4;
        page.Clear = true;

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (true, null, "Rating cleared. Nothing was saved."),
            (result is RedirectToPageResult, page.TempData["RatingScore"], page.TempData["ToastMessage"]),
            "The form should redirect, leaving the toast and no score.");
    }

    /// <summary>
    /// Unit test to verify that a score shown is drawn to the nearest half star.
    /// </summary>
    /// <param name="score">The score.</param>
    /// <param name="expected">The part each of the five stars should be.</param>
    [TestMethod]
    [DataRow(0.0, "off off off off off", DisplayName = "None")]
    [DataRow(3.2, "on on on off off", DisplayName = "Just past a whole star")]
    [DataRow(3.25, "on on on half off", DisplayName = "Halfway to the half")]
    [DataRow(3.6, "on on on half off", DisplayName = "Near the half")]
    [DataRow(3.75, "on on on on off", DisplayName = "Halfway to the next")]
    [DataRow(5.0, "on on on on on", DisplayName = "All")]
    public void PartOf_AScore_DrawsTheNearestHalfStar(double score, string expected)
    {
        // Act (When)
        string stars = string.Join(' ', Enumerable.Range(1, 5).Select(star => IndexModel.PartOf(score, star)));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            stars,
            "The stars should show the score to the nearest half.");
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
        PageContext context = PageRequests.Create(kind, "/Components/Rating/Index");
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
