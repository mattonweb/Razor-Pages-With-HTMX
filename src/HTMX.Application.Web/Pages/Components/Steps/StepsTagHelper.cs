namespace HTMX.Application.Web.Pages.Components.Steps;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws the steps as the brand gives them, where the user is in a task done in a few steps: <c>steps</c> on the
/// ordered list, and on each of its items the step's state, <c>steps="done"</c>, <c>steps="current"</c>,
/// <c>steps="next"</c> or <c>steps="error"</c>. An item holds its circle, a <c>span</c> with the step's number, a check
/// or a cross, then its label, which may be a link or a button that leads back to the step, and an optional
/// <c>steps="detail"</c>. A done step and one with an error say so out of sight, and the current step says
/// <c>aria-current="step"</c>. <c>steps-layout="vertical"</c> on the list makes it a column.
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
/// so that forced colors keep it. In a column a step's height is its own content's, so the line there is the earlier
/// step's <c>::after</c>, down from its own circle, in the color that step leaves in <c>--steps-after</c>.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class StepsTagHelper : ComponentTagHelper
{
    private const string Name = "steps";
    private const string LayoutAttributeName = "steps-layout";

    private const string Steps = "m-0 flex list-none p-0";

    // A column: each step a circle beside its label, and its detail under the label. The steps take this from the list,
    // whose rules for its items win over a step's own.
    private const string Vertical =
        " flex-col [&>li]:grid [&>li]:flex-none [&>li]:grid-cols-[2rem_minmax(0,1fr)] [&>li]:gap-x-3 [&>li]:gap-y-0 "
        + "[&>li]:justify-items-start [&>li]:pb-6 [&>li]:text-left [&>li:last-child]:pb-0 [&>li]:before:hidden "
        + "[&>li:not(:last-child)]:after:absolute [&>li:not(:last-child)]:after:top-9 "
        + "[&>li:not(:last-child)]:after:bottom-1 [&>li:not(:last-child)]:after:left-[15px] "
        + "[&>li:not(:last-child)]:after:border-l-2 "
        + "[&>li:not(:last-child)]:after:border-[color:var(--steps-after)] "
        + "[&>li:has(>[data-steps-detail])>span:first-child]:row-span-2 "
        + "[&>li:has(>[data-steps-detail])>span:first-child]:self-start [&_[data-steps-detail]]:mt-0.5";

    // What every step shares: its column, its circle, and the line from the circle before it.
    private const string Step =
        "relative flex flex-1 flex-col items-center gap-2 text-center text-sm before:absolute before:top-4 "
        + "before:right-[calc(50%+1.25rem)] before:left-[calc(-50%+1.25rem)] before:-translate-y-1/2 "
        + "before:border-t-2 first:before:hidden [&>span:first-child]:flex [&>span:first-child]:size-8 "
        + "[&>span:first-child]:items-center [&>span:first-child]:justify-center [&>span:first-child]:rounded-full "
        + "[&>span:first-child]:border-2 [&>:is(a,button)]:cursor-pointer [&>:is(a,button)]:text-inherit "
        + "[&>:is(a,button)]:hover:underline";

    private const string Done =
        Step + " [--steps-after:var(--accent-fill)] before:border-accent-fill "
        + "[&>span:first-child]:border-accent-fill "
        + "[&>span:first-child]:bg-accent-fill [&>span:first-child]:text-on-accent";

    private const string Current =
        Step + " [--steps-after:var(--border)] font-semibold before:border-accent-fill "
        + "[&>span:first-child]:border-accent-fill "
        + "[&>span:first-child]:bg-surface [&>span:first-child]:text-accent";

    private const string Next =
        Step + " [--steps-after:var(--border)] text-fg-muted before:border-line "
        + "[&>span:first-child]:border-line-input";

    private const string Error =
        Step + " [--steps-after:var(--accent-fill)] text-danger before:border-accent-fill "
        + "[&>span:first-child]:border-danger [&>span:first-child]:bg-surface";

    // 2px under the label, of the 8px the step keeps between its parts.
    private const string Detail = "-mt-1.5 text-xs font-normal text-fg-muted";

    /// <summary>
    /// Gets or sets how the steps stand: <c>horizontal</c>, the default, or <c>vertical</c>.
    /// </summary>
    [HtmlAttributeName(LayoutAttributeName)]
    public string? Layout { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Steps + this.LayoutClasses(),
            "done" =>
                Done,
            "current" =>
                Current,
            "next" =>
                Next,
            "error" =>
                Error,
            "detail" =>
                Detail,
            _ =>
                throw new InvalidOperationException(
                    "A step is done, current, next or error, its part is detail, and the list itself is none, not "
                    + $"\"{part}\"."),
        };
    }

    /// <summary>
    /// Says out of sight that a done step is done or that one with an error needs attention, marks the current step as
    /// the one the user is on, and marks a detail, by which its step makes room for it.
    /// </summary>
    /// <param name="part">
    /// The step's state or part, as the view names it, or <see langword="null"/> for the list.
    /// </param>
    /// <param name="output">The element as it will be written.</param>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part == "done")
        {
            output.PostContent.AppendHtml("<span class=\"sr-only\"> (done)</span>");
        }

        if (part == "error")
        {
            output.PostContent.AppendHtml("<span class=\"sr-only\"> (needs attention)</span>");
        }

        if (part == "current")
        {
            output.Attributes.SetAttribute("aria-current", "step");
        }

        if (part == "detail")
        {
            output.Attributes.SetAttribute(new TagHelperAttribute("data-steps-detail"));
        }
    }

    /// <summary>
    /// Gives the utilities a layout adds to the list.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The steps have no such layout.</exception>
    private string LayoutClasses()
    {
        return this.Layout switch
        {
            null or "horizontal" =>
                string.Empty,
            "vertical" =>
                Vertical,
            _ =>
                throw new InvalidOperationException(
                    $"The steps' layout is horizontal or vertical, not \"{this.Layout}\"."),
        };
    }
}
