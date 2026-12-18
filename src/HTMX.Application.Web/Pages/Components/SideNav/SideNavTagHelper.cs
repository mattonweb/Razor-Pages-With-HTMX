namespace HTMX.Application.Web.Pages.Components.SideNav;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws the side nav as the brand gives it, the application's pages down the left of the shell: <c>side-nav</c> on
/// the <c>&lt;nav&gt;</c>, <c>side-nav="link"</c> on each link, holding its icon and a <c>side-nav="label"</c>,
/// <c>side-nav="group"</c> on an optional label over a group of links, and <c>side-nav="foot"</c> on the links that
/// leave the application, pinned to the bottom.
/// </summary>
/// <remarks>
/// The current link is the one that says <c>aria-current="page"</c>, which the view sets, so its look comes from that
/// state rather than a class of its own. The link colors the icon inside it, so the icon needs no class. In the rail,
/// which the <c>rail:</c> variant in app.css reads from <c>data-nav</c>, a label and a group label leave the screen
/// but stay for a screen reader, and each link's title gives a tooltip. In forced colors the current link's fill and
/// bar are gone, so it takes the theme's highlight, by name, and adjusts no colors, since the browser would otherwise
/// draw a plate in the window's color behind its text; its bar, which that brings back, goes. Where the nav sits in
/// the window is the app shell's. Tailwind finds the class names it generates by reading this file, so each is
/// written out whole. It sits beside the Side nav page, so that the component is one folder; the base class it
/// shares with the other components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class SideNavTagHelper : ComponentTagHelper
{
    private const string Name = "side-nav";

    private const string Nav = "flex flex-col gap-0.5 overflow-x-hidden border-r border-line bg-surface py-2";

    private const string Link = "flex h-10 items-center gap-3 whitespace-nowrap px-[14px] text-fg "
        + "hover:bg-surface-hover hover:no-underline [&>svg]:text-icon "
        + "aria-[current=page]:bg-accent-subtle aria-[current=page]:font-semibold aria-[current=page]:text-accent "
        + "aria-[current=page]:shadow-[inset_3px_0_0_var(--accent)] aria-[current=page]:[&>svg]:text-accent "
        + "forced-colors:aria-[current=page]:bg-[color:Highlight] "
        + "forced-colors:aria-[current=page]:text-[color:HighlightText] "
        + "forced-colors:aria-[current=page]:forced-color-adjust-none forced-colors:aria-[current=page]:shadow-none";

    private const string Label = "rail:sr-only";

    private const string Group = "whitespace-nowrap px-[14px] pt-4 pb-1 text-xs font-semibold uppercase "
        + "tracking-[0.04em] text-fg-muted rail:sr-only";

    private const string Foot = "mt-auto flex flex-col gap-0.5 border-t border-line pt-2";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Nav,
            "link" =>
                Link,
            "label" =>
                Label,
            "group" =>
                Group,
            "foot" =>
                Foot,
            _ =>
                throw new InvalidOperationException(
                    $"A side nav's part is link, label, group or foot, or none for the nav itself, not \"{part}\"."),
        };
    }
}
