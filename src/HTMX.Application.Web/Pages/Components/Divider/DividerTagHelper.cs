namespace HTMX.Application.Web.Pages.Components.Divider;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a divider as the brand gives it, a line that parts two groups of content: <c>divider</c> on an
/// <c>&lt;hr&gt;</c> across its container, <c>divider="vertical"</c> on an <c>&lt;hr&gt;</c> between the items of a
/// row, and <c>divider="labeled"</c> on an element whose text, such as "or", sits centered on the line.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Divider page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// Every line is a border, never a background, so that forced colors draw it. A labeled divider's lines are its
/// <c>::before</c> and <c>::after</c>, which take the space either side of the label.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class DividerTagHelper : ComponentTagHelper
{
    private const string Name = "divider";

    private const string Horizontal = "my-4 h-0 border-0 border-t border-line";

    private const string Vertical = "m-0 h-auto w-0 self-stretch border-0 border-l border-line";

    private const string Labeled = "my-4 flex items-center gap-3 text-xs text-fg-muted "
        + "before:flex-1 before:border-t before:border-line after:flex-1 after:border-t after:border-line";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Horizontal,
            "vertical" =>
                Vertical,
            "labeled" =>
                Labeled,
            _ =>
                throw new InvalidOperationException(
                    $"A divider's parts are vertical and labeled, or none for a horizontal one, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // An hr is a separator, horizontal unless it says otherwise.
        if (part == "vertical")
        {
            output.Attributes.SetAttribute("aria-orientation", "vertical");
        }
    }
}
