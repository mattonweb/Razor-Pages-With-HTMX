namespace HTMX.Application.Web.Pages;

using System;
using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;

/// <summary>
/// The HTMX 4 headers the pages read and write: whether HTMX sent a request, whether it will swap part of the page,
/// which page and which element it came from, how to send the browser to another page after a save or to sign in, and
/// which address an action's answer draws.
/// </summary>
public static class HtmxHeaders
{
    // HTMX sends this, set to "true", on every request it makes; a browser loading a page on its own does not.
    private const string Request = "HX-Request";

    // HTMX sends this, set to "true", when Back or Forward needs a page it pushed into the history. HTMX 4.0.2 sends it
    // without HX-Request: the request it builds for Back replaces the one that holds the usual headers.
    private const string HistoryRestoreRequest = "HX-History-Restore-Request";

    // HTMX 4 says on every request whether it will swap part of the page ("partial") or the whole body ("full"), as
    // when the back button restores a page, or a page's part that hx-select picks from it.
    private const string RequestType = "HX-Request-Type";
    private const string PartialRequestType = "partial";

    // Asks HTMX to load another page as a boosted link would: a GET whose answer replaces the body, with its URL
    // pushed into the history.
    private const string Location = "HX-Location";

    // Asks HTMX to put an address in place of the current one in the history, loading nothing and adding no entry.
    private const string ReplaceUrl = "HX-Replace-Url";

    // Asks HTMX to add an address to the history after the swap, as a new entry that Back leaves.
    private const string PushUrl = "HX-Push-Url";

    // Asks HTMX to swap this answer in another way than the element that sent the request says.
    private const string Reswap = "HX-Reswap";

    // Asks HTMX to swap this answer into another element than the one the request named.
    private const string Retarget = "HX-Retarget";

    // Asks HTMX to raise events on the page once the answer is swapped in, for elements that listen for them.
    private const string Trigger = "HX-Trigger";

    // HTMX sends this on every request: the address the browser shows, the page the request comes from.
    private const string CurrentUrl = "HX-Current-URL";

    // HTMX sends this on every request: the element that sent it, written tag#id with the id URI-encoded, as
    // a#product-clear-filter, or the tag alone for an element with no id.
    private const string Source = "HX-Source";

    // Asks HTMX to load another page with a full reload, as the browser follows a link without HTMX.
    private const string Redirect = "HX-Redirect";

    /// <summary>
    /// Says whether HTMX sent a request, for part of a page or for the whole of one, Back and Forward included, rather
    /// than the browser on its own.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns><see langword="true"/> when HTMX sent it.</returns>
    public static bool IsHtmxRequest(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        IHeaderDictionary headers = request.Headers;
        return headers[Request] == "true" || headers[HistoryRestoreRequest] == "true";
    }

    /// <summary>
    /// Says whether a request came from HTMX to swap part of a page, rather than to load a whole one.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns><see langword="true"/> when HTMX will swap the response into part of the page.</returns>
    public static bool IsPartialRequest(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        IHeaderDictionary headers = request.Headers;
        return headers[RequestType] == PartialRequestType;
    }

    /// <summary>
    /// Says whether HTMX sent a request from the element with a given id, such as a link that clears a list's filter,
    /// so that the answer can say where the keyboard goes next. Only where the keyboard goes may depend on it: what
    /// the page shows comes from its address, which a request without HTMX carries too.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="id">The element's id.</param>
    /// <returns><see langword="true"/> when HTMX names that element as the one that sent the request.</returns>
    public static bool IsSentBy(HttpRequest request, string id)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        IHeaderDictionary headers = request.Headers;
        string source = headers[Source].ToString();
        int mark = source.IndexOf('#', StringComparison.Ordinal);
        if (mark < 0)
        {
            return false;
        }

