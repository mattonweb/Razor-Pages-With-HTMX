namespace HTMX.Application.Web.Pages.Components.Field;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a field as the brand gives it, one value in a form: <c>field</c> on the element that holds the label, the
/// control at the field's full width, an optional hint and the validation message; <c>field="hint"</c> on the hint;
/// <c>field="message"</c> on the message, which takes no space while it is empty; and <c>field="summary"</c> on the
/// summary of errors that belong to no single field, at the top of a form, which takes no space while there are none.
/// The label of a field whose control is required is followed by a red asterisk, which a screen reader does not read.
/// A group of controls, such as rows or a relation field, is a fieldset that says <c>field</c>, whose legend looks like
/// a label, 4px above what it names.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole.
/// </para>
/// <para>
/// A group of radio buttons is required when its fieldset, with the radiogroup role, says <c>aria-required="true"</c>. A
/// control is required when it says so itself, or carries the <c>data-val-required</c> attribute
/// that the framework's tag helpers write for <c>[Required]</c>; the required control's tag helper beside this one
/// gives such a control <c>aria-required</c>, which is what a screen reader announces. The asterisk is text the
/// stylesheet adds after the label, which a browser would read as part of the control's name, "Name *", so it is given
/// empty alt text, <c>' *' / ''</c>, as the breadcrumbs' slashes are.
/// </para>
/// <para>
/// The framework's validation summary tag helper marks a summary with no errors <c>.validation-summary-valid</c>, and
/// that is how the summary knows to hide. An invalid control's own look is an element default, in Styles/base.css.
/// </para>
/// <para>
/// It sits beside the Field page, whose sample form starts an invented project, and beside the tag helpers that tie an
/// invalid control to its message and have a required control say so, so that the component is one folder; the base
/// class it shares with the other components stays in TagHelpers.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class FieldTagHelper : ComponentTagHelper
{
    private const string Name = "field";

    private const string Field =
        "grid min-w-0 content-start gap-1 [&>:is(label,legend)]:text-sm [&>:is(label,legend)]:font-semibold "
        + "[&>:is(label,legend)]:text-fg [&>legend]:mb-1 "
        + "[&_:is(input:not([type=checkbox],[type=radio]),select,textarea)]:w-full "
        + "has-[:is([aria-required=true],[data-val-required])]:[&>:is(label,legend)]:after:text-danger "
        + "has-[:is([aria-required=true],[data-val-required])]:[&>:is(label,legend)]:after:content-['_*'_/_''] "
        + "aria-required:[&>legend]:after:text-danger aria-required:[&>legend]:after:content-['_*'_/_'']";

    private const string Hint = "text-sm text-fg-muted";

    private const string Message = "text-sm text-danger empty:hidden";

    private const string Summary =
        "mb-4 rounded-lg border border-danger-line bg-danger-subtle px-4 py-3 text-danger [&_ul]:m-0 "
        + "[&_ul]:list-disc [&_ul]:pl-5 [&.validation-summary-valid]:hidden";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Field,
            "hint" =>
                Hint,
            "message" =>
                Message,
            "summary" =>
                Summary,
            _ =>
                throw new InvalidOperationException(
                    $"A field's parts are hint, message and summary, or none for the field itself, not \"{part}\"."),
        };
    }
}
