namespace HTMX.Test.Integration;

using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Microsoft.Playwright;

/// <summary>
/// Holds back the save a form sends, in a browser test, so that the test can read what the form shows while the save
/// runs, and count the saves the browser sends.
/// </summary>
internal static class HeldPosts
{
    // Scripts that read the form while its save is held: its submit buttons, those disabled, and the ids of the
    // elements that say they are busy.
    private const string CountSubmitButtons = "form => form.querySelectorAll('button[type=submit]').length";
    private const string CountDisabled = "form => form.querySelectorAll('button[type=submit]:disabled').length";
    private const string ListBusy =
        "form => Array.from(form.querySelectorAll('[aria-busy=true]'), element => element.id).join('|')";

    // A script that says whether the form has left the page, replaced by the save's answer.
    private const string Replaced = "form => !form.isConnected";

    // How long the held save may take to arrive.
    private static readonly TimeSpan Arrival = TimeSpan.FromSeconds(5);

    // How long to wait, once the save's answer has replaced the form, for a second save that waited behind it: HTMX
    // sends a request it queued as soon as the one before it is answered.
    private static readonly TimeSpan Settle = TimeSpan.FromMilliseconds(500);

    /// <summary>
    /// Presses Enter in a form's field, holds back the save it sends, presses Enter there again and reads the form,
    /// then lets the save go and waits until its answer has replaced the form.
    /// </summary>
    /// <param name="page">The page, showing the form.</param>
    /// <param name="path">The path the form posts to, without its query, such as /contacts/10007/edit.</param>
    /// <param name="form">A selector that finds the form.</param>
    /// <param name="field">The field to press Enter in.</param>
    /// <returns>What the form showed while its save was held, and how many saves the browser sent.</returns>
    internal static async Task<HeldForm> PressEnterTwiceAsync(IPage page, string path, string form, ILocator field)
    {
        ConcurrentQueue<string> posted = new ConcurrentQueue<string>();
        TaskCompletionSource arrived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await page.RouteAsync(url => IsAt(url, path), route => HoldAsync(route, posted, arrived, release.Task))
            .ConfigureAwait(false);
        IElementHandle held = await page.QuerySelectorAsync(form).ConfigureAwait(false)
            ?? throw new InvalidOperationException("The page has no form that the selector finds.");
        try
        {
            await field.PressAsync("Enter").ConfigureAwait(false);
            await arrived.Task.WaitAsync(Arrival).ConfigureAwait(false);
            await field.PressAsync("Enter").ConfigureAwait(false);
            int buttons = await held.EvaluateAsync<int>(CountSubmitButtons).ConfigureAwait(false);
            int disabled = await held.EvaluateAsync<int>(CountDisabled).ConfigureAwait(false);
            string busy = await held.EvaluateAsync<string>(ListBusy).ConfigureAwait(false);
            release.SetResult();
            await page.WaitForFunctionAsync(Replaced, held).ConfigureAwait(false);
            await Task.Delay(Settle).ConfigureAwait(false);
            return new HeldForm { Posts = posted.Count, SubmitButtons = buttons, Disabled = disabled, Busy = busy };
        }
        finally
        {
            release.TrySetResult();
        }
    }

    /// <summary>
    /// Says whether a request goes to the path the form posts to, whatever its query.
    /// </summary>
    /// <param name="url">The request's address.</param>
    /// <param name="path">The form's path.</param>
    /// <returns><see langword="true"/> when the request goes there.</returns>
    private static bool IsAt(string url, string path)
    {
        return string.Equals(new Uri(url).AbsolutePath, path, StringComparison.Ordinal);
    }

    /// <summary>
    /// Lets a request to the form's path go on at once, unless it is a post: a post is counted, and held until the
    /// test lets it go.
    /// </summary>
    /// <param name="route">The request, as the browser routes it.</param>
    /// <param name="posted">The posts so far, by address.</param>
    /// <param name="arrived">Completed when the first post arrives.</param>
    /// <param name="release">Completes when the test lets the posts go.</param>
    /// <returns>A task that completes when the request has gone on.</returns>
    private static async Task HoldAsync(
        IRoute route,
        ConcurrentQueue<string> posted,
        TaskCompletionSource arrived,
        Task release)
    {
        if (string.Equals(route.Request.Method, "POST", StringComparison.Ordinal))
        {
            posted.Enqueue(route.Request.Url);
            arrived.TrySetResult();
            await release.ConfigureAwait(false);
        }

        try
        {
            await route.ContinueAsync().ConfigureAwait(false);
        }
        catch (PlaywrightException)
        {
            // The page closed while the post was held, as when the test failed, so there is nothing left to let go.
        }
    }
}
