namespace HTMX.Application.Web.Pages.Components.Tabs;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws tabs as the brand gives them, links to the sections of one page: <c>tabs</c> on the labelled navigation
/// landmark, <c>tabs="tab"</c> on each link, whose section is current when it says <c>aria-current="page"</c>, and
/// <c>tabs="count"</c> on an optional count after a link's label.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. The current tab
/// keeps its accent under the pointer. It sits beside the Tabs page, which shows a record's tabs, each section with its
/// own address, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class TabsTagHelper : ComponentTagHelper
{
    private const string Name = "tabs";

    private const string Tabs = "mb-4 flex flex-wrap gap-1 border-b border-line";

    // In forced colors a transparent bar takes the text color, under every tab: there the others have no bar, with its
    // 2px as padding instead, and the current one's is the theme's highlight, by name.
    private const string Tab =
        "-mb-px inline-flex items-center gap-2 border-b-2 border-transparent px-3 py-2 font-semibold text-fg-muted "
        + "hover:no-underline not-aria-[current=page]:hover:text-fg aria-[current=page]:border-accent "
        + "aria-[current=page]:text-accent forced-colors:not-aria-[current=page]:border-b-0 "
        + "forced-colors:not-aria-[current=page]:pb-2.5 forced-colors:aria-[current=page]:border-[color:Highlight]";

    private const string Count =
        "min-w-5 rounded-full bg-neutral-subtle px-1.5 text-center text-xs text-fg-muted tabular-nums "
        + "forced-colors:border";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Tabs,
            "tab" =>
                Tab,
            "count" =>
                Count,
            _ =>
                throw new InvalidOperationException(
                    $"Tabs' parts are tab and count, or none for the landmark itself, not \"{part}\"."),
        };
    }
}
