namespace HTMX.Test.Integration.Application.Web.Pages.Components.Indicator;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Indicator page, at /components/indicator, run through the whole application: an
/// inbox whose icon carries a badge, drawn by the indicator's tag helper, which sits in the page's own folder,
/// counting the notices shown, with the notices hidden in the query string and the card answered alone to HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/indicator";

    // An element that still carries the indicator attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+indicator[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The inbox's badge, drawn and hidden from assistive technology, with its figures, straight after the inbox's
    // icon: no later badge on the page counts.
    private static readonly Regex InboxBadge = new Regex(
        "id=\"notices-heading\"[^>]*>\\s*<span[^>]*>\\s*<svg(?:(?!</svg>)[\\s\\S])*</svg>\\s*"
        + "<span(?=[^>]*\\sclass=\"[^\"]*\\bbg-accent-fill\\b)(?=[^>]*\\saria-hidden=\"true\")[^>]*>"
        + "(?<count>[^<]+)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A notice's Hide link, by the notice's number, and where it goes.
    private static readonly Regex HideLink = new Regex(
        "<a(?=[^>]*\\sid=\"hide-(?<id>\\d+)\")[^>]*\\shref=\"(?<href>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A badge, a word or a dot, drawn and hidden from assistive technology: its utilities, and what it holds.
    private static readonly Regex Mark = new Regex(
        "<span class=\"(?<classes>pointer-events-none absolute [^\"]+)\" aria-hidden=\"true\">(?<says>[^<]*)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The utilities that say which corner a mark is at, and those that fill a badge in each tone.
    private static readonly string[] Corners =
    [
        "top-(--mark-inset) right-(--mark-inset)", "top-(--mark-inset) left-(--mark-inset)",
        "bottom-(--mark-inset) right-(--mark-inset)", "bottom-(--mark-inset) left-(--mark-inset)",
    ];

    private static readonly string[] Fills =
    [
        "bg-accent-fill", "bg-danger-fill", "bg-success-fill", "bg-warning-fill", "bg-info-fill", "bg-neutral-fill",
    ];

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every part drawn, the badge counting every notice, the heading saying the count in words, and each
    /// Hide link adding its notice to the address.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_CountsEveryNotice()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        string badge = InboxBadge.Match(page.Body).Groups["count"].Value;
        bool said = page.Body.Contains("Inbox<span class=\"sr-only\">, 4 notices</span>", StringComparison.Ordinal);
        string first = HideLink.Match(page.Body).Groups["href"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("4", true, "/components/indicator?hidden=10001"),
            (badge, said, first),
            "The badge should count four notices, said in words, and a Hide link add its notice to the address.");
    }

    /// <summary>
    /// Integration test to verify that a Hide link followed by HTMX gets the card alone, counted down, without the
    /// notices hidden, and with the next notice's Hide link taking the keyboard.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_HiddenAskedForByHtmx_AnswersTheCardCountedDown()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, Address + "?hidden=10002", HtmxRequest.Partial)
            .ConfigureAwait(false);
        string badge = InboxBadge.Match(card.Body).Groups["count"].Value;
        string shown = string.Join(",", HideLink.Matches(card.Body).Select(static link => link.Groups["id"].Value));
        string next = HideLink.Matches(card.Body).First(static link => link.Groups["id"].Value == "10003")
            .Groups["href"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "3", "10001,10003,10004", true),
            (card.Status, Html.IsWholePage(card.Body), badge, shown, Html.Focused(card.Body, "hide-10003")),
            "HTMX should get the card alone, counted down to three, with the next Hide link focused.");
        Assert.AreEqual(
            "/components/indicator?hidden=10002,10003",
            next,
            "The next Hide link should add its notice after the one hidden.");
    }

    /// <summary>
    /// Integration test to verify that with every notice hidden the card draws no badge, says so in words and in an
    /// empty state, and offers Show all.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_EveryNoticeHidden_DrawsNoBadge()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address + "?hidden=10001,10002,10003,10004", HtmxRequest.None)
            .ConfigureAwait(false);
        bool said = page.Body.Contains("Inbox<span class=\"sr-only\">, no notices</span>", StringComparison.Ordinal);
        bool empty = page.Body.Contains("No notices shown", StringComparison.Ordinal);
        bool showAll = page.Body.Contains("id=\"show-all\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, true, true),
            (page.Status, InboxBadge.IsMatch(page.Body), said, empty, showAll),
            "The card should draw no badge, say there are no notices, and offer Show all.");
    }

    /// <summary>
    /// Integration test to verify that the examples draw a word, a mark at each corner and one in each tone, every one
    /// hidden from a screen reader.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheExamples()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string examples = Html.Card(page.Body, "examples-heading");
        string[] marks = [.. Mark.Matches(examples).Select(static mark => mark.Groups["classes"].Value)];
        string words = string.Join(",", Mark.Matches(examples)
            .Select(static mark => mark.Groups["says"].Value)
            .Where(static says => says.Any(char.IsLetter)));
        int corners = Corners.Count(corner => marks.Any(mark => mark.Contains(corner, StringComparison.Ordinal)));
        int tones = Fills.Count(fill => marks.Any(mark => mark.Contains(fill, StringComparison.Ordinal)));

        // Assert (Then)
        Assert.AreEqual(
            ("New,Beta", 4, 6),
            (words, corners, tones),
            "The examples should draw two words, a mark at each of four corners, and a badge in each of six tones.");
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
