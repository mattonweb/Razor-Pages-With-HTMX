namespace HTMX.Test.Unit.Application.Web.Pages.Components.Alert;

using System;
using HTMX.Application.Web.Pages.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AlertPage = HTMX.Application.Web.Pages.Components.Alert.IndexModel;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AlertPage"/> class: the Alert page, which shows
/// the alert in each of its tones, and notices that mark themselves seen as they come into view, under an alert that
/// counts the new ones and whose buttons mark them all.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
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
        AlertPage page = CreatePage(new NoticeBoard(), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "Only a page that HTMX loaded should put the keyboard on its heading.");
    }

    /// <summary>
    /// Unit test to verify that the page shows every notice, and counts the new ones for the alert.
    /// </summary>
    [TestMethod]
    public void OnGet_OneNoticeSeen_CountsTheOthersAsNew()
    {
        // Arrange (Given)
        NoticeBoard board = new NoticeBoard();
        board.MarkSeen(10001);
        AlertPage page = CreatePage(board, HtmxRequest.None);

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (16, 15),
            (page.Notices.Length, page.NewNotices),
            "The page should show every notice, and count the one seen no longer.");
    }

    /// <summary>
    /// Unit test to verify that a notice HTMX marks seen as it comes into view is marked, and the answer, 204, has
    /// nothing to draw.
    /// </summary>
    [TestMethod]
    public void OnPostSeen_KnownNotice_MarksItAndAnswersNoContent()
    {
        // Arrange (Given)
        NoticeBoard board = new NoticeBoard();
        AlertPage page = CreatePage(board, HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostSeen(10003);

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status204NoContent, true),
            ((result as StatusCodeResult)?.StatusCode, board.All()[2].Seen),
            "The notice should be seen, with nothing to draw.");
    }

    /// <summary>
    /// Unit test to verify that a notice the board does not have answers 404.
    /// </summary>
    [TestMethod]
    public void OnPostSeen_UnknownNotice_AnswersNotFound()
    {
        // Arrange (Given)
        AlertPage page = CreatePage(new NoticeBoard(), HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostSeen(99);

        // Assert (Then)
        Assert.IsInstanceOfType<NotFoundResult>(
            result,
            "A notice the board does not have should answer 404.");
    }

    /// <summary>
    /// Unit test to verify that Mark all as seen marks every notice, and answers HTMX with the notices drawn again.
    /// </summary>
    [TestMethod]
    public void OnPostAllSeen_ByHtmx_AnswersTheNoticesAllSeen()
    {
        // Arrange (Given)
        AlertPage page = CreatePage(new NoticeBoard(), HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostAllSeen();

        // Assert (Then)
        Assert.AreEqual(
            ("_NoticesSample", 16, 0),
            ((result as PartialViewResult)?.ViewName, page.Notices.Length, page.NewNotices),
            "HTMX should get the notices alone, with none new.");
    }

    /// <summary>
    /// Unit test to verify that Mark all as seen, pressed without HTMX, marks every notice and redirects back to the
    /// page, at the notices, so that refreshing the page does not post again.
    /// </summary>
    [TestMethod]
    public void OnPostAllSeen_WithoutHtmx_RedirectsToTheNotices()
    {
        // Arrange (Given)
        NoticeBoard board = new NoticeBoard();
        AlertPage page = CreatePage(board, HtmxRequest.None);

        // Act (When)
        RedirectToPageResult? redirect = page.OnPostAllSeen() as RedirectToPageResult;

        // Assert (Then)
        Assert.AreEqual(
            ("notices", true),
            (redirect?.Fragment, Array.TrueForAll(board.All(), static notice => notice.Seen)),
            "Every notice should be seen, and the browser sent back to the notices.");
    }

    /// <summary>
    /// Unit test to verify that Mark all as new marks every notice new again, and the section HTMX gets counts them so.
    /// </summary>
    [TestMethod]
    public void OnPostAllNew_ByHtmx_CountsEveryNoticeNew()
    {
        // Arrange (Given)
        NoticeBoard board = new NoticeBoard();
        board.MarkAll(seen: true);
        AlertPage page = CreatePage(board, HtmxRequest.Partial);

        // Act (When)
        page.OnPostAllNew();

        // Assert (Then)
        Assert.AreEqual(
            16,
            page.NewNotices,
            "Every notice should be new.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="board">The notices.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static AlertPage CreatePage(NoticeBoard board, HtmxRequest kind)
    {
        return new AlertPage(board)
        {
            PageContext = PageRequests.Create(kind, "/Components/Alert/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
