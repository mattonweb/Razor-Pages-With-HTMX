namespace HTMX.Application.Web.Pages.Components.SideNav;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws the side nav as the brand gives it, the application's pages down the left of the shell: <c>side-nav</c> on the
/// <c>&lt;nav&gt;</c>, <c>side-nav="link"</c> on each link, holding its icon and a <c>side-nav="label"</c>,
/// <c>side-nav="group"</c> on an optional label over a group of links, and <c>side-nav="foot"</c> on the links that
/// leave the application, pinned to the bottom. A link may end with a <c>side-nav="count"</c>. A place with pages of
/// its own is a <c>side-nav="branch"</c>, a <c>&lt;details&gt;</c> whose summary is a <c>side-nav="link"</c> that ends
/// with a chevron, over a <c>side-nav="sub-link"</c> for each page, with a <c>side-nav="rail-link"</c> before it.
/// </summary>
/// <remarks>
/// <para>
/// The current link is the one that says <c>aria-current="page"</c>, which the view sets, so its look comes from that
/// state rather than a class of its own. The link colors the icon inside it, so the icon needs no class. In the rail,
/// which the <c>rail:</c> variant in app.css reads from <c>data-nav</c>, a label and a group label leave the screen
/// but stay for a screen reader, and each link's title gives a tooltip. In forced colors the current link's fill and
/// bar are gone, so it takes the theme's highlight, by name, and adjusts no colors, since the browser would otherwise
/// draw a plate in the window's color behind its text; its bar, which that brings back, goes.
/// </para>
/// <para>
/// The browser opens and closes a branch, with no script, and the view writes <c>open</c> on the one that holds the
/// current page. In the rail a branch would open to links with no icon to show, so the branch goes and its rail link, a
/// plain link to the place's first page, shows instead.
/// </para>
/// <para>
/// Where the nav sits in
/// the window is the app shell's. Tailwind finds the class names it generates by reading this file, so each is
/// written out whole. It sits beside the Side nav page, so that the component is one folder; the base class it
/// shares with the other components stays in TagHelpers.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class SideNavTagHelper : ComponentTagHelper
{
    private const string Name = "side-nav";

    private const string Nav = "flex flex-col gap-0.5 overflow-x-hidden border-r border-line bg-surface py-2";

    // What every link shares: its icon and label in a row, and the colors of the current page's.
    private const string Row = "items-center gap-3 whitespace-nowrap text-fg "
        + "hover:bg-surface-hover hover:no-underline [&>svg]:text-icon "
        + "aria-[current=page]:bg-accent-subtle aria-[current=page]:font-semibold aria-[current=page]:text-accent "
        + "aria-[current=page]:shadow-[inset_3px_0_0_var(--accent)] aria-[current=page]:[&>svg]:text-accent "
        + "forced-colors:aria-[current=page]:bg-[color:Highlight] "
        + "forced-colors:aria-[current=page]:text-[color:HighlightText] "
        + "forced-colors:aria-[current=page]:forced-color-adjust-none forced-colors:aria-[current=page]:shadow-none";

    private const string Link = "flex h-10 px-[14px] " + Row;

    private const string RailLink = "hidden h-10 px-[14px] rail:flex " + Row;

    // Its label starts under the branch's: past the 14px at the side, the 20px icon and the 12px after it.
    private const string SubLink = "flex h-9 pr-[14px] pl-[46px] " + Row;

    // Closed over the current page's link, it takes the current link's accent, so that the page's place still shows.
    private const string Branch = "rail:hidden [&>a]:mt-0.5 [&>summary]:cursor-pointer [&>summary]:list-none "
        + "[&>summary::-webkit-details-marker]:hidden [&>summary>svg:last-child]:ml-auto "
        + "[&>summary>svg:last-child]:transition-[rotate] [&>summary>svg:last-child]:duration-150 "
        + "[&[open]>summary>svg:last-child]:rotate-90 "
        + "[&:not([open]):has([aria-current=page])>summary]:font-semibold "
        + "[&:not([open]):has([aria-current=page])>summary]:text-accent "
        + "[&:not([open]):has([aria-current=page])>summary>svg]:text-accent";

    private const string Count = "ml-auto min-w-5 rounded-full bg-neutral-subtle px-1.5 text-center text-xs "
        + "font-semibold text-fg-muted tabular-nums forced-colors:border rail:sr-only";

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
            "count" =>
                Count,
            "branch" =>
                Branch,
            "sub-link" =>
                SubLink,
            "rail-link" =>
                RailLink,
            _ =>
                throw new InvalidOperationException(
                    "A side nav's part is link, label, count, group, branch, sub-link, rail-link or foot, or none for "
                    + $"the nav itself, not \"{part}\"."),
        };
    }
}
