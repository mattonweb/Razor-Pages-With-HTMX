namespace HTMX.Test.Integration;

using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;

/// <summary>
/// Waits, in a browser test, for what follows a page load without waiting for the load event: the page at an address,
/// read whole, or the keyboard on an element.
/// </summary>
/// <remarks>
/// Playwright's own waits for a page's address end in a wait for the page's load state, which first looks at the
/// states it has seen and only then listens for the next one (Playwright for .NET 1.65.1, Frame.cs,
/// <c>WaitForLoadStateAsync</c> and <c>WaitForNavigationInternalAsync</c>). Its driver records a state and raises its
/// event on a thread of its own, so a load that comes between the look and the listening is missed, and the wait runs
/// out with the page long loaded; on a busy machine that happens. These waits read the page instead, again and again.
/// </remarks>
internal static class PageWaits
{
    // How many times a wait for an address reads the page: every 50 milliseconds, five seconds in all, as long as
    // Playwright's own waits in these tests.
    private const int Reads = 100;

    // A script that reads the page's path and query, with their escapes, and how far the browser has read the page.
    private const string Location = "() => [location.pathname + location.search, document.readyState]";

    // A script that says whether the keyboard is on the element with an id, the page itself counting as an empty id.
    private const string FocusedOn = "id => (document.activeElement?.id ?? '') === id";

    // A script that reads the id of the element the keyboard is on, or an empty id for the page itself.
    private const string FocusedId = "() => document.activeElement?.id ?? ''";

    // How long a wait for an address waits between reads.
    private static readonly TimeSpan BetweenReads = TimeSpan.FromMilliseconds(50);

    // How long to wait for the keyboard to land.
    private static readonly PageWaitForFunctionOptions FiveSeconds = new PageWaitForFunctionOptions { Timeout = 5000 };

    /// <summary>
    /// Waits until the page is at an address, its path and query, and the browser has read the page whole, whether it
    /// loaded a new page or HTMX pushed the address.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="pathAndQuery">The path and query expected, such as /components/relation?lead=10004, with any
    /// escapes in it as the address has them.</param>
    /// <returns>A task that completes when the page is at the address.</returns>
    /// <exception cref="TimeoutException">The page was somewhere else, or still being read, after five
    /// seconds.</exception>
    internal static Task ForAddressAsync(IPage page, string pathAndQuery)
    {
        return ForAddressAsync(
            page,
            address => string.Equals(address, pathAndQuery, StringComparison.Ordinal),
            pathAndQuery);
    }

    /// <summary>
    /// Waits until the page is at an address whose path and query match a pattern, and the browser has read the page
    /// whole, whether it loaded a new page or HTMX pushed the address.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="pathAndQuery">The pattern the path and query should match.</param>
    /// <returns>A task that completes when the page is at such an address.</returns>
    /// <exception cref="TimeoutException">The page was somewhere else, or still being read, after five
    /// seconds.</exception>
    internal static Task ForAddressAsync(IPage page, Regex pathAndQuery)
    {
        return ForAddressAsync(page, pathAndQuery.IsMatch, pathAndQuery.ToString());
    }

    /// <summary>
    /// Waits for the keyboard to land on the element with an id, as autofocus puts it there once a page has loaded or
    /// HTMX has swapped, and reads where it is then: on that element, or, after five seconds, wherever it went, for
    /// the test to report.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="id">The element's id, or an empty id for the page itself.</param>
    /// <returns>The id of the element the keyboard is on, or an empty id when it is on the page itself.</returns>
    internal static async Task<string> ForFocusAsync(IPage page, string id)
    {
        try
        {
            await page.WaitForFunctionAsync(FocusedOn, id, FiveSeconds).ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            // The keyboard went somewhere else, which is read below for the test to report.
        }

        return await page.EvaluateAsync<string>(FocusedId).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the page again and again until it is at the address expected and read whole.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="arrived">Says whether a path and query is the one expected.</param>
    /// <param name="expected">The address expected, as the timeout's message names it.</param>
    /// <returns>A task that completes when the page is at the address.</returns>
    /// <exception cref="TimeoutException">The page was somewhere else, or still being read, after five
    /// seconds.</exception>
    private static async Task ForAddressAsync(IPage page, Func<string, bool> arrived, string expected)
    {
        (string Address, bool Read) seen = await ReadLocationAsync(page).ConfigureAwait(false);
        bool there = seen.Read && arrived(seen.Address);
        for (int read = 1; read < Reads && !there; read++)
        {
            await Task.Delay(BetweenReads).ConfigureAwait(false);
            seen = await ReadLocationAsync(page).ConfigureAwait(false);
            there = seen.Read && arrived(seen.Address);
        }

        if (!there)
        {
            throw new TimeoutException($"The page was at {seen.Address}, not {expected}, or still being read.");
        }
    }

    /// <summary>
    /// Reads the page's path and query, and whether the browser has read the page whole: past its loading, so that
    /// every element the page holds is there.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns>The path and query, with their escapes, and whether the page has been read whole.</returns>
    private static async Task<(string Address, bool Read)> ReadLocationAsync(IPage page)
    {
        try
        {
            string[] location = await page.EvaluateAsync<string[]>(Location).ConfigureAwait(false);
            return (location[0], !string.Equals(location[1], "loading", StringComparison.Ordinal));
        }
        catch (PlaywrightException)
        {
            // The page was between two documents, as a navigation commits, so there was nothing to read; the next
            // read finds the new one.
            return (string.Empty, false);
        }
    }
}
