namespace HTMX.Test.Unit.Application.Web.Pages.Components.Swap;

using System;
using HTMX.Application.Web.Pages.Components.Swap;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Swap page, whose star
/// buttons post the state they turn a session to, answered with the button's form for HTMX and with a redirect to the
/// session otherwise.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page shows every session, its heading focused only when HTMX loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public void OnGet_AnyRequest_ShowsEverySession(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind), new SwapSessions());

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (4, focused),
            (page.Sessions.Count, page.HeadingFocused),
            "Every session should be shown, the heading focused only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that a star sent by HTMX is kept, and answered with the button's form in its new state.
    /// </summary>
    [TestMethod]
    public void OnPost_HtmxRequest_AnswersTheFormStarred()
    {
        // Arrange (Given)
        SwapSessions sessions = new SwapSessions();
        IndexModel page = CreatePage(HtmxRequest.Partial, sessions);

        // Act (When)
        PartialViewResult? partial = page.OnPost(10002, starred: true) as PartialViewResult;
        SwapSession? answered = partial?.Model as SwapSession;

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.StarPartial, 10002, true, true),
            (partial?.ViewName, answered?.Id, answered?.Starred, sessions.All()[1].Starred),
            "HTMX should get the form for the session, starred, and the board keep the star.");
    }

    /// <summary>
    /// Unit test to verify that a star sent without HTMX is kept and redirected back to the page, at the session's
    /// button, so that refreshing the page sends nothing again.
    /// </summary>
    [TestMethod]
    public void OnPost_WithoutHtmx_RedirectsToTheSession()
    {
        // Arrange (Given)
        SwapSessions sessions = new SwapSessions();
        IndexModel page = CreatePage(HtmxRequest.None, sessions);

        // Act (When)
        RedirectToPageResult? redirect = page.OnPost(10001, starred: false) as RedirectToPageResult;

        // Assert (Then)
        Assert.AreEqual(
            ("star-10001", false),
            (redirect?.Fragment, sessions.All()[0].Starred),
            "The post should redirect to the session's button, the star taken away.");
    }

    /// <summary>
    /// Unit test to verify that a star for a session there is not is not found.
    /// </summary>
    [TestMethod]
    public void OnPost_UnknownSession_ReturnsNotFound()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial, new SwapSessions());

        // Act (When)
        IActionResult result = page.OnPost(99, starred: true);

        // Assert (Then)
        Assert.IsInstanceOfType<NotFoundResult>(
            result,
            "A session there is not should not be found.");
    }

    /// <summary>
    /// Unit test to verify that following the workshop is kept, and answered with the example for HTMX and with a
    /// redirect to its button otherwise.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="view">The view answered with, or <see langword="null"/> for a redirect.</param>
    /// <param name="fragment">The element redirected to, or <see langword="null"/> for a view.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), IndexModel.WordsExample, null, DisplayName = "Sent by HTMX")]
    [DataRow(nameof(HtmxRequest.None), null, "follow-workshop", DisplayName = "Sent by the browser")]
    public void OnPostFollow_AnyRequest_KeepsItAndAnswers(string kind, string? view, string? fragment)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind), new SwapSessions());

        // Act (When)
        IActionResult result = page.OnPostFollow(following: true);

        // Assert (Then)
        Assert.AreEqual(
            (true, view, fragment),
            (page.Following, (result as PartialViewResult)?.ViewName, (result as RedirectToPageResult)?.Fragment),
            "The workshop should be followed, and the answer be the example or a redirect to it.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="sessions">The board the stars are kept on.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind, SwapSessions sessions)
    {
        return new IndexModel(sessions)
        {
            PageContext = PageRequests.Create(kind, "/Components/Swap/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
