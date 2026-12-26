namespace HTMX.Test.Integration.Application.Web.Pages.Components.Reorder;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Reorder list page, at /components/reorder, run through the whole application:
/// every part drawn, a move answered with the new order and its address, and, in Edge, a row dragged, one moved by its
/// button with HTMX and with script off, and a drag that could not be saved.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/reorder";

    // The ids of the steps, in the order their rows stand in.
    private const string Order =
        "() => [...document.querySelectorAll('[data-reorder-id]')].map(input => input.value.slice(-1)).join('')";

    // An element that still carries the reorder attribute, which the tag helper takes away when it draws a part. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+reorder[=\\s/>]",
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
    /// Integration test to verify that HTMX gets the form in the new order, with its address and a toast.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_AMove_AnswersTheNewOrder()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        KeyValuePair<string, string>[] form =
        [
            new KeyValuePair<string, string>("__RequestVerificationToken", token),
            new KeyValuePair<string, string>("step", "10001"),
            new KeyValuePair<string, string>("step", "10002"),
            new KeyValuePair<string, string>("down", "10001"),
        ];

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, $"{Address}?handler=Move", HtmxRequest.Partial, form)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, $"{Address}?step=10002&step=10001&step=10003&step=10004&step=10005"),
            (answer.Status, Html.IsWholePage(answer.Body), answer.Headers["HX-Replace-Url"]),
            "HTMX should get the form alone, and the address of the new order.");
        Assert.Contains(
            "Load the van is now 2 of 5. Nothing was kept.",
            answer.Body,
            "The answer should carry the toast.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a row dragged past two others stays there once it is saved, and that Escape
    /// puts a row back.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Drag_ARowByItsHandle_SavesTheOrderItIsDroppedIn()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await DragTheFirstBelowTheThirdAsync(page).ConfigureAwait(false);
            await page.Mouse.UpAsync().ConfigureAwait(false);
            await page.GetByText("Load the van is now 3 of 5.").WaitForAsync().ConfigureAwait(false);
            string dropped = await page.EvaluateAsync<string>(Order).ConfigureAwait(false);
            await DragTheFirstBelowTheThirdAsync(page).ConfigureAwait(false);
            string dragging = await page.EvaluateAsync<string>(Order).ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            await page.Mouse.UpAsync().ConfigureAwait(false);
            string putBack = await page.EvaluateAsync<string>(Order).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("23145", "31245", "23145"),
                (dropped, dragging, putBack),
                "The row should stay where it was dropped, and go back on Escape.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that when the server fails, the rows go back to the order it knows, and a toast
    /// says that something went wrong.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Drag_ThatCannotBeSaved_PutsTheRowsBack()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.RouteAsync(
                "**/*handler=Move*",
                static route => route.FulfillAsync(new RouteFulfillOptions { Status = 500 })).ConfigureAwait(false);
            await DragTheFirstBelowTheThirdAsync(page).ConfigureAwait(false);
            await page.Mouse.UpAsync().ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string order = await page.EvaluateAsync<string>(Order).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                "12345",
                order,
                "An order that was not saved should not stay on the page.");
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Move down moves its row and keeps the keyboard, with HTMX and with script
    /// off, when the handles are not on the page.
    /// </summary>
    /// <param name="scripting">How the browser runs script, by its name in <see cref="Scripting"/>.</param>
    /// <param name="handles">Whether the handles should show.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), true, DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), false, DisplayName = "With script off")]
    public async Task MoveDown_Pressed_KeepsTheKeyboardOnTheButton(string scripting, bool handles)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting)).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.FocusAsync("#down-10004").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await page.GetByText("Welcome the guests is now 5 of 5.").WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "down-10004").ConfigureAwait(false);
            bool shown = await page.Locator("[data-reorder-handle]").First.IsVisibleAsync().ConfigureAwait(false);
            string address = new Uri(page.Url).Query;

            // Assert (Then)
            Assert.AreEqual(
                ("down-10004", handles, "?step=10001&step=10002&step=10003&step=10005&step=10004"),
                (focused, shown, address),
                "The row should be last, its button keeping the keyboard, and the order in the address.");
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
    /// Drags the first row by its handle to just below the middle of the third, and holds it there.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns>A task that completes with the pointer still down.</returns>
    /// <exception cref="InvalidOperationException">A handle is not on the page.</exception>
    private static async Task DragTheFirstBelowTheThirdAsync(IPage page)
    {
        ILocator handles = page.Locator("[data-reorder-handle]");
        await handles.Nth(2).ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
        LocatorBoundingBoxResult from = await BoxOfAsync(handles.Nth(0)).ConfigureAwait(false);
        LocatorBoundingBoxResult to = await BoxOfAsync(handles.Nth(2)).ConfigureAwait(false);
        await page.Mouse.MoveAsync(from.X + (from.Width / 2), from.Y + (from.Height / 2)).ConfigureAwait(false);
        await page.Mouse.DownAsync().ConfigureAwait(false);
        await page.Mouse
            .MoveAsync(to.X + (to.Width / 2), to.Y + to.Height, new MouseMoveOptions { Steps = 8 })
            .ConfigureAwait(false);
    }

    private static async Task<LocatorBoundingBoxResult> BoxOfAsync(ILocator element)
    {
        return await element.BoundingBoxAsync().ConfigureAwait(false)
            ?? throw new InvalidOperationException("The handle should be on the page.");
    }

    #endregion Private Methods
}
