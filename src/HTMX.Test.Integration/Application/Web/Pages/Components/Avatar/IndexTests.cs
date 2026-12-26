namespace HTMX.Test.Integration.Application.Web.Pages.Components.Avatar;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Avatar page, at /components/avatar, run through the whole application: the
/// signed-in user's initials, drawn in the header and again as the page's sample by the avatar's tag helper, which
/// sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/avatar";

    // An element that still carries the avatar attribute, which the tag helper takes away when it draws the avatar.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnAvatar = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+avatar[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An avatar, drawn: an image named for the user, its initials in a circle 32px across.
    private static readonly Regex DrawnAvatar = new Regex(
        "<span role=\"img\" aria-label=\"(?<name>[^\"]+)\" class=\"[^\"]*\\brounded-full\\b[^\"]*\\bsize-8\\b[^\"]*\">"
        + "DU</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The opening tag of any avatar, by the round shape and the initials' weight that every one has.
    private static readonly Regex Circle = new Regex(
        "<(?:img|span)[^>]*\\sclass=\"inline-grid flex-none place-items-center rounded-full[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An avatar that a screen reader is given a name for, or not given at all.
    private static readonly Regex Named = new Regex(
        "\\s(?:alt=\"[^\"]+\"|aria-label=\"[^\"]+\"|aria-hidden=\"true\")",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, and two avatars drawn: the header's, named for who is signed in, and the sample's, named for the
    /// user.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheAvatars()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnAvatar.Count(page.Body);
        string named = string.Join(
            " | ",
            DrawnAvatar.Matches(page.Body).Select(static match => match.Groups["name"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, "Signed in as Demo User"),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, named),
            "The page should arrive whole, its heading unfocused, with the header's avatar drawn.");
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
    /// Integration test to verify that every avatar on the page is named by its person, or hidden where the name is
    /// written beside it, and that the group says how many people it leaves out.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_NamesEveryAvatar()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string[] circles = [.. Circle.Matches(page.Body).Select(static match => match.Value)];
        int unnamed = circles.Count(static circle => !Named.IsMatch(circle));
        bool more = page.Body.Contains("aria-label=\"3 more people\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (16, 0, true),
            (circles.Length, unnamed, more),
            "Every avatar should be named or hidden, and the group should say how many people it leaves out.");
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
