namespace HTMX.Test.Integration.Application.Web.Pages.Components.WindowFrame;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Window frame page, at /components/window-frame, run through the whole
/// application: the console that runs it and its About box, each in a frame drawn by the window frame's tag helper,
/// which sits in the page's own folder, under a title bar that names it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/window-frame";

    // An element that still carries the window-frame attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+window-frame[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A frame: a figure named by the element that holds its title.
    private static readonly Regex Frame = new Regex(
        "<figure[^>]*\\saria-labelledby=\"(?<title>[a-z-]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A title, by its id.
    private static readonly Regex TitleText = new Regex(
        "<span[^>]*\\sid=\"(?<id>[a-z-]+-title)\"[^>]*>(?<title>[^<]+)<",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The circles, hidden from assistive technology.
    private static readonly Regex Dots = new Regex(
        "<span(?=[^>]*\\saria-hidden=\"true\")[^>]*><span></span><span></span><span></span></span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, two frames each named by its
    /// title, the console listening on the scheme and host asked for, and each frame's circles hidden.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsTwoWindowsUnderTheirTitles()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string listening = $"Now listening on: {browser.BaseAddress!.Scheme}://{browser.BaseAddress.Authority}<";

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string frames = string.Join(
            ",",
            Frame.Matches(page.Body).Select(static match => match.Groups["title"].Value));
        string titles = string.Join(
            ",",
            TitleText.Matches(page.Body).Select(static match => match.Groups["title"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("console-title,about-title", "Terminal: dotnet run,About HTMLX Pages", 2, true),
            (frames, titles, Dots.Count(page.Body), page.Body.Contains(listening, StringComparison.Ordinal)),
            "Each frame should be named by its title, with its circles hidden, the console on the address asked for.");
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
