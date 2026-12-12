namespace HTMX.Application.Web.Pages.Components.Fab;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a floating action button as the brand gives it, a round button fixed at the window's bottom right that opens
/// a speed dial of actions above it: <c>fab</c> on the button, <c>fab="dial"</c> on the popover it opens, which holds
/// the actions, <c>fab="action"</c> on each action, and <c>fab="room"</c> on an empty element at the page's end that
/// keeps the button off its last line.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Floating action button page, so that the component is one folder; the base class it shares with the other
/// components stays in TagHelpers.
/// </para>
/// <para>
/// The dial follows the button in the page, so the button turns its plus into a cross while the popover after it is
/// open, with no script. The button gets <c>data-bottom-bar</c>, by which the application's script raises a toast
/// that would cover it.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class FabTagHelper : ComponentTagHelper
{
    private const string Name = "fab";

    // 56px across, 16px from the window's bottom and right, 24px from 640px. The border is transparent until forced
    // colors draw it, so that the button keeps its shape there.
    private const string Button =
        "fixed right-4 bottom-4 z-40 flex size-14 cursor-pointer items-center justify-center rounded-full border-2 "
        + "border-transparent bg-accent-fill text-on-accent shadow-popup hover:bg-accent-fill-hover sm:right-6 "
        + "sm:bottom-6 [&>svg]:size-6 [&>svg]:transition-transform [&>svg]:duration-150 "
        + "motion-reduce:[&>svg]:transition-none [&:has(+:popover-open)>svg]:rotate-45";

    // 8px above the button, the actions' right edges on the button's, or in the middle of the window where the
    // browser cannot place it by its button. The popover's own frame is taken away: each action draws its own.
    private const string Dial =
        "inset-auto m-0 mb-2 flex-col items-end gap-2 overflow-visible border-0 bg-transparent p-0 open:flex "
        + "[position-area:top_span-left] [position-try-fallbacks:flip-block] "
        + "not-supports-[position-area:top]:inset-0 not-supports-[position-area:top]:m-auto "
        + "not-supports-[position-area:top]:h-fit";

    private const string Action =
        "inline-flex h-control cursor-pointer items-center gap-2 whitespace-nowrap rounded-full border "
        + "border-line-input bg-surface px-4 font-semibold text-fg shadow-popup hover:bg-surface-hover "
        + "[&>svg]:size-[18px] [&>svg]:text-icon";

    private const string Room = "block h-20";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Button,
            "dial" =>
                Dial,
            "action" =>
                Action,
            "room" =>
                Room,
            _ =>
                throw new InvalidOperationException(
                    "A floating action button's parts are dial, action and room, or none for the button, "
                    + $"not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The script raises a toast above the button by this, and the room is empty space, read by nobody.
        if (part is null)
        {
            output.Attributes.SetAttribute("data-bottom-bar", string.Empty);
        }
        else if (part == "room")
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
