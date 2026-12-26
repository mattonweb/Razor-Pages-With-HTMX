namespace HTMX.Test.Unit.Application.Web.Pages.Components.Card;

using System;
using HTMX.Application.Web.Pages.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using IndexModel = HTMX.Application.Web.Pages.Components.Card.IndexModel;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Card page, which shows
/// the card and each of its parts, and ends with a card whose answer raises an event and a card that asks for itself
/// again when it hears it.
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
        IndexModel page = CreatePage(new NoteBoard(), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "Only a page that HTMX loaded should put the keyboard on its heading.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for part of the page, as the notes' card does when it hears the event,
    /// gets that card alone, with the notes, and the browser on its own gets the whole page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="cardAlone">Whether the answer should be the notes' card alone.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), true, DisplayName = "The notes' card asking for itself")]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "The browser on its own")]
    public void OnGet_EachKindOfRequest_AnswersTheNotesCardOrThePage(string kind, bool cardAlone)
    {
        // Arrange (Given)
        NoteBoard board = new NoteBoard();
        board.Write("A note.");
        IndexModel page = CreatePage(board, Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (cardAlone ? "_NotesCard" : null, !cardAlone, 1),
            ((result as PartialViewResult)?.ViewName, result is PageResult, page.Notes.Length),
            "The notes' card should get itself alone, and the browser the page, with the notes.");
    }

    /// <summary>
    /// Unit test to verify that the order's current tab is the one the address names, or the first, and that its
    /// address names it.
    /// </summary>
    /// <param name="name">The tab, as the query string names it, or <see langword="null"/>.</param>
    /// <param name="expected">The name of the tab that should be current.</param>
    [TestMethod]
    [DataRow(null, "delivery", DisplayName = "None named")]
    [DataRow("ITEMS", "items", DisplayName = "One named, in capitals")]
    [DataRow("history", "delivery", DisplayName = "No such tab")]
    public void CurrentTab_AName_IsTheOneShown(string? name, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new NoteBoard(), HtmxRequest.None);

        // Act (When)
        page.TabName = name;

        // Assert (Then)
        Assert.AreEqual(
            (expected, $"/Components/Card/Index?tab={expected}"),
            (page.CurrentTab.Name, page.TabAddress(page.CurrentTab)),
            "The tab named should be the current one, at an address that names it.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for a tab gets the order's card alone, varying by the request type, rather
    /// than the notes' card, which asks for the same page with no tab.
    /// </summary>
    [TestMethod]
    public void OnGet_TabAskedForByHtmx_AnswersTheOrdersCard()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new NoteBoard(), HtmxRequest.Partial);
        page.TabName = "items";

        // Act (When)
        IActionResult result = page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.TabsExample, "HX-Request-Type"),
            ((result as PartialViewResult)?.ViewName, page.Response.Headers.Vary.ToString()),
            "HTMX should get the order's card alone.");
    }

    /// <summary>
    /// Unit test to verify that a note written with HTMX is on the board, and the answer is the note's card, empty
    /// again, its field taking the keyboard, with HX-Trigger naming the event the notes' card listens for.
    /// </summary>
    [TestMethod]
    public void OnPost_WrittenByHtmx_AnswersTheNoteCardAndRaisesTheEvent()
    {
        // Arrange (Given)
        NoteBoard board = new NoteBoard();
        IndexModel page = CreatePage(board, HtmxRequest.Partial);
        page.Input = new NoteInput { Text = "Call the depot about Thursday." };

        // Act (When)
        IActionResult result = page.OnPost();
        IHeaderDictionary headers = page.Response.Headers;

        // Assert (Then)
        string trigger = headers["HX-Trigger"].ToString();
        Assert.AreEqual(
            ("_NoteCard", "notes-changed", string.Empty, true, 1),
            ((result as PartialViewResult)?.ViewName, trigger, page.Input.Text, page.TextFocused, board.Newest().Length),
            "The note should be written, and the empty card answered with the event.");
    }

    /// <summary>
    /// Unit test to verify that a note written without HTMX is redirected back to the page, at the note's card, since
    /// the cards end a long page, and raises no event.
    /// </summary>
    [TestMethod]
    public void OnPost_WrittenWithoutHtmx_RedirectsToTheNoteCard()
    {
        // Arrange (Given)
        NoteBoard board = new NoteBoard();
        IndexModel page = CreatePage(board, HtmxRequest.None);
        page.Input = new NoteInput { Text = "Call the depot about Thursday." };

        // Act (When)
        IActionResult result = page.OnPost();
        RedirectToPageResult? redirect = result as RedirectToPageResult;

        // Assert (Then)
        Assert.AreEqual(
            ("note-card", false, 1),
            (redirect?.Fragment, page.Response.Headers.ContainsKey("HX-Trigger"), board.Newest().Length),
            "The note should be written, and the browser sent back to the note's card.");
    }

    /// <summary>
    /// Unit test to verify that a refused note answers 422 with the note's card and raises nothing, since nothing
    /// changed.
    /// </summary>
    [TestMethod]
    public void OnPost_Refused_RaisesNothing()
    {
        // Arrange (Given)
        NoteBoard board = new NoteBoard();
        IndexModel page = CreatePage(board, HtmxRequest.Partial);
        page.ModelState.AddModelError("Input.Text", "Write a note.");

        // Act (When)
        IActionResult result = page.OnPost();
        IHeaderDictionary headers = page.Response.Headers;
        string? view = (result as PartialViewResult)?.ViewName;

        // Assert (Then)
        Assert.AreEqual(
            ("_NoteCard", StatusCodes.Status422UnprocessableEntity, false, 0),
            (view, page.Response.StatusCode, headers.ContainsKey("HX-Trigger"), board.Newest().Length),
            "A refused note should get 422 with its card, write nothing and raise no event.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request: the headers HTMX 4 sends for that kind of request, and
    /// what a partial needs to render.
    /// </summary>
    /// <param name="board">The notes.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(NoteBoard board, HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Card/Index");
        return new IndexModel(board)
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            Url = new StubUrlHelper(context),
        };
    }

    #endregion Private Methods
}
