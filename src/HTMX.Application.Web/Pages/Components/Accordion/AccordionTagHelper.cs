namespace HTMX.Application.Web.Pages.Components.Accordion;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws an accordion as the brand gives it, collapses of which at most one is open: <c>accordion</c> on the element
/// around them, which frames them all, takes each one's own frame away, and stands them together with a line between
/// each and the next. Each collapse is a <c>details</c> drawn by the collapse's own tag helper, and all of them carry
/// the same <c>name</c>, so the browser closes the open one as another opens, with no script.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Accordion page, which shows it, so that the component is one folder; the base class it shares with the other
/// components stays in TagHelpers.
/// </para>
/// <para>
/// Each utility here names the accordion and the <c>details</c> under it, so that it weighs more than the collapse's
/// own and wins over it. The summaries' corners are square but at the frame's own corners, rather than clipped by the
/// frame, since a clip would cut off the focus ring, which stands 2px outside the summary.
/// </para>
/// </remarks>
[HtmlTargetElement("div", Attributes = Name)]
public sealed class AccordionTagHelper : ComponentTagHelper
{
    private const string Name = "accordion";

    private const string Accordion =
        "rounded-lg border border-line bg-surface [&>details]:mt-0 [&>details]:rounded-none [&>details]:border-0 "
        + "[&>details]:bg-transparent [&>details+details]:border-t [&>details+details]:border-line "
        + "[&>details>summary]:rounded-none "
        + "[&>details:first-child>summary]:rounded-t-[calc(var(--radius-lg)-1px)] "
        + "[&>details:last-child:not([open])>summary]:rounded-b-[calc(var(--radius-lg)-1px)]";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Accordion,
            _ =>
                throw new InvalidOperationException(
                    $"An accordion has no parts, only the element around its collapses, not \"{part}\"."),
        };
    }
}
