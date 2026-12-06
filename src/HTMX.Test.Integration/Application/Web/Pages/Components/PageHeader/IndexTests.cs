namespace HTMX.Test.Integration.Application.Web.Pages.Components.PageHeader;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Page header page, at /components/page-header, run through the whole application:
/// the page's own header and a record's, drawn by the page header's tag helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/page-header";

    // The class the tag helper gives each part, which no other component on the page has.
    private const string Header = "class=\"mb-6 grid gap-2\"";

    private const string TitleRow = "class=\"flex flex-wrap items-center justify-between gap-3\"";

    private const string Title = "class=\"flex flex-wrap items-center gap-3\"";

    private const string Actions = "class=\"inline-flex flex-wrap items-center gap-2\"";

    // An element that still carries the page-header attribute, which the tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPageHeader = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+page-header[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A heading of the first level.
    private static readonly Regex FirstLevelHeading = new Regex(
        "<h1[\\s>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the page header's tag helper, found by the application in its new folder, draws the
    /// page's own header and the record's, leaving no element with the attribute that names the header or one of its
    /// parts, while the page keeps one heading of the first level.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsBothHeadersWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPageHeader.Count(page.Body);
        string drawn = $"header {Occurrences(page.Body, Header)}, title row {Occurrences(page.Body, TitleRow)}, "
            + $"title {Occurrences(page.Body, Title)}, actions {Occurrences(page.Body, Actions)}";
        int firstLevelHeadings = FirstLevelHeading.Count(page.Body);
        bool sample = page.Body.Contains(
            "<h2 id=\"sample-heading\" class=\"text-2xl leading-tight\">Pat Example</h2>",
            StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("header 2, title row 2, title 1, actions 1", 1, true),
            (drawn, firstLevelHeadings, sample),
            "Both headers should be drawn, the record's with its title and actions, and the page should keep one h1.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole, with its heading focused, so
    /// that the keyboard starts at the top of the page.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByABoostedLink_AnswersTheWholePageWithItsHeadingFocused()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.Boosted).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body)),
            "A boosted link should get the whole page, its heading focused.");
    }

    /// <summary>
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Counts how often a value appears in a text, without overlaps.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="value">The value.</param>
    /// <returns>How often it appears.</returns>
    private static int Occurrences(string text, string value)
    {
        int count = 0;
        int at = text.IndexOf(value, StringComparison.Ordinal);
        while (at >= 0)
        {
            count++;
            at = text.IndexOf(value, at + value.Length, StringComparison.Ordinal);
        }

        return count;
    }

    #endregion Private Methods
}
