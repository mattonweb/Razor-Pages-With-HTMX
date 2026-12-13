namespace HTMX.Test.Integration.Application.Web.Pages.Components.BrowserFrame;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Browser frame page, at /components/browser-frame, run through the whole
/// application: two views of it, each in a frame drawn by the browser frame's tag helper, which sits in the page's own
/// folder, under the address that shows it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/browser-frame";

    // An element that still carries the browser-frame attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+browser-frame[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A frame: a figure named by the element that holds its address.
    private static readonly Regex Frame = new Regex(
        "<figure[^>]*\\saria-labelledby=\"(?<address>[a-z-]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An address, by its id.
    private static readonly Regex AddressText = new Regex(
        "<span[^>]*\\sid=\"(?<id>[a-z-]+-address)\"[^>]*>(?<address>[^<]+)<",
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
    /// address, the addresses those of the home page and the Carousel page's second slide on the host asked for, and
    /// each frame's circles hidden.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsTwoViewsUnderTheirAddresses()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string host = browser.BaseAddress!.Authority;

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string frames = string.Join(
            ",",
            Frame.Matches(page.Body).Select(static match => match.Groups["address"].Value));
        string addresses = string.Join(
            ",",
            AddressText.Matches(page.Body).Select(static match => match.Groups["address"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("home-address,carousel-address", $"{host}/,{host}/components/carousel?slide=2", 2),
            (frames, addresses, Dots.Count(page.Body)),
            "Each frame should be named by its address, on the host asked for, with its circles hidden.");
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
