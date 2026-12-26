namespace HTMX.Test.Integration.Application.Web.Pages.Components.ProgressBar;

using System;
using System.Collections.Generic;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Progress bar page, at /components/progress-bar, run through the whole
/// application: invented tasks at three points on their way, each a field whose label says how far it has got, with a
/// bar drawn by the progress bar's tag helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/progress-bar";

    // What the page's bars say, each label beside its bar's own figures.
    private const string Said = "0 of 10 steps done = 0/10 | 42% = 42/100 | 7 of 10 steps done = 7/10"
        + " | 10 of 10 steps done = 10/10 | paused at 64% = 64/100 | stopped at 3 of 10 steps = 3/10";

    // An element that still carries the progress-bar attribute, which the tag helper takes away when it draws the bar.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnBar = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+progress-bar[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A bar, drawn, after the label that names it and says how far it has got: the label's own figures are the bar's.
    private static readonly Regex LabelledBar = new Regex(
        "<label for=\"(?<id>[a-z-]+)\">[^<]*: (?<label>[^<]+)</label>\\s*"
        + "<progress id=\"\\k<id>\" max=\"(?<max>\\d+)\" value=\"(?<value>\\d+)\" class=\"[^\"]*\\bh-2\\b[^\"]*\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // One selector list that names both browsers' part done, which each browser would drop whole.
    private static readonly Regex SharedRule = new Regex(
        "::-webkit-progress-value[^{]*,[^{]*::-moz-progress-bar|::-moz-progress-bar[^{]*,[^{]*::-webkit-progress-value",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A running job's progress bar, as Razor writes it: its label, which says the steps done, then the bar, out of 10,
    // drawn by the progress bar's tag helper.
    private static readonly Regex StepsBar = new Regex(
        "<label for=\"job-progress\">Working: (?<said>\\d+) of 10 steps done</label>\\s*"
        + "<progress id=\"job-progress\" max=\"10\" value=\"(?<value>\\d+)\" "
        + "class=\"[^\"]*\\bh-2\\b[^\"]*\"></progress>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every bar drawn, and each named by a label that says the same as its bar.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheBars()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnBar.Count(page.Body);
        string said = string.Join(
            " | ",
            LabelledBar.Matches(page.Body).Select(static match => string.Concat(
                match.Groups["label"].Value, " = ", match.Groups["value"].Value, "/", match.Groups["max"].Value)));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, Said),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, said),
            "The page should arrive whole, its heading unfocused, every bar drawn and named by a label that agrees.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole with its heading focused.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByABoostedLink_FocusesTheHeading()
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
    /// Integration test to verify that the stylesheet draws the part done in each browser's own pseudo-element, each
    /// in a rule of its own, since a browser drops a whole rule for one selector it does not know.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task GetStylesheet_ThePartDone_DrawsItInEachBrowsersOwnRule()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        string stylesheet = await browser.GetStringAsync(new Uri("/css/app.css", UriKind.Relative))
            .ConfigureAwait(false);
        bool webkit = stylesheet.Contains("::-webkit-progress-value", StringComparison.Ordinal);
        bool gecko = stylesheet.Contains("::-moz-progress-bar", StringComparison.Ordinal);
        bool shared = SharedRule.IsMatch(stylesheet);

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (webkit, gecko, shared),
            "The stylesheet should draw the part done for Edge and for Firefox, never in one rule.");
    }

    /// <summary>
    /// Integration test to verify that Start, sent by HTMX, answers the job and pushes its address, and that a poll of
    /// that address gets the job alone, still polling while it runs.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_StartedByHtmx_AnswersAJobThatPolls()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, []);

        // Act (When)
        Answer started = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        Answer poll = await Requests.GetAsync(browser, Address + "?job=10001", HtmxRequest.Partial)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "/components/progress-bar?job=10001", HttpStatusCode.OK, false),
            (started.Status, started.Headers["HX-Push-Url"], poll.Status, Html.IsWholePage(poll.Body)),
            "Start should answer the job and push its address, and a poll should get the job alone.");
        Assert.Contains(
            "hx-trigger=\"every 1s\"",
            poll.Body,
            "The job should poll while it runs.");
    }

    /// <summary>
    /// Integration test to verify that a running job draws its steps as a progress bar out of ten, named by a label
    /// that says the same steps, and that its Check again link loads the page at the job.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_ARunningJob_DrawsItsStepsAsAProgressBar()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, []);
        await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);

        // Act (When)
        Answer poll = await Requests.GetAsync(browser, Address + "?job=10001", HtmxRequest.Partial)
            .ConfigureAwait(false);
        Match bar = StepsBar.Match(poll.Body);
        bool check = poll.Body.Contains(
            "<a id=\"job-check\" href=\"/components/progress-bar?job=10001#job\">",
            StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (true, bar.Groups["value"].Value, true),
            (bar.Success, bar.Groups["said"].Value, check),
            "The job should draw a bar out of 10 steps named by a label that says them, and link to itself.");
    }

    /// <summary>
    /// Integration test to verify that an address naming a job that does not exist gets the page, which says so, with
    /// 404.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_UnknownJob_Answers404()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, Address + "?job=99999", HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.NotFound, true),
            (answer.Status, answer.Body.Contains("No job has the number 99999", StringComparison.Ordinal)),
            "An unknown job should get the page saying so, with 404.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Start runs a job whose bar the server moves every second, puts the job's
    /// address in the address bar, and, once the job has finished, stops asking and says so in a toast. The console
    /// reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Start_TheJob_PollsUntilItFinishes()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Start the job" })
                .ClickAsync()
                .ConfigureAwait(false);
            await page.Locator("#job-progress").WaitForAsync().ConfigureAwait(false);
            await page.WaitForURLAsync("**?job=10001").ConfigureAwait(false);
            await page.GetByText("Finished: all 10 steps are done.")
                .WaitForAsync(new LocatorWaitForOptions { Timeout = 20000 })
                .ConfigureAwait(false);
            await page.GetByText("Job 10001 has finished.").WaitForAsync().ConfigureAwait(false);
            int polling = await page.Locator("#job[hx-trigger]").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                0,
                polling,
                "The finished job should no longer poll.");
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
