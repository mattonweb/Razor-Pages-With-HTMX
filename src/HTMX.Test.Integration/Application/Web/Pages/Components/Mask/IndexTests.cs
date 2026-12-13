namespace HTMX.Test.Integration.Application.Web.Pages.Components.Mask;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Mask page, at /components/mask, run through the whole application: the
/// application's illustration cut to each of the brand's shapes by the mask's tag helper, which sits in the page's own
/// folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/mask";

    // An element that still carries the mask attribute, which the tag helper takes away when it draws a shape. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+mask[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A masked picture: an image with no text alternative, square and clipped to a polygon, then the shape's name.
    private static readonly Regex Masked = new Regex(
        "<img(?=[^>]*\\salt=\"\")[^>]*\\sclass=\"[^\"]*aspect-square \\[clip-path:(?<polygon>polygon\\([^)]+\\))\\]\""
        + "[^>]*>\\s*<code>mask=\"(?<shape>[a-z]+)\"</code>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every mask drawn, and the illustration cut to each
    /// of the four shapes in the brand's order.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsEachShape()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string shapes = string.Join(
            ",",
            Masked.Matches(page.Body).Select(static match => match.Groups["shape"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            "hexagon,diamond,pentagon,star",
            shapes,
            "The illustration should be cut to each shape, in the brand's order.");
    }

    /// <summary>
    /// Integration test to verify that the stylesheet the application serves draws each shape's polygon, so that
    /// Tailwind found every shape's class whole in the tag helper.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_Stylesheet_DrawsEveryShape()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);

        // Act (When)
        string stylesheet = await browser.GetStringAsync(new Uri("/css/app.css", UriKind.Relative))
            .ConfigureAwait(false);
        string[] missing = [.. Masked.Matches(page.Body)
            .Select(static match => "clip-path: " + match.Groups["polygon"].Value.Replace('_', ' '))
            .Where(rule => !stylesheet.Contains(rule, StringComparison.Ordinal))];

        // Assert (Then)
        Assert.AreEqual(
            (4, 0),
            (Masked.Count(page.Body), missing.Length),
            "The stylesheet should draw every shape's polygon, not: " + string.Join(" | ", missing));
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
