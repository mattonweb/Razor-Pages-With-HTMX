namespace HTMX.Test.Unit.Application.Web.Pages.Components.Diffs;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Diffs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Diff page, whose sample
/// shows what changed between the two versions the query string names, and answers HTMX with its card alone.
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
        IActionResult result = page.OnGet(null, null);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused),
            (result is PageResult, page.HeadingFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that versions HTMX asked for from the sample answer with its card alone, comparing them,
    /// and move no keyboard to the page's heading.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheSampleAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(1, 2);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SamplePartial, 1, 2, false),
            ((result as PartialViewResult)?.ViewName, page.From, page.To, page.HeadingFocused),
            "HTMX should get the sample alone, comparing the versions sent, and the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the versions compared are those the query string names, or, for one it does not name
    /// or a number that names no version, the version before the newest and the newest.
    /// </summary>
    /// <param name="from">The version sent as before, or a negative number for none.</param>
    /// <param name="to">The version sent as after, or a negative number for none.</param>
    /// <param name="expected">The versions compared, such as "3 to 4".</param>
    [TestMethod]
    [DataRow(-1, -1, "3 to 4", DisplayName = "None, the newest change")]
    [DataRow(1, 4, "1 to 4", DisplayName = "Two versions")]
    [DataRow(4, 2, "4 to 2", DisplayName = "Newest first")]
    [DataRow(0, 7, "3 to 4", DisplayName = "Numbers that name no version, passed over")]
    public void OnGet_VersionsGiven_ComparesTheKnownOnes(int from, int to, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        int? before = from < 0 ? null : from;
        int? after = to < 0 ? null : to;

        // Act (When)
        page.OnGet(before, after);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            $"{page.From} to {page.To}",
            "The versions compared should be those sent, or the newest change.");
    }

    /// <summary>
    /// Unit test to verify that the diff is headed by the versions' names, the newest called current, and captioned by
    /// what it compares, and lists the fields that changed between them.
    /// </summary>
    [TestMethod]
    public void OnGet_FirstAndNewest_DrawsTheirDiff()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(1, 4);
        string fields = string.Join(" ", page.Diff.Changes.Select(static change => change.Field));

        // Assert (Then)
        Assert.AreEqual(
            ("What changed from version 1 to version 4", "Version 1", "Version 4 (current)", "Email Role Site"),
            (page.Diff.Caption, page.Diff.BeforeHeading, page.Diff.AfterHeading, fields),
            "The diff should be captioned and headed by the two versions, over the fields that changed.");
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
            PageContext = PageRequests.Create(kind, "/Components/Diffs/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
