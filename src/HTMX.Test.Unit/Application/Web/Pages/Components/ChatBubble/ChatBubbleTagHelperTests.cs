namespace HTMX.Test.Unit.Application.Web.Pages.Components.ChatBubble;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.ChatBubble;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ChatBubbleTagHelper"/> class: the utilities the
/// thread, its messages and the form under it get, and that a part the chat does not have is refused.
/// </summary>
[TestClass]
public sealed class ChatBubbleTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the thread and each part get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the thread.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "gap-3", DisplayName = "The thread, its messages 12px apart")]
    [DataRow("", "list-none", DisplayName = "The thread, with no numbers shown")]
    [DataRow("theirs", "justify-items-start", DisplayName = "Others' message, at the start of the line")]
    [DataRow("yours", "justify-items-end", DisplayName = "Your message, at the end of the line")]
    [DataRow("yours", "gap-1", DisplayName = "Your message, its bubble 4px under its header")]
    [DataRow("header", "text-xs", DisplayName = "The header, in the small text")]
    [DataRow("header", "[&>:first-child]:font-semibold", DisplayName = "The header's name, semibold")]
    [DataRow("their-bubble", "bg-neutral-subtle", DisplayName = "Others' bubble, neutral")]
    [DataRow("their-bubble", "rounded-es-sm", DisplayName = "Others' bubble, squarer at the start")]
    [DataRow("your-bubble", "bg-accent-subtle", DisplayName = "Your bubble, in the accent's pale fill")]
    [DataRow("your-bubble", "rounded-ee-sm", DisplayName = "Your bubble, squarer at the end")]
    [DataRow("your-bubble", "max-w-4/5", DisplayName = "A bubble, up to four fifths of the thread")]
    [DataRow("their-bubble", "border", DisplayName = "A bubble, bordered for forced colors")]
    [DataRow("composer", "border-t", DisplayName = "The form, under a line")]
    [DataRow("row", "[&>button]:flex-none", DisplayName = "The row, Send keeping its width")]
    [DataRow("avatar", "row-span-2", DisplayName = "An avatar, beside the header and the bubble")]
    [DataRow(
        "theirs",
        "has-[>[data-chat-avatar]]:grid-cols-[auto_minmax(0,1fr)]",
        DisplayName = "Others' message, an avatar at its start")]
    [DataRow("yours", "[&>[data-chat-avatar]]:col-start-2", DisplayName = "Your message, an avatar at its end")]
    [DataRow("footer", "text-fg-muted", DisplayName = "The footer, muted")]
    [DataRow("file", "not-first:mt-2", DisplayName = "A file, 8px under the text")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("chat")
            : new TagHelperAttribute("chat", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ChatBubbleTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that an avatar is found by the message that makes room for it, and says nothing to a screen
    /// reader, since the header names the author.
    /// </summary>
    [TestMethod]
    public void Process_AnAvatar_IsMarkedAndHidden()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("chat", new HtmlString("avatar"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ChatBubbleTagHelper(), attribute);
        bool marked = output.Attributes.ContainsName("data-chat-avatar");
        string? hidden = output.Attributes["aria-hidden"]?.Value?.ToString();

        // Assert (Then)
        Assert.AreEqual(
            (true, "true"),
            (marked, hidden),
            "The avatar should be marked for its message and hidden from a screen reader.");
    }

    /// <summary>
    /// Unit test to verify that a part the chat does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("chat", new HtmlString("reaction"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new ChatBubbleTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A chat has no reaction part, so it should be refused.");
    }

    #endregion Public Methods
}
