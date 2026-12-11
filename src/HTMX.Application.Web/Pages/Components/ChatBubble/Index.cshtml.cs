namespace HTMX.Application.Web.Pages.Components.ChatBubble;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Claims;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Chat bubble page, at /components/chat-bubble: a conversation with an invented help desk, its messages drawn by
/// <see cref="ChatBubbleTagHelper"/>, which sits beside this page, so that the component is one folder. The thread is
/// kept in <see cref="ChatThread"/>, one conversation for everyone who opens the page.
/// </summary>
/// <remarks>
/// The form under the thread posts a message with the number of the newest message the page shows. HTMX gets back
/// every message after that one, the new message and the help desk's answer among them, and adds them to the end of
/// the thread; the same answer draws the form again, empty, in an <c>hx-partial</c>. Without HTMX the post redirects
/// to the page, at the answer.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws messages, within the thread or alone in answer to HTMX.
    /// </summary>
    public const string MessagesPartial = "_Messages";

    /// <summary>
    /// The partial view that draws the form under the thread.
    /// </summary>
    public const string ComposerPartial = "_Composer";

    // What HTMX gets for a post: the messages it has not seen, and the form again.
    private const string AnswerPartial = "_Answer";

    // The heading a message from the help desk shows to everyone, and one from a user shows to that user.
    private const string You = "You";

    // The conversation.
    private readonly ChatThread _thread;

    // The clock whose time zone the messages' times are shown in.
    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="thread">The conversation.</param>
    /// <param name="clock">The clock whose time zone the messages' times are shown in.</param>
    public IndexModel(ChatThread thread, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(thread);
        ArgumentNullException.ThrowIfNull(clock);
        this._thread = thread;
        this._clock = clock;
    }

    /// <summary>
    /// Gets or sets the form's values, as the browser posted them.
    /// </summary>
    [BindProperty]
    public ChatInput Input { get; set; } = new ChatInput();

    /// <summary>
    /// Gets the messages drawn: the whole thread on the page, or those HTMX has not seen in answer to a post.
    /// </summary>
    public IReadOnlyList<ChatMessage> Messages { get; private set; } = [];

    /// <summary>
    /// Gets the number of the newest message the page shows, which the form sends back with the next message.
    /// </summary>
    public long Newest { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the message's field takes the keyboard: after a message was sent with HTMX, so
    /// that the next can be written at once.
    /// </summary>
    public bool TextFocused { get; private set; }

    /// <summary>
    /// Names a message's element, which a redirect without HTMX goes to.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <returns>The element's id, such as <c>message-10003</c>.</returns>
    public static string MessageId(ChatMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return "message-" + message.Number.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Says whether the signed-in user wrote a message, which stands at the end of the line and is headed "You".
    /// </summary>
    /// <param name="message">The message.</param>
    /// <returns><see langword="true"/> when the signed-in user wrote it.</returns>
    public bool IsYours(ChatMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return message.Writer is not null && message.Writer == SignedInUser.Find(this.User);
    }

    /// <summary>
    /// Gives the name a message is headed with: "You" for the signed-in user's own, the author's name otherwise.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <returns>The name.</returns>
    public string AuthorOf(ChatMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return this.IsYours(message) ? You : message.Author;
    }

    /// <summary>
    /// Gives the time of day a message was sent, in the server's time zone, as the user's language writes it.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <returns>The time, such as <c>10:42</c>.</returns>
    public string TimeOf(ChatMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        DateTimeOffset local = TimeZoneInfo.ConvertTime(message.Sent, this._clock.LocalTimeZone);
        return local.ToString("t", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Shows the whole thread, with the form under it.
    /// </summary>
    public void OnGet()
    {
        this.ShowThread();
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }

    /// <summary>
    /// Sends a message. A message that fails answers 422 with the form, and HTMX gets no message to add. A message sent
    /// without HTMX is redirected to the page, at the help desk's answer; with HTMX the answer is every message after
    /// the newest the page shows, and the form, empty again.
    /// </summary>
    /// <param name="after">The number of the newest message the page shows.</param>
    /// <returns>The messages and the form, the page, or the redirect.</returns>
    public IActionResult OnPost(long after)
    {
        if (!this.ModelState.IsValid)
        {
            return this.Refused(after);
        }

        string author = this.User.FindFirstValue(ClaimTypes.Name) ?? "Not set";
        UserId writer = SignedInUser.Of(this.User);
        ChatMessage[] sent = this._thread.Send(writer, author, this.Input.Text);
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.RedirectToPage(null, null, null, MessageId(sent[sent.Length - 1]));
        }

        this.Messages = this._thread.After(after);
        this.Newest = sent[sent.Length - 1].Number;
        this.ModelState.Clear();
        this.Input = new ChatInput();
        this.TextFocused = true;
        return this.Partial(AnswerPartial, this);
    }

    /// <summary>
    /// Answers a message that fails with 422: the form alone for HTMX, which adds nothing to the thread, and the whole
    /// page otherwise.
    /// </summary>
    /// <param name="after">The number of the newest message the page shows.</param>
    /// <returns>The form or the page.</returns>
    private IActionResult Refused(long after)
    {
        this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            this.ShowThread();
            return this.Page();
        }

        this.Newest = after;
        return this.Partial(AnswerPartial, this);
    }

    /// <summary>
    /// Draws the whole thread, and the form under it with the newest message's number.
    /// </summary>
    private void ShowThread()
    {
        ChatMessage[] messages = this._thread.All();
        this.Messages = messages;
        this.Newest = messages.Length == 0 ? 0 : messages[messages.Length - 1].Number;
    }
}
