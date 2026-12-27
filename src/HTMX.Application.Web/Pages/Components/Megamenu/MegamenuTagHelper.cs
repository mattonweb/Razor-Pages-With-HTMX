namespace HTMX.Application.Web.Pages.Components.Megamenu;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a megamenu as the brand gives it, a bar of places whose buttons each open a panel of links:
/// <c>megamenu</c> on the <c>nav</c>; <c>megamenu="button"</c> on each button, which opens its panel with
/// <c>popovertarget</c>; <c>megamenu="panel"</c> on the popover that follows the button; <c>megamenu="links"</c> on the
/// list in it; <c>megamenu="link"</c> on each link, which holds the place's name and a line about it; and
/// <c>megamenu="end"</c> on what stands at the bar's right end, such as the user menu.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Megamenu page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The bar names itself <c>--megamenu</c> as an anchor, a name that only what is inside the bar sees, and each panel is
/// placed below it and made as wide as it. A browser that cannot place a panel by the bar shows it in the middle of the
/// window. The browser opens and closes the panels, one at a time, with no script; a button knows its panel is open by
/// the <c>:popover-open</c> panel that follows it.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class MegamenuTagHelper : ComponentTagHelper
{
    private const string Name = "megamenu";

    private const string Bar =
        "flex flex-wrap gap-1 rounded-lg border border-line bg-surface p-1 [anchor-name:--megamenu] "
        + "[anchor-scope:--megamenu]";

    // A button's open state is the 2px line along its bottom edge, as a current tab's, which forced colors draw in
    // Highlight; the top padding moves its label up by the line's height less, so that it stays where it was.
    private const string Button =
        "inline-flex h-control cursor-pointer items-center gap-2 rounded-sm px-3 font-semibold text-fg-muted "
        + "hover:bg-surface-hover hover:text-fg [&>svg]:size-4 [&>svg]:text-icon [&>svg]:transition-[rotate] "
        + "[&>svg]:duration-150 motion-reduce:[&>svg]:transition-none [&:has(+:popover-open)]:rounded-b-none "
        + "[&:has(+:popover-open)]:border-b-2 [&:has(+:popover-open)]:border-accent [&:has(+:popover-open)]:pt-0.5 "
        + "[&:has(+:popover-open)]:text-accent [&:has(+:popover-open)>svg]:rotate-180 "
        + "forced-colors:[&:has(+:popover-open)]:border-[color:Highlight]";

    // 4px below the bar and as wide as it, no taller than the room below it; in the middle of the window, 16px inside
    // its edges, where the browser cannot place it by the bar.
    private const string Panel =
        "inset-auto m-0 mt-1 max-h-full w-[anchor-size(width)] overflow-y-auto rounded-lg border border-line "
        + "bg-surface p-4 text-fg shadow-popup [position-anchor:--megamenu] [position-area:bottom] "
        + "not-supports-[position-area:bottom]:inset-4 not-supports-[position-area:bottom]:m-auto "
        + "not-supports-[position-area:bottom]:h-fit not-supports-[position-area:bottom]:w-auto";

    // Columns at least 192px wide, as many as fit, so that a narrow window stacks them in one.
    private const string Links =
        "m-0 grid list-none grid-cols-[repeat(auto-fill,minmax(12rem,1fr))] gap-x-4 gap-y-1 p-0";

    // The name, then the line about the place under it; the page the user is on in the accent's wash.
    private const string Link =
        "grid rounded-sm p-2 text-fg hover:bg-surface-hover hover:no-underline [&>:first-child]:font-semibold "
        + "[&>:last-child]:text-sm [&>:last-child]:text-fg-muted aria-[current=page]:bg-accent-subtle "
        + "aria-[current=page]:[&>:first-child]:text-accent";

    private const string End = "ml-auto flex items-center gap-2 pr-1";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Bar,
            "button" =>
                Button,
            "panel" =>
                Panel,
            "links" =>
                Links,
            "link" =>
                Link,
            "end" =>
                End,
            _ =>
                throw new InvalidOperationException(
                    "A megamenu's parts are button, panel, links, link and end, or none for the bar itself, not "
                    + $"\"{part}\"."),
        };
    }
}
