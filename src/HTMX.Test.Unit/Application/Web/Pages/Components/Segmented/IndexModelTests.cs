namespace HTMX.Test.Unit.Application.Web.Pages.Components.Segmented;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.Segmented;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Segmented control page,
/// whose sample list shows the view the query string names and answers HTMX with its card alone.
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
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnGet(null);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused),
            (result is PageResult, page.HeadingFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a view HTMX asked for from the sample list answers with the list's card alone, in that
    /// view, and moves no keyboard to the page's heading.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheSampleListAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet("archived");

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SampleListPartial, RecordStatus.Archived, false),
            ((result as PartialViewResult)?.ViewName, page.Status, page.HeadingFocused),
            "HTMX should get the sample list alone, in the view it asked for, with the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the sample list holds the projects in the view the query string names, in order of
    /// name, and the active ones when the view is missing or one the list does not have.
    /// </summary>
    /// <param name="status">The view, as sent.</param>
    /// <param name="expected">The rows' names, in order.</param>
    [TestMethod]
    [DataRow(null, "Atlas Compass Harbor Meadow", DisplayName = "No view, the active projects")]
    [DataRow("active", "Atlas Compass Harbor Meadow", DisplayName = "Active")]
    [DataRow("ARCHIVED", "Beacon Lantern", DisplayName = "Archived, in capitals")]
    [DataRow("all", "Atlas Beacon Compass Harbor Lantern Meadow", DisplayName = "All")]
    [DataRow("deleted", "Atlas Compass Harbor Meadow", DisplayName = "Unknown, the active projects")]
    public void OnGet_StatusGiven_ShowsThatViewsRows(string? status, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(status);
        string names = string.Join(" ", page.Rows.Select(static row => row.Name));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            names,
            "The rows should be the projects in the view asked for, in order of name.");
    }

    /// <summary>
    /// Unit test to verify that only the current view's segment says it is current.
    /// </summary>
    [TestMethod]
    public void AriaCurrent_ArchivedShown_MarksOnlyArchived()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet("archived");

        // Act (When)
        string active = page.AriaCurrent(RecordStatus.Active) ?? "none";
        string archived = page.AriaCurrent(RecordStatus.Archived) ?? "none";
        string all = page.AriaCurrent(RecordStatus.All) ?? "none";

        // Assert (Then)
        Assert.AreEqual(
            ("none", "page", "none"),
            (active, archived, all),
            "Only Archived's segment should say it is current.");
    }

    /// <summary>
    /// Unit test to verify that each segment counts the projects in its own view.
    /// </summary>
    /// <param name="view">The segment's view, by its name in <see cref="RecordStatus"/>.</param>
    /// <param name="expected">How many projects the view holds.</param>
    [TestMethod]
    [DataRow(nameof(RecordStatus.Active), 4, DisplayName = "Active")]
    [DataRow(nameof(RecordStatus.Archived), 2, DisplayName = "Archived")]
    [DataRow(nameof(RecordStatus.All), 6, DisplayName = "All")]
    public void CountIn_EachView_CountsItsProjects(string view, int expected)
    {
        // Arrange (Given)
        RecordStatus status = Enum.Parse<RecordStatus>(view);

        // Act (When)
        int count = IndexModel.CountIn(status);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            count,
            "The segment should count the projects in its own view.");
    }

    /// <summary>
    /// Unit test to verify that a segment's link names its view in the query string, and that the default view's link
    /// names none, so that the page has one address for it.
    /// </summary>
    [TestMethod]
    public void StatusRouteValues_EachView_NamesItUnlessDefault()
    {
        // Arrange (Given)
        RecordStatus[] views = [RecordStatus.Active, RecordStatus.Archived, RecordStatus.All];

        // Act (When)
        Dictionary<string, string>[] values = [.. views.Select(IndexModel.StatusRouteValues)];

        // Assert (Then)
        Assert.AreEqual(
            (0, "archived", "all"),
            (values[0].Count, values[1]["status"], values[2]["status"]),
            "Active's link should name no view, and the others should name theirs.");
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
            PageContext = PageRequests.Create(kind, "/Components/Segmented/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
