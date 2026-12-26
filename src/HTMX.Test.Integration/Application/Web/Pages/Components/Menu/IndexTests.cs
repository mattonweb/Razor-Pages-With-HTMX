namespace HTMX.Test.Integration.Application.Web.Pages.Components.Menu;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Menu page, at /components/menu, run through the whole application: its
/// menus, drawn by the menu's tag helper, which sits in the page's own folder, each opened by a button that names it;
/// and, in Edge, an item pressed by its key and a table shaped by the choices in a menu.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/menu";

    // The ids of the page's menus, in order.
    private const string EveryMenu = "contact-menu places-menu view-menu send-menu depot-menu";

    // An element that still carries the menu attribute, which the menu's tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that the layout's menu: variant, in a class, does not count.
    private static readonly Regex UndrawnMenu = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+menu[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A menu the tag helper drew, by the width only the menu itself has, and its id, in whichever order the element
    // writes them; it may be a form or a nav. A class's > is written &gt;, so no > ends the element early.
    private static readonly Regex DrawnMenu = new Regex(
        "<(?:div|form|nav)(?=[^>]*\\sclass=\"[^\"]*\\bmin-w-\\[180px\\])(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A button that opens a menu, and the id of the menu it names. One that hides its menu says so after the id.
    private static readonly Regex Opener = new Regex(
        "\\spopovertarget=\"(?<id>[^\"]+)\"(?!\\s+popovertargetaction)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the menu's tag helper, found by the application in its new folder, draws each of the
    /// page's five menus, leaving no element with the attribute that names a menu or one of its parts.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEachMenuWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnMenu.Count(page.Body);
        int menus = DrawnMenu.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 5),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, menus),
            "The page should arrive whole, its heading unfocused, with its five menus drawn by the tag helper.");
    }

    /// <summary>
    /// Integration test to verify that each menu on the page has one button that opens it, and that the button names a
    /// menu the page holds, so that each button opens something and each menu is in reach.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_OpensEachMenuFromOneButton()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string menus = IdsIn(DrawnMenu, page.Body);
        string opened = IdsIn(Opener, page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (EveryMenu, EveryMenu),
            (menus, opened),
            "Each menu should be opened by one button, and each button should open a menu on the page.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that an item's key presses it while its menu is open, closing the menu and
    /// giving the keyboard back to its button, and does nothing while the menu is closed. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Key_OfAnItem_PressesItOnlyWhileItsMenuIsOpen()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("e").ConfigureAwait(false);
            await page.ClickAsync("#contact-open").ConfigureAwait(false);
            await page.Keyboard.PressAsync("d").ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string said = await edge.Toast.InnerTextAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "contact-open").ConfigureAwait(false);
            int open = await page.Locator(":popover-open").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.StartsWith(
                "Duplicate was pressed.",
                said,
                "Only the key pressed while the menu was open should press an item.");
            Assert.AreEqual(
                ("contact-open", 0),
                (focused, open),
                "The menu should close, the keyboard back on its button.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a choice in the menu changes the table and the address: at once with HTMX,
    /// the menu staying open, and by Apply with script off.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="open">How many menus should be open after it.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), 1, DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), 0, DisplayName = "With script off")]
    public async Task Choose_AColumn_ChangesTheTable(string scripting, int open)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.ClickAsync("#view-open").ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#view-menu input[value='status']").ConfigureAwait(false);
            if (mode == Scripting.Off)
            {
                await page.ClickAsync("#view-menu button").ConfigureAwait(false);
            }

            await PageWaits.ForAddressAsync(page, $"{Address}?show=site&sort=name").ConfigureAwait(false);
            string[] columns = [.. await page.Locator("#view-table th").AllInnerTextsAsync().ConfigureAwait(false)];
            int menus = await page.Locator(":popover-open").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Supplier Site", open),
                (string.Join(" ", columns), menus),
                "The table should lose the column, and the menu stay open with HTMX.");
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
    /// Reads the menu ids a pattern finds in a text, in order, each as often as it is found.
    /// </summary>
    /// <param name="pattern">The pattern, whose group <c>id</c> is a menu's id.</param>
    /// <param name="text">The text.</param>
    /// <returns>The ids, in order, joined by spaces.</returns>
    private static string IdsIn(Regex pattern, string text)
    {
        return string.Join(" ", pattern.Matches(text).Select(static match => match.Groups["id"].Value));
    }

    #endregion Private Methods
}
