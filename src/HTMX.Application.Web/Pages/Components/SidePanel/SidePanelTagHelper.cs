namespace HTMX.Application.Web.Pages.Components.SidePanel;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a side panel as the brand gives it, a quick look at one record without leaving the page: <c>side-panel</c>
/// on the <c>&lt;dialog open&gt;</c> that is the panel, and within it <c>side-panel="header"</c>,
/// <c>side-panel="title"</c>, <c>side-panel="body"</c> and <c>side-panel="footer"</c>.
/// </summary>
/// <remarks>
/// The panel covers the window's right edge, full height and 420px wide, or the window's width when that is less,
/// above the page but not modal, so the page beside it stays usable. It slides in from the right as it is drawn, and
/// back out while HTMX waits to swap in the page without it, which marks the element it swaps with
/// <c>htmx-swapping</c>; with reduced motion it does neither. Its body scrolls on its own.
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Side panel page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class SidePanelTagHelper : ComponentTagHelper
{
    private const string Name = "side-panel";

    // A dialog's own margin, padding, border, height and color give way to the panel's.
    private const string Panel = "fixed inset-y-0 right-0 left-auto z-40 m-0 flex h-full max-h-none w-[420px] "
        + "max-w-full flex-col border-0 border-l border-line bg-surface p-0 text-fg shadow-popup "
        + "transition-transform duration-200 ease-[ease] starting:translate-x-full in-[.htmx-swapping]:translate-x-full "
        + "motion-reduce:transition-none";

    private const string Header = "flex items-start gap-3 border-b border-line p-4";

    private const string Title = "grid flex-1 justify-items-start gap-2";

    private const string Body = "flex-1 overflow-y-auto p-4";

    private const string Footer = "flex flex-wrap justify-end gap-2 border-t border-line px-4 py-3";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Panel,
            "header" =>
                Header,
            "title" =>
                Title,
            "body" =>
                Body,
            "footer" =>
                Footer,
            _ =>
                throw new InvalidOperationException(
                    "A side panel's parts are header, title, body and footer, or none for the panel itself, not "
                    + $"\"{part}\"."),
        };
    }
}
