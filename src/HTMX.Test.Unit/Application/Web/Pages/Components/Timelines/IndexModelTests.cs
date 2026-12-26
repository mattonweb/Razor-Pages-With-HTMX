namespace HTMX.Test.Unit.Application.Web.Pages.Components.Timelines;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Timelines;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Timeline page, whose
/// sample rolls back as a record's History tab does, the roll-backs kept in its address, answering HTMX with its card
/// and a toast and redirecting without it.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, and that the timeline is
    /// the sample after the roll-backs the address names, posting to that address.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public void OnGet_RollBacksInTheAddress_DrawsTheTimelineAfterThem(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet([2]);

        // Assert (Then)
        Assert.AreEqual(
            (focused, 4, "/components/timeline?handler=RollBack&back=2", "#sample-timeline"),
            (page.HeadingFocused, page.Timeline.Current.Value, page.Timeline.RollBackAction, page.Timeline.Target),
            "The timeline should be at version 4, posting to its own address, the heading focused only for HTMX.");
    }

    /// <summary>
    /// Unit test to verify that the activity log shows four events at first and never more than there are, and that
    /// Show more leads to the next ones, keeping the roll-backs.
    /// </summary>
    /// <param name="shown">How many events the query string asks for, or <see langword="null"/>.</param>
    /// <param name="expected">How many should show.</param>
    /// <param name="more">Where Show more should lead without HTMX.</param>
    [TestMethod]
    [DataRow(null, 4, "/components/timeline?back=2&shown=8#event-5", DisplayName = "None asked for")]
    [DataRow(8, 8, "/components/timeline?back=2&shown=12#event-9", DisplayName = "Eight")]
    [DataRow(99, 9, "/components/timeline?back=2&shown=13#event-10", DisplayName = "More than there are")]
    [DataRow(-1, 4, "/components/timeline?back=2&shown=8#event-5", DisplayName = "Fewer than none")]
    public void EventsShown_AsAskedFor_StaysWithinTheLog(int? shown, int expected, string more)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Shown = shown;

        // Act (When)
        page.OnGet([2]);

        // Assert (Then)
        Assert.AreEqual(
            (expected, more, (int?)null),
            (page.EventsShown, page.MoreAddress, page.FirstAdded),
            "The log should show what was asked for, within what it holds, and move no keyboard.");
    }

    /// <summary>
    /// Unit test to verify that Show more is answered with the log alone, the keyboard going to the first event it
    /// added, and that it asks for the next ones in turn.
    /// </summary>
    /// <param name="shown">How many events were asked for.</param>
    /// <param name="first">The first event added.</param>
    [TestMethod]
    [DataRow(8, 5, DisplayName = "The second four")]
    [DataRow(12, 9, DisplayName = "The last, fewer than four")]
    public void OnGetActivity_MoreEvents_FocusesTheFirstAdded(int shown, int first)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Shown = shown;

        // Act (When)
        IActionResult result = page.OnGetActivity(null);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ActivityExample, (int?)first),
            ((result as PartialViewResult)?.ViewName, page.FirstAdded),
            "The log should come back alone, its first added event taking the keyboard.");
    }

    /// <summary>
    /// Unit test to verify that the log's days are newest first, as their events are, and lose none.
    /// </summary>
    [TestMethod]
    public void ByDay_EveryEvent_ComesNewestFirst()
    {
        // Arrange (Given)
        const string Expected = "4:3,3:2,2:2,1:2";

        // Act (When)
        string days = string.Join(
            ",",
            ActivityLog.ByDay(ActivityLog.All.Count).Select(static day => $"{day.Key.Day}:{day.Count()}"));

        // Assert (Then)
        Assert.AreEqual(
            Expected,
            days,
            "Each day should hold its own events, the newest day first.");
    }

    /// <summary>
    /// Unit test to verify that a roll-back HTMX sends is answered with the sample's card at the new version, a toast
    /// with Undo, and the new address pushed, the keyboard going to the sample's heading.
    /// </summary>
    [TestMethod]
    public void OnPostRollBack_ByHtmx_AnswersTheCardAndAToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostRollBack(1, 4, [2]);
        string pushed = page.Response.Headers["HX-Push-Url"].ToString();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.RolledBackPartial, 5, "/components/timeline?back=2&back=1", true),
            ((result as PartialViewResult)?.ViewName, page.Timeline.Current.Value, pushed, page.SampleFocused),
            "HTMX should get the card at version 5, the new address pushed and the sample's heading focused.");
        Assert.AreEqual(
            "/components/timeline?handler=RollBack&back=2&back=1&to=4&version=5",
            page.Toast?.UndoAction,
            "Undo should roll back again, to version 4, from version 5.");
    }

    /// <summary>
    /// Unit test to verify that a roll-back sent without HTMX redirects to the new address, its toast waiting in
    /// TempData.
    /// </summary>
    [TestMethod]
    public void OnPostRollBack_WithoutHtmx_RedirectsToTheNewAddress()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        IActionResult result = page.OnPostRollBack(2, 3, null);

        // Assert (Then)
        Assert.AreEqual(
            ("/components/timeline?back=2", "Rolled back to version 2, as version 4. Only the address keeps it."),
            ((result as RedirectResult)?.Url, page.TempData["ToastMessage"]),
            "The post should redirect to the address that names the roll-back, the toast waiting.");
    }

    /// <summary>
    /// Unit test to verify that a roll-back the sample cannot make, or one from a version that is not the current one,
    /// is refused.
    /// </summary>
    /// <param name="to">The version to go back to.</param>
    /// <param name="version">The version the timeline showed as current.</param>
    [TestMethod]
    [DataRow(3, 3, DisplayName = "To the current version")]
    [DataRow(1, 2, DisplayName = "From a version that is not the current one")]
    public void OnPostRollBack_NotPossible_AnswersBadRequest(int to, int version)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostRollBack(to, version, null);

        // Assert (Then)
        Assert.IsInstanceOfType<BadRequestResult>(
            result,
            "A roll-back the sample cannot make should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with TempData and the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Timelines/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
