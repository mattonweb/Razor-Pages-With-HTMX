namespace HTMX.Test.Integration.Application.Web.Pages.Components.MultiSelect;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Multi-select page, at /components/multi-select, run through the whole
/// application: every part drawn, and, in Edge, people added and taken away with HTMX and with script off.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/multi-select";

    // The names on the tags, and what the line under the box says.
    private const string Read = "() => [...document.querySelectorAll('#people-chosen li')]"
        + ".map(tag => tag.innerText.trim()).join() + ': ' + document.getElementById('people-said').innerText";

    // An element that still carries the multi-select attribute, which the tag helper takes away when it draws a part. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+multi-select[=\\s/>]",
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
    /// Integration test to verify that HTMX gets the form with the person's tag, and what was done for the line under
    /// it, which stays on the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_APersonAdded_SaysSoInTheStatusLine()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, $"{Address}?person=10011&find=jordan", HtmxRequest.Partial)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false),
            (answer.Status, Html.IsWholePage(answer.Body)),
            "HTMX should get a part of the page.");
        Assert.Contains(
            "hx-swap=\"innerHTML\">Jordan Demo added. 2 people are chosen.</hx-partial>",
            answer.Body,
            "The answer should say who was added.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a suggestion chosen from the keyboard becomes a tag and leaves the input
    /// empty with the keyboard in it, and that Remove gives the keyboard to the next Remove.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Choose_ThenRemove_KeepsTheKeyboardWhereTheNextPressIs()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.FocusAsync("#find").ConfigureAwait(false);
            await page.Keyboard.TypeAsync("blake").ConfigureAwait(false);
            await page.Locator("#find-suggestions:not([hidden]) [role=option]").WaitForAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("ArrowDown").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await page.GetByText("Blake Prototype added.").WaitForAsync().ConfigureAwait(false);
            string added = await page.EvaluateAsync<string>(Read).ConfigureAwait(false);
            string onInput = await PageWaits.ForFocusAsync(page, "find").ConfigureAwait(false);
            string text = await page.InputValueAsync("#find").ConfigureAwait(false);
            await page.ClickAsync("#remove-10011").ConfigureAwait(false);
            await page.GetByText("Pat Example removed.").WaitForAsync().ConfigureAwait(false);
            string removed = await page.EvaluateAsync<string>(Read).ConfigureAwait(false);
            string onNext = await PageWaits.ForFocusAsync(page, "remove-10013").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Pat Example,Sam Sample,Blake Prototype: Blake Prototype added. 3 people are chosen.", "find", string.Empty),
                (added, onInput, text),
                "The person should have a tag, and the input be ready for the next.");
            Assert.AreEqual(
                ("Sam Sample,Blake Prototype: Pat Example removed. 2 people are chosen.", "remove-10013"),
                (removed, onNext),
                "The tag should be gone, with the keyboard on the next Remove.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that with no script Add adds the person typed, and Remove takes one away.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Add_WithScriptOff_AddsWhatWasTyped()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.Off).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.FillAsync("#find", "blake").ConfigureAwait(false);
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Add", Exact = true }).ClickAsync().ConfigureAwait(false);
            await page.GetByText("Blake Prototype added.").WaitForAsync().ConfigureAwait(false);
            await page.ClickAsync("#remove-10013").ConfigureAwait(false);
            await page.GetByText("Sam Sample removed.").WaitForAsync().ConfigureAwait(false);
            string said = await page.InnerTextAsync("#people-said").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                "Sam Sample removed. 2 people are chosen.",
                said,
                "Each press should load the page with the people as they now are.");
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
