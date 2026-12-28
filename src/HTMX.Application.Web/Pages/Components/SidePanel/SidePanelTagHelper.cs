namespace HTMX.Application.Web.Pages.Components.SidePanel;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a side panel as the brand gives it, a quick look at one record without leaving the page: <c>side-panel</c>
/// on the <c>&lt;dialog open&gt;</c> that is the panel, or <c>side-panel="modal"</c> on a <c>&lt;dialog&gt;</c>
/// that a button opens over a scrim, for a form; <c>side-panel-size="wide"</c> on either for a wider one; and
/// within it <c>side-panel="header"</c>, <c>side-panel="title"</c>, <c>side-panel="body"</c> and
/// <c>side-panel="footer"</c>.
/// </summary>
/// <remarks>
/// The panel covers the window's right edge, full height and 420px wide, or the window's width when that is less,
/// above the page but not modal, so the page beside it stays usable. It slides in from the right as it is drawn, and
/// back out while HTMX waits to swap in the page without it, which marks the element it swaps with
/// <c>htmx-swapping</c>; with reduced motion it does neither. A modal one slides as the browser opens and closes it. A
/// form inside it adds no box of its own, so its parts lay out as the panel's. The body scrolls on its own.
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Side panel page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class SidePanelTagHelper : ComponentTagHelper
{
    private const string Name = "side-panel";
    private const string SizeAttributeName = "side-panel-size";

    // A dialog's own margin, padding, border, height and color give way to the panel's.
    private const string Shared = "fixed inset-y-0 right-0 left-auto z-40 m-0 h-full max-h-none max-w-full flex-col "
        + "border-0 border-l border-line bg-surface p-0 text-fg shadow-popup duration-200 ease-[ease] "
        + "motion-reduce:transition-none [&>form]:contents";

    private const string Panel = Shared + " flex transition-transform starting:translate-x-full "
        + "in-[.htmx-swapping]:translate-x-full";

    // Closed, a dialog is not drawn, so it stays drawn, and above the page, until it has slid out.
    private const string Modal = Shared + " translate-x-full transition-[translate,display,overlay] "
        + "transition-discrete backdrop:bg-scrim open:flex open:translate-x-0 starting:open:translate-x-full";

    private const string Header = "flex items-start gap-3 border-b border-line p-4";

    private const string Title = "grid flex-1 justify-items-start gap-2";

    private const string Body = "flex-1 overflow-y-auto p-4";

    private const string Footer = "flex flex-wrap justify-end gap-2 border-t border-line px-4 py-3";

    /// <summary>
    /// Gets or sets the panel's size: <c>medium</c>, the default, or <c>wide</c>.
    /// </summary>
    [HtmlAttributeName(SizeAttributeName)]
    public string? Size { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                $"{Panel} {this.Width()}",
            "modal" =>
                $"{Modal} {this.Width()}",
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
                    "A side panel is modal or not, and its parts are header, title, body and footer, not "
                    + $"\"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part == "footer")
        {
            // By which the application's script keeps a toast from covering the panel's actions.
            output.Attributes.SetAttribute(new TagHelperAttribute("data-bottom-bar"));
        }
    }

    /// <summary>
    /// Gives the utility of the panel's width.
    /// </summary>
    /// <returns>The utility.</returns>
    /// <exception cref="InvalidOperationException">The panel has no such size.</exception>
    private string Width()
    {
        return this.Size switch
        {
            null or "medium" =>
                "w-[420px]",
            "wide" =>
                "w-xl",
            _ =>
                throw new InvalidOperationException($"A side panel's size is medium or wide, not \"{this.Size}\"."),
        };
    }
}
