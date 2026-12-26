namespace HTMX.Test.Integration.Application.Web.Pages.Components.Divider;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Divider page, at /components/divider, run through the whole application: a
/// horizontal, a labeled and a vertical divider, each drawn by the divider's tag helper, which sits in the page's own
/// folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/divider";

    // An element that still carries the divider attribute, which the tag helper takes away when it draws one.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+divider[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A horizontal divider, drawn: an hr with a top border and no orientation.
    private static readonly Regex Horizontal = new Regex(
        "<hr(?=[^>]*\\sclass=\"[^\"]*\\bborder-t\\b)(?![^>]*aria-orientation)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A vertical divider, drawn: an hr with a left border that says it is vertical.
    private static readonly Regex Vertical = new Regex(
        "<hr(?=[^>]*\\sclass=\"[^\"]*\\bborder-l\\b)(?=[^>]*\\saria-orientation=\"vertical\")",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A labeled divider, drawn, with its word.
    private static readonly Regex Labeled = new Regex(
        "<div(?=[^>]*\\sclass=\"[^\"]*before:border-t)[^>]*>or</div>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A label with the line after it alone, and one in the middle of a vertical line, drawn.
    private static readonly Regex OtherLabeled = new Regex(
        "<div(?=[^>]*\\sclass=\"[^\"]*after:border-[tl])(?![^>]*before:border-t)[^>]*>(?<label>[^<]+)</div>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every divider drawn, and one of each kind.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEachKindOfDivider()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        (int, int, int) kinds = (Horizontal.Count(page.Body), Labeled.Count(page.Body), Vertical.Count(page.Body));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, (1, 1, 1)),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, kinds),
            "The page should arrive whole, its heading unfocused, with one of each divider drawn.");
        Assert.AreEqual(
            "Thursday 3 December,Friday 4 December,or",
            string.Join(",", OtherLabeled.Matches(page.Body).Select(static match => match.Groups["label"].Value)),
            "The two labels at the start and the one on a vertical line should be drawn.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole with its heading focused.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByABoostedLink_FocusesTheHeading()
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
}
