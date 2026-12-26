namespace HTMX.Test.Unit.Application.Web.Pages.Components.Tree;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Tree;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the folders its address
/// opens, what a folder is answered with as it opens, and what was checked.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the folders named in the address are drawn open, and that the heading takes the keyboard
    /// only when a boosted link loaded the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public void OnGet_FoldersInTheAddress_OpensThem(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind), "?open=10001");

        // Act (When)
        page.OnGet([10001]);

        // Assert (Then)
        Assert.AreEqual(
            (focused, "10001", false),
            (page.HeadingFocused, string.Join(',', page.Folders.Open), page.IsShared),
            "The folder named should be open, with nothing shared.");
    }

    /// <summary>
    /// Unit test to verify that a folder that opens is answered with what is in it, and anything else with 404.
    /// </summary>
    /// <param name="id">The id asked for.</param>
    /// <param name="names">What should be in the answer, or <see langword="null"/> for 404.</param>
    [TestMethod]
    [DataRow(10008L, "Invitation.docx, Reminder.docx", DisplayName = "A folder")]
    [DataRow(10003L, null, DisplayName = "A file")]
    [DataRow(1L, null, DisplayName = "Nothing")]
    public void OnGetFolder_AnId_AnswersWhatIsInIt(long id, string? names)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial, string.Empty);

        // Act (When)
        IActionResult result = page.OnGetFolder(id);
        TreeLevel? level = (result as PartialViewResult)?.Model as TreeLevel;

        // Assert (Then)
        Assert.AreEqual(
            (names, names is null),
            (level is null ? null : string.Join(", ", level.Nodes.Select(static node => node.Name)), result is NotFoundResult),
            "A folder should be answered with its own level alone.");
    }

    /// <summary>
    /// Unit test to verify that only files count as shared, for HTMX as a line and without it on the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="partial">The partial view expected, or <see langword="null"/> for the page.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), IndexModel.SharedPartial, DisplayName = "By HTMX")]
    [DataRow(nameof(HtmxRequest.None), null, DisplayName = "By the browser")]
    public void OnGetShare_FilesAndAFolder_CountsTheFiles(string kind, string? partial)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind), string.Empty);

        // Act (When)
        IActionResult result = page.OnGetShare([10003, 10002, 10009, 1]);

        // Assert (Then)
        Assert.AreEqual(
            (partial, "10003,10009", true),
            ((result as PartialViewResult)?.ViewName, string.Join(',', page.Shared), page.IsShared),
            "The two files should be counted, and the folder and the id nothing has left out.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="query">The request's query string, or an empty string.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind, string query)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Tree/Index");
        HttpRequest request = context.HttpContext.Request;
        request.QueryString = new QueryString(query);
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            Url = new StubUrlHelper(context),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
