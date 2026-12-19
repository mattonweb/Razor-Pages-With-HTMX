namespace HTMX.Test.Unit.Application.Web.Pages.Components.BulkBar;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.BulkBar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Bulk bar page, whose
/// sample's actions take the tasks checked, keep the result in its address, answer HTMX with its card and a toast and
/// redirect without it.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page shows the state its address names, its heading focused only when HTMX loaded
    /// the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_StateInTheAddress_ShowsIt(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnGet([10002], [10005]);
        string state = string.Join(" ", page.State.Done) + " | " + string.Join(" ", page.State.Archived);

        // Assert (Then)
        Assert.AreEqual(
            (true, "10002 | 10005", focused),
            (result is PageResult, state, page.HeadingFocused),
            "The whole page should show the state, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for the sample gets its card alone, the keyboard going to the sample's
    /// heading only when the empty grid's Start over sent the request, since that link is not in the card.
    /// </summary>
    /// <param name="source">The HX-Source header HTMX sent.</param>
    /// <param name="focused">Whether the sample's heading should take the focus.</param>
    [TestMethod]
    [DataRow("a#sample-start-over", true, DisplayName = "Start over")]
    [DataRow("a#toast-undo", false, DisplayName = "Anything else")]
    public void OnGet_PartialRequest_AnswersTheSampleAlone(string source, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Request.Headers["HX-Source"] = source;

        // Act (When)
        IActionResult result = page.OnGet(null, null);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SamplePartial, focused, false),
            ((result as PartialViewResult)?.ViewName, page.SampleFocused, page.HeadingFocused),
            "HTMX should get the sample alone, its heading focused only after Start over.");
    }

    /// <summary>
    /// Unit test to verify that an action HTMX sends is answered with the sample's card in the new state, a toast whose
    /// Undo takes the opposite action on the same tasks, and the new address pushed, the keyboard going to the sample's
    /// heading.
    /// </summary>
    [TestMethod]
    public void OnPostDone_ByHtmx_AnswersTheCardAndAToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostDone([10004, 10002], [10001], null);
        string pushed = page.Response.Headers["HX-Push-Url"].ToString();
        string undo = "/components/bulk-bar?handler=Reopen&done=10001&done=10002&done=10004&task=10002&task=10004";

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ActedPartial, "/components/bulk-bar?done=10001&done=10002&done=10004", true),
            ((result as PartialViewResult)?.ViewName, pushed, page.SampleFocused),
            "HTMX should get the card, the new address pushed and the sample's heading focused.");
        Assert.AreEqual(
            ("Marked 2 tasks done.", undo),
            (page.Toast?.Message, page.Toast?.UndoAction),
            "The toast should say what was done, and its Undo reopen the same tasks.");
    }

    /// <summary>
    /// Unit test to verify that an action sent without HTMX redirects to the new address, its toast waiting in
    /// TempData.
    /// </summary>
    [TestMethod]
    public void OnPostArchive_WithoutHtmx_RedirectsToTheNewAddress()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        IActionResult result = page.OnPostArchive([10003], null, null);

        // Assert (Then)
        Assert.AreEqual(
            ("/components/bulk-bar?archived=10003", "Archived 1 task."),
            ((result as RedirectResult)?.Url, page.TempData["ToastMessage"]),
            "The post should redirect to the address that names the archive, the toast waiting.");
    }

    /// <summary>
    /// Unit test to verify that each action's toast says what it did, and that its Undo takes the opposite action.
    /// </summary>
    /// <param name="action">The handler, by its action's name.</param>
    /// <param name="expected">The toast's message, then the handler its Undo posts to.</param>
    [TestMethod]
    [DataRow(nameof(BulkBarAction.Reopen), "Reopened 1 task. Done", DisplayName = "Reopen, undone by Done")]
    [DataRow(nameof(BulkBarAction.Restore), "Restored 1 task. Archive", DisplayName = "Restore, undone by Archive")]
    public void OnPost_EachAction_SaysWhatItDidAndUndoesIt(string action, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        int[] done = [10006];
        int[] archived = [10006];

        // Act (When)
        _ = action == nameof(BulkBarAction.Reopen)
            ? page.OnPostReopen([10006], done, [])
            : page.OnPostRestore([10006], done, archived);
        string undo = page.Toast?.UndoAction?.Split('&')[0].Split('=')[1] ?? string.Empty;

        // Assert (Then)
        Assert.AreEqual(
            expected,
            $"{page.Toast?.Message} {undo}",
            "The toast should say what was done, and its Undo take the opposite action.");
    }

    /// <summary>
    /// Unit test to verify that an action that can change none of the tasks sent, as from a page out of date or with
    /// none checked, is refused.
    /// </summary>
    /// <param name="sent">The ids sent, a space apart, or an empty string for none.</param>
    [TestMethod]
    [DataRow("", DisplayName = "None checked")]
    [DataRow("10002", DisplayName = "One already done")]
    [DataRow("99", DisplayName = "One that is no task")]
    public void OnPostDone_NothingToChange_AnswersBadRequest(string sent)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        int[] tasks = [.. sent.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)];

        // Act (When)
        IActionResult result = page.OnPostDone(tasks, [10002], null);

        // Assert (Then)
        Assert.IsInstanceOfType<BadRequestResult>(
            result,
            "An action with nothing to change should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs and TempData for a toast.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/BulkBar/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
