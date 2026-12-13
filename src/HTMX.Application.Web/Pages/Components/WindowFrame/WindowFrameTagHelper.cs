namespace HTMX.Application.Web.Pages.Components.WindowFrame;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a window frame as the brand gives it, a program's window shown inside a page: <c>window-frame</c> on the
/// <c>figure</c>; <c>window-frame="bar"</c> on the title bar across its top, <c>window-frame="dots"</c> on the three
/// empty circles at the bar's start, and <c>window-frame="title"</c> on the title; and <c>window-frame="view"</c> on
/// what the window shows, or <c>window-frame="console"</c> on a console's lines.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Window frame page, so that the component is one folder; the base class it shares with the other components stays
/// in TagHelpers.
/// </para>
/// <para>
/// The bar has three columns, the outer two as wide as each other, so that the title sits in the middle of the frame
/// with nothing after it. The dots part draws its three children, empty elements the view writes, and hides them
/// from assistive technology, since they only decorate. The view names the figure by its title.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class WindowFrameTagHelper : ComponentTagHelper
{
    private const string Name = "window-frame";

    // No wider than its place, even as an item of a grid, and its corners clip the bar's background.
    private const string Frame = "block min-w-0 overflow-hidden rounded-lg border border-line bg-surface shadow-card";

    private const string Bar =
        "grid grid-cols-[3rem_minmax(0,1fr)_3rem] items-center gap-3 border-b border-line bg-page px-3 py-2";

    private const string Dots =
        "flex gap-1.5 [&>*]:size-2.5 [&>*]:rounded-full [&>*]:border [&>*]:border-line-input";

    private const string Title = "truncate text-center text-xs text-fg-muted";

    private const string View = "block p-4";

    // Each line is a child, so that the whitespace between them draws nothing, and wraps rather than scrolls.
    private const string Console =
        "grid p-4 font-mono text-sm [&>*]:break-all [&>*]:whitespace-pre-wrap";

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
            "title" =>
                Title,
            "view" =>
                View,
            "console" =>
                Console,
            _ =>
                throw new InvalidOperationException(
                    "A window frame's parts are bar, dots, title, view and console, or none for its frame, "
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
