namespace HTMX.Test.Integration.Application.Web.Pages.Components;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Components page, at /components, run through the whole application: its cards are
/// in alphabetical order, one for each component's folder, each with its drawing, painted with the brand's tokens
/// alone, and every page it lists says how its component uses HTMX. In
/// Edge, every link is boosted, so HTMX loads the next page in place and the keyboard goes to its heading, Back
/// included.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // A component page a card leads to, by the address its link leads to.
    private static readonly Regex ListedPage = new Regex(
        "<a[^>]*\\shref=\"(/components/[^\"]+)\"[^>]*>(?<name>[^<]+)</a>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A drawing in the illustrations' file, by its id.
    private static readonly Regex Drawing = new Regex(
        "<symbol id=\"(?<name>[A-Za-z]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A card's use of a drawing.
    private static readonly Regex DrawingUse = new Regex(
        "<use href=\"/illustrations\\.svg#(?<name>[A-Za-z]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A color a drawing is painted with: a token, by its name, or anything else, whole.
    private static readonly Regex Paint = new Regex(
        "\\s(?:fill|stroke)=\"(?:var\\(--(?<token>[a-z-]+)\\)|(?<other>[^\"]+))\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Browser test to verify, in Edge, that a boosted link loads the next page in place, with its address pushed and
    /// the keyboard on its heading, and that Back, which HTMX answers by asking for the page again, puts the keyboard
    /// on the earlier page's heading. The console reports no error.
    /// </summary>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task BoostedLink_ThenBack_PutsTheKeyboardOnEachHeading()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync("/components").ConfigureAwait(false);
            ILocator focusedHeading = page.Locator("h1:focus");

            // Act (When)
            await page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Pager", Exact = true })
                .ClickAsync()
                .ConfigureAwait(false);
            await page.WaitForURLAsync("**/components/pager").ConfigureAwait(false);
            string? forward = await focusedHeading.TextContentAsync().ConfigureAwait(false);
            await page.GoBackAsync().ConfigureAwait(false);
            await page.WaitForURLAsync("**/components").ConfigureAwait(false);
            await page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Components", Level = 1 })
                .WaitForAsync()
                .ConfigureAwait(false);
            string? back = await focusedHeading.TextContentAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Pager", "Components"),
                (forward, back),
                "Each page's heading should take the keyboard, Back's included.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Integration test to verify that the page has a card for every component, in alphabetical order.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_Cards_AreEveryComponentInAlphabeticalOrder()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        const string Folder = "HTMX.Application.Web.Pages.Components.";
        int components = typeof(ExampleSource).Assembly.GetTypes()
            .Count(static type => type.Name == "IndexModel"
                && type.Namespace?.StartsWith(Folder, StringComparison.Ordinal) == true);

        // Act (When)
        Answer page = await Requests.GetAsync(browser, "/components", HtmxRequest.None).ConfigureAwait(false);
        string[] names = [.. ListedPage.Matches(page.Body).Select(static link => link.Groups["name"].Value)];
        string[] sorted = [.. names.Order(StringComparer.OrdinalIgnoreCase)];

        // Assert (Then)
        Assert.HasCount(components, names, "Every component should have a card.");
        CollectionAssert.AreEqual(sorted, names, "The cards should be in alphabetical order.");
    }

    /// <summary>
    /// Integration test to verify that every card shows a drawing the illustrations' file holds, and that the file holds
    /// none that no card shows.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_Cards_EachShowTheirOwnDrawing()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer file = await Requests.GetAsync(browser, "/illustrations.svg", HtmxRequest.None).ConfigureAwait(false);
        string[] held = [.. Drawing.Matches(file.Body).Select(static symbol => symbol.Groups["name"].Value)];

        // Act (When)
        Answer page = await Requests.GetAsync(browser, "/components", HtmxRequest.None).ConfigureAwait(false);
        string[] shown = [.. DrawingUse.Matches(page.Body).Select(static use => use.Groups["name"].Value)];

        // Assert (Then)
        Assert.HasCount(ListedPage.Matches(page.Body).Count, shown, "Every card should show a drawing.");
        CollectionAssert.AreEquivalent(held, shown, "The file should hold each card's drawing, once, and no other.");
    }

    /// <summary>
    /// Integration test to verify that the drawings are painted with the brand's tokens alone, so that they follow the
    /// theme, and that the page gives each of those tokens a system color for when the system forces its own.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_Drawings_ArePaintedWithTokensThePageForces()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer page = await Requests.GetAsync(browser, "/components", HtmxRequest.None).ConfigureAwait(false);

        // Act (When)
        Answer file = await Requests.GetAsync(browser, "/illustrations.svg", HtmxRequest.None).ConfigureAwait(false);
        MatchCollection paints = Paint.Matches(file.Body);
        string[] literal =
        [
            .. paints.Select(static paint => paint.Groups["other"].Value)
                .Where(static color => color.Length > 0 && color != "none")
                .Distinct(),
        ];
        string[] unforced =
        [
            .. paints.Select(static paint => paint.Groups["token"].Value)
                .Where(static token => token.Length > 0)
                .Distinct()
                .Where(token => !page.Body.Contains($"forced-colors:[--{token}:", StringComparison.Ordinal)),
        ];

        // Assert (Then)
        Assert.IsNotEmpty(paints, "The drawings should be painted.");
        Assert.IsEmpty(literal, "Colors that are not tokens: " + string.Join(", ", literal));
        Assert.IsEmpty(unforced, "Tokens with no system color: " + string.Join(", ", unforced));
    }

    /// <summary>
    /// Integration test to verify that every component page the Components page lists has an HTMX section, which says
    /// how the component uses HTMX or that it needs none.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_EveryPageListed_HasAnHtmxSection()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer components = await Requests.GetAsync(browser, "/components", HtmxRequest.None).ConfigureAwait(false);
        MatchCollection listed = ListedPage.Matches(components.Body);
        List<string> without = [];

        // Act (When)
        foreach (Match link in listed)
        {
            string address = link.Groups[1].Value;
            Answer page = await Requests.GetAsync(browser, address, HtmxRequest.None).ConfigureAwait(false);
            if (!page.Body.Contains("<h2 id=\"htmx-heading\">HTMX</h2>", StringComparison.Ordinal))
            {
                without.Add(address);
            }
        }

        // Assert (Then)
        Assert.IsNotEmpty(listed, "The Components page should list the component pages.");
        Assert.IsEmpty(without, "Pages with no HTMX section: " + string.Join(", ", without));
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
