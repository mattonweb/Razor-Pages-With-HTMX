namespace HTMX.Test.Integration.Application.Web.Pages.Users;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the users list, at /users, run through the whole application: that the card HTMX
/// draws again after a sort or a status keeps each link's id, so that HTMX can put the keyboard back on it.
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
