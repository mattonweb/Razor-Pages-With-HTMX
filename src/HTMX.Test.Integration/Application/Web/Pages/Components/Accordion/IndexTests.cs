namespace HTMX.Test.Integration.Application.Web.Pages.Components.Accordion;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Accordion page, at /components/accordion, run through the whole application:
/// three questions about the page in one accordion, the first open, drawn by the accordion's tag helper, which sits in
/// the page's own folder, around collapses drawn by the collapse's.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/accordion";

    // An element that still carries the collapse or accordion attribute, which their tag helpers take away when they
    // draw one. Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex Undrawn = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+(?:collapse|accordion)[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A collapse the tag helper drew: its opening tag, whose attributes say whether it is open and what name it has,
    // and its summary's words after the chevron.
    private static readonly Regex DrawnCollapse = new Regex(
        "<details(?<attributes>[^>]*\\sclass=\"rounded-lg border border-line\\b[^>]*)>\\s*<summary><svg[^>]*>.*?</svg>"
        + "(?<title>[^<]+)</summary>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // A collapse's body the tag helper drew.
    private static readonly Regex DrawnBody = new Regex(
        "<div class=\"pr-4 pb-4 pl-10\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An accordion the tag helper drew, by its first utilities.
    private static readonly Regex DrawnAccordion = new Regex(
        "<div class=\"rounded-lg border border-line bg-surface \\[&amp;&gt;details\\]:mt-0\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the accordion's tag helper draws one frame round three collapses, the first open,
    /// all sharing one name, which is what lets only one be open, leaving no element with either attribute.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheAccordionWithTheTagHelpers()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = Undrawn.Count(page.Body);
        string questions = page.Body.Split("id=\"icons-heading\"", 2)[0];
        string collapses = string.Join("|", DrawnCollapse.Matches(questions).Select(static match => Described(match)));
        int bodies = DrawnBody.Count(questions);
        int accordions = DrawnAccordion.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (
                3,
                "Does this accordion need script? open [about-this-page]|"
                + "What does HTMX do here? closed [about-this-page]|"
                + "What if my browser is older? closed [about-this-page]",
                3),
            (accordions, collapses, bodies),
            "Three accordions should be drawn, the first of three collapses sharing one name, only the first open.");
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
    /// Says what a drawn collapse is: its title, whether it is open, and the name it shares, if any.
    /// </summary>
    /// <param name="collapse">The collapse, as the pattern found it.</param>
    /// <returns>Its title, then open or closed, then its name in brackets when it has one.</returns>
    private static string Described(Match collapse)
    {
        string attributes = collapse.Groups["attributes"].Value;
        bool open = Regex.IsMatch(attributes, "\\sopen(?:[\\s=]|$)", RegexOptions.None, TimeSpan.FromSeconds(1));
        Match name = Regex.Match(attributes, "\\sname=\"([^\"]+)\"", RegexOptions.None, TimeSpan.FromSeconds(1));
        string shared = name.Success ? $" [{name.Groups[1].Value}]" : string.Empty;
        return $"{collapse.Groups["title"].Value.Trim()} {(open ? "open" : "closed")}{shared}";
    }

    #endregion Private Methods
}
