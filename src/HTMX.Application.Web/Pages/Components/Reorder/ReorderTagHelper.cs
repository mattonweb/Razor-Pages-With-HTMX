namespace HTMX.Application.Web.Pages.Components.Reorder;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a reorder list as the brand gives it: <c>reorder</c> beside <c>list</c> on the <c>ol</c>, and
/// <c>reorder="handle"</c> on the element at each row's start that the row is dragged by, which holds the <c>grip</c>
/// icon.
/// </summary>
/// <remarks>
/// <para>
/// The rows are the List component's. The application's script finds a handle by <c>data-reorder-handle</c>, which this
/// writes with <c>data-action</c>, so that a handle is not on the page without script, and hides it from assistive
/// technology, which has the buttons. While a row is dragged the script marks it <c>data-dragging</c>.
/// </para>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Reorder list page, so that the component is one folder.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class ReorderTagHelper : ComponentTagHelper
{
    private const string Name = "reorder";

    private const string List =
        "[&>[data-dragging]]:relative [&>[data-dragging]]:z-1 [&>[data-dragging]]:bg-accent-subtle "
        + "[&>[data-dragging]]:shadow-popup [&>[data-dragging]]:select-none "
        + "forced-colors:[&>[data-dragging]]:outline-2 forced-colors:[&>[data-dragging]]:-outline-offset-2 "
        + "forced-colors:[&>[data-dragging]]:outline-[Highlight]";

    // touch-none leaves a finger on the handle to the script, rather than to the page's scroll.
    private const string Handle =
        "-ml-1 flex h-control w-6 flex-none cursor-grab touch-none items-center justify-center text-icon "
        + "active:cursor-grabbing";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                List,
            "handle" =>
                Handle,
            _ =>
                throw new InvalidOperationException(
                    $"A reorder list's part is handle, or none for the list itself, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part == "handle")
        {
            output.Attributes.SetAttribute(new TagHelperAttribute("data-reorder-handle"));
            output.Attributes.SetAttribute("data-action", "drag-row");
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