        string sender = Uri.UnescapeDataString(source.Substring(mark + 1));
        return string.Equals(sender, id, StringComparison.Ordinal);
    }

    /// <summary>
    /// Reads the page a request comes from, as the address bar shows it, keeping only its path and query. A return
    /// address built from it names a path on this site, but the page that sends the browser there still checks that it
    /// is local, since the header is the sender's to write.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns>The path and query, such as <c>/components/app-shell</c>, or <see langword="null"/> when HTMX did not
    /// name an absolute address.</returns>
    public static string? CurrentPage(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        string? current = request.Headers[CurrentUrl];
        return Uri.TryCreate(current, UriKind.Absolute, out Uri? address) ? address.PathAndQuery : null;
    }

    /// <summary>
    /// Says that the response depends on whether HTMX asked for part of the page, so that a cache keeps the two
    /// answers to one URL apart. The header is added to any Vary already set, so what another part of the application
    /// varies by is kept.
    /// </summary>
    /// <param name="response">The response.</param>
    public static void VaryByRequestType(HttpResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);
        IHeaderDictionary headers = response.Headers;
        headers.Append(HeaderNames.Vary, RequestType);
    }

    /// <summary>
    /// Asks HTMX to load another page in place of this one, with its URL pushed into the history. A save that HTMX
    /// sent answers this way rather than with a redirect: <c>fetch</c> would follow the redirect itself and HTMX would
    /// swap the whole of the next page into the part of this one that sent the save.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <param name="url">The page to load.</param>
    public static void LoadPage(HttpResponse response, string url)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        IHeaderDictionary headers = response.Headers;
        headers[Location] = url;
    }

    /// <summary>
    /// Asks HTMX to load another page with a full reload, as the browser follows a link, rather than swapping it in: a
    /// page outside the application's own flow, such as a sign-in page, which may be another site's. The HTMX reference
    /// asks for a 2xx answer with it, since HTMX never sees the headers of a 3xx, which <c>fetch</c> follows itself.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <param name="url">The page to load.</param>
    public static void LoadPageWithReload(HttpResponse response, string url)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        IHeaderDictionary headers = response.Headers;
        headers[Redirect] = url;
    }

    /// <summary>
    /// Asks HTMX to show an address in the address bar in place of the current one, without loading it or adding to
    /// the history: the address of what the answer draws. An answer to a toast's Undo needs it, because the Undo can be
    /// sent after the user has moved the page on, and its answer draws the page where the action ran.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <param name="url">The address of what the answer draws.</param>
    public static void ReplaceAddress(HttpResponse response, string url)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        IHeaderDictionary headers = response.Headers;
        headers[ReplaceUrl] = url;
    }

    /// <summary>
    /// Asks HTMX to add the address of what the answer draws to the history, as a new entry: an action that starts
    /// something new, whose page has an address of its own, which Back leaves for the page it started from.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <param name="url">The address of what the answer draws.</param>
    public static void PushAddress(HttpResponse response, string url)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        IHeaderDictionary headers = response.Headers;
        headers[PushUrl] = url;
    }

    /// <summary>
    /// Asks HTMX to swap this one answer in another way than the element that sent the request says, such as a form
    /// that morphs while the user works in it and is replaced once it is done, which empties it and closes what it
    /// opened.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <param name="swap">How to swap it, as <c>hx-swap</c> says it, such as <c>outerHTML</c>.</param>
    public static void SwapAs(HttpResponse response, string swap)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentException.ThrowIfNullOrWhiteSpace(swap);
        IHeaderDictionary headers = response.Headers;
        headers[Reswap] = swap;
    }

    /// <summary>
    /// Asks HTMX to swap this one answer into another element than the request named, such as the one field of a form
    /// that a press in it changes, where the form's own target is all of them.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <param name="selector">The element, such as <c>#appointment-day-field</c>.</param>
    public static void SwapInto(HttpResponse response, string selector)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentException.ThrowIfNullOrWhiteSpace(selector);
        IHeaderDictionary headers = response.Headers;
        headers[Retarget] = selector;
    }

    /// <summary>
    /// Asks HTMX to raise an event once the answer is swapped in, so that an element elsewhere on the page that listens
    /// for it, such as a list that loads itself again, can act without the answer knowing it is there.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <param name="eventName">The event's name, such as <c>notes-changed</c>.</param>
    public static void RaiseEvent(HttpResponse response, string eventName)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentException.ThrowIfNullOrWhiteSpace(eventName);
        IHeaderDictionary headers = response.Headers;
        headers[Trigger] = eventName;
    }
}
