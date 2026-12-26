namespace HTMX.Application.Web.Pages.Components.Popover;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a popover as the brand gives it, a small panel beside the button that opens it, which can hold links, buttons
/// and a form: <c>popover-panel</c> on the element with the browser's own <c>popover</c> attribute, and within it
/// <c>popover-panel="header"</c>, <c>popover-panel="body"</c> and <c>popover-panel="footer"</c>. Its
/// <c>popover-side</c> is <c>below</c>, the default, <c>above</c>, <c>left</c> or <c>right</c>.
/// </summary>
/// <remarks>
/// The browser places the panel 4px from its button, moves it to the other side when it does not fit, and shows it in
/// the middle of the window when it cannot place it by the button. The attribute is popover-panel, since popover is the
/// browser's own. Tailwind finds the class names it generates by reading this file, so each is written out whole. It
/// sits beside the Popover page, so that the component is one folder; the base class it shares with the other
/// components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class PopoverTagHelper : ComponentTagHelper
{
    private const string Name = "popover-panel";
    private const string SideAttributeName = "popover-side";

    private const string Panel =
        "inset-auto m-0 max-h-[calc(100dvh_-_2_*_var(--space-4))] w-[320px] max-w-[calc(100vw_-_2_*_var(--space-4))] "
        + "rounded-lg border border-line bg-surface p-0 text-fg shadow-popup open:flex open:flex-col "
        + "not-supports-[position-area:bottom]:inset-0 not-supports-[position-area:bottom]:m-auto "
        + "not-supports-[position-area:bottom]:h-fit";

    // Below and above line up with the button's left edge, or with its right one where that has the room.
    private const string FlipsBoth = " [position-try-fallbacks:flip-block,flip-inline,flip-block_flip-inline]";

    // Beside the button there may be no room on either side, as on a phone, so the panel goes below it instead.
    private const string FlipsThenBelow = " "
        + "[position-try-fallbacks:flip-inline,bottom_span-right,bottom_span-left,bottom_span-all]";

    private const string Header =
        "flex items-center justify-between gap-3 border-b border-line py-2 pr-2 pl-4 [&>:first-child]:font-semibold";

    private const string Body = "flex-1 overflow-y-auto p-4";

    private const string Footer = "flex flex-wrap justify-end gap-2 border-t border-line px-4 py-3";

    /// <summary>
    /// Gets or sets the side of its button the panel opens on: <c>below</c>, the default, <c>above</c>, <c>left</c> or
    /// <c>right</c>.
    /// </summary>
    [HtmlAttributeName(SideAttributeName)]
    public string? Side { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Panel + this.Placement(),
            "header" =>
                Header,
            "body" =>
                Body,
            "footer" =>
                Footer,
            _ =>
                throw new InvalidOperationException(
                    $"A popover's parts are header, body and footer, or none for the panel itself, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities that place the panel on its side of the button.
    /// </summary>
    /// <returns>The utilities, led by a space.</returns>
    /// <exception cref="InvalidOperationException">The popover has no such side.</exception>
    private string Placement()
    {
        return this.Side switch
        {
            null or "below" =>
                " mt-1 [position-area:bottom_span-right]" + FlipsBoth,
            "above" =>
                " mb-1 [position-area:top_span-right]" + FlipsBoth,
            "left" =>
                " mr-1 [position-area:left_span-bottom]" + FlipsThenBelow,
            "right" =>
                " ml-1 [position-area:right_span-bottom]" + FlipsThenBelow,
            _ =>
                throw new InvalidOperationException(
                    $"A popover's side is below, above, left or right, not \"{this.Side}\"."),
        };
    }
}
