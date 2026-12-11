namespace HTMX.Test.Unit.Application.Web.Pages.Components.ChatBubble;

using System;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.ChatBubble;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ChatThread"/> class: the Chat bubble page's shared
/// conversation with an invented help desk, which answers every message and keeps the newest twenty.
/// </summary>
[TestClass]
public sealed class ChatThreadTests
{
    #region Private Fields

    // The time the thread starts at.
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 11, 10, 0, 0, TimeSpan.Zero);

    // The user who writes the messages.
    private static readonly UserId Writer = new UserId(10001);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the thread starts with three messages, numbered from 10001, the second a user's.
    /// </summary>
    [TestMethod]
    public void All_NewThread_ReadsTheStartOfTheConversation()
    {
        // Arrange (Given)
        ChatThread thread = new ChatThread(new FakeTimeProvider(Now));

        // Act (When)
        ChatMessage[] messages = thread.All();

        // Assert (Then)
        CollectionAssert.AreEqual(
            new[] { "10001 Sam Sample", "10002 Demo User", "10003 Sam Sample" },
            messages.Select(static message => $"{message.Number} {message.Author}").ToArray(),
            "The thread should start with the help desk, Demo User and the help desk again.");
        Assert.AreEqual(
            (null, Writer, Now.AddMinutes(-4)),
            (messages[0].Writer, messages[1].Writer, messages[2].Sent),
            "Only Demo User's message should have a writer, and the last be sent four minutes ago.");
    }

    /// <summary>
    /// Unit test to verify that a message sent is trimmed, kept with the clock's time, and answered by the help desk.
    /// </summary>
    [TestMethod]
    public void Send_AMessage_KeepsItAndTheAnswer()
    {
        // Arrange (Given)
        ChatThread thread = new ChatThread(new FakeTimeProvider(Now));

        // Act (When)
        ChatMessage[] sent = thread.Send(Writer, "Demo User", "  Can I change the delivery day?  ");

        // Assert (Then)
        Assert.AreEqual(
            (10004L, "Can I change the delivery day?", Now, (UserId?)Writer),
            (sent[0].Number, sent[0].Text, sent[0].Sent, sent[0].Writer),
            "The message should be kept trimmed, at the clock's time, written by the user.");
        Assert.AreEqual(
            (10005L, ChatThread.HelpDesk, (UserId?)null),
            (sent[1].Number, sent[1].Author, sent[1].Writer),
            "The help desk should answer it.");
    }

    /// <summary>
    /// Unit test to verify that the messages after one are those written since, oldest first.
    /// </summary>
    [TestMethod]
    public void After_AMessageShown_ReadsTheNewerOnes()
    {
        // Arrange (Given)
        ChatThread thread = new ChatThread(new FakeTimeProvider(Now));
        thread.Send(Writer, "Demo User", "First.");

        // Act (When)
        ChatMessage[] newer = thread.After(10003);

        // Assert (Then)
        CollectionAssert.AreEqual(
            new[] { 10004L, 10005L },
            newer.Select(static message => message.Number).ToArray(),
            "The messages after 10003 should be the one sent and its answer.");
    }

    /// <summary>
    /// Unit test to verify that the thread keeps the newest twenty messages, letting the oldest go.
    /// </summary>
    [TestMethod]
    public void Send_PastTwenty_KeepsTheNewestTwenty()
    {
        // Arrange (Given)
        ChatThread thread = new ChatThread(new FakeTimeProvider(Now));

        // Act (When)
        for (int message = 1; message <= 9; message++)
        {
            thread.Send(Writer, "Demo User", $"Message {message}.");
        }

        ChatMessage[] messages = thread.All();

        // Assert (Then)
        Assert.AreEqual(
            (ChatThread.Kept, 10002L, 10021L),
            (messages.Length, messages[0].Number, messages[messages.Length - 1].Number),
            "The thread should keep messages 10002 to 10021.");
    }

    #endregion Public Methods
}
