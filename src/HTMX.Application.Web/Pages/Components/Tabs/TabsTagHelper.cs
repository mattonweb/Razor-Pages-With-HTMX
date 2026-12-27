namespace HTMX.Application.Web.Pages.Components.Tabs;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws tabs as the brand gives them, links to the sections of one page: <c>tabs</c> on the labelled navigation
/// landmark, <c>tabs="tab"</c> on each link, whose section is current when it says <c>aria-current="page"</c>, and
/// <c>tabs="count"</c> on an optional count after a link's label. <c>tabs-layout="vertical"</c> on the landmark puts
/// the tabs in a column, inside a <c>tabs="beside"</c> that holds it and the section.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. The current tab
/// keeps its accent under the pointer, and a tab that says <c>aria-disabled="true"</c> does not change under it. It
/// sits beside the Tabs page, which shows a record's tabs, each section with its own address, so that the component is
/// one folder; the base class it shares with the other components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class TabsTagHelper : ComponentTagHelper
{
    private const string Name = "tabs";
    private const string LayoutAttributeName = "tabs-layout";

    private const string Tabs = "mb-4 flex flex-wrap gap-1 border-b border-line";

    // In a card as wide as xl, a column whose line is on its right, each tab's bar over it; in a narrower one, the row.
    // The tabs take this from the column, whose rules for its links win over a tab's own.
    private const string Vertical =
        " @xl:mb-0 @xl:w-[200px] @xl:flex-none @xl:flex-col @xl:border-r @xl:border-b-0 @xl:[&>a]:-mr-px "
        + "@xl:[&>a]:mb-0 @xl:[&>a]:border-r-2 @xl:[&>a]:border-b-0 "
        + "forced-colors:@xl:[&>a:not([aria-current=page])]:pb-2 "
        + "forced-colors:@xl:[&>a:not([aria-current=page])]:border-r-0";

    private const string Beside =
        "@xl:flex @xl:items-start @xl:gap-6 [&>:last-child]:min-w-0 [&>:last-child]:flex-1";

    // In forced colors a transparent bar takes the text color, under every tab: there the others have no bar, with its
    // 2px as padding instead, and the current one's is the theme's highlight, by name.
    private const string Tab =
        "-mb-px inline-flex items-center gap-2 border-b-2 border-transparent px-3 py-2 font-semibold text-fg-muted "
        + "hover:no-underline not-aria-[current=page]:not-aria-disabled:hover:text-fg "
        + "aria-[current=page]:border-accent aria-[current=page]:text-accent aria-disabled:cursor-not-allowed "
        + "aria-disabled:text-fg-disabled forced-colors:aria-disabled:text-[color:GrayText] "
        + "[&>svg]:size-[18px] forced-colors:not-aria-[current=page]:border-b-0 "
        + "forced-colors:not-aria-[current=page]:pb-2.5 forced-colors:aria-[current=page]:border-[color:Highlight]";

    private const string Count =
        "min-w-5 rounded-full bg-neutral-subtle px-1.5 text-center text-xs text-fg-muted tabular-nums "
        + "forced-colors:border";

    /// <summary>
    /// Gets or sets how the tabs stand: <c>horizontal</c>, the default, or <c>vertical</c>.
    /// </summary>
    [HtmlAttributeName(LayoutAttributeName)]
    public string? Layout { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Tabs + this.LayoutClasses(),
            "beside" =>
                Beside,
            "tab" =>
                Tab,
            "count" =>
                Count,
            _ =>
                throw new InvalidOperationException(
                    $"Tabs' parts are beside, tab and count, or none for the landmark itself, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities a layout adds to the row.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The tabs have no such layout.</exception>
    private string LayoutClasses()
    {
        return this.Layout switch
        {
            null or "horizontal" =>
                string.Empty,
            "vertical" =>
                Vertical,
            _ =>
                throw new InvalidOperationException(
                    $"Tabs' layout is horizontal or vertical, not \"{this.Layout}\"."),
        };
    }
}
