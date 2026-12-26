namespace HTMX.Application.Web.Pages.Components.DateField;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a date field as the brand gives it: <c>date-field</c> on the input group that holds one
/// <c>&lt;input type="date"&gt;</c>, or two for a range, and the button that opens a calendar; and
/// <c>date-field="calendar"</c> on the popover the calendar is in, after the group, which the browser places 4px below
/// the button, right edges aligned, or above it when there is no room below.
/// </summary>
/// <remarks>
/// <para>
/// The calendar itself is the Calendar component's. The input keeps the browser's own way of typing a date, and loses
/// the browser's own calendar button, since the group has one.
/// </para>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Date field page, so that the component is one folder.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class DateFieldTagHelper : ComponentTagHelper
{
    private const string Name = "date-field";

    private const string Group =
        "[&>input]:min-w-34 [&>input]:tabular-nums [&>input::-webkit-calendar-picker-indicator]:hidden";

    private const string Calendar =
        "inset-auto mx-0 mt-1 mb-0 rounded-lg border border-line bg-surface p-3 text-fg shadow-popup "
        + "[position-area:bottom_span-left] [position-try-fallbacks:flip-block] "
        + "not-supports-[position-area:bottom]:inset-0 not-supports-[position-area:bottom]:m-auto "
        + "not-supports-[position-area:bottom]:h-fit";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Group,
            "calendar" =>
                Calendar,
            _ =>
                throw new InvalidOperationException(
                    $"A date field's one part is calendar, or none for the group itself, not \"{part}\"."),
        };
    }
}
