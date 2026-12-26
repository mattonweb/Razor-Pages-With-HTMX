namespace HTMX.Application.Web.Pages.Components.ComboBox;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a combo box as the brand gives it: <c>combo-box</c> on the element that holds the text input, the button
/// that shows every suggestion and the suggestions; and on their parts:
/// <list type="bullet">
/// <item><description><c>suggestions</c>, the panel under the input, which starts <c>hidden</c>;</description></item>
/// <item><description><c>option</c>, one suggestion in it;</description></item>
/// <item><description><c>note</c>, the line under them, or in their place.</description></item>
/// </list>
/// </summary>
/// <remarks>
/// <para>
/// The application's script finds the combo box by <c>data-combo</c> and the panel by <c>data-combo-suggestions</c>,
/// which this writes. The script gives the input its combobox role, since without script it is a text input.
/// </para>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Combo box page, so that the component is one folder.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class ComboBoxTagHelper : ComponentTagHelper
{
    private const string Name = "combo-box";

    private const string Combo =
        "relative [&>input]:w-full [&>input]:pr-9 [&>button]:absolute [&>button]:top-1 [&>button]:right-1";

    private const string Suggestions =
        "absolute inset-x-0 top-full z-10 mt-1 max-h-[280px] overflow-y-auto rounded-lg border border-line bg-surface "
        + "p-1 text-fg shadow-popup";

    private const string Option =
        "flex min-h-control cursor-pointer items-center gap-2 rounded-sm px-2 py-1 hover:bg-surface-hover "
        + "aria-selected:bg-surface-hover forced-colors:aria-selected:outline-2 "
        + "forced-colors:aria-selected:-outline-offset-2 forced-colors:aria-selected:outline-[Highlight]";

    private const string Note = "px-2 py-1 text-xs text-fg-muted wrap-anywhere";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Combo,
            "suggestions" =>
                Suggestions,
            "option" =>
                Option,
            "note" =>
                Note,
            _ =>
                throw new InvalidOperationException(
                    "A combo box's parts are suggestions, option and note, or none for the combo box itself, not "
                    + $"\"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part is null)
        {
            output.Attributes.SetAttribute(new TagHelperAttribute("data-combo"));
        }

        if (part == "suggestions")
        {
            output.Attributes.SetAttribute(new TagHelperAttribute("data-combo-suggestions"));
        }
    }
}
