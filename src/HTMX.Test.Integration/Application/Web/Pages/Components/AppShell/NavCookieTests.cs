namespace HTMX.Test.Integration.Application.Web.Pages.Components.AppShell;

using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains browser tests, in Edge, for what lasts of the menu button's choice from page to page: a rail chosen in a
/// wide window does, and the full nav opened over a narrow one does not.
/// </summary>
[TestClass]
public sealed class NavCookieTests : IDisposable
{
    #region Private Fields

    // The side nav's two widths, in pixels.
    private const float Rail = 48;
    private const float Full = 256;

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Browser test to verify that, in a wide window, a rail chosen with the menu button is still a rail on the page a
    /// link loads over HTMX and on one the browser loads itself, with the button saying so; and that the full nav,
    /// chosen again, lasts the same way. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task MainMenu_PressedInAWideWindow_LastsFromPageToPage()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(1280, 800).ConfigureAwait(false);
            await page.GotoAsync("/organizations").ConfigureAwait(false);

            // Act (When)
            await MenuButton(page).ClickAsync().ConfigureAwait(false);
            await FollowUsersAsync(page).ConfigureAwait(false);
            (float Width, string? Said) railOverHtmx = await ReadNavAsync(page).ConfigureAwait(false);
            await page.GotoAsync("/organizations").ConfigureAwait(false);
            (float Width, string? Said) railLoaded = await ReadNavAsync(page).ConfigureAwait(false);
            await MenuButton(page).ClickAsync().ConfigureAwait(false);
            await FollowUsersAsync(page).ConfigureAwait(false);
            (float Width, string? Said) fullOverHtmx = await ReadNavAsync(page).ConfigureAwait(false);
            await page.GotoAsync("/organizations").ConfigureAwait(false);
            (float Width, string? Said) fullLoaded = await ReadNavAsync(page).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ((Rail, "false"), (Rail, "false"), (Full, "true"), (Full, "true")),
                (railOverHtmx, railLoaded, fullOverHtmx, fullLoaded),
                "Each choice should last on the next page, loaded over HTMX or by the browser.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify that the full nav opened over a narrow window is closed on the page its link loads, and
    /// that opening it leaves a rail chosen in a wide window kept. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task MainMenu_OpenedInANarrowWindow_ClosesWithALinkAndKeepsNothing()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(1280, 800).ConfigureAwait(false);
            await page.GotoAsync("/organizations").ConfigureAwait(false);
            await MenuButton(page).ClickAsync().ConfigureAwait(false);
            await page.SetViewportSizeAsync(600, 800).ConfigureAwait(false);

            // Act (When)
            await MenuButton(page).ClickAsync().ConfigureAwait(false);
            (float Width, string? Said) opened = await ReadNavAsync(page).ConfigureAwait(false);
            await FollowUsersAsync(page).ConfigureAwait(false);
            (float Width, string? Said) followed = await ReadNavAsync(page).ConfigureAwait(false);
            await page.SetViewportSizeAsync(1280, 800).ConfigureAwait(false);
            await page.GotoAsync("/organizations").ConfigureAwait(false);
            (float Width, string? Said) wide = await ReadNavAsync(page).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ((600f, "true"), (Rail, "false"), (Rail, "false")),
                (opened, followed, wide),
                "The nav should fill the narrow window, close with the link, and still be a rail in the wide one.");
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
    /// Finds the header's menu button.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns>The button.</returns>
    private static ILocator MenuButton(IPage page)
    {
        return page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Main menu" });
    }

    /// <summary>
    /// Finds the side nav.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns>The nav.</returns>
    private static ILocator Nav(IPage page)
    {
        return page.GetByRole(AriaRole.Navigation, new PageGetByRoleOptions { Name = "Main", Exact = true });
    }

    /// <summary>
    /// Follows the side nav's Users link, which HTMX loads, and waits for the page it leads to.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns>A task that completes when the page shows.</returns>
    private static async Task FollowUsersAsync(IPage page)
    {
        await Nav(page)
            .GetByRole(AriaRole.Link, new LocatorGetByRoleOptions { Name = "Users" })
            .ClickAsync()
            .ConfigureAwait(false);
        await page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Users", Level = 1 })
            .WaitForAsync()
            .ConfigureAwait(false);
        await page.Locator("[data-action=toggle-nav][aria-expanded]").WaitForAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the side nav's width, and what the menu button says of it.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns>The width in pixels, and the button's <c>aria-expanded</c>.</returns>
    private static async Task<(float Width, string? Said)> ReadNavAsync(IPage page)
    {
        LocatorBoundingBoxResult? box = await Nav(page).BoundingBoxAsync().ConfigureAwait(false);
        string? said = await MenuButton(page).GetAttributeAsync("aria-expanded").ConfigureAwait(false);
        return (box?.Width ?? 0, said);
    }

    #endregion Private Methods
}
