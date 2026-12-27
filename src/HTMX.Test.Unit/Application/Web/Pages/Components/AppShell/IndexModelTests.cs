namespace HTMX.Test.Unit.Application.Web.Pages.Components.AppShell;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.AppShell;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NoticeBoard = HTMX.Application.Web.Pages.Components.NoticeBoard;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the App shell page, whose
/// heading takes the focus only when HTMX loaded it, whose sample header counts and marks the board's notices, and
/// whose sample user menu signs nobody out.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus only when HTMX loaded the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_AnyRequest_FocusesTheHeadingOnlyForHtmx(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind), new NoticeBoard());

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the sample header lists the first four notices and counts every new one, listed or not.
    /// </summary>
    [TestMethod]
    public void OnGet_ANoticeSeen_CountsTheRest()
    {
        // Arrange (Given)
        NoticeBoard board = new NoticeBoard();
        board.MarkSeen(10001);
        IndexModel page = CreatePage(HtmxRequest.None, board);

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (4, 1, 15),
            (page.Notices.Length, page.Notices.Count(static notice => notice.Seen), page.NewNotices),
            "The header should list four notices, one of them seen, and count the fifteen that are new.");
    }

    /// <summary>
    /// Unit test to verify that marking the notices answers HTMX with the sample header alone, its count what is left.
    /// </summary>
    /// <param name="seen">Whether the notices are marked seen, or new again.</param>
    /// <param name="left">How many should be new after it.</param>
    [TestMethod]
    [DataRow(true, 0, DisplayName = "Marked seen")]
    [DataRow(false, 16, DisplayName = "Marked new")]
    public void OnPostNotices_ByHtmx_AnswersTheHeaderAlone(bool seen, int left)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial, new NoticeBoard());

        // Act (When)
        IActionResult result = page.OnPostNotices(seen);

        // Assert (Then)
        Assert.AreEqual(
            ("_NoticesExample", left),
            ((result as PartialViewResult)?.ViewName, page.NewNotices),
            "HTMX should get the header alone, counting what is still new.");
    }

    /// <summary>
    /// Unit test to verify that marking the notices without HTMX redirects back to the sample header.
    /// </summary>
    [TestMethod]
    public void OnPostNotices_WithoutHtmx_RedirectsToTheHeader()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None, new NoticeBoard());

        // Act (When)
        IActionResult result = page.OnPostNotices(seen: true);

        // Assert (Then)
        Assert.AreEqual(
            IndexModel.NoticesFragment,
            (result as RedirectToPageResult)?.Fragment,
            "The redirect should land on the sample header.");
    }

    /// <summary>
    /// Unit test to verify that the sample's Sign out answers HTMX with the menu's header, its button focused, and a
    /// toast, and otherwise redirects.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="partial">Whether a partial should answer it, rather than a redirect.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), true, DisplayName = "By HTMX")]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Without HTMX")]
    public void OnPostSignOut_AnyRequest_SaysNobodyIsSignedOut(string kind, bool partial)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind), new NoticeBoard());

        // Act (When)
        IActionResult result = page.OnPostSignOut();

        // Assert (Then)
        Assert.AreEqual(
            (partial, !partial, partial, partial),
            (result is PartialViewResult, result is RedirectToPageResult, page.UserFocused, page.Toast is not null),
            "HTMX should get the header and the toast; any other request, a redirect.");
    }

    /// <summary>
    /// Unit test to verify that the page needs its board.
    /// </summary>
    [TestMethod]
    public void Constructor_NoBoard_ThrowsArgumentNullException()
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            _ = new IndexModel(null!);
        }
        catch (ArgumentNullException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A page with no board should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request, with TempData and what a partial needs to render.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="board">The notices.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(HtmxRequest kind, NoticeBoard board)
    {
        PageContext context = PageRequests.Create(kind, "/Components/AppShell/Index");
        return new IndexModel(board)
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
