namespace HTMX.Application.Web.Pages.Components.Field;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Gives a control a size other than the default, as the brand's form controls give them: <c>control-size="small"</c>
/// or <c>"large"</c> on an <c>&lt;input&gt;</c>, a <c>&lt;select&gt;</c> or a <c>&lt;textarea&gt;</c>, matching a
/// button's small and large. The controls of an input group take the group's size instead.
/// </summary>
/// <remarks>
/// How a control looks is an element default, in Styles/base.css, which any utility replaces. A textarea takes the
/// size's type and padding, and keeps its own height. Tailwind finds the class names it generates by reading this
/// file, so each is written out whole.
/// </remarks>
[HtmlTargetElement("input", Attributes = Name)]
[HtmlTargetElement("select", Attributes = Name)]
[HtmlTargetElement("textarea", Attributes = Name)]
public sealed class ControlSizeTagHelper : ComponentTagHelper
{
    private const string Name = "control-size";

    private const string Small = "px-2 text-xs [&:not(textarea)]:h-6";

    private const string Large = "px-4 text-base [&:not(textarea)]:h-10";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null or "medium" =>
                string.Empty,
            "small" =>
                Small,
            "large" =>
                Large,
            _ =>
                throw new InvalidOperationException(
                    $"A control's size is small, medium or large, not \"{part}\"."),
        };
    }
}
