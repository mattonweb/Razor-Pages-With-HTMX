namespace HTMX.Application.Web.Pages.Components.ChatBubble;

using System;
using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The Chat bubble page's thread: one conversation with an invented help desk for everyone who opens the page, keeping
/// the newest messages only. The help desk answers every message at once, from a few invented answers in turn.
/// </summary>
public sealed class ChatThread
{
    /// <summary>
    /// How many messages the thread keeps; the oldest goes when another is written.
    /// </summary>
    public const int Kept = 20;

    /// <summary>
    /// The invented help desk's name, which heads its messages.
    /// </summary>
    public const string HelpDesk = "Sam Sample";

    // The first message's number; message numbers are as wide as record identifiers.
    private const long FirstMessage = 10001;

    // The help desk's answers, given in turn.
    private static readonly string[] Answers =
    [
        "Thanks, I have noted that against your account.",
        "Good question. I will find out and write back here.",
        "That should be sorted now. Could you try again?",
        "Is there anything else I can help with today?",
    ];

    // The clock the messages are sent by.
    private readonly TimeProvider _clock;

    // The messages kept, oldest first. Every read and write locks it.
    private readonly List<ChatMessage> _messages = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="ChatThread"/> class, with the start of an invented conversation
    /// between Demo User, whom every request is signed in as, and the help desk, a few minutes before now.
    /// </summary>
    /// <param name="clock">The clock the messages are sent by.</param>
    public ChatThread(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this._clock = clock;
        DateTimeOffset now = clock.GetUtcNow();
        UserId demoUser = new UserId(10001);
        this.Add(null, HelpDesk, "Hello, this is the example help desk. How can I help?", now.AddMinutes(-6));
        this.Add(demoUser, "Demo User", "The invoice for order 10042 shows an old address.", now.AddMinutes(-5));
        this.Add(null, HelpDesk, "Thanks. I have corrected it, and a new invoice is on its way.", now.AddMinutes(-4));
    }

    /// <summary>
    /// Reads every message kept, oldest first.
    /// </summary>
    /// <returns>The messages.</returns>
    public ChatMessage[] All()
    {
        lock (this._messages)
        {
            return [.. this._messages];
        }
    }

    /// <summary>
    /// Reads the messages written after one, oldest first: those a page that shows that message has not seen.
    /// </summary>
    /// <param name="number">The newest message's number the page shows.</param>
    /// <returns>The messages after it.</returns>
    public ChatMessage[] After(long number)
    {
        lock (this._messages)
        {
            return [.. this._messages.FindAll(message => message.Number > number)];
        }
    }

    /// <summary>
    /// Writes a user's message, and the help desk's answer after it.
    /// </summary>
    /// <param name="writer">The user who wrote the message.</param>
    /// <param name="author">The user's name.</param>
    /// <param name="text">The message's text, which must hold something other than white space.</param>
    /// <returns>The message and the answer, with their numbers.</returns>
    public ChatMessage[] Send(UserId writer, string author, string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        DateTimeOffset sent = this._clock.GetUtcNow();
        lock (this._messages)
        {
            ChatMessage message = this.Add(writer, author, text.Trim(), sent);
            string answer = Answers[(int)(message.Number % Answers.Length)];
            return [message, this.Add(null, HelpDesk, answer, sent)];
        }
    }

    /// <summary>
    /// Adds a message after the newest, and lets go of the oldest once more than <see cref="Kept"/> are kept. The
    /// caller holds the lock, or is the constructor.
    /// </summary>
    /// <param name="writer">The user who wrote it, or <see langword="null"/> for the help desk.</param>
    /// <param name="author">Its author's name.</param>
    /// <param name="text">Its text.</param>
    /// <param name="sent">When it was sent.</param>
    /// <returns>The message, with its number.</returns>
    private ChatMessage Add(UserId? writer, string author, string text, DateTimeOffset sent)
    {
        long number = this._messages.Count == 0 ? FirstMessage : this._messages[this._messages.Count - 1].Number + 1;
        ChatMessage message = new ChatMessage
        {
            Number = number,
            Author = author,
            Writer = writer,
            Text = text,
            Sent = sent,
        };
        this._messages.Add(message);
        if (this._messages.Count > Kept)
        {
            this._messages.RemoveAt(0);
        }

        return message;
    }
}
