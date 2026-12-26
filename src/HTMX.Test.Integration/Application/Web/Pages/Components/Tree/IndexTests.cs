namespace HTMX.Test.Integration.Application.Web.Pages.Components.Tree;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Tree view page, at /components/tree, run through the whole application: every
/// part drawn, a folder answered with what is in it, and, in Edge, folders loaded as they open, with HTMX and with
/// script off, and a folder's checkbox following those in it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/tree";

    // Each checkbox of the tree: x for checked, - for partly checked, o for neither.
    private const string Boxes = "() => [...document.querySelectorAll('[data-tree-choice] > input')]"
        + ".map(box => box.indeterminate ? '-' : box.checked ? 'x' : 'o').join('')";

    // An element that still carries the tree attribute, which the tag helper takes away when it draws a part. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+tree[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole with every part drawn, its heading focused only when a
    /// boosted link loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public async Task Get_ThePage_DrawsEveryPart(string kind, bool focused)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, Enum.Parse<HtmxRequest>(kind)).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, focused, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, with every part drawn.");
    }

    /// <summary>
    /// Integration test to verify that a folder that opens gets its own level, whose folders load in their turn.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_AFolder_AnswersItsLevel()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, $"{Address}?handler=Folder&id=10001", HtmxRequest.Partial)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false),
            (answer.Status, Html.IsWholePage(answer.Body)),
            "HTMX should get a part of the page.");
        Assert.Contains(
            "id=\"folder-10002\" hx-get=\"/components/tree?id=10002&amp;handler=Folder\" hx-trigger=\"toggle once\"",
            answer.Body,
            "A folder in it should load as it opens too.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a folder shows what is in it once opened, and a folder in that one too:
    /// with HTMX by itself, and with script off by the link it holds.
    /// </summary>
    /// <param name="scripting">How the browser runs script, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.WithoutHtmx), DisplayName = "Without HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Open_AFolder_LoadsWhatIsInIt(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting)).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            foreach (string folder in new[] { "#folder-10001", "#folder-10008" })
            {
                await page.ClickAsync($"{folder} > summary").ConfigureAwait(false);
                if (scripting != nameof(Scripting.On))
                {
                    await page.ClickAsync($"{folder} > [data-inside] > a").ConfigureAwait(false);
                }

                await page.Locator($"{folder} > ul").WaitForAsync().ConfigureAwait(false);
            }

            bool shown = await page.GetByText("Invitation.docx").First.IsVisibleAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.IsTrue(
                shown,
                "Both folders should be open, the file in the second in sight.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a folder's checkbox shows a dash while only some of its files are checked,
    /// checks them all, and that the files alone are sent.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Check_AFolder_ChecksWhatIsInIt()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            string first = await page.EvaluateAsync<string>(Boxes).ConfigureAwait(false);
            await page.Locator("[data-action='check-branch']").First.CheckAsync().ConfigureAwait(false);
            string all = await page.EvaluateAsync<string>(Boxes).ConfigureAwait(false);
            await page.ClickAsync("label[for='share-10003']").ConfigureAwait(false);
            string some = await page.EvaluateAsync<string>(Boxes).ConfigureAwait(false);
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Share", Exact = true }).ClickAsync().ConfigureAwait(false);
            await page.GetByText("1 file chosen. Nothing was shared.").WaitForAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("-oxooo", "xxxooo", "-oxooo"),
                (first, all, some),
                "The folder's box should follow the boxes in it, and they it.");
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
