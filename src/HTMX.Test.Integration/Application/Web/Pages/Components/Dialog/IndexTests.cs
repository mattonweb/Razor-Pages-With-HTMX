namespace HTMX.Test.Integration.Application.Web.Pages.Components.Dialog;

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
/// Contains integration tests for the Dialog page, at /components/dialog, run through the whole application: a dialog,
/// one of each other size, a confirm dialog in each of its tones and a preview dialog, drawn by the dialog's tag helper,
/// which sits in the page's own folder, each opened by a button that names it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/dialog";

    // An element that still carries the dialog attribute, which the dialog's tag helper takes away when it draws one.
    private static readonly Regex UndrawnDialog = new Regex(
        "<[a-z]+\\b[^>]*\\sdialog[=\\s>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A dialog the tag helper drew, by the shadow only the dialog itself has, and its id.
    private static readonly Regex DrawnDialog = new Regex(
        "<dialog\\b[^>]*\\sid=\"(?<id>[^\"]+)\"[^>]*\\bshadow-popup\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A button that opens a dialog, and the id of the dialog it names.
    private static readonly Regex Opener = new Regex(
        "\\scommandfor=\"(?<id>[^\"]+)\"\\s+command=\"show-modal\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the dialog's tag helper, found by the application in its new folder, draws the page's
    /// nine dialogs and one for each of its three files, leaving no element with the attribute that names a dialog or
    /// one of its parts.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEveryDialogWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnDialog.Count(page.Body);
        int drawn = DrawnDialog.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 12),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn),
            "The page should arrive whole, its heading unfocused, with its twelve dialogs drawn by the tag helper.");
    }

    /// <summary>
    /// Integration test to verify that each dialog on the page has one button that opens it, and that each such button
    /// names a dialog the page holds, so that no button opens nothing and no dialog is out of reach.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_OpensEachDialogFromOneButton()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string dialogs = IdsIn(DrawnDialog, page.Body);
        string opened = IdsIn(Opener, page.Body);

        // Assert (Then)
        Assert.AreEqual(
            dialogs,
            opened,
            "Each dialog should be opened by one button, and each button should open a dialog on the page.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that an extra large dialog fills a phone's window, edge to edge, and is a box
    /// in the middle of a wider one.
    /// </summary>
    /// <param name="window">The window's width.</param>
    /// <param name="left">Where the dialog should start.</param>
    /// <param name="width">How wide the dialog should be.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(375, 0, 375, DisplayName = "On a phone")]
    [DataRow(1200, 88, 1024, DisplayName = "In a wide window")]
    public async Task Open_AnExtraLargeDialog_FillsAPhoneAlone(int window, int left, int width)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(window, 800).ConfigureAwait(false);
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("[commandfor='extra-large-dialog']").ConfigureAwait(false);
            LocatorBoundingBoxResult? box = await page.Locator("#extra-large-dialog").BoundingBoxAsync()
                .ConfigureAwait(false);
            float? middle = box?.Y + (box?.Height / 2);

            // Assert (Then)
            Assert.AreEqual(
                ((float)left, (float)width, 400f),
                (box?.X, box?.Width, middle),
                "An extra large dialog should fill a phone's window, and be in the middle of a wider one.");
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Escape closes a dialog, and not one that stays until it is answered.
    /// </summary>
    /// <param name="dialog">The dialog's id.</param>
    /// <param name="open">Whether it should still be open.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow("small-dialog", false, DisplayName = "One that closes")]
    [DataRow("answer-dialog", true, DisplayName = "One that stays until answered")]
    public async Task Escape_InADialog_ClosesItUnlessItNeedsAnAnswer(string dialog, bool open)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.ClickAsync($"[commandfor='{dialog}'][command='show-modal']").ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            bool visible = await page.Locator("#" + dialog).IsVisibleAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                open,
                visible,
                "Escape should close a dialog that does not need an answer.");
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
    /// Reads the dialog ids a pattern finds in a text, in order, each as often as it is found.
    /// </summary>
    /// <param name="pattern">The pattern, whose group <c>id</c> is a dialog's id.</param>
    /// <param name="text">The text.</param>
    /// <returns>The ids, in order, joined by spaces.</returns>
    private static string IdsIn(Regex pattern, string text)
    {
        List<string> ids = [.. pattern.Matches(text).Select(static match => match.Groups["id"].Value)];
        ids.Sort(StringComparer.Ordinal);
        return string.Join(" ", ids);
    }

    #endregion Private Methods
}
