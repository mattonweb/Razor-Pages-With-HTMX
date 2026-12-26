namespace HTMX.Application.Web.Pages.Components.MultiSelect;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a multi-select as the brand gives it: <c>multi-select</c> on the box that looks like a text input and holds
/// the tags and a <c>combo-box</c>, and <c>multi-select="tags"</c> on the list of tags, each a <c>chip</c> with its
/// Remove.
/// </summary>
/// <remarks>
/// <para>
/// The combo box in it gives up its own frame, and its suggestions open under the whole box. The box takes the look of
/// the input's focus and of its invalid state.
/// </para>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Multi-select page, so that the component is one folder.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class MultiSelectTagHelper : ComponentTagHelper
{
    private const string Name = "multi-select";

    private const string Box =
        "relative flex min-h-control flex-wrap items-center gap-1 rounded-sm border border-line-input bg-surface p-[3px] "
        + "has-[[data-combo]>input:focus]:border-accent has-[[data-combo]>input:focus]:outline "
        + "has-[[data-combo]>input:focus]:outline-accent forced-colors:has-[[data-combo]>input:focus]:outline-2 "
        + "forced-colors:has-[[data-combo]>input:focus]:outline-[Highlight] "
        + "has-[[aria-invalid=true]]:border-danger has-[[aria-invalid=true]:focus]:border-danger "
        + "has-[[aria-invalid=true]:focus]:outline-danger "
        + "[&>[data-combo]]:static [&>[data-combo]]:min-w-32 [&>[data-combo]]:flex-1 "
        + "[&>[data-combo]>input]:h-6 [&>[data-combo]>input]:border-0 [&>[data-combo]>input]:bg-transparent "
        + "[&>[data-combo]>input]:px-2 [&>[data-combo]>input]:outline-none";

    private const string Tags = "contents list-none [&>li]:flex [&>li]:min-w-0";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Box,
            "tags" =>
                Tags,
            _ =>
                throw new InvalidOperationException(
                    $"A multi-select's part is tags, or none for the box itself, not \"{part}\"."),
        };
    }
}
