namespace HTMX.Application.Web.Pages.Components.ChatBubble;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a chat as the brand gives it, messages in a conversation with the user's own at the end of the line and
/// everyone else's at its start: <c>chat</c> on the thread's <c>ol</c>, <c>chat="theirs"</c> or <c>chat="yours"</c> on
/// each message, <c>chat="header"</c> on its author and time, <c>chat="their-bubble"</c> or <c>chat="your-bubble"</c>
/// on its text, and <c>chat="composer"</c> and <c>chat="row"</c> on the form that writes the next. A message may also
/// have <c>chat="avatar"</c>, first, around its author's avatar, <c>chat="footer"</c>, under the bubble, and
/// <c>chat="file"</c>, a link to a file in the bubble.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Chat bubble page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// A bubble is as wide as its text, up to four fifths of the thread, so that the side it stands at shows. Its corner
/// nearest its author's side is the small radius, and its border keeps its shape in forced colors.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class ChatBubbleTagHelper : ComponentTagHelper
{
    private const string Name = "chat";

    // The thread is a list with no numbers shown, its messages 12px apart.
    private const string Thread = "m-0 grid list-none gap-3 p-0";

    // A message's header, then its bubble 4px under it, at its side of the thread.
    private const string Theirs = "grid justify-items-start gap-1 "
        + "has-[>[data-chat-avatar]]:grid-cols-[auto_minmax(0,1fr)] has-[>[data-chat-avatar]]:gap-x-2 "
        + "[&>[data-chat-avatar]~*]:col-start-2";

    private const string Yours = "grid justify-items-end gap-1 "
        + "has-[>[data-chat-avatar]]:grid-cols-[minmax(0,1fr)_auto] has-[>[data-chat-avatar]]:gap-x-2 "
        + "[&>[data-chat-avatar]]:col-start-2 [&>[data-chat-avatar]~*]:col-start-1";

    // Beside the header and the bubble, level with the header.
    private const string Avatar = "row-span-2 row-start-1 flex";

    private const string Footer = "text-xs text-fg-muted";

    private const string File =
        "flex items-center gap-2 not-first:mt-2 [&>svg]:shrink-0 [&>svg]:text-icon "
        + "[&>span]:shrink-0 [&>span]:text-fg-muted";

    // The author's name, semibold in the text color, then the time it was sent, 8px later.
    private const string Header =
        "flex flex-wrap items-baseline gap-x-2 text-xs text-fg-muted [&>:first-child]:font-semibold "
        + "[&>:first-child]:text-fg";

    private const string Bubble = "m-0 max-w-4/5 rounded-lg border px-3 py-2 text-fg wrap-anywhere";

    private const string TheirBubble = Bubble + " rounded-es-sm border-neutral-line bg-neutral-subtle";

    private const string YourBubble = Bubble + " rounded-ee-sm border-line bg-accent-subtle";

    // The form under the thread, parted from it by a line.
    private const string Composer = "block border-t border-line p-4";

    // The control with Send 8px after it, on one row; Send keeps its width.
    private const string Row = "flex items-start gap-2 [&>button]:flex-none";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Thread,
            "theirs" =>
                Theirs,
            "yours" =>
                Yours,
            "header" =>
                Header,
            "their-bubble" =>
                TheirBubble,
            "your-bubble" =>
                YourBubble,
            "avatar" =>
                Avatar,
            "footer" =>
                Footer,
            "file" =>
                File,
            "composer" =>
                Composer,
            "row" =>
                Row,
            _ =>
                throw new InvalidOperationException(
                    "A chat's parts are theirs, yours, header, their-bubble, your-bubble, avatar, footer, file, "
                    + $"composer and row, or none for the thread, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The message makes room for its avatar by the first; the header names the author, so the avatar says nothing.
        if (part == "avatar")
        {
            output.Attributes.SetAttribute("data-chat-avatar", string.Empty);
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
