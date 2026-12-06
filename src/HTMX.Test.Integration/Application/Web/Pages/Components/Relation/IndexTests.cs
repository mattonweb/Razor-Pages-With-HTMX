namespace HTMX.Test.Integration.Application.Web.Pages.Components.Relation;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Relation field page, at /components/relation, run through the whole application:
/// an invented project's lead, in the box the relation field's tag helper draws, which sits in the page's own folder,
/// named by the query string and chosen in a picker that answers HTMX with the sample's card alone, and, in Edge, the
/// picker chosen from with HTMX and without it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/relation";

    // An element that still carries the relation attribute, which the tag helper takes away when it draws the box.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnRelation = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+relation[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A box the tag helper drew, by the utilities it starts with.
    private static readonly Regex DrawnRelation = new Regex(
        "<div class=\"flex min-h-control items-center gap-2 rounded-sm border border-line-input\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A radio in the picker, and its id.
    private static readonly Regex Radio = new Regex(
        "<input(?=[^>]*\\stype=\"radio\")(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A radio that is checked, and its id.
    private static readonly Regex CheckedRadio = new Regex(
        "<input(?=[^>]*\\stype=\"radio\")(?=[^>]*\\schecked=\"checked\")(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The field's button, by its name, and whether it says autofocus.
    private static readonly Regex FieldButton = new Regex(
        "<button(?=[^>]*\\saria-label=\"(?<name>Change lead|Choose a lead)\")"
        + "(?<focused>(?=[^>]*\\sautofocus=\"autofocus\"))?[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the relation field's tag helper, found by the application in its new folder, draws the
    /// box, leaving no element with the attribute that names it, with no lead chosen, and a picker that lists the
    /// people who can be chosen, sorted by name, the archived one left out, none of them checked.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheFieldWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnRelation.Count(page.Body);
        int drawn = DrawnRelation.Count(page.Body);
        string button = FieldButton.Match(page.Body).Groups["name"].Value;
        string radios = Joined(Radio, page.Body);
        string checkedRadios = Joined(CheckedRadio, page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 1),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn),
            "The page should arrive whole, its heading unfocused, with the box drawn and nothing left undrawn.");
        Assert.AreEqual(
            ("Choose a lead", "lead-10003 lead-10004 lead-10005 lead-10001 lead-10002", string.Empty),
            (button, radios, checkedRadios),
            "No lead should be chosen, and the picker should list the five people who can be, none checked.");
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
    /// Integration test to verify that a lead the picker sends with HTMX gets the sample's card alone, with a cache
    /// told to keep it apart from the page, naming the lead by a link to the projects they lead, with the field's
    /// button saying autofocus and the lead's radio checked.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LeadSentByHtmx_AnswersTheSampleFieldAlone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?lead=10002", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool sampleField = card.Body.Contains("id=\"sample-field\"", StringComparison.Ordinal);
        bool linked = card.Body.Contains(
            "href=\"/components/filter-box?filter=Sam%20Sample\"",
            StringComparison.Ordinal);
        Match button = FieldButton.Match(card.Body);
        string checkedRadios = Joined(CheckedRadio, card.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), sampleField),
            "HTMX should get the sample's card alone, varying by its header.");
        Assert.AreEqual(
            (true, "Change lead", true, "lead-10002"),
            (linked, button.Groups["name"].Value, button.Groups["focused"].Success, checkedRadios),
            "The card should link to the lead, put the keyboard on Change, and check the lead's radio.");
    }

    /// <summary>
    /// Integration test to verify that an archived lead, whom the picker no longer lists, is still named, muted and
    /// followed 8px later by the Archived chip, with no radio checked.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_ArchivedLead_FollowsTheirLinkWithTheChip()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}?lead=10006", HtmxRequest.None)
            .ConfigureAwait(false);
        string chipped = string.Join("|", Html.ArchivedLinksWithTheirChip(page.Body));
        string button = FieldButton.Match(page.Body).Groups["name"].Value;
        string checkedRadios = Joined(CheckedRadio, page.Body);

        // Assert (Then)
        Assert.AreEqual(
            ("/components/filter-box?filter=Drew%20Stub", "Change lead", string.Empty),
            (chipped, button, checkedRadios),
            "The archived lead should be named, muted and chipped, with no radio checked.");
    }

    /// <summary>
    /// Integration test to verify that an identifier that names nobody leaves the field with no lead, rather than
    /// failing.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_UnknownLead_ShowsNoLead()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}?lead=99999", HtmxRequest.None)
            .ConfigureAwait(false);
        bool noLead = page.Body.Contains(">No lead</span>", StringComparison.Ordinal);
        string button = FieldButton.Match(page.Body).Groups["name"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, "Choose a lead"),
            (page.Status, noLead, button),
            "An identifier that names nobody should leave no lead chosen.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the field's button opens the picker and that Choose names the person
    /// chosen, in the field and in the address, and closes the picker: with HTMX, which replaces the card and puts the
    /// keyboard back on the field's button, and without it, when the browser sends the form itself and loads the page.
    /// The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="focused">The name of what has the keyboard afterward, or the tag of an element with none.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), "Change lead", DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.WithoutHtmx), "BODY", DisplayName = "Without HTMX")]
    [DataRow(nameof(Scripting.Off), "BODY", DisplayName = "With script off")]
    public async Task Choose_APerson_NamesThemAsTheLead(string scripting, string focused)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator picker = page.Locator("#lead-picker");
            ILocator chooseALead = page.GetByRole(
                AriaRole.Button,
                new PageGetByRoleOptions { Name = "Choose a lead", Exact = true });
            ILocator chooseLead = page.GetByRole(
                AriaRole.Button,
                new PageGetByRoleOptions { Name = "Choose lead", Exact = true });
            ILocator changeLead = page.GetByRole(
                AriaRole.Button,
                new PageGetByRoleOptions { Name = "Change lead", Exact = true });

            // Act (When)
            await chooseALead.ClickAsync().ConfigureAwait(false);
            await picker.GetByLabel("Casey Mockup").CheckAsync().ConfigureAwait(false);
            await chooseLead.ClickAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Address + "?lead=10004").ConfigureAwait(false);
            await changeLead.WaitForAsync().ConfigureAwait(false);
            string? lead = await page.Locator("#sample-field fieldset a").TextContentAsync().ConfigureAwait(false);
            bool open = await picker.EvaluateAsync<bool>("dialog => dialog.open").ConfigureAwait(false);
            string active = await page.EvaluateAsync<string>(
                    "() => document.activeElement.getAttribute('aria-label') ?? document.activeElement.tagName")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Casey Mockup", false, focused),
                (lead?.Trim(), open, active),
                "The field should name the person chosen, with the picker closed and the keyboard where it belongs.");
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
    /// Reads the ids a pattern finds in a text, in order.
    /// </summary>
    /// <param name="pattern">The pattern, whose group <c>id</c> holds each id.</param>
    /// <param name="text">The text.</param>
    /// <returns>The ids, in order, joined by spaces.</returns>
    private static string Joined(Regex pattern, string text)
    {
        return string.Join(" ", pattern.Matches(text).Select(static match => match.Groups["id"].Value));
    }

    #endregion Private Methods
}
