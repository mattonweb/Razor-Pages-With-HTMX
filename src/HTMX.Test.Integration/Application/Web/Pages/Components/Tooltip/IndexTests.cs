namespace HTMX.Test.Integration.Application.Web.Pages.Components.Tooltip;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Tooltip page, at /components/tooltip, run through the whole application: the
/// tooltips, drawn by their tag helper, which sits in the page's own folder, each named by its control.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/tooltip";

    // An element that still carries the tooltip attribute, which the tag helper takes away when it draws one.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnTooltip = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+tooltip[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A drawn holder, marked for the script, around its control.
    private static readonly Regex Holder = new Regex(
        "<span class=\"group/tooltip relative inline-flex\" data-tooltip>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A control and the tooltip it names, by the attribute that names it, the tooltip's attributes in any order.
    private static readonly Regex NamedTooltip = new Regex(
        "<button[^>]*\\saria-(?<by>labelledby|describedby)=\"(?<id>tip-[a-z]+)\"[^>]*>.*?</button>\\s*"
        + "<span(?=[^>]*\\sclass=\"[^\"]*\\binvisible\\b)(?=[^>]*\\srole=\"tooltip\")(?=[^>]*\\sid=\"\\k<id>\")[^>]*>"
        + "(?<text>[^<]+)</span>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every tooltip drawn and hidden at first, each in a marked holder and named by its control: the four
    /// icon-only buttons by the tooltip that is their name, and the rest by one that describes them.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEachTooltipNamedByItsControl()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnTooltip.Count(page.Body);
        int holders = Holder.Count(page.Body);
        string named = string.Join("|", NamedTooltip.Matches(page.Body).Select(static tip => Named(tip)));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 9),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, holders),
            "The page should arrive whole, its heading unfocused, with nine holders drawn and nothing left undrawn.");
        Assert.AreEqual(
            "labelledby:Edit|labelledby:Copy|labelledby:History|labelledby:Archive|"
            + "describedby:Puts the record back in the list|describedby:On the left|describedby:Over it|"
            + "describedby:Under it|describedby:On the right",
            named,
            "Each control should name its tooltip, an icon-only button as its name and any other as its description.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole, with its heading focused, so
    /// that the keyboard starts at the top of the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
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
    /// Says how a control names its tooltip, and what the tooltip says.
    /// </summary>
    /// <param name="tip">The control and its tooltip, as the pattern found them.</param>
    /// <returns>The attribute that names it, without aria-, and the tooltip's text, a colon apart.</returns>
    private static string Named(Match tip)
    {
        return tip.Groups["by"].Value + ":" + tip.Groups["text"].Value;
    }

    #endregion Private Methods
}
