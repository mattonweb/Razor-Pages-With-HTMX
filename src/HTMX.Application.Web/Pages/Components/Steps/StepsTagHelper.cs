namespace HTMX.Application.Web.Pages.Components.Steps;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws the steps as the brand gives them, where the user is in a task done in a few steps: <c>steps</c> on the
/// ordered list, and on each of its items the step's state, <c>steps="done"</c>, <c>steps="current"</c> or
/// <c>steps="next"</c>. An item holds its circle, a <c>span</c> with the step's number or a check, then its label. A
/// done step says so out of sight, and the current step says <c>aria-current="step"</c>.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Steps page, which shows each state in a form split into steps, so that the component is one folder; the base class
/// it shares with the other components stays in TagHelpers.
/// </para>
/// <para>
/// The line that joins two circles is the later step's <c>::before</c>, from the edge of the circle before it to the
/// edge of its own, colored by the later step's state. It is a border rather than a fill, as the circles' rings are,
/// so that forced colors keep it.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class StepsTagHelper : ComponentTagHelper
{
    private const string Name = "steps";

    private const string Steps = "m-0 flex list-none p-0";

    // What every step shares: its column, its circle, and the line from the circle before it.
    private const string Step =
        "relative flex flex-1 flex-col items-center gap-2 text-center text-sm before:absolute before:top-4 "
        + "before:right-[calc(50%+1.25rem)] before:left-[calc(-50%+1.25rem)] before:-translate-y-1/2 "
        + "before:border-t-2 first:before:hidden [&>span:first-child]:flex [&>span:first-child]:size-8 "
        + "[&>span:first-child]:items-center [&>span:first-child]:justify-center [&>span:first-child]:rounded-full "
        + "[&>span:first-child]:border-2";

    private const string Done =
        Step + " before:border-accent-fill [&>span:first-child]:border-accent-fill "
        + "[&>span:first-child]:bg-accent-fill [&>span:first-child]:text-on-accent";

    private const string Current =
        Step + " font-semibold before:border-accent-fill [&>span:first-child]:border-accent-fill "
        + "[&>span:first-child]:bg-surface [&>span:first-child]:text-accent";

    private const string Next =
        Step + " text-fg-muted before:border-line [&>span:first-child]:border-line-input";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Steps,
            "done" =>
                Done,
            "current" =>
                Current,
            "next" =>
                Next,
            _ =>
                throw new InvalidOperationException(
                    $"A step is done, current or next, or none for the list itself, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Says out of sight that a done step is done, and marks the current step as the one the user is on.
    /// </summary>
    /// <param name="part">The step's state, as the view names it, or <see langword="null"/> for the list.</param>
    /// <param name="output">The element as it will be written.</param>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part == "done")
        {
            output.PostContent.AppendHtml("<span class=\"sr-only\"> (done)</span>");
        }

        if (part == "current")
        {
            output.Attributes.SetAttribute("aria-current", "step");
        }
    }
}
