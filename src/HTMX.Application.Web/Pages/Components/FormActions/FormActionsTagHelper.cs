namespace HTMX.Application.Web.Pages.Components.FormActions;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws the form action bar as the brand gives it, the last thing in a form, sticking to the bottom of the window
/// while a long form scrolls: <c>form-actions</c> on the bar, which holds any actions on the whole record at the left,
/// and <c>form-actions="end"</c> on the group at the right end that holds Cancel and the one primary action.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. The bar's own
/// elements ask for none of the room the window keeps clear of the bar when it brings an element into view
/// (Styles/base.css): the bar stays where it is while the form scrolls, so scrolling to one of its buttons would only
/// move the form under it.
/// </para>
/// <para>
/// It sits beside the Form action bar page, whose sample form edits an invented project, so that the component is one
/// folder; the base class it shares with the other components stays in TagHelpers.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class FormActionsTagHelper : ComponentTagHelper
{
    private const string Name = "form-actions";

    private const string FormActions =
        "sticky bottom-4 z-5 mt-4 flex flex-wrap items-center gap-2 rounded-md border border-line bg-surface px-4 "
        + "py-3 shadow-popup [&_*]:scroll-my-0";

    private const string End = "ml-auto flex flex-wrap gap-2";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                FormActions,
            "end" =>
                End,
            _ =>
                throw new InvalidOperationException(
                    $"A form action bar's one part is end, or none for the bar itself, not \"{part}\"."),
        };
    }
}
