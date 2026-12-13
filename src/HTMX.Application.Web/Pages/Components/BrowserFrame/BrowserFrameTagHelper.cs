namespace HTMX.Application.Web.Pages.Components.BrowserFrame;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a browser frame as the brand gives it, a view shown inside a frame with its address above it:
/// <c>browser-frame</c> on the <c>figure</c>; <c>browser-frame="bar"</c> on the bar across its top,
/// <c>browser-frame="dots"</c> on the three empty circles at the bar's start, and <c>browser-frame="address"</c> on
/// the address; and <c>browser-frame="view"</c> on what the frame shows.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Browser frame page, so that the component is one folder; the base class it shares with the other components stays
/// in TagHelpers.
/// </para>
/// <para>
/// The dots part draws its three children, empty elements the view writes, and hides them from assistive technology,
/// since they only decorate. The view names the figure by its address.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class BrowserFrameTagHelper : ComponentTagHelper
{
    private const string Name = "browser-frame";

    // No wider than its place, even as an item of a grid, and its corners clip the bar's background.
    private const string Frame = "block min-w-0 overflow-hidden rounded-lg border border-line bg-surface shadow-card";

    private const string Bar = "flex items-center gap-3 border-b border-line bg-page px-3 py-2";

    private const string Dots =
        "flex shrink-0 gap-1.5 [&>*]:size-2.5 [&>*]:rounded-full [&>*]:border [&>*]:border-line-input";

    private const string Address =
        "min-w-0 flex-1 truncate rounded-full border border-line bg-surface px-3 py-1 text-xs text-fg-muted";

    private const string View = "block p-4";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Frame,
            "bar" =>
                Bar,
            "dots" =>
                Dots,
            "address" =>
                Address,
            "view" =>
                View,
            _ =>
                throw new InvalidOperationException(
                    "A browser frame's parts are bar, dots, address and view, or none for its frame, "
                    + $"not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The circles only decorate.
        if (part == "dots")
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
