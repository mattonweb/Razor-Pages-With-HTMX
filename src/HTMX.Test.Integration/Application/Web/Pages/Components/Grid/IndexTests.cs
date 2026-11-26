namespace HTMX.Test.Integration.Application.Web.Pages.Components.Grid;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Grid page, at /components/grid, run through the whole application: its grids,
/// drawn by the grid's tag helper, which sits in the page's own folder, and its sample grid, which sorts by the query
/// string and answers HTMX with its card alone.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/grid";

    // An element that still carries the grid attribute, which the grid's tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that a class named grid, Tailwind's, does not count.
    private static readonly Regex UndrawnGrid = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+grid[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A table the tag helper drew, by the utilities only the table itself has.
    private static readonly Regex DrawnTable = new Regex(
        "<table class=\"w-full border-collapse\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A sample's name in the sample grid's title cell, which only a sample with no record page draws in a strong.
    private static readonly Regex SampleTitle = new Regex(
        "<strong>(?<name>[^<]+)</strong><span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the grid's tag helper, found by the application in its new folder, draws the page's
    /// four tables, leaving no element with the attribute that names a grid or one of its parts.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEveryGridWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnGrid.Count(page.Body);
        int drawn = DrawnTable.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 4),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn),
            "The page should arrive whole, its heading unfocused, with its four tables drawn by the tag helper.");
    }

    /// <summary>
    /// Integration test to verify that a sort HTMX sends from the sample grid gets the grid's card alone, with its rows
    /// in the order asked for and its column's header saying so, and a cache told to keep it apart from the page.
    /// </summary>
    [TestMethod]
    public async Task Get_SortSentByHtmx_AnswersTheSampleGridSorted()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        string sorted = $"{Address}?sort=items&dir=descending";
        Answer card = await Requests.GetAsync(browser, sorted, HtmxRequest.Partial).ConfigureAwait(false);
        IEnumerable<string> names = SampleTitle.Matches(card.Body).Select(static match => match.Groups["name"].Value);
        string order = string.Join(", ", names);
        bool sampleGrid = card.Body.Contains("id=\"sample-grid\"", StringComparison.Ordinal);
        bool headerSorted = card.Body.Contains("aria-sort=\"descending\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true, true),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), sampleGrid, headerSorted),
            "HTMX should get the sample grid's card alone, its Items header sorted, varying by HX-Request-Type.");
        Assert.AreEqual(
            "Drew Stub, Pat Example, Alex Placeholder, Casey Mockup, Jordan Demo",
            order,
            "The rows should come with the most items first.");
    }

    /// <summary>
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods
}
