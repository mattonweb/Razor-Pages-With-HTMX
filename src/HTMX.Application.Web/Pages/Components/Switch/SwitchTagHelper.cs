namespace HTMX.Application.Web.Pages.Components.Switch;

using System;
using System.Linq;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a switch as the brand gives it, a yes-or-no value: <c>switch</c> on a checkbox that says
/// <c>role="switch"</c>, drawn as a track 36px by 20px with a 16px knob that slides 16px, and <c>switch="label"</c>
/// on the label around it, which holds its text 8px after the track and is the click target, at least as high as a
/// control. <c>switch="hint"</c> is a line under the label, in line with its text.
/// </summary>
/// <remarks>
/// The checkbox is the track itself, its browser look taken away (<c>appearance-none</c>), so the focus ring goes round
/// the track and the checkbox keeps all it does: the keyboard, the form and the role. The knob is its <c>::before</c>,
/// which slides as the checkbox is checked; with reduced motion it moves at once. In forced colors the fills would take
/// the window's color, so the track keeps a border and, when on, takes the theme's highlight, and the knob is drawn in
/// the theme's text color, or the highlight's when on, each kept as it is. The tag helper's attribute leaves the page,
/// so the checkbox is never the browser's own switch that some browsers draw for an attribute of the same name. A
/// switch is always answered, on or off, so it is never required: the tag helper runs after ASP.NET's input tag helper
/// and takes away the <c>data-val-required</c> that a <c>bool</c> it is bound to gets, which would have the field mark
/// it with an asterisk. Tailwind finds the class names it generates by reading this file, so each is written out whole.
/// It sits beside the Switch page, so that the component is one folder; the base class it shares with the other
/// components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class SwitchTagHelper : ComponentTagHelper
{
    private const string Name = "switch";

    private const string Track = "relative m-0 h-5 w-9 flex-none cursor-pointer appearance-none rounded-full "
        + "bg-line-input transition-colors checked:bg-accent-fill "
        + "before:absolute before:top-0.5 before:left-0.5 before:size-4 before:rounded-full before:bg-on-accent "
        + "before:transition-transform before:content-[''] checked:before:translate-x-4 "
        + "forced-colors:border forced-colors:border-[color:CanvasText] forced-colors:bg-[color:Canvas] "
        + "forced-colors:before:top-px forced-colors:before:left-px forced-colors:before:bg-[color:CanvasText] "
        + "forced-colors:checked:bg-[color:Highlight] forced-colors:checked:before:bg-[color:HighlightText] "
        + "forced-colors:forced-color-adjust-none disabled:cursor-not-allowed disabled:bg-neutral-line "
        + "disabled:checked:bg-fg-disabled forced-colors:disabled:border-[color:GrayText] "
        + "forced-colors:disabled:bg-[color:Canvas] forced-colors:disabled:checked:bg-[color:Canvas] "
        + "forced-colors:disabled:before:bg-[color:GrayText]";

    private const string Label = "inline-flex min-h-control cursor-pointer items-center gap-2 "
        + "has-disabled:cursor-not-allowed has-disabled:text-fg-disabled "
        + "forced-colors:has-disabled:text-[color:GrayText]";

    // In line with the label's text: the track's 36px and the 8px after it.
    private const string Hint = "pl-11 text-sm text-fg-muted";

    /// <summary>
    /// Gets the order the tag helper runs in: after ASP.NET's input tag helper, which runs at 0, so that the
    /// validation attributes it writes are there to take away.
    /// </summary>
    public override int Order => 1;

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Track,
            "label" =>
                Label,
            "hint" =>
                Hint,
            _ =>
                throw new InvalidOperationException(
                    $"A switch's parts are label and hint, or none for the switch itself, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Takes away the switch's <c>data-val-required</c>, and its <c>data-val</c> when nothing else is left to
    /// validate, since a switch is always answered.
    /// </summary>
    /// <param name="part">The part, or <see langword="null"/> for the switch itself.</param>
    /// <param name="output">The element as it will be written.</param>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part is not null)
        {
            return;
        }

        output.Attributes.RemoveAll("data-val-required");
        if (!output.Attributes.Any(static attribute => attribute.Name.StartsWith("data-val-", StringComparison.Ordinal)))
        {
            output.Attributes.RemoveAll("data-val");
        }
    }
}
