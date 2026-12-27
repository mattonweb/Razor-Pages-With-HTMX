namespace HTMX.Test.Integration.Application.Web.Pages.Components.RadialProgress;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Radial progress page, at /components/radial-progress, run through the whole
/// application: a checklist with a ring above it, drawn by the radial progress's tag helper, which sits in the page's
/// own folder, saying how much is done, with the tasks done in the query string and the card answered alone to HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/radial-progress";

    // An element that still carries the radial progress attribute, which the tag helper takes away when it draws one.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnRing = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+radial-progress[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The first radial progress on the page, the checklist's: its value, its words, its ring and its figure.
    private static readonly Regex FirstRing = new Regex(
        "<div(?=[^>]*\\srole=\"progressbar\")(?=[^>]*\\saria-valuenow=\"(?<now>\\d+)\")"
        + "(?=[^>]*\\saria-valuetext=\"(?<words>[^\"]+)\")[^>]*>\\s*<svg(?<ring>(?:(?!</svg>)[\\s\\S])*)</svg>"
        + "(?<figure>[^<]*)</div>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A ring in an example: the label that names it, its size, and the color of the part done, when any is.
    private static readonly Regex ExampleRing = new Regex(
        "<div(?=[^>]*\\srole=\"progressbar\")(?=[^>]*\\saria-labelledby=\"(?<label>[^\"]+)\")"
        + "[^>]*\\bsize-(?<size>\\d+)\\b[^>]*>\\s*<svg[^>]*><circle[^>]*>(?:<circle class=\"stroke-(?<tone>[a-z]+) )?",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A task's link, by the task's number: where it goes and what it says before the task's name.
    private static readonly Regex TaskLink = new Regex(
        "<a(?=[^>]*\\sid=\"task-(?<id>\\d+)\")[^>]*\\shref=\"(?<href>[^\"]+)\"[^>]*>(?<says>[^<]+)<",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every ring drawn, the checklist's at 0 with nothing done drawn, and the first task's link marking it
    /// done in the address.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsNothingDone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnRing.Count(page.Body);
        Match ring = FirstRing.Match(page.Body);
        Match first = TaskLink.Match(page.Body);
        bool dashed = ring.Groups["ring"].Value.Contains("stroke-dasharray", StringComparison.Ordinal);
        (string Now, string Words, string Figure) said = Said(ring);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (("0", "0 of 5 tasks done", "0%"), false, "/components/radial-progress?done=10001", "Mark done"),
            (said, dashed, first.Groups["href"].Value, first.Groups["says"].Value),
            "The ring should stand at 0 with nothing done drawn, and the first link mark its task done.");
    }

    /// <summary>
    /// Integration test to verify that a task's link followed by HTMX gets the card alone, the ring filled as far as
    /// the tasks done, and each done task's link marking it not done.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_TasksDoneAskedForByHtmx_AnswersTheCardFilled()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, Address + "?done=10003,10001", HtmxRequest.Partial)
            .ConfigureAwait(false);
        Match ring = FirstRing.Match(card.Body);
        Match first = TaskLink.Match(card.Body);
        bool drawn = ring.Groups["ring"].Value.Contains("stroke-dasharray=\"40 100\"", StringComparison.Ordinal);
        (string Now, string Words, string Figure) said = Said(ring);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, ("40", "2 of 5 tasks done", "40%")),
            (card.Status, Html.IsWholePage(card.Body), said),
            "HTMX should get the card alone, its ring at 40% for two tasks of five.");
        Assert.AreEqual(
            (true, "/components/radial-progress?done=10003", "Mark not done"),
            (drawn, first.Groups["href"].Value, first.Groups["says"].Value),
            "The ring should be drawn to 40, and a done task's link mark it not done.");
    }

    /// <summary>
    /// Integration test to verify that with one task done, its link takes it back to the page with no query string.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_OneTaskDone_LinksBackToNoneDone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address + "?done=10001", HtmxRequest.None).ConfigureAwait(false);
        Match first = TaskLink.Match(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "/components/radial-progress", "Mark not done"),
            (page.Status, first.Groups["href"].Value, first.Groups["says"].Value),
            "The only task done should link back to the page with nothing done.");
    }

    /// <summary>
    /// Integration test to verify that the examples draw a ring in each size and tone, each a progressbar named by the
    /// label beside it.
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
        Match[] rings = [.. ExampleRing.Matches(examples).Cast<Match>()];
        int named = rings
            .Select(static ring => $"id=\"{ring.Groups["label"].Value}\"")
            .Count(label => examples.Contains(label, StringComparison.Ordinal));
        string sizes = string.Join(",", rings.Take(3).Select(static ring => ring.Groups["size"].Value));
        string tones = string.Join(",", rings.Skip(3).Take(4).Select(static ring => ring.Groups["tone"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (11, 11, "12,20,32", "accent,success,warning,danger"),
            (rings.Length, named, sizes, tones),
            "The examples should draw three sizes, four tones and four rooms, each ring named by its label.");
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
    /// Reads what a radial progress says: its value, its words and the figure inside its ring.
    /// </summary>
    /// <param name="ring">The ring, as <see cref="FirstRing"/> found it.</param>
    /// <returns>Its value, its words and its figure.</returns>
    private static (string Now, string Words, string Figure) Said(Match ring)
    {
        return (ring.Groups["now"].Value, ring.Groups["words"].Value, ring.Groups["figure"].Value);
    }

    #endregion Private Methods
}
