namespace HTMX.Test.Integration.Application.Web.Pages.Components.CodeSample;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Code sample page, at /components/code-sample, run through the whole
/// application: the command that starts it and the Carousel page's controls, each drawn by the code sample's tag
/// helper, which sits in the page's own folder, with a Copy button that the application's script answers.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/code-sample";

    // The lines of the Terminal sample, as Copy should write them: the command without its prompt, and what it prints.
    private const string RunLines = "dotnet run --project src/HTMX.Application.Web\n"
        + "info: Microsoft.Hosting.Lifetime[14]\n"
        + "      Now listening on: http://localhost:5049";

    // An element that still carries the code-sample attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+code-sample[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A sample's lines: a region that takes the keyboard, and the id of what names it.
    private static readonly Regex Lines = new Regex(
        "<pre(?=[^>]*\\srole=\"region\")(?=[^>]*\\stabindex=\"0\")[^>]*\\saria-labelledby=\"(?<title>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A prompt, hidden from assistive technology, and what it says.
    private static readonly Regex Prompt = new Regex(
        "<span(?=[^>]*\\saria-hidden=\"true\")[^>]*\\sdata-prompt[^>]*>(?<prompt>[^<]*)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A marked line, on the accent's soft color.
    private static readonly Regex MarkedLine = new Regex(
        "<span(?=[^>]*\\sclass=\"[^\"]*\\bbg-accent-subtle\\b)[^>]*\\sdata-code-line",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A Copy button, which the script answers.
    private static readonly Regex CopyButton = new Regex(
        "<button[^>]*\\sdata-action=\"copy-code\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, each sample's lines a region
    /// named by a title on the page, the prompts hidden, one line marked, and a Copy button to each sample.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsBothSamples()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        string[] titles = Lines.Matches(page.Body).Select(static match => match.Groups["title"].Value).ToArray();
        bool named = titles.All(title => page.Body.Contains($"id=\"{title}\"", StringComparison.Ordinal));
        string prompts = string.Concat(Prompt.Matches(page.Body).Select(static match => match.Groups["prompt"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (5, true, "$1234", 1, 6),
            (titles.Length, named, prompts, MarkedLine.Count(page.Body), CopyButton.Count(page.Body)),
            "The samples and the examples' code should be named regions, one line marked, each with a Copy button.");
    }

    /// <summary>
    /// Browser test to verify that Copy writes the sample's lines to the clipboard without their prompts and says so,
    /// and that with script off it is not on the page.
    /// </summary>
    /// <param name="scripting">Whether the browser runs script, by its name in <see cref="Scripting"/>.</param>
    /// <param name="copied">What the clipboard should hold, or an empty string when there is no Copy to press.</param>
    /// <param name="said">What the status should say once Copy is pressed.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), RunLines, "Copied", DisplayName = "With script on")]
    [DataRow(nameof(Scripting.Off), "", "", DisplayName = "With script off")]
    public async Task Copy_Pressed_CopiesTheLinesWithoutTheirPrompts(string scripting, string copied, string said)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator copy = page.Locator("#run [data-action='copy-code']");
            bool shown = await copy.IsVisibleAsync().ConfigureAwait(false);
            string clipboard = string.Empty;
            string status = string.Empty;

            // Act (When)
            if (shown)
            {
                // The clipboard is stood in for, so that the test reads what was written without asking the browser's
                // permission.
                await page.EvaluateAsync(
                        "() => { navigator.clipboard.writeText = async (text) => { window.copiedText = text; }; }")
                    .ConfigureAwait(false);
                await copy.ClickAsync().ConfigureAwait(false);
                await page.Locator("#run [role='status']", new PageLocatorOptions { HasText = said })
                    .WaitForAsync()
                    .ConfigureAwait(false);
                clipboard = await page.EvaluateAsync<string>("() => window.copiedText ?? ''").ConfigureAwait(false);
                status = await page.Locator("#run [role='status']").TextContentAsync().ConfigureAwait(false)
                    ?? string.Empty;
            }

            // Assert (Then)
            Assert.AreEqual(
                (copied.Length > 0, copied, said),
                (shown, clipboard, status),
                "Copy should be there only with script, and copy the lines without their prompts, saying so.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Copy beside a link to share copies the link, that the example's own Copy,
    /// which holds it, copies the example's code instead, and that each says so in its own status.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Copy_BesideALink_CopiesTheLinkAlone()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.EvaluateAsync(
                    "() => { navigator.clipboard.writeText = async (text) => { window.copiedText = text; }; }")
                .ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#share [data-action='copy-code']").ConfigureAwait(false);
            await page.Locator("#share [role='status']", new PageLocatorOptions { HasText = "Copied" })
                .WaitForAsync()
                .ConfigureAwait(false);
            string link = await page.EvaluateAsync<string>("() => window.copiedText").ConfigureAwait(false);
            await page.ClickAsync("[data-action='copy-code'][aria-describedby='value-heading']").ConfigureAwait(false);
            await page.WaitForFunctionAsync("() => window.copiedText.startsWith('<div')").ConfigureAwait(false);
            string code = await page.EvaluateAsync<string>("() => window.copiedText").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("https://atlas.example/projects/harbor-lane?view=team", true),
                (link, code.StartsWith("<div field code-sample=\"field\"", StringComparison.Ordinal)),
                "Each Copy should copy what is its own: the link, and the example's code.");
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
