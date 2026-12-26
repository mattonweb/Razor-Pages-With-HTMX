namespace HTMX.Test.Integration.Application.Web.Pages;

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the comparison page, at /comparison, run through the whole application: each of its
/// links leads to a component page's HTMX section. In Edge, the keyboard starts at that section too.
/// </summary>
[TestClass]
public sealed class ComparisonTests : IDisposable
{
    #region Private Fields

    // The page, and the id of the section its links lead to on a component's page.
    private const string Address = "/comparison";
    private const string SectionId = "htmx-heading";

    // Says whether the browser has gone to the section: it does so once the stylesheet is there and the page can be
    // drawn, which can be after the page has been read whole.
    private const string AtSection = "id => document.querySelector(':target')?.id === id";

    // Says whether the keyboard is on something inside the HTMX section.
    private const string KeyboardInSection =
        "() => document.activeElement.closest('[aria-labelledby=\"htmx-heading\"]') !== null";

    // A link to a part of a component's page, by the page's address and the part's id.
    private static readonly Regex SectionLink = new Regex(
        "<a[^>]*\\shref=\"(?<page>/components/[^\"#]+)#(?<id>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that every link to a part of a component's page names a part that page has.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_EveryLinkToASection_LeadsToOneThatExists()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer comparison = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        MatchCollection links = SectionLink.Matches(comparison.Body);
        List<string> broken = [];

        // Act (When)
        foreach (Match link in links)
        {
            string address = link.Groups["page"].Value;
            string id = link.Groups["id"].Value;
            Answer page = await Requests.GetAsync(browser, address, HtmxRequest.None).ConfigureAwait(false);
            if (!page.Body.Contains("id=\"" + id + "\"", StringComparison.Ordinal))
            {
                broken.Add(address + "#" + id);
            }
        }

        // Assert (Then)
        Assert.IsNotEmpty(links, "The comparison should link to the components that show it.");
        Assert.IsEmpty(broken, "Links that lead nowhere: " + string.Join(", ", broken));
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a link to a component's HTMX section starts the keyboard there: the next
    /// Tab goes to the section's first control, not to the top of the page. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task SectionLink_Followed_StartsTheKeyboardAtTheSection()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Dialog", Exact = true })
                .ClickAsync()
                .ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, "/components/dialog").ConfigureAwait(false);
            await page.WaitForFunctionAsync(AtSection, SectionId).ConfigureAwait(false);
            await page.Keyboard.PressAsync("Tab").ConfigureAwait(false);
            bool inSection = await page.EvaluateAsync<bool>(KeyboardInSection).ConfigureAwait(false);

            // Assert (Then)
            Assert.EndsWith("#" + SectionId, page.Url, "The address should name the section.");
            Assert.IsTrue(inSection, "The keyboard should go on from the section, not from the top of the page.");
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
}
