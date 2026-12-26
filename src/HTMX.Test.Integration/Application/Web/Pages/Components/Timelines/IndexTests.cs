namespace HTMX.Test.Integration.Application.Web.Pages.Components.Timelines;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Timeline page, at /components/timeline, run through the whole application: an
/// invented depot's versions in the timeline drawn by the timeline's tag helper, which sits in the page's own folder,
/// rolled back as a record's History tab does, with the roll-backs kept in the address.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/timeline";

    // An element that still carries the timeline attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+timeline[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An entry, drawn, with whether its dot is filled with the brand.
    private static readonly Regex Entry = new Regex(
        "<li class=\"(?=[^\"]*\\bpl-8\\b)(?<classes>[^\"]*)\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An entry's version badge, by its number.
    private static readonly Regex Badge = new Regex(
        ">v(?<number>[0-9]+)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn and the depot's three versions,
    /// newest first, only the current one's dot filled.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheThreeVersions()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("3 2 1", "filled empty empty"),
            (Versions(page.Body), Dots(page.Body)),
            "The versions should come newest first, only the current one's dot filled.");
    }

    /// <summary>
    /// Integration test to verify that the roll-backs an address names are drawn as versions at the top, and that the
    /// roll-backs offered post to that address, so that each keeps those already made.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_RollBacksInTheAddress_DrawsThemAndPostsToThem()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}?back=2&back=1", HtmxRequest.None)
            .ConfigureAwait(false);
        bool action = page.Body.Contains(
            "action=\"/components/timeline?handler=RollBack&amp;back=2&amp;back=1\"",
            StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            ("5 4 3 2 1", true),
            (Versions(page.Body), action),
            "The two roll-backs should be versions 4 and 5, and a roll-back should post to the address keeping them.");
    }

    /// <summary>
    /// Integration test to verify that a roll-back HTMX sends is answered with the sample's card alone, the new
    /// version at the top, the new address pushed, and a toast for the layout's region.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_RollBackByHtmx_AnswersTheCardAndAToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests
            .PostAsync(browser, $"{Address}?handler=RollBack", HtmxRequest.Partial, form)
            .ConfigureAwait(false);
        bool alone = answer.Body.StartsWith("<section id=\"sample-timeline\"", StringComparison.Ordinal);
        bool toast = answer.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal)
            && answer.Body.Contains("Rolled back to version 2, as version 4.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, "4 3 2 1", $"{Address}?back=2", true),
            (answer.Status, alone, Versions(answer.Body), answer.Headers["HX-Push-Url"], toast),
            "HTMX should get the card alone at version 4, the address pushed, and a toast.");
    }

    /// <summary>
    /// Integration test to verify that a roll-back sent without HTMX redirects to the new address, which shows the new
    /// version and the toast.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_RollBackWithoutHtmx_RedirectsToTheNewAddress()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests
            .PostAsync(browser, $"{Address}?handler=RollBack", HtmxRequest.None, form)
            .ConfigureAwait(false);
        string location = answer.Headers["Location"];
        Answer page = await Requests.GetAsync(browser, location, HtmxRequest.None).ConfigureAwait(false);
        bool toast = page.Body.Contains("Rolled back to version 2, as version 4.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, $"{Address}?back=2", "4 3 2 1", true),
            (answer.Status, location, Versions(page.Body), toast),
            "The post should redirect to the new address, which shows version 4 and the toast.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that opening version 2 and rolling back to it in its dialog adds version 4 at
    /// the top, with a toast, at an address that names it: with HTMX, the keyboard going to the sample's heading, and
    /// with script off, which loads the page. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task RollBack_ToVersionTwo_AddsVersionFour(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.Locator("summary", new PageLocatorOptions { HasText = "v2" }).ClickAsync().ConfigureAwait(false);
            await page.ClickAsync("button[commandfor=rollback-2]").ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#rollback-2 button[type=submit]").ConfigureAwait(false);
            await edge.Toast.Filter(new LocatorFilterOptions { HasText = "Rolled back to version 2, as version 4." })
                .WaitForAsync()
                .ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?back=2").ConfigureAwait(false);
            string top = await page.Locator("#sample-timeline summary").First.InnerTextAsync().ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "sample-timeline-heading").ConfigureAwait(false)
                : "a new page";

            // Assert (Then)
            Assert.AreEqual(
                (true, mode == Scripting.On ? "sample-timeline-heading" : "a new page"),
                (top.StartsWith("v4", StringComparison.Ordinal), focused),
                "Version 4 should be at the top, the keyboard on the sample's heading when HTMX sent the roll-back.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Show more adds the activity log's next events: with HTMX, the keyboard
    /// going to the first of them and the address staying as it was, and with script off, which loads the page at the first
    /// of them, the roll-backs in its address kept.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="address">Where the page should be afterwards.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), "?back=2", DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), "?back=2&shown=8#event-5", DisplayName = "With script off")]
    public async Task ShowMore_InTheActivityLog_AddsOlderEvents(string scripting, string address)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync($"{Address}?back=2").ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#activity-more").ConfigureAwait(false);
            await page.Locator("#event-8").WaitForAsync().ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "event-5").ConfigureAwait(false)
                : "event-5";
            int events = await page.Locator("#activity li").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (8, "event-5", true),
                (events, focused, page.Url.EndsWith(Address + address, StringComparison.Ordinal)),
                "Eight events should show, the fifth taking the keyboard, at the address expected.");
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
    /// Reads the version numbers drawn, in order.
    /// </summary>
    /// <param name="body">The page or the answer.</param>
    /// <returns>The numbers, a space apart, such as "3 2 1".</returns>
    private static string Versions(string body)
    {
        return string.Join(" ", Badge.Matches(body).Select(static match => match.Groups["number"].Value));
    }

    /// <summary>
    /// Reads whether each entry's dot is filled with the brand, in order.
    /// </summary>
    /// <param name="body">The page or the answer.</param>
    /// <returns>Each dot, filled or empty, a space apart.</returns>
    private static string Dots(string body)
    {
        return string.Join(
            " ",
            Entry.Matches(body).Select(static match => Filled(match) ? "filled" : "empty"));
    }

    /// <summary>
    /// Says whether an entry's dot is filled with the brand, as the current version's is.
    /// </summary>
    /// <param name="entry">The entry's opening tag, as found.</param>
    /// <returns><see langword="true"/> when its dot is filled.</returns>
    private static bool Filled(Match entry)
    {
        return entry.Groups["classes"].Value.Contains("after:bg-brand", StringComparison.Ordinal);
    }

    /// <summary>
    /// Builds the form a roll-back's dialog posts to go back to version 2 from version 3: the antiforgery token, read
    /// from the page, and the two versions.
    /// </summary>
    /// <param name="browser">The client, which keeps cookies as a browser does.</param>
    /// <returns>The form's fields.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> FormAsync(HttpClient browser)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        KeyValuePair<string, string>[] fields =
        [
            new KeyValuePair<string, string>("to", "2"),
            new KeyValuePair<string, string>("version", "3"),
        ];
        return Html.Form(token, fields);
    }

    #endregion Private Methods
}
