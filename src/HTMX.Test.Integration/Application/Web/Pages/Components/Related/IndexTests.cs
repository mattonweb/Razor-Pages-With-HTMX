namespace HTMX.Test.Integration.Application.Web.Pages.Components.Related;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Related-record link page, at /components/related, run through the whole
/// application: links to invented people, one of them archived, drawn by the related-record link's tag helper, which
/// sits in the page's own folder, and, in Edge, how a link in a sentence sits on its line.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/related";

    // The link in the sample sentence, which a comma follows.
    private const string SentenceLink = "section[aria-labelledby='sentence-heading'] p a";

    // Measures a link against the comma after it, which no line starts with, so it stays on the link's line: how far
    // the link's words sit below the comma, whose font they share, so that only a baseline apart moves them, and how
    // far the middle of the link's icon sits from the middle of its words, each in pixels to a tenth.
    private const string MeasureAgainstTheComma =
        "link => {"
        + " const box = (node, end) => { const range = document.createRange(); range.setStart(node, 0);"
        + " range.setEnd(node, end); return range.getBoundingClientRect(); };"
        + " const words = [...link.childNodes].find(node => node.nodeType === Node.TEXT_NODE && node.data.trim());"
        + " const wordBox = box(words, words.length); const commaBox = box(link.nextSibling, 1);"
        + " const iconBox = link.querySelector('svg').getBoundingClientRect();"
        + " const tenths = pixels => Math.round(pixels * 10) / 10;"
        + " return [tenths(wordBox.bottom - commaBox.bottom),"
        + " tenths((iconBox.top + iconBox.bottom - wordBox.top - wordBox.bottom) / 2)]; }";

    // An element that still carries the related attribute, which the tag helper takes away when it draws a link. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnRelated = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+related[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A link the tag helper drew, by its utilities, muted or not, where it goes, and its words after an icon hidden
    // from screen readers, in whichever order the element writes its attributes. Razor encodes the & and the > in the
    // utility that centers the icon.
    private static readonly Regex DrawnRelated = new Regex(
        "<a(?=[^>]*\\sclass=\"inline-flex items-baseline gap-1 no-underline hover:underline "
        + "\\[&amp;&gt;svg\\]:self-center(?<muted> text-fg-muted)?\")"
        + "(?=[^>]*\\shref=\"(?<href>[^\"]+)\")[^>]*>\\s*<svg(?=[^>]*\\saria-hidden=\"true\")[^>]*>.*?</svg>"
        + "(?<words>[^<]+)</a>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the related-record link's tag helper, found by the application in its new folder, draws
    /// each link after its hidden icon, the archived one muted and followed 8px later by its chip, leaving no element
    /// with the attribute that names it, and that each link leads to its person's sample page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheLinksWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string expected = "Pat Example /components/tabs|"
            + "Drew Stub /components/filter-box?filter=Drew%20Stub archived|"
            + "Sam Sample /components/filter-box?filter=Sam%20Sample";

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnRelated.Count(page.Body);
        string links = string.Join("|", DrawnRelated.Matches(page.Body).Select(static match => Described(match)));
        string chipped = string.Join("|", Html.ArchivedLinksWithTheirChip(page.Body));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (expected, "/components/filter-box?filter=Drew%20Stub"),
            (links, chipped),
            "Each link should be drawn, the archived one muted and followed 8px later by its chip.");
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
    /// Browser test to verify, in Edge, that a related-record link in a sentence puts its words on the sentence's
    /// baseline, with its icon centered on them, rather than taking its baseline from the icon's bottom edge, which
    /// lifted its words 3px above the words around them. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Load_ALinkInASentence_PutsItsWordsOnTheSentencesBaseline()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator link = page.Locator(SentenceLink);

            // Act (When)
            double[] offsets = await link.EvaluateAsync<double[]>(MeasureAgainstTheComma).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (0d, true),
                (offsets[0], Math.Abs(offsets[1]) <= 1),
                "The link's words should sit on the sentence's baseline, its icon centered on them.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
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
    /// Says what a link is: its words, where it goes, and whether it is muted, as an archived record's is.
    /// </summary>
    /// <param name="link">The link, as the pattern found it.</param>
    /// <returns>Its words and its address, a space apart, and then "archived" for a muted one.</returns>
    private static string Described(Match link)
    {
        string words = link.Groups["words"].Value;
        string href = link.Groups["href"].Value;
        string archived = link.Groups["muted"].Success ? " archived" : string.Empty;
        return $"{words} {href}{archived}";
    }

    #endregion Private Methods
}
