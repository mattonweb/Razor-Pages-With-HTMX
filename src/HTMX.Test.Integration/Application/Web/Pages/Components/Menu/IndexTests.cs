namespace HTMX.Test.Integration.Application.Web.Pages.Components.Menu;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Menu page, at /components/menu, run through the whole application: a record's
/// actions in a menu, drawn by the menu's tag helper, which sits in the page's own folder, and opened by a button that
/// names it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/menu";

    // An element that still carries the menu attribute, which the menu's tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that the layout's menu: variant, in a class, does not count.
    private static readonly Regex UndrawnMenu = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+menu[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A menu the tag helper drew, by the width only the menu itself has, and its id, in whichever order the element
    // writes them. A class's > is written &gt;, so no > ends the element early.
    private static readonly Regex DrawnMenu = new Regex(
        "<div(?=[^>]*\\sclass=\"[^\"]*\\bmin-w-\\[180px\\])(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An item the tag helper drew, by the height and width every item has, and its color: the text's or the danger's.
    private static readonly Regex DrawnItem = new Regex(
        "class=\"[^\"]*\\bh-control w-full\\b[^\"]*\\s(?<color>text-fg|text-danger)\\s",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A button that opens a menu, and the id of the menu it names.
    private static readonly Regex Opener = new Regex(
        "\\spopovertarget=\"(?<id>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the menu's tag helper, found by the application in its new folder, draws the page's
    /// menu with three items and the danger item last, leaving no element with the attribute that names a menu or one
    /// of its parts.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheMenuWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnMenu.Count(page.Body);
        int menus = DrawnMenu.Count(page.Body);
        string items = string.Join(
            " ",
            DrawnItem.Matches(page.Body).Select(static match => match.Groups["color"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 1, "text-fg text-fg text-fg text-danger"),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, menus, items),
            "The page should arrive whole, its heading unfocused, with its menu and items drawn by the tag helper.");
    }

    /// <summary>
    /// Integration test to verify that the page's menu has one button that opens it, and that the button names the
    /// menu the page holds, so that the button opens something and the menu is in reach.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_OpensTheMenuFromOneButton()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string menus = IdsIn(DrawnMenu, page.Body);
        string opened = IdsIn(Opener, page.Body);

        // Assert (Then)
        Assert.AreEqual(
            ("sample-menu", "sample-menu"),
            (menus, opened),
            "The page's one menu should be opened by one button, and the button should open that menu.");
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
