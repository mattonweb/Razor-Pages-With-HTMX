namespace HTMX.Test.Integration.Application.Web.Pages.Components.ChatBubble;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Chat bubble page, at /components/chat-bubble, run through the whole application:
/// a conversation with an invented help desk, drawn by the chat's tag helper, which sits in the page's own folder, and
/// a form that sends a message and is answered to HTMX with the messages the page has not seen and the form again.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/chat-bubble";

    // An element that still carries the chat attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+chat[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A message, by its number, and the name it is headed with.
    private static readonly Regex Message = new Regex(
        "<li[^>]*\\sid=\"message-(?<number>\\d+)\"[^>]*>\\s*<div[^>]*>\\s*<span>(?<author>[^<]*)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The form's hidden field that says the newest message the page shows.
    private static readonly Regex Newest = new Regex(
        "<input type=\"hidden\" name=\"after\" value=\"(?<number>\\d+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The form, answered in an hx-partial that takes the old form's place.
    private static readonly Regex ComposerPartial = new Regex(
        "<hx-partial hx-target=\"#chat-form\" hx-swap=\"outerHTML\">\\s*<form id=\"chat-form\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with every part drawn,
    /// the thread in a log, Demo User's message headed "You", and the form carrying the newest message's number.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsTheThread()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        bool log = page.Body.Contains("role=\"log\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, true, "10003"),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, log, NewestOf(page)),
            "The page should arrive whole, heading unfocused, nothing undrawn, the thread a log, and 10003 newest.");
        Assert.AreEqual(
            "10001:Sam Sample,10002:You,10003:Sam Sample",
            Messages(page.Body),
            "The thread should start with the help desk, Demo User's message headed You, and the help desk again.");
    }

    /// <summary>
    /// Integration test to verify that a message posted by HTMX is answered with the message and the help desk's
    /// answer alone, and the form again with the newest number and its field focused, and that both are kept.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_SentByHtmx_AnswersTheNewMessagesAndTheForm()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form =
            await MessageFormAsync(browser, "Hello.").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool composer = ComposerPartial.IsMatch(answer.Body);
        bool focused = Html.Focused(answer.Body, "Input_Text");

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "10004:You,10005:Sam Sample", true, "10005", true),
            (answer.Status, Html.IsWholePage(answer.Body), Messages(answer.Body), composer, NewestOf(answer), focused),
            "HTMX should get the two new messages, and the form again with 10005 newest and its field focused.");
        Assert.AreEqual(
            "10001:Sam Sample,10002:You,10003:Sam Sample,10004:You,10005:Sam Sample",
            Messages(page.Body),
            "The page loaded after should show both messages kept.");
    }

    /// <summary>
    /// Integration test to verify that an empty message posted by HTMX answers 422 with the form alone, in an
    /// hx-partial, so that HTMX adds nothing to the thread.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_EmptyByHtmx_AnswersTheFormAlone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form =
            await MessageFormAsync(browser, string.Empty).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        string body = answer.Body.Trim();
        bool refused = body.Contains("Write a message.", StringComparison.Ordinal);
        bool alone = body.StartsWith("<hx-partial", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, true, string.Empty, true, "10003"),
            (answer.Status, alone, Messages(body), refused, NewestOf(answer)),
            "HTMX should get 422 and the form alone, with its message and 10003 still newest.");
    }

    /// <summary>
    /// Integration test to verify that a message posted without HTMX is redirected back to the page, at the help desk's
    /// answer.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_WithoutHtmx_RedirectsToTheAnswer()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form =
            await MessageFormAsync(browser, "Hello.").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, "/components/chat-bubble#message-10005"),
            (answer.Status, answer.Headers["Location"]),
            "The post should redirect to the page, at the help desk's answer.");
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
    /// Builds the form that sends a message from a page that shows the thread as it starts, with the page's
    /// antiforgery token.
    /// </summary>
    /// <param name="browser">The browser, which keeps the antiforgery cookie.</param>
    /// <param name="text">The message.</param>
    /// <returns>The form's fields.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> MessageFormAsync(
        HttpClient browser,
        string text)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        return Html.Form(token, new Dictionary<string, string> { ["after"] = "10003", ["Input.Text"] = text });
    }

    /// <summary>
    /// Reads each message: its number and the name it is headed with.
    /// </summary>
    /// <param name="html">The page or the answer.</param>
    /// <returns>The messages, such as <c>10002:You</c>, separated by commas.</returns>
    private static string Messages(string html)
    {
        List<string> messages = [];
        foreach (Match message in Message.Matches(html))
        {
            messages.Add($"{message.Groups["number"].Value}:{message.Groups["author"].Value}");
        }

        return string.Join(",", messages);
    }

    /// <summary>
    /// Reads the newest message's number the form carries.
    /// </summary>
    /// <param name="answer">The page or the answer.</param>
    /// <returns>The number, or an empty string when there is no form.</returns>
    private static string NewestOf(Answer answer)
    {
        return Newest.Match(answer.Body).Groups["number"].Value;
    }

    #endregion Private Methods
}
