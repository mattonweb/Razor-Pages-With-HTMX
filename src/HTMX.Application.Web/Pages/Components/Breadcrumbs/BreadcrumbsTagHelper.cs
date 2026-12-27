namespace HTMX.Application.Web.Pages.Components.Breadcrumbs;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws breadcrumbs as the brand gives them, where a page sits: <c>breadcrumbs</c> on the navigation landmark
/// labelled "Breadcrumb", which holds an ordered list of links. A "/" goes before each item after the first, and the
/// last item, the current page, is text marked <c>aria-current="page"</c>. The list and its items take their look from
/// the landmark, so the view writes them as plain HTML. The first link may be an icon alone, and
/// <c>breadcrumbs="more"</c> is the button that opens a menu of the items a long trail folds away.
/// </summary>
/// <remarks>
/// The "/" is drawn, not written: its alternative text is empty, so a screen reader, which already says where each
/// item of the list starts, does not read it out. Tailwind finds the class names it generates by reading this file,
/// so each is written out whole. It sits beside the Breadcrumbs page, so that the component is one folder; the base
/// class it shares with the other components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class BreadcrumbsTagHelper : ComponentTagHelper
{
    private const string Name = "breadcrumbs";

    private const string Breadcrumbs =
        "[&>ol]:m-0 [&>ol]:flex [&>ol]:list-none [&>ol]:flex-wrap [&>ol]:items-center [&>ol]:gap-2 [&>ol]:p-0 "
        + "[&>ol]:text-sm [&>ol]:text-fg-muted [&_li+li]:before:mr-2 [&_li+li]:before:text-fg-disabled "
        + "[&_li+li]:before:content-['/'_/_''] [&_[aria-current=page]]:text-fg [&_li>a:has(>svg)]:block "
        + "[&_li:has(>button)]:flex [&_li:has(>button)]:items-center";

    // As high as a line of the trail and its 2px above and below, so that the trail is no taller for it.
    private const string More =
        "-my-0.5 inline-flex h-6 w-6 cursor-pointer items-center justify-center rounded-sm text-icon "
        + "hover:bg-surface-hover";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Breadcrumbs,
            "more" =>
                More,
            _ =>
                throw new InvalidOperationException(
                    $"Breadcrumbs' one part is more, or none for the landmark itself, not \"{part}\"."),
        };
    }
}
