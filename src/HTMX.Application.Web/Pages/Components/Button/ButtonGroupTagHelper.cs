namespace HTMX.Application.Web.Pages.Components.Button;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a button group as the brand gives it, a few secondary buttons joined edge to edge: <c>button-group</c> on the
/// element that holds them, which also says <c>role="group"</c> and has a name.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. The group shapes the
/// buttons inside it, so that a button needs no option that says where in the group it stands.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class ButtonGroupTagHelper : ComponentTagHelper
{
    private const string Name = "button-group";

    // Each button but the first lies 1px over the one before, so the two share a border, and only the outer corners
    // are round. The one under the pointer or with the focus is drawn above its neighbors, so its border and ring are
    // whole.
    private const string Group =
        "inline-flex [&>*]:relative [&>*]:rounded-none [&>*:first-child]:rounded-l-sm "
        + "[&>*:last-child]:rounded-r-sm [&>*:not(:first-child)]:-ml-px [&>*:hover]:z-1 [&>*:focus-visible]:z-2";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part is null
            ? Group
            : throw new InvalidOperationException($"A button group has no part named \"{part}\".");
    }
}
