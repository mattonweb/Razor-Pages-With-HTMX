namespace HTMX.Application.Web.Pages.Components.RadioGroup;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a radio group as the brand gives it, one value from a few that are all in sight: <c>radio-group</c> on the
/// column that holds the answers, in a fieldset whose legend asks the question, or <c>radio-group="row"</c> for short
/// answers side by side, and <c>radio-group="option"</c> on each answer, which holds a radio button, its label and an
/// optional hint.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Radio group page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers. An
/// answer looks as a stacked choice does, so the two share its utilities.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class RadioGroupTagHelper : ComponentTagHelper
{
    private const string Name = "radio-group";

    private const string Column = "grid gap-2";

    private const string Row = "flex flex-wrap gap-x-4 gap-y-2";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Column,
            "row" =>
                Row,
            "option" =>
                StackedOption.Utilities,
            _ =>
                throw new InvalidOperationException(
                    $"A radio group's part is row or option, or none for the column, not \"{part}\"."),
        };
    }
}
