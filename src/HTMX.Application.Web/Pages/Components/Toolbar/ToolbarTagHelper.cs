namespace HTMX.Application.Web.Pages.Components.Toolbar;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a toolbar as the brand gives it, the row at the top of a list's card: <c>toolbar</c> on the row, which holds a
/// filter box at the left and a segmented control, a navigation landmark, at the right end, and
/// <c>toolbar="actions"</c> on the element after them that holds the buttons that act on the whole list. It wraps onto
/// two lines on a narrow card.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Toolbar page, which shows a list filtered by both of the toolbar's controls at once, so that the component is one
/// folder; the base class it shares with the other components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class ToolbarTagHelper : ComponentTagHelper
{
    private const string Name = "toolbar";

    private const string Toolbar =
        "flex flex-wrap items-center gap-3 border-b border-line px-4 py-3 [&>nav]:ml-auto";

    // At the right end: pushed there by its own margin, or by the segmented control's when one is before it.
    private const string Actions = "ml-auto flex flex-wrap gap-2 [nav+&]:ml-0";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Toolbar,
            "actions" =>
                Actions,
            _ =>
                throw new InvalidOperationException(
                    $"A toolbar's one part is actions, or none for the row itself, not \"{part}\"."),
        };
    }
}
