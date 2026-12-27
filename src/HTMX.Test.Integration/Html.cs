namespace HTMX.Test.Integration;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

/// <summary>
/// Reads what a test needs from the HTML an answer holds, without a browser.
/// </summary>
internal static class Html
{
    // The hidden field Razor writes in every form that posts, which holds the antiforgery token.
    private static readonly Regex TokenField = new Regex(
        "<input[^>]*name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The headers an element and those inside it send, as JSON in an inherited hx-headers, which Razor writes encoded.
    private static readonly Regex InheritedHeaders = new Regex(
        "hx-headers:inherited=\"([^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A page's heading that takes the keyboard when the page arrives, as Razor writes a true autofocus.
    private static readonly Regex FocusedHeadingTag = new Regex(
        "<h1[^>]*\\bautofocus\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The Clear filter link an empty list offers, with its id and the address it leads to, HTML-encoded.
    private static readonly Regex ClearFilterLink = new Regex(
        "<a(?=[^>]*\\sid=\"(?<id>[^\"]+)\")(?=[^>]*\\shref=\"(?<href>[^\"]+)\")[^>]*>Clear filter</a>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An attribute that takes the keyboard to its element when the HTML arrives, as Razor writes a true autofocus.
    private static readonly Regex Autofocus = new Regex(
        "\\sautofocus\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A submit button's opening tag.
    private static readonly Regex SubmitButton = new Regex(
        "<button(?=[^>]*\\stype=\"submit\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A muted link to an archived record and the Archived chip after it, in a flex row whose 8px gap alone spaces
    // them: only whitespace, which the row leaves out, comes between them, and the chip has no margin, which would add
    // to the gap. Before the link the row may hold a hidden input, as a relation field's box does.
    private static readonly Regex ArchivedLinkAndChip = new Regex(
        "<(?:span|div)(?=[^>]*\\sclass=\"[^\"]*\\bflex\\b)(?=[^>]*\\sclass=\"[^\"]*\\bgap-2\\b)[^>]*>\\s*"
        + "(?:<input[^>]*>\\s*)?"
        + "<a(?=[^>]*\\sclass=\"[^\"]*\\btext-fg-muted\\b)(?=[^>]*\\shref=\"(?<href>[^\"]+)\")[^>]*>"
        + "(?:(?!</a>).)*</a>\\s*<span(?![^>]*\\bml-)[^>]*>Archived</span>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// Reads one card of a page, or another section element, by its id, up to the first section that ends after it.
    /// </summary>
    /// <param name="html">The HTML.</param>
    /// <param name="id">The section's id.</param>
    /// <returns>The section's HTML, from its id on.</returns>
    internal static string Card(string html, string id)
    {
        int start = html.IndexOf($"id=\"{id}\"", StringComparison.Ordinal);
        if (start < 0)
        {
            throw new InvalidOperationException($"The HTML has no element with the id {id}.");
        }

        int end = html.IndexOf("</section>", start, StringComparison.Ordinal);
        return end < 0 ? html[start..] : html[start..end];
    }

    /// <summary>
    /// Says whether HTML is a whole page, in the application's layout, rather than a partial.
    /// </summary>
    /// <param name="html">The HTML.</param>
    /// <returns><see langword="true"/> for a whole page.</returns>
    internal static bool IsWholePage(string html)
    {
        return html.Contains("<html", StringComparison.Ordinal);
    }

    /// <summary>
    /// Says whether the page's heading takes the keyboard when the HTML arrives.
    /// </summary>
    /// <param name="html">The HTML.</param>
    /// <returns><see langword="true"/> when the heading says autofocus.</returns>
    internal static bool HeadingFocused(string html)
    {
        return FocusedHeadingTag.IsMatch(html);
    }

    /// <summary>
    /// Says whether the element with an id takes the keyboard when the HTML arrives, by the autofocus on its tag.
    /// </summary>
    /// <param name="html">The HTML.</param>
    /// <param name="id">The element's id.</param>
    /// <returns><see langword="true"/> when the element says autofocus.</returns>
    internal static bool Focused(string html, string id)
    {
        string pattern = "<[a-z][a-z0-9]*(?=[^>]*\\sid=\"" + Regex.Escape(id) + "\")[^>]*>";
        Match tag = Regex.Match(html, pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
        return tag.Success && Autofocus.IsMatch(tag.Value);
    }

    /// <summary>
    /// Reads the opening tag of the first submit button after the opening tag of the form that posts to an address:
    /// the form's default button, which Enter in one of its fields presses.
    /// </summary>
    /// <param name="html">The HTML.</param>
    /// <param name="action">The address the form posts to, as its action attribute writes it.</param>
    /// <returns>The button's opening tag, or an empty string when no submit button follows.</returns>
    internal static string DefaultButton(string html, string action)
    {
        string pattern = "<form(?=[^>]*\\saction=\"" + Regex.Escape(action) + "\")[^>]*>";
        Match form = Regex.Match(html, pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
        if (!form.Success)
        {
            throw new InvalidOperationException("The HTML has no form that posts to " + action + ".");
        }

        return SubmitButton.Match(html, form.Index + form.Length).Value;
    }

    /// <summary>
    /// Reads the id of the Clear filter link an empty list offers, by which HTMX names it in HX-Source.
    /// </summary>
    /// <param name="html">The HTML.</param>
    /// <returns>The link's id, or an empty string when there is no such link or it has no id.</returns>
    internal static string ClearFilterId(string html)
    {
        return ClearFilterLink.Match(html).Groups["id"].Value;
    }

    /// <summary>
    /// Reads the address the Clear filter link an empty list offers leads to, as the browser reads it.
    /// </summary>
    /// <param name="html">The HTML.</param>
    /// <returns>The address, or an empty string when there is no such link.</returns>
    internal static string ClearFilterAddress(string html)
    {
        return WebUtility.HtmlDecode(ClearFilterLink.Match(html).Groups["href"].Value);
    }

    /// <summary>
    /// Lists where each link to an archived record leads, when the brand's Archived chip follows it 8px later: in a
    /// flex row whose gap alone spaces them, with no space Razor writes and no margin on the chip to add to it.
    /// </summary>
    /// <param name="html">The HTML.</param>
    /// <returns>Each such link's address, in the order the HTML has them.</returns>
    internal static string[] ArchivedLinksWithTheirChip(string html)
    {
        return ArchivedLinkAndChip.Matches(html)
            .Select(static match => WebUtility.HtmlDecode(match.Groups["href"].Value))
            .ToArray();
    }

    /// <summary>
    /// Reads the antiforgery token from the first form on a page that posts.
    /// </summary>
    /// <param name="html">The page's HTML.</param>
    /// <returns>The token.</returns>
    internal static string AntiforgeryToken(string html)
    {
        Match match = TokenField.Match(html);
        return match.Success
            ? match.Groups[1].Value
            : throw new InvalidOperationException("The page has no form that posts, so no antiforgery token.");
    }

    /// <summary>
    /// Reads the headers the first element on a page that says <c>hx-headers:inherited</c> sends with every request
    /// from inside it.
    /// </summary>
    /// <param name="html">The page's HTML.</param>
    /// <returns>The headers, by name.</returns>
    internal static Dictionary<string, string> InheritedHxHeaders(string html)
    {
        Match match = InheritedHeaders.Match(html);
        if (!match.Success)
        {
            throw new InvalidOperationException("The page has no element that says hx-headers:inherited.");
        }

        string json = WebUtility.HtmlDecode(match.Groups[1].Value);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(json)
            ?? throw new InvalidOperationException("The element's hx-headers holds no headers.");
    }

    /// <summary>
    /// Builds a form's fields, the antiforgery token first.
    /// </summary>
    /// <param name="token">The antiforgery token.</param>
    /// <param name="fields">The form's other fields, by name; a name may come more than once, as rows that share a
    /// name post.</param>
    /// <returns>The fields, ready to post.</returns>
    internal static IEnumerable<KeyValuePair<string, string>> Form(
        string token,
        IEnumerable<KeyValuePair<string, string>> fields)
    {
        List<KeyValuePair<string, string>> form = [new KeyValuePair<string, string>("__RequestVerificationToken", token)];
        form.AddRange(fields);
        return form;
    }
}
