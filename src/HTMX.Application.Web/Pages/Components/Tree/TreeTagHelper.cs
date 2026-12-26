namespace HTMX.Application.Web.Pages.Components.Tree;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a tree view as the brand gives it: <c>tree</c> on each <c>ul</c>, the first and those inside it, and on their
/// parts:
/// <list type="bullet">
/// <item><description><c>branch</c>, a <c>&lt;details&gt;</c> whose <c>&lt;summary&gt;</c> starts with a small
/// <c>chevron-right</c> and holds the name, and which holds the next <c>ul</c>;</description></item>
/// <item><description><c>item</c>, a leaf's link, label or text;</description></item>
/// <item><description><c>fact</c>, a short fact at a row's right, such as a size;</description></item>
/// <item><description><c>choice</c>, on an <c>li</c> that starts with a checkbox.</description></item>
/// </list>
/// </summary>
/// <remarks>
/// <para>
/// The link to the page shown says <c>aria-current="page"</c>, which the view sets, so its look comes from that
/// attribute. The application's script finds a row with a checkbox by <c>data-tree-choice</c>, which this writes.
/// </para>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Tree view page, so that the component is one folder.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class TreeTagHelper : ComponentTagHelper
{
    private const string Name = "tree";

    // A level inside a branch starts under the middle of the branch's chevron, along a line.
    private const string Level =
        "m-0 list-none p-0 [details>&]:ml-4 [details>&]:border-l [details>&]:border-line";

    private const string Branch =
        "min-w-0 [&>summary]:flex [&>summary]:min-h-control [&>summary]:cursor-pointer [&>summary]:list-none "
        + "[&>summary]:items-center [&>summary]:gap-2 [&>summary]:rounded-sm [&>summary]:px-2 [&>summary]:wrap-anywhere "
        + "[&>summary:hover]:bg-surface-hover [&>summary::-webkit-details-marker]:hidden [&>summary>svg]:shrink-0 "
        + "[&>summary>svg]:text-icon [&>summary>svg:first-child]:transition-[rotate] "
        + "[&>summary>svg:first-child]:duration-150 [&>summary>svg:first-child]:ease-[ease] "
        + "[&[open]>summary>svg:first-child]:rotate-90";

    // The room at the left is the branch's padding, its chevron and the gap after it, so that names line up.
    private const string Item =
        "flex min-h-control min-w-0 items-center gap-2 rounded-sm pr-2 pl-8 text-fg wrap-anywhere "
        + "[a&]:hover:bg-surface-hover [a&]:hover:no-underline [label&]:cursor-pointer [label&]:hover:bg-surface-hover "
        + "[&>svg]:shrink-0 [&>svg]:text-icon aria-[current=page]:bg-accent-subtle aria-[current=page]:font-semibold "
        + "aria-[current=page]:text-accent forced-colors:aria-[current=page]:outline-2 "
        + "forced-colors:aria-[current=page]:-outline-offset-2 forced-colors:aria-[current=page]:outline-[Highlight]";

    private const string Fact = "ml-auto shrink-0 text-xs font-normal text-fg-muted";

    // The checkbox stands where a chevron would, clear of the level's line, so a leaf's label starts right after it.
    private const string Choice =
        "flex items-start gap-1 [&>input]:mt-2 [&>input]:flex-none [&>:not(input)]:flex-1 [&>label]:pl-1 "
        + "[details_&]:pl-3";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Level,
            "branch" =>
                Branch,
            "item" =>
                Item,
            "fact" =>
                Fact,
            "choice" =>
                Choice,
            _ =>
                throw new InvalidOperationException(
                    "A tree's parts are branch, item, fact and choice, or none for a level of it, not "
                    + $"\"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part == "choice")
        {
            output.Attributes.SetAttribute(new TagHelperAttribute("data-tree-choice"));
        }
    }
}
