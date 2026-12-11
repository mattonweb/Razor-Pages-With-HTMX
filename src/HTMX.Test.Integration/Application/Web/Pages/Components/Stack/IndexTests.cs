namespace HTMX.Test.Integration.Application.Web.Pages.Components.Stack;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Stack page, at /components/stack, run through the whole application: a tip on
/// top of a stack drawn by the stack's tag helper, which sits in the page's own folder, with the edges of the tips to
/// come under it, the tip shown in the query string and the stack answered alone to HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/stack";

    // An element that still carries the stack attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+stack[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An edge: an empty element 8px high, hidden from assistive technology.
    private static readonly Regex Edge = new Regex(
        "<div(?=[^>]*\\saria-hidden=\"true\")(?=[^>]*\\sclass=\"[^\"]*\\bh-2\\b)[^>]*></div>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The card's heading, which says where the user is.
    private static readonly Regex Place = new Regex(
        "id=\"tips-heading\">(?<place>[^<]+)<",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A link by its id, and where it goes.
    private static readonly Regex TipLink = new Regex(
        "<a(?=[^>]*\\sid=\"tip-(?<name>[a-z]+)\")[^>]*\\shref=\"(?<href>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with every part drawn,
    /// the first tip on top of two edges, and Next alone, going to the second tip.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsTheFirstTip()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        string place = Place.Match(page.Body).Groups["place"].Value;
        string links = Links(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("Tip 1 of 5", 2, "next=/components/stack?tip=2"),
            (place, Edge.Count(page.Body), links),
            "The first tip should be on top of two edges, with Next alone.");
    }

    /// <summary>
    /// Integration test to verify that HTMX asking for the last tip gets the stack alone, with no edge, and Start
    /// again taking the keyboard in place of Next.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LastTipAskedForByHtmx_AnswersTheStackWithNoEdge()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer stack = await Requests.GetAsync(browser, Address + "?tip=5", HtmxRequest.Partial)
            .ConfigureAwait(false);
        string place = Place.Match(stack.Body).Groups["place"].Value;
        string links = Links(stack.Body);
        bool focused = Html.Focused(stack.Body, "tip-again");

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "Tip 5 of 5", 0, true),
            (stack.Status, Html.IsWholePage(stack.Body), place, Edge.Count(stack.Body), focused),
            "HTMX should get the stack alone at the last tip, with no edge and Start again focused.");
        Assert.AreEqual(
            "previous=/components/stack?tip=4,again=/components/stack",
            links,
            "The last tip should go back to the fourth, or start again at the first.");
    }

    /// <summary>
    /// Integration test to verify that with one tip waiting, the stack shows one edge.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_OneTipWaiting_ShowsOneEdge()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address + "?tip=4", HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, 1),
            (page.Status, Edge.Count(page.Body)),
            "One tip waiting should show one edge.");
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
    /// Reads the stack's links: each one's name and where it goes.
    /// </summary>
    /// <param name="html">The page or the answer.</param>
    /// <returns>The links, such as <c>next=/components/stack?tip=2</c>, separated by commas.</returns>
    private static string Links(string html)
    {
        return string.Join(
            ",",
            TipLink.Matches(html).Select(static link => $"{link.Groups["name"].Value}={link.Groups["href"].Value}"));
    }

    #endregion Private Methods
}
