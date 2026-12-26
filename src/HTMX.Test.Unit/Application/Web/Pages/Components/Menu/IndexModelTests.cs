namespace HTMX.Test.Unit.Application.Web.Pages.Components.Menu;

using System;
using HTMX.Application.Web.Pages.Components.Menu;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Menu page, whose table
/// follows its menu of choices and whose items say in a toast which was pressed.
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
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet(show: null, sort: null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the table shows the columns and has the order the address says, and both columns by
    /// name when it says nothing.
    /// </summary>
    /// <param name="show">The columns, as sent, with commas between them.</param>
    /// <param name="sort">The order, as sent.</param>
    /// <param name="status">Whether the status should show.</param>
    /// <param name="site">Whether the site should show.</param>
    /// <param name="first">The supplier that should come first.</param>
    [TestMethod]
    [DataRow("", null, true, true, "Example Freight", DisplayName = "Nothing said")]
    [DataRow("status,site", "name", true, true, "Example Freight", DisplayName = "Both, by name")]
    [DataRow("site", "site", false, true, "Sample Supplies", DisplayName = "The site, by site")]
    [DataRow("", "name", false, false, "Example Freight", DisplayName = "Every box clear")]
    public void OnGet_Choices_ShapeTheTable(string show, string? sort, bool status, bool site, string first)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(show.Split(','), sort);

        // Assert (Then)
        Assert.AreEqual(
            (status, site, first),
            (page.ShowsStatus, page.ShowsSite, page.Suppliers[0].Name),
            "The table should follow the choices.");
    }

    /// <summary>
    /// Unit test to verify that an item pressed is named in the toast HTMX gets with its example, the button that opens
    /// the menu focused, and that one no menu has presses nothing.
    /// </summary>
    /// <param name="choice">The item, as sent.</param>
    /// <param name="message">What the toast should say.</param>
    [TestMethod]
    [DataRow("edit", "Edit was pressed. Nothing was changed.", DisplayName = "Edit")]
    [DataRow("duplicate", "Duplicate was pressed. Nothing was changed.", DisplayName = "Duplicate")]
    [DataRow("delete", "Delete permanently was pressed. Nothing was changed.", DisplayName = "Delete")]
    [DataRow("send", "Send was pressed. Nothing was changed.", DisplayName = "Send")]
    [DataRow("send-tomorrow", "Send tomorrow at 8:00 was pressed. Nothing was changed.", DisplayName = "Send later")]
    [DataRow("save-draft", "Save as a draft was pressed. Nothing was changed.", DisplayName = "Save")]
    [DataRow("<b>", "Nothing was pressed. Nothing was changed.", DisplayName = "No such item")]
    public void OnPost_AnItemByHtmx_AnswersItsExampleAndTheToast(string choice, string message)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPost(choice, split: true);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.PressedPartial, message, true, true),
            ((result as PartialViewResult)?.ViewName, page.Toast?.Message, page.OpenerFocused, page.IsSplit),
            "HTMX should get the item's example, its button focused, and the toast that names the item.");
    }

    /// <summary>
    /// Unit test to verify that an item pressed without HTMX redirects back to the page, with the toast waiting.
    /// </summary>
    [TestMethod]
    public void OnPost_AnItemWithoutHtmx_RedirectsWithTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        IActionResult result = page.OnPost("edit", split: false);

        // Assert (Then)
        Assert.AreEqual(
            (true, "Edit was pressed. Nothing was changed."),
            (result is RedirectToPageResult, page.TempData["ToastMessage"] as string),
            "The browser should be sent back to the page, the toast waiting in TempData.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request, with TempData and what a partial needs to render.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Menu/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
