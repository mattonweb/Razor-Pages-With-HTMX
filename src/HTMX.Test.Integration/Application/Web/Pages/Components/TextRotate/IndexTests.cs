namespace HTMX.Test.Integration.Application.Web.Pages.Components.TextRotate;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Text rotate page, at /components/text-rotate, run through the whole
/// application: a heading and a line whose words take turns, drawn by the text rotate's tag helper, which sits in the
/// page's own folder, and the animation the theme compiles for them.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/text-rotate";

    // An element that still carries the text-rotate attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+text-rotate[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A text rotate: its words, hidden from assistive technology, then the text alternative beside the box.
    private static readonly Regex Rotate = new Regex(
        "<span[^>]*\\saria-hidden=\"true\"[^>]*>(?<words>(?:<span\\s*>[^<]+</span>)+)</span>\\s*</span>\\s*"
        + "<span\\s+class=\"sr-only\">(?<alternative>[^<]+)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // One word.
    private static readonly Regex Word = new Regex(
        "<span\\s*>(?<word>[^<]+)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, and two text rotates, each with
    /// its words hidden and a text alternative beside it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsTwoTextRotates()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string rotates = string.Join(
            " | ",
            Rotate.Matches(page.Body).Select(static match => string.Join(
                    ",",
                    Word.Matches(match.Groups["words"].Value).Select(static word => word.Groups["word"].Value))
                + " = " + match.Groups["alternative"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            "filter,sort,page,update in place = filter, sort, page and update in place | and,or = and",
            rotates,
            "Each text rotate's words should be hidden, with a text alternative beside it.");
    }

    /// <summary>
    /// Integration test to verify that the stylesheet the application serves holds the animation and counts two to
    /// four words, so that Tailwind compiled the theme's animation and found the tag helper's classes whole.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_Stylesheet_HoldsTheAnimation()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string[] rules =
        [
            "@keyframes text-rotate",
            "steps(var(--words), jump-none)",
            "--words: 2",
            "--words: 3",
            "--words: 4",
        ];

        // Act (When)
        string stylesheet = await browser.GetStringAsync(new Uri("/css/app.css", UriKind.Relative))
            .ConfigureAwait(false);
        string[] missing = [.. rules.Where(rule => !stylesheet.Contains(rule, StringComparison.Ordinal))];

        // Assert (Then)
        Assert.IsEmpty(
            missing,
            "The stylesheet should hold the animation and its word counts, not miss: " + string.Join(" | ", missing));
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
