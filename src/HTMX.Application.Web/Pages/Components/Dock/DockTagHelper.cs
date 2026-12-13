namespace HTMX.Application.Web.Pages.Components.Dock;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a dock as the brand gives it, the places of an application in a bar along the bottom of a phone's screen:
/// <c>dock</c> on the <c>nav</c>, and <c>dock="link"</c> on each link, an icon over its label in a <c>span</c>, which
/// is current when it says <c>aria-current="page"</c>.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Dock page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class DockTagHelper : ComponentTagHelper
{
    private const string Name = "dock";

    // The links share the bar's width equally, however many there are.
    private const string Bar = "grid auto-cols-fr grid-flow-col gap-1 border-t border-line bg-surface p-1";

    // In forced colors a transparent bar takes the text color, over every link: there the others have no bar, with its
    // 2px as padding instead, and the current one's is the theme's highlight, by name.
    private const string Link =
        "flex min-h-14 min-w-0 flex-col items-center justify-center gap-1 border-t-2 border-transparent px-1 py-1.5 "
        + "text-xs text-fg-muted hover:bg-surface-hover hover:no-underline [&>svg]:text-icon [&>span]:max-w-full "
        + "[&>span]:truncate aria-[current=page]:border-accent aria-[current=page]:font-semibold "
        + "aria-[current=page]:text-accent aria-[current=page]:[&>svg]:text-accent "
        + "forced-colors:not-aria-[current=page]:border-t-0 forced-colors:not-aria-[current=page]:pt-2 "
        + "forced-colors:aria-[current=page]:border-[color:Highlight]";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Bar,
            "link" =>
                Link,
            _ =>
                throw new InvalidOperationException(
                    $"A dock's part is link, or none for the bar itself, not \"{part}\"."),
        };
    }
}
