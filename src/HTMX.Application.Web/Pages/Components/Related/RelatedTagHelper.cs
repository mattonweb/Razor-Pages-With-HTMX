namespace HTMX.Application.Web.Pages.Components.Related;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a related-record link as the brand gives it, another record named by a link led by its type's icon:
/// <c>related</c> on the link, or <c>related="archived"</c>, muted, for a record that is archived, which the view
/// follows with a neutral Archived chip 8px after it. The view gives the icon its small size.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. A view that
/// chooses at run time writes an empty value for a record that is not archived, since a null one would leave the
/// attribute, and so the link's look, out. It sits beside the Related-record link page, which shows links to invented
/// people in a record's fields and in a sentence, so that the component is one folder; the base class it shares with
/// the other components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class RelatedTagHelper : ComponentTagHelper
{
    private const string Name = "related";

    // Its icon sets it apart from the words around it, so it takes no underline from a paragraph it stands in, only
    // under the pointer, as a link that stands on its own does. Its words sit on the baseline of the line around it,
    // and its icon is centered on them: a row that centered both would take its baseline from the icon's bottom edge,
    // which lifts the words 3px above the sentence's.
    private const string Related = "inline-flex items-baseline gap-1 no-underline hover:underline [&>svg]:self-center";

    private const string Archived = Related + " text-fg-muted";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Related,
            "archived" =>
                Archived,
            _ =>
                throw new InvalidOperationException(
                    $"A related-record link is archived, or nothing for any other record, not \"{part}\"."),
        };
    }
}
