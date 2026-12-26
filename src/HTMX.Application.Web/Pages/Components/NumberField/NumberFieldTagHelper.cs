namespace HTMX.Application.Web.Pages.Components.NumberField;

using System;
using System.Globalization;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a number field as the brand gives it, a number between a minus and a plus button: <c>number-field</c> on the
/// input group that holds an <c>&lt;input type="number"&gt;</c>, and <c>number-field="less"</c> and <c>"more"</c> on
/// the buttons at its ends.
/// </summary>
/// <remarks>
/// <para>
/// The group and the buttons keep their own attributes, <c>input-group</c> and <c>button</c>, which draw most of it.
/// What is here is the number in the middle, and what the application's script finds the buttons by: a press steps the
/// input, and the button that would pass a limit says <c>aria-disabled="true"</c>. They are out of the keyboard's
/// order, since the input's own arrow keys do the same, and without script they are not shown: the browser's own arrows
/// are.
/// </para>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Number field page, so that the component is one folder.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class NumberFieldTagHelper : ComponentTagHelper
{
    private const string Name = "number-field";

    // The browser's own arrows go only where script runs, and so where the buttons are.
    private const string Group =
        "max-w-48 flex-nowrap! [&>input]:text-center [&>input]:tabular-nums "
        + "[@media(scripting:enabled)]:[&>input]:[appearance:textfield] "
        + "[@media(scripting:enabled)]:[&>input::-webkit-inner-spin-button]:appearance-none";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Group,
            "less" or "more" =>
                string.Empty,
            _ =>
                throw new InvalidOperationException(
                    $"A number field's parts are less and more, or none for the group itself, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        TagHelperAttributeList attributes = output.Attributes;
        if (part is null)
        {
            attributes.SetAttribute("data-number-field", string.Empty);
            return;
        }

        int direction = part == "less" ? -1 : 1;
        attributes.SetAttribute("data-action", "step-number");
        attributes.SetAttribute("data-step", direction.ToString(CultureInfo.InvariantCulture));
        attributes.SetAttribute("tabindex", "-1");
    }
}
