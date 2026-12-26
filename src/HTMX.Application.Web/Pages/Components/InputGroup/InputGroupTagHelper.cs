namespace HTMX.Application.Web.Pages.Components.InputGroup;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws an input group as the brand gives it, a control joined to what completes it: <c>input-group</c> on the element
/// that holds an input or a select, words, an icon and a button, in the order they read, and <c>input-group="text"</c>
/// on the words. <c>input-group-size="small"</c> or <c>"large"</c> sizes the group; a button in it takes the same
/// <c>button-size</c>.
/// </summary>
/// <remarks>
/// <para>
/// Every part keeps its own border, moved 1px over its neighbor's, so an invalid or a disabled control looks as it does
/// anywhere, and the part with the focus comes to the front so that its ring is whole. An icon is not a joined part: it
/// lies over the input, whose padding makes room for it, and lets clicks through. A group too narrow for its parts
/// wraps them onto a second line rather than leave the input no room.
/// </para>
/// <para>
/// A field makes every control in it as wide as itself, so a select here sets the width it starts from rather than its
/// width. Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside
/// the Input group page, so that the component is one folder.
/// </para>
/// <para>
/// The size is a bound attribute, public and settable because Razor sets it; that is the framework's shape, as a page
/// model's bound property is.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class InputGroupTagHelper : ComponentTagHelper
{
    private const string Name = "input-group";
    private const string SizeAttributeName = "input-group-size";

    private const string Group =
        "relative flex w-full flex-wrap items-stretch pt-px pl-px [&>:not(svg)]:-mt-px [&>:not(svg)]:-ml-px "
        + "[&>input]:min-w-20 [&>input]:flex-1 "
        + "[&>select]:flex-[0_0_max-content] [&>button]:shrink-0 [&>:focus-visible]:relative [&>:focus-visible]:z-1 "
        + "[&>[aria-invalid=true]]:relative [&>[aria-invalid=true]]:z-1 "
        + "[&>:not(:first-child,svg+*,svg)]:rounded-l-none "
        + "[&>:not(:last-child,:has(+svg:last-child))]:rounded-r-none "
        + "[&>svg]:pointer-events-none [&>svg]:absolute [&>svg]:z-2 [&>svg]:size-[18px] "
        + "[&>svg]:text-icon [&>svg:first-child]:left-3 [&>svg:last-child]:right-3 "
        + "[&>svg:first-child~input]:pl-[38px] [&>input:has(+svg:last-child)]:pr-[38px]";

    private const string Medium = " [&>svg]:top-[7px]";

    private const string Small =
        " [&>svg]:top-[3px] [&>:is(input,select,span)]:h-6 [&>:is(input,select,span)]:px-2 "
        + "[&>:is(input,select,span)]:text-xs";

    private const string Large =
        " [&>svg]:top-[11px] [&>:is(input,select,span)]:h-10 [&>:is(input,select,span)]:px-4 "
        + "[&>:is(input,select,span)]:text-base";

    private const string Text =
        "inline-flex shrink-0 items-center rounded-sm border border-line-input bg-neutral-subtle px-3 "
        + "whitespace-nowrap text-fg-muted";

    /// <summary>
    /// Gets or sets the group's size: <c>medium</c>, the default, <c>small</c> or <c>large</c>.
    /// </summary>
    [HtmlAttributeName(SizeAttributeName)]
    public string? Size { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Group + this.SizeClasses(),
            "text" =>
                Text,
            _ =>
                throw new InvalidOperationException(
                    $"An input group's part is text, or none for the group itself, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities of the group's size.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The group has no such size.</exception>
    private string SizeClasses()
    {
        return this.Size switch
        {
            null or "medium" =>
                Medium,
            "small" =>
                Small,
            "large" =>
                Large,
            _ =>
                throw new InvalidOperationException(
                    $"An input group's size is small, medium or large, not \"{this.Size}\"."),
        };
    }
}
