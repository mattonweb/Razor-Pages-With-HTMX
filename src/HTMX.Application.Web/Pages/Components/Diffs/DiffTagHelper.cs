namespace HTMX.Application.Web.Pages.Components.Diffs;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a diff as the brand gives it, the values a change replaced beside the values it put in their place:
/// <c>diff</c> on the frame, and within it <c>diff="table"</c>, <c>diff="caption"</c>, <c>diff="head"</c>,
/// <c>diff="field-heading"</c>, <c>diff="heading"</c>, <c>diff="body"</c>, <c>diff="field"</c>, <c>diff="value"</c>,
/// <c>diff="before"</c> and <c>diff="after"</c>.
/// </summary>
/// <remarks>
/// The frame scrolls sideways when it is narrower than the table's 440px; the view gives it the keyboard and a name,
/// since nothing in the table takes the keyboard. The old value is a <c>del</c>, struck through in the danger color on
/// its subtle fill, and the new one an <c>ins</c> on the success color's, not underlined: the column headings carry
/// the meaning, and the colors only reinforce it.
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Diff page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class DiffTagHelper : ComponentTagHelper
{
    private const string Name = "diff";

    private const string Frame = "relative overflow-x-auto rounded-lg border border-line";

    private const string Table = "w-full min-w-[440px] table-fixed border-collapse text-sm";

    private const string Caption = "sr-only";

    private const string Head = "text-fg-muted";

    // The last row draws no line under it, since the frame's border is there.
    private const string Body = "[&>tr:last-child>*]:border-b-0";

    // Every cell, a heading or a value: 8px by 12px of padding, a line below, aligned top, breaking anywhere.
    private const string Cell = "border-b border-line px-3 py-2 text-left align-top wrap-anywhere";

    // The Field column is 120px wide; Before and After share the rest.
    private const string FieldHeading = Cell + " w-[120px] font-semibold";

    private const string Heading = Cell + " font-semibold";

    private const string Before = "bg-danger-subtle text-fg line-through decoration-danger";

    private const string After = "bg-success-subtle text-fg no-underline";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Frame,
            "table" =>
                Table,
            "caption" =>
                Caption,
            "head" =>
                Head,
            "field-heading" =>
                FieldHeading,
            "heading" =>
                Heading,
            "body" =>
                Body,
            "field" =>
                Heading,
            "value" =>
                Cell,
            "before" =>
                Before,
            "after" =>
                After,
            _ =>
                throw new InvalidOperationException(
                    "A diff's parts are table, caption, head, field-heading, heading, body, field, value, before and "
                    + $"after, or none for the frame itself, not \"{part}\"."),
        };
    }
}
