namespace HTMX.Application.Web.Pages.Components.ChatBubble;

using System;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// One message in the Chat bubble page's thread, written by a user or by the invented help desk.
/// </summary>
public sealed record ChatMessage
{
    /// <summary>
    /// Gets the message's number, which its element's id carries, and which the form sends back for the newest message
    /// the page shows.
    /// </summary>
    required public long Number { get; init; }

    /// <summary>
    /// Gets the name of whoever wrote the message, such as "Sam Sample".
    /// </summary>
    required public string Author { get; init; }

    /// <summary>
    /// Gets the user who wrote the message, or <see langword="null"/> when the help desk wrote it.
    /// </summary>
    public UserId? Writer { get; init; }

    /// <summary>
    /// Gets the message's text.
    /// </summary>
    required public string Text { get; init; }

    /// <summary>
    /// Gets when the message was sent.
    /// </summary>
    required public DateTimeOffset Sent { get; init; }
}
