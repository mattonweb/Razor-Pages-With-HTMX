namespace HTMX.Test.Integration.Application.Web.Pages.Components.Hero;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Hero page, at /components/hero, run through the whole application: the opening of
/// a landing page for invented projects, drawn by the hero's tag helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/hero";

    // An element that still carries the hero attribute, which the tag helper takes away when it draws the hero or one
    // of its parts. Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnHero = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+hero[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A hero the tag helper drew, each part by its first utilities, in order: the illustration, with empty alternative
    // text, and then the text, its heading and its words, a sentence, and the actions, whatever they hold.
    private static readonly Regex DrawnHero = new Regex(
        "<div class=\"flex items-center gap-6\\b[^\"]*\">\\s*"
        + "<img(?=[^>]*\\sclass=\"size-\\[180px\\] )(?=[^>]*\\salt=\"\")[^>]*>\\s*"
        + "<div class=\"grid min-w-0\\b[^\"]*\">\\s*<h2 id=\"sample-heading\">(?<heading>[^<]+)</h2>\\s*"
        + "<p>[^<]+</p>\\s*<div class=\"mt-2 inline-flex\\b[^\"]*\">(?<actions>.*?)</div>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // An action, a link drawn as a button with an icon before its words, and where it goes, in whichever order the
    // element writes its attributes.
    private static readonly Regex Action = new Regex(
        "<a(?=[^>]*\\sclass=\"inline-flex\\b)(?=[^>]*\\shref=\"(?<href>[^\"]+)\")[^>]*>\\s*<svg.*?</svg>"
        + "(?<words>[^<]+)</a>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // A primary action, by its fill, and where it goes.
    private static readonly Regex PrimaryAction = new Regex(
        "<a(?=[^>]*\\sclass=\"[^\"]*\\sbg-accent-fill\\s)(?=[^>]*\\shref=\"(?<href>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the hero's tag helper, found by the application in its new folder, draws the one hero,
    /// its illustration hidden from screen readers before its text, leaving no element with the attribute that names
    /// the hero or one of its parts, and that its actions lead to the Toolbar page's views, the primary one first.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheHeroWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string expected = "Projects /components/toolbar|Archived projects /components/toolbar?status=archived";

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnHero.Count(page.Body);
        int drawn = DrawnHero.Count(page.Body);
        Match hero = DrawnHero.Match(page.Body);
        string heading = hero.Groups["heading"].Value;
        string actions = ActionsIn(hero.Groups["actions"].Value);
        string primary = PrimaryIn(hero.Groups["actions"].Value);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 1),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn),
            "The page should arrive whole, its heading unfocused, with one hero drawn and nothing left undrawn.");
        Assert.AreEqual(
            ("Every project, and who leads it", expected, "/components/toolbar"),
            (heading, actions, primary),
            "The hero should name the projects, and its actions lead to their views, Projects the primary one.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole, with its heading focused, so
    /// that the keyboard starts at the top of the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByABoostedLink_AnswersTheWholePageWithItsHeadingFocused()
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
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Reads each action, in order: its words and where it goes.
    /// </summary>
    /// <param name="html">The hero's actions.</param>
    /// <returns>Each action's words and address, joined by bars.</returns>
    private static string ActionsIn(string html)
    {
        return string.Join("|", Action.Matches(html).Select(static match => Described(match)));
    }

    /// <summary>
    /// Reads where each primary action goes, in order.
    /// </summary>
    /// <param name="html">The hero's actions.</param>
    /// <returns>Each primary action's address, joined by bars.</returns>
    private static string PrimaryIn(string html)
    {
        return string.Join("|", PrimaryAction.Matches(html).Select(static match => match.Groups["href"].Value));
    }

    /// <summary>
    /// Says what an action is: its words, then where it goes.
    /// </summary>
    /// <param name="action">The action, as the pattern found it.</param>
    /// <returns>Its words and its address, a space apart.</returns>
    private static string Described(Match action)
    {
        string words = action.Groups["words"].Value;
        string href = action.Groups["href"].Value;
        return $"{words} {href}";
    }

    #endregion Private Methods
}
