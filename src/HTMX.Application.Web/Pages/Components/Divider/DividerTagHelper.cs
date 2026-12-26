namespace HTMX.Application.Web.Pages.Components.Divider;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a divider as the brand gives it, a line that parts two groups of content: <c>divider</c> on an
/// <c>&lt;hr&gt;</c> across its container, <c>divider="vertical"</c> on an <c>&lt;hr&gt;</c> between the items of a
/// row, and <c>divider="labeled"</c> on an element whose text, such as "or", sits centered on the line, or
/// <c>divider="labeled-start"</c> on one whose text the line follows. <c>divider="labeled-vertical"</c> is a vertical
/// line with its text in the middle.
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

    private const string LabeledStart = "my-4 flex items-center gap-3 text-xs text-fg-muted "
        + "after:flex-1 after:border-t after:border-line";

    private const string LabeledVertical = "flex flex-col items-center gap-2 self-stretch text-xs text-fg-muted "
        + "before:min-h-4 before:flex-1 before:border-l before:border-line "
        + "after:min-h-4 after:flex-1 after:border-l after:border-line";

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
            "labeled-start" =>
                LabeledStart,
            "labeled-vertical" =>
                LabeledVertical,
            _ =>
                throw new InvalidOperationException(
                    "A divider's kinds are vertical, labeled, labeled-start and labeled-vertical, or none for a "
                    + $"horizontal one, not \"{part}\"."),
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
