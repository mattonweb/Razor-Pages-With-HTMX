namespace HTMX.Test.Integration.Application.Web.Pages.Components.Pager;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Pager page, at /components/pager, run through the whole application: a list of
/// invented orders under a pager, drawn by the pager's tag helper, which sits in the page's own folder, that pages by
/// key, its Previous and Next taking the page's main content with HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/pager";

    // An element that still carries the pager attribute, which the pager's tag helper takes away when it draws one.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPager = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+pager[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The pager the tag helper drew at the foot of its card, by its line above it and its columns.
    private static readonly Regex DrawnPager = new Regex(
        "<footer(?=[^>]*\\sclass=\"border-t grid\\b)[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Previous or Next as a link, by its rel, and where it goes, in whichever order the element writes them.
    private static readonly Regex PageLink = new Regex(
        "<a(?=[^>]*\\srel=\"(?<rel>prev|next)\")(?=[^>]*\\shref=\"(?<href>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Previous or Next with nowhere to go, which is not a link.
    private static readonly Regex Unavailable = new Regex(
        "<span(?=[^>]*\\saria-disabled=\"true\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An order in the list, and its number.
    private static readonly Regex Order = new Regex(
        "<strong>Order (?<number>[0-9]+)</strong>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the pager's tag helper, found by the application in its new folder, draws the pager
    /// under the first ten orders, leaving no element with the attribute that names the pager or one of its parts, with
    /// Next a link to the page after them and Previous not a link.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsThePagerWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPager.Count(page.Body);
        int pagers = DrawnPager.Count(page.Body);
        string orders = Range(page.Body);
        bool summary = page.Body.Contains(
            "Showing <strong>10</strong> of <strong>128</strong>",
            StringComparison.Ordinal);
        string links = Links(page.Body);
        int unavailable = Unavailable.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (1, "10001-10010", true, "next /components/pager?after=10010", 1),
            (pagers, orders, summary, links, unavailable),
            "The pager should be drawn under the first ten orders, with Next a link and Previous not.");
    }

    /// <summary>
    /// Integration test to verify that a page HTMX asks for as Next does, whole, since Next takes the page's main
    /// content, shows the orders after the cursor at the size asked for, with its heading focused, and Previous and
    /// Next keeping that size.
    /// </summary>
    [TestMethod]
    public async Task Get_PageSentByHtmx_AnswersTheWholePageAtThatPage()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}?after=10010&size=25", HtmxRequest.Boosted)
            .ConfigureAwait(false);
        string orders = Range(page.Body);
        bool summary = page.Body.Contains(
            "Showing <strong>25</strong> of <strong>128</strong>",
            StringComparison.Ordinal);
        bool selected = page.Body.Contains("<option value=\"25\" selected=\"selected\">", StringComparison.Ordinal);
        string links = Links(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body)),
            "HTMX should get the whole page, its heading focused.");
        Assert.AreEqual(
            (
                "10011-10035",
                true,
                true,
                "prev /components/pager?before=10011&amp;size=25 next /components/pager?after=10035&amp;size=25"),
            (orders, summary, selected, links),
            "The page should hold the 25 orders after the cursor, with Previous and Next keeping the size.");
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
    /// Reads the numbers of the first and last orders in a page.
    /// </summary>
    /// <param name="body">The page.</param>
    /// <returns>The first and last numbers, such as 10001-10010, or an empty text when it lists none.</returns>
    private static string Range(string body)
    {
        string[] numbers = [.. Order.Matches(body).Select(match => match.Groups["number"].Value)];
        return numbers.Length == 0 ? string.Empty : $"{numbers[0]}-{numbers[numbers.Length - 1]}";
    }

    /// <summary>
    /// Reads Previous's and Next's links in a page, in order.
    /// </summary>
    /// <param name="body">The page.</param>
    /// <returns>Each link's rel and where it goes, joined by spaces.</returns>
    private static string Links(string body)
    {
        return string.Join(
            " ",
            PageLink.Matches(body).Select(match => $"{match.Groups["rel"].Value} {match.Groups["href"].Value}"));
    }

    #endregion Private Methods
}
