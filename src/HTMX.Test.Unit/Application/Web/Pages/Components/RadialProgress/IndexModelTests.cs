namespace HTMX.Test.Unit.Application.Web.Pages.Components.RadialProgress;

using System;
using System.Collections.Generic;
using HTMX.Application.Web.Pages.Components.RadialProgress;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Radial progress page,
/// whose checklist marks done the tasks its query string names, says how much is done, and answers HTMX with the card
/// alone.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page marks done the tasks its query string names, ignoring numbers it does not
    /// know and repeats, keeps them in the checklist's order, and says how much is done.
    /// </summary>
    /// <param name="done">The query string's value, or <see langword="null"/>.</param>
    /// <param name="kept">The numbers done, as the page keeps them.</param>
    /// <param name="percent">The percentage the ring should show.</param>
    /// <param name="words">What the ring says in words.</param>
    [TestMethod]
    [DataRow(null, "", 0, "0 of 5 tasks done", DisplayName = "Nothing done")]
    [DataRow("10003,10001", "10001,10003", 40, "2 of 5 tasks done", DisplayName = "Two done, in the list's order")]
    [DataRow("10002,x,99,10002", "10002", 20, "1 of 5 tasks done", DisplayName = "Unknown and repeated ignored")]
    [DataRow(
        "10001,10002,10003,10004,10005",
        "10001,10002,10003,10004,10005",
        100,
        "5 of 5 tasks done",
        DisplayName = "All done")]
    public void OnGet_TasksDone_SaysHowMuchIsDone(string? done, string kept, int percent, string words)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(done);

        // Assert (Then)
        Assert.AreEqual(
            (kept, percent, words),
            (string.Join(",", page.Done), page.Percent, page.DoneText),
            "The page should mark done the tasks named, in the list's order, and say how much is done.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for the card gets it alone, with the heading left where it is.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheCard()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet("10001");
        string vary = page.Response.Headers.Vary.ToString();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ChecklistPartial, "HX-Request-Type", false),
            ((result as PartialViewResult)?.ViewName, vary, page.HeadingFocused),
            "HTMX should get the card alone, varying by the request type, with the heading not focused.");
    }

    /// <summary>
    /// Unit test to verify that the page loaded whole gets the whole page, its heading focused only when HTMX loaded
    /// it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_WholePageRequest_AnswersThePage(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnGet("10002");

        // Assert (Then)
        Assert.AreEqual(
            (true, focused),
            (result is PageResult, page.HeadingFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a task's link marks it the other way, keeping the others as they are, in the
    /// checklist's order, and leaves the query string empty when nothing is done.
    /// </summary>
    /// <param name="done">The tasks done now.</param>
    /// <param name="index">The place in the checklist of the task whose link is pressed.</param>
    /// <param name="next">The tasks done after, or an empty string for none.</param>
    [TestMethod]
    [DataRow("10001,10003", 1, "10001,10002,10003", DisplayName = "Marked done, in its place")]
    [DataRow("10001,10003", 0, "10003", DisplayName = "Marked not done")]
    [DataRow("10001", 0, "", DisplayName = "The last marked not done, no query string")]
    public void ToggleRouteValues_ATask_MarksItTheOtherWay(string done, int index, string next)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet(done);
        RadialTask task = RadialTasks.All[index];

        // Act (When)
        Dictionary<string, string> values = page.ToggleRouteValues(task);

        // Assert (Then)
        Assert.AreEqual(
            (next, next.Length == 0 ? 0 : 1),
            (values.GetValueOrDefault(IndexModel.DoneKey, string.Empty), values.Count),
            "The link should mark its task the other way and keep the others.");
    }

    /// <summary>
    /// Unit test to verify that a task's link is named by the task's number, so that it keeps its id when the card is
    /// drawn again.
    /// </summary>
    [TestMethod]
    public void ToggleId_ATask_NamesItsLink()
    {
        // Arrange (Given)
        RadialTask task = RadialTasks.All[0];

        // Act (When)
        string id = IndexModel.ToggleId(task);

        // Assert (Then)
        Assert.AreEqual(
            "task-10001",
            id,
            "The link should be named by its task's number.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        return new IndexModel
        {
            PageContext = PageRequests.Create(kind, "/Components/RadialProgress/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
