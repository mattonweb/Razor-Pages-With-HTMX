namespace HTMX.Application.Web.Pages.Components.BulkBar;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a bulk bar as the brand gives it, what can be done to the rows checked in a grid's selection column:
/// <c>bulk-bar</c> on the labelled region after the grid, inside the form that holds the rows' boxes, and
/// <c>bulk-bar="count"</c> on the count it leads with.
/// </summary>
/// <remarks>
/// The bar shows only while a box in a row of its form is checked, which the stylesheet decides, so it appears with no
/// script too. It sticks 16px above the bottom of the window while its card is in view. The bar gets
/// <c>data-bulk-bar</c>, by which the application's script finds it to count the rows checked, and
/// <c>data-bottom-bar</c>, by which it keeps the toasts from covering it.
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Bulk bar page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class BulkBarTagHelper : ComponentTagHelper
{
    private const string Name = "bulk-bar";

    // Hidden until a row's box in its form is checked; then a row of its parts, centered and as wide as they are.
    private const string Bar = "sticky bottom-4 mx-auto my-3 hidden w-fit max-w-[calc(100%-32px)] flex-wrap "
        + "items-center gap-2 rounded-lg border border-line bg-surface p-2 pl-4 shadow-popup "
        + "in-[form:has(tbody_input:checked)]:flex";

    private const string Count = "font-semibold tabular-nums";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Bar,
            "count" =>
                Count,
            _ =>
                throw new InvalidOperationException(
                    $"A bulk bar's one part is count, or none for the bar itself, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part is null)
        {
            output.Attributes.SetAttribute(new TagHelperAttribute("data-bulk-bar"));
            output.Attributes.SetAttribute(new TagHelperAttribute("data-bottom-bar"));
        }
    }
}
