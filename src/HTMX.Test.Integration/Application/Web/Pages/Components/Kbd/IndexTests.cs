namespace HTMX.Test.Integration.Application.Web.Pages.Components.Kbd;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Kbd page, at /components/kbd, run through the whole application: the keys this
/// application answers to, single keys and combinations, each drawn by the kbd's tag helper, which sits in the page's
/// own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/kbd";

    // An element that still carries the kbd attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+kbd[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A combination, drawn: a kbd around Shift and Tab, each a key drawn, with a plus between them.
    private static readonly Regex ShiftTab = new Regex(
        "<kbd class=\"[^\"]*\\bgap-1\\b[^\"]*\"><kbd class=\"[^\"]*\\bfont-mono\\b[^\"]*\">Shift</kbd>"
        + "\\+<kbd class=\"[^\"]*\\bfont-mono\\b[^\"]*\">Tab</kbd></kbd>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An arrow key, drawn: its arrow hidden from a screen reader, which hears its name in words.
    private static readonly Regex LeftArrow = new Regex(
        "<kbd class=\"[^\"]*\\bfont-mono\\b[^\"]*\"><span aria-hidden=\"true\">←</span>"
        + "<span class=\"sr-only\">Left arrow</span></kbd>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every key drawn, a combination nested as HTML nests it, and an arrow key named in words.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheKeys()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        bool combined = ShiftTab.IsMatch(page.Body);
        bool named = LeftArrow.IsMatch(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, true, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, combined, named),
            "The page should arrive whole, its heading unfocused, every key drawn, Shift+Tab nested and arrows named.");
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
