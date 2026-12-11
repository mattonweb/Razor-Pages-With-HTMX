namespace HTMX.Application.Web.Pages.Components.Collapse;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a collapse as the brand gives it, a section whose body shows only when the user opens it: <c>collapse</c> on
/// a <c>details</c>, whose <c>summary</c> is its title led by a chevron icon, and <c>collapse="body"</c> on the element
/// that holds what it shows when open. The summary and its chevron take their look from the collapse, so the view
/// writes them as plain HTML; the browser opens and closes it with no script.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Collapse page, which shows each part, so that the component is one folder; the base class it shares with the other
/// components stays in TagHelpers.
/// </para>
/// <para>
/// The 8px between collapses in a column is written inside <c>:where()</c>, which weighs nothing, so that an accordion,
/// which stands its collapses together, takes it away. The summary's corners are the frame's, less its border, and
/// square at the bottom while the collapse is open, so that its fill under the pointer stays inside the frame.
/// </para>
/// </remarks>
[HtmlTargetElement("details", Attributes = Name)]
[HtmlTargetElement("div", Attributes = Name)]
public sealed class CollapseTagHelper : ComponentTagHelper
{
    private const string Name = "collapse";

    // The frame, the space between collapses in a column, and the summary with its chevron.
    private const string Collapse =
        "rounded-lg border border-line bg-surface [:where(&)+&]:mt-2 [&>summary]:flex [&>summary]:cursor-pointer "
        + "[&>summary]:list-none [&>summary]:items-center [&>summary]:gap-2 [&>summary]:px-4 [&>summary]:py-3 "
        + "[&>summary]:font-semibold [&>summary]:rounded-[calc(var(--radius-lg)-1px)] [&[open]>summary]:rounded-b-none "
        + "[&>summary:hover]:bg-surface-hover [&>summary::-webkit-details-marker]:hidden [&>summary>svg]:shrink-0 "
        + "[&>summary>svg]:text-icon [&>summary>svg]:transition-[rotate] [&>summary>svg]:duration-150 "
        + "[&>summary>svg]:ease-[ease] [&[open]>summary>svg]:rotate-90";

    // What shows when open, starting where the title starts: 16px of padding, the chevron's 16px and the 8px after it.
    private const string Body = "pr-4 pb-4 pl-10";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Collapse,
            "body" =>
                Body,
            _ =>
                throw new InvalidOperationException(
                    $"A collapse's one part is body, or none for the collapse itself, not \"{part}\"."),
        };
    }
}
