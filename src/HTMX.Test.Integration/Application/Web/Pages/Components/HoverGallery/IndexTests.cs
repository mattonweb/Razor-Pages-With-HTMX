namespace HTMX.Test.Integration.Application.Web.Pages.Components.HoverGallery;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Hover gallery page, at /components/hover-gallery, run through the whole
/// application: the tour's first four slides in one frame, the one shown chosen by where the pointer is, drawn by the
/// hover gallery's tag helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/hover-gallery";

    // An element that still carries the hover-gallery attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+hover-gallery[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The gallery: one image, named, holding its pictures and then its zones.
    private static readonly Regex Gallery = new Regex(
        "<div(?=[^>]*\\srole=\"img\")[^>]*\\sid=\"tour-preview\"[^>]*\\saria-label=\"(?<name>[^\"]+)\"[^>]*>"
        + "(?<inside>.*?)\\s*</div>\\s*<p>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // A picture's icon, by its name in the sprite.
    private static readonly Regex PictureIcon = new Regex(
        "<div[^>]*>\\s*<svg[^>]*>\\s*<use href=\"[^\"#]*#(?<icon>[a-z-]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A zone.
    private static readonly Regex Zone = new Regex(
        "<span></span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, and the gallery one image named
    /// for the tour's first four slides, holding a picture and a zone for each.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsTheGallery()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Razor writes the apostrophe as a character reference.
        const string Name = "The tour&#x27;s first four slides: Organizations, Users, History and Components";

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Match gallery = Gallery.Match(page.Body);
        string inside = gallery.Groups["inside"].Value;
        string icons = string.Join(",", PictureIcon.Matches(inside).Select(static icon => icon.Groups["icon"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (Name, "building,users,history,palette", 4),
            (gallery.Groups["name"].Value, icons, Zone.Count(inside)),
            "The gallery should be one named image, with a picture and a zone for each of the four slides.");
    }

    /// <summary>
    /// Browser test to verify that the pointer over each quarter of the gallery shows that slide's picture, and that
    /// the first shows again when the pointer leaves.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Pointer_AcrossTheGallery_ShowsEachPictureInTurn()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator frame = page.Locator("#tour-preview");
            await frame.ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            LocatorBoundingBoxResult? box = await frame.BoundingBoxAsync().ConfigureAwait(false);
            Assert.IsNotNull(box, "The gallery should be on the page.");
            string[] shown = new string[5];

            // Act (When)
            for (int quarter = 0; quarter < 4; quarter++)
            {
                float across = box.X + (box.Width * ((quarter * 0.25f) + 0.125f));
                await page.Mouse.MoveAsync(across, box.Y + (box.Height / 2)).ConfigureAwait(false);
                shown[quarter] = await ShownAsync(page).ConfigureAwait(false);
            }

            await page.Mouse.MoveAsync(1, 1).ConfigureAwait(false);
            shown[4] = await ShownAsync(page).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                "building,users,history,palette,building",
                string.Join(",", shown),
                "Each quarter should show its slide's picture, and the first should show again off the gallery.");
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
    /// Reads which pictures of the gallery are showing, by their icons.
    /// </summary>
    /// <param name="page">The page in Edge.</param>
    /// <returns>The icons of the pictures showing, such as <c>users</c>, separated by commas.</returns>
    private static Task<string> ShownAsync(IPage page)
    {
        return page.EvaluateAsync<string>(
            "() => [...document.querySelectorAll('#tour-preview > div')]"
            + ".filter(picture => getComputedStyle(picture).visibility === 'visible')"
            + ".map(picture => picture.querySelector('use').getAttribute('href').split('#')[1]).join(',')");
    }

    #endregion Private Methods
}
