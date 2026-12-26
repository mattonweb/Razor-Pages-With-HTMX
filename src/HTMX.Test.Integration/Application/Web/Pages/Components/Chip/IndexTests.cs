namespace HTMX.Test.Integration.Application.Web.Pages.Components.Chip;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Chip page, at /components/chip, run through the whole application: every option
/// of the chip, drawn by the chip's tag helper, which sits in the page's own folder, and the filters its address lifts.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/chip";

    // An element that still carries the chip attribute, which the chip's tag helper takes away when it draws one.
    private static readonly Regex UndrawnChip = new Regex(
        "<[a-z]+\\b[^>]*\\schip=\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A chip the tag helper drew, by the shape every design and tone shares, and its label, when that is all it holds.
    private static readonly Regex DrawnChip = new Regex(
        "<span class=\"inline-flex h-[567] [^\"]*\\brounded-full\\b[^\"]*\">(?<label>[^<]+)<",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the chip's tag helper, found by the application in its new folder, draws all six tones
    /// in each of the three designs, leaving no element with the attribute that names a tone.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEveryChipWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnChip.Count(page.Body);
        string[] labels = [.. DrawnChip.Matches(page.Body).Select(static chip => chip.Groups["label"].Value)];
        int complete = labels.CountBy(static label => label).Count(static label => label.Value >= 3);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, complete >= 6),
            "The page should arrive whole, its heading unfocused, with all six tones drawn in each design.");
    }

    /// <summary>
    /// Integration test to verify that a filter's Remove leads to the page without that filter, at the filters, when
    /// there is no HTMX, and that the page then offers to put it back.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_AFilterLifted_LeavesItOutAndOffersItBack()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer whole = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, Address + "?lead=any", HtmxRequest.None).ConfigureAwait(false);
        bool linked = whole.Body.Contains("href=\"/components/chip?lead=any#filters\"", StringComparison.Ordinal);
        bool left = page.Body.Contains("id=\"remove-lead\"", StringComparison.Ordinal);
        bool other = page.Body.Contains("id=\"remove-status\"", StringComparison.Ordinal);
        bool offered = page.Body.Contains("Put the filters back</a>", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (true, false, true, true),
            (linked, left, other, offered),
            "Remove should lead to the page without its filter alone, which offers to put it back.");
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
