namespace HTMX.Test.Integration.Application.Web.Pages.Components.Diffs;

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
/// Contains integration tests for the Diff page, at /components/diff, run through the whole application: what changed
/// between two versions of an invented contact, in the diff drawn by the diff's tag helper, which sits in the page's
/// own folder, with the two versions in the query string and the sample's card alone for HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, which its form also sends to.
    private const string Address = "/components/diff";

    // An element that still carries the diff attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+diff[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A row of the diff: its field, then the value before and after, each struck through, put in or Not set.
    private static readonly Regex Row = new Regex(
        "<th scope=\"row\" class=\"[^\"]*\">(?<field>[A-Za-z]+)</th>\\s*"
        + "<td class=\"[^\"]*\">(?:<del class=\"[^\"]*\\bline-through\\b[^\"]*\">(?<before>[^<]+)</del>"
        + "|Not set)</td>\\s*"
        + "<td class=\"[^\"]*\">(?:<ins class=\"[^\"]*\\bbg-success-subtle\\b[^\"]*\">(?<after>[^<]+)</ins>"
        + "|Not set)</td>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The frame, which takes the keyboard and is named by what the diff compares.
    private static readonly Regex Frame = new Regex(
        "<div tabindex=\"0\" role=\"region\" aria-label=\"(?<name>[^\"]+)\" class=\"[^\"]*\\boverflow-x-auto\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The selected option of a select, by the select's id.
    private static readonly Regex Selected = new Regex(
        "<select id=\"(?<id>diff-from|diff-to)\"[^>]*>(?:(?!</select>).)*?"
        + "<option value=\"(?<number>[0-9])\" selected=\"selected\">",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // The form, which HTMX sends as a version changes.
    private static readonly Regex Form = new Regex(
        "<form method=\"get\" action=\"/components/diff\" hx-get=\"/components/diff\" "
        + "hx-trigger=\"change, submit\" hx-push-url=\"true\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, comparing the version before the
    /// newest with the newest in a form HTMX sends as one changes: the phone number taken away and the site moved, in
    /// a frame named by what it compares.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheNewestChange()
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
            ("diff-from 3, diff-to 4", true, "What changed from version 3 to version 4"),
            (Versions(page.Body), Form.IsMatch(page.Body), Frame.Match(page.Body).Groups["name"].Value),
            "The form should choose versions 3 and 4, sent by HTMX, over a frame named by what it compares.");
        Assert.AreEqual(
            "Phone: 555-0100 to Not set; Site: North quay to South quay",
            Rows(page.Body),
            "The diff should list only the phone number taken away and the site moved.");
    }

    /// <summary>
    /// Integration test to verify that versions HTMX sends are answered with the sample's card alone, varying by
    /// HX-Request-Type, the versions chosen and the fields that changed between them.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_VersionsSentByHtmx_AnswersTheSampleAlone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?from=1&to=2", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool alone = card.Body.StartsWith("<section id=\"sample-diff\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), alone),
            "HTMX should get the sample's card alone, varying by HX-Request-Type.");
        Assert.AreEqual(
            ("diff-from 1, diff-to 2", "Phone: Not set to 555-0100"),
            (Versions(card.Body), Rows(card.Body)),
            "The two versions should be chosen, over the phone number added.");
    }

    /// <summary>
    /// Integration test to verify that the same version on both sides says nothing changed rather than drawing a
    /// table with no rows.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_TheSameVersionTwice_SaysNothingChanged()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?from=2&to=2", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool said = card.Body.Contains("Nothing changed: both sides are version 2.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (true, false),
            (said, Frame.IsMatch(card.Body)),
            "The card should say nothing changed, with no diff.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that choosing version 1 to compare from shows what changed since it, at an
    /// address that names both versions: as it changes with HTMX, the keyboard left on the select, and by Apply with
    /// script off, which loads the page. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Select_VersionOne_ShowsWhatChangedSinceIt(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.FocusAsync("#diff-from").ConfigureAwait(false);

            // Act (When)
            await page.SelectOptionAsync("#diff-from", "1").ConfigureAwait(false);
            if (mode == Scripting.Off)
            {
                await page.ClickAsync("#sample-diff button[type=submit]").ConfigureAwait(false);
            }

            await PageWaits.ForAddressAsync(page, $"{Address}?from=1&to=4").ConfigureAwait(false);
            IReadOnlyList<string> fields = await page.Locator("#sample-diff tbody th").AllTextContentsAsync()
                .ConfigureAwait(false);
            string chosen = await page.InputValueAsync("#diff-from").ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "diff-from").ConfigureAwait(false)
                : "a new page";

            // Assert (Then)
            Assert.AreEqual(
                ("Email Role Site", "1", mode == Scripting.On ? "diff-from" : "a new page"),
                (string.Join(" ", fields), chosen, focused),
                "What changed since version 1 should show, the keyboard on the select when HTMX sent it.");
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
    /// Reads the version each select has chosen.
    /// </summary>
    /// <param name="body">The page or the answer.</param>
    /// <returns>The versions, such as "diff-from 3, diff-to 4".</returns>
    private static string Versions(string body)
    {
        return string.Join(
            ", ",
            Selected.Matches(body).Select(static match =>
                match.Groups["id"].Value + " " + match.Groups["number"].Value));
    }

    /// <summary>
    /// Reads each row of the diff, in order, with its values before and after.
    /// </summary>
    /// <param name="body">The page or the answer.</param>
    /// <returns>The rows, such as "Site: North quay to South quay".</returns>
    private static string Rows(string body)
    {
        return string.Join("; ", Row.Matches(body).Select(static match => Change(match)));
    }

    /// <summary>
    /// Writes one row of the diff as its field and its values, a missing one as Not set.
    /// </summary>
    /// <param name="row">The row's match.</param>
    /// <returns>The row, such as "Phone: Not set to 555-0100".</returns>
    private static string Change(Match row)
    {
        string before = row.Groups["before"].Success ? row.Groups["before"].Value : "Not set";
        string after = row.Groups["after"].Success ? row.Groups["after"].Value : "Not set";
        return $"{row.Groups["field"].Value}: {before} to {after}";
    }

    #endregion Private Methods
}
