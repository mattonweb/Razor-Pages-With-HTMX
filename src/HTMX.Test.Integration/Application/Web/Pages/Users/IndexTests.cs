namespace HTMX.Test.Integration.Application.Web.Pages.Users;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the users list, at /users, run through the whole application: that the card HTMX
/// draws again after a sort or a status keeps each link's id, so that HTMX can put the keyboard back on it, and that
/// the card it draws for Clear filter puts the keyboard in the filter box; and browser tests that Enter in a filter box,
/// here and wherever else a list has one, sends one request.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The ids of the card's sort links and status segments, each of which HTMX looks for in the new card.
    private static readonly string[] LinkIds =
    [
        "user-sort-name",
        "user-sort-username",
        "user-sort-email",
        "user-sort-updated",
        "user-status-active",
        "user-status-archived",
        "user-status-all",
    ];

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that a sort HTMX sends gets the card alone, with each sort link and status segment
    /// carrying its id once, so that the keyboard stays on the one that was pressed.
    /// </summary>
    [TestMethod]
    public async Task Get_SortSentByHtmx_KeepsEachLinksId()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, "/users?sort=email&dir=ascending", HtmxRequest.Partial)
            .ConfigureAwait(false);
        string[] missing = [.. LinkIds.Where(id => CountOf($"id=\"{id}\"", card.Body) != 1)];

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, string.Empty),
            (card.Status, Html.IsWholePage(card.Body), string.Join(", ", missing)),
            "HTMX should get the card alone, with each sort link and status segment carrying its id once.");
    }

    /// <summary>
    /// Integration test to verify that the Status header sorts, and says so, only while the list shows both statuses,
    /// and that the list then starts with the status asked for.
    /// </summary>
    /// <param name="address">The list's address.</param>
    /// <param name="sorts">Whether the header should be a link.</param>
    /// <param name="archivedFirst">Whether the list should start with an archived row.</param>
    [TestMethod]
    [DataRow("/users?status=all&sort=status", true, false, DisplayName = "All, active first")]
    [DataRow("/users?status=all&sort=status&dir=descending", true, true, DisplayName = "All, archived first")]
    [DataRow("/users?sort=status", false, false, DisplayName = "Active")]
    public async Task Get_SortedByStatus_OffersItOnlyInTheAllView(string address, bool sorts, bool archivedFirst)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, address, HtmxRequest.Partial).ConfigureAwait(false);
        int body = card.Body.IndexOf("<tbody", StringComparison.Ordinal);
        string firstRow = card.Body[body..card.Body.IndexOf("</tr>", body, StringComparison.Ordinal)];
        bool isLink = card.Body.Contains("id=\"user-sort-status\"", StringComparison.Ordinal);
        bool isArchived = firstRow.Contains(">Archived<", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, sorts, archivedFirst),
            (card.Status, isLink, isArchived),
            "The Status header should be a link only in the All view, whose first row has the status asked for.");
    }

    /// <summary>
    /// Integration test to verify that the list a filter left empty offers Clear filter with the id HTMX names it by,
    /// and that the card HTMX gets for that link marks the filter box autofocus: the link is not in the card it asks
    /// for, so the keyboard goes on from the box, empty again, rather than from the page's body.
    /// </summary>
    [TestMethod]
    public async Task Get_ClearFilterSentByHtmx_FocusesTheFilterBox()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer empty = await Requests.GetAsync(browser, "/users?filter=Nothing+matches", HtmxRequest.Partial)
            .ConfigureAwait(false);
        string id = Html.ClearFilterId(empty.Body);
        string address = Html.ClearFilterAddress(empty.Body);
        Dictionary<string, string> sentBy = new Dictionary<string, string> { ["HX-Source"] = "a#" + id };

        // Act (When)
        Answer card = await Requests.GetAsync(browser, address, HtmxRequest.Partial, sentBy).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            ("user-clear-filter", true),
            (id, Html.Focused(card.Body, "user-filter")),
            "Clear filter should carry its id, and the card HTMX gets for it should put the keyboard in the box.");
    }

    /// <summary>
    /// Browser test to verify that a filter typed and sent with Enter asks once: neither the box nor the keystroke
    /// still waiting sends a request of its own, which would give up the one before it, and the keyboard stays in the
    /// box.
    /// </summary>
    /// <param name="address">The page that holds the list.</param>
    /// <param name="box">The filter box's id.</param>
    /// <param name="filter">What is typed.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow("/users", "user-filter", "Blair", DisplayName = "The users")]
    [DataRow("/organizations", "organization-filter", "Sample", DisplayName = "The organizations")]
    [DataRow("/components/filter-box", "sample-filter", "a", DisplayName = "The Filter box sample")]
    [DataRow("/components/toolbar", "sample-filter", "a", DisplayName = "The Toolbar sample")]
    public async Task Enter_InTheFilterBox_SendsOneRequest(string address, string box, string filter)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(address).ConfigureAwait(false);
            ConcurrentQueue<string> sent = new ConcurrentQueue<string>();
            page.Request += (sender, request) =>
            {
                if (request.ResourceType == "fetch")
                {
                    sent.Enqueue(request.Url);
                }
            };
            Regex filtered = new Regex(
                $"^{Regex.Escape(address)}\\?filter={filter}(&|$)",
                RegexOptions.CultureInvariant,
                TimeSpan.FromSeconds(1));

            // Act (When)
            await page.ClickAsync($"#{box}").ConfigureAwait(false);
            await page.Keyboard.TypeAsync(filter).ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, filtered).ConfigureAwait(false);

            // Longer than the 300ms a keystroke waits, so that one still waiting would have been sent.
            await Task.Delay(TimeSpan.FromMilliseconds(500)).ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, box).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (1, box),
                (sent.Count, focused),
                "Enter should send one request and leave the keyboard in the box: " + string.Join(" | ", sent));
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
    /// Counts how many times a text appears in another.
    /// </summary>
    /// <param name="text">The text to look for.</param>
    /// <param name="within">The text to look in.</param>
    /// <returns>How many times it appears.</returns>
    private static int CountOf(string text, string within)
    {
        return within.Split(text).Length - 1;
    }

    #endregion Private Methods
}
