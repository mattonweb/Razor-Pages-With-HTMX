namespace HTMX.Application.Web.Pages.Components.RangeSlider;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a range slider as the brand gives it, a number chosen by moving along a scale: <c>range</c> on the
/// <c>&lt;input type="range"&gt;</c>, <c>range="row"</c> on the element that holds its label and the value chosen,
/// <c>range="value"</c> on the <c>&lt;output&gt;</c> that shows the value, and <c>range="scale"</c> on the element
/// under the slider that holds its lowest and highest values.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Range slider page, which filters a list by one, so that the component is one folder; the base class it shares with
/// the other components stays in TagHelpers.
/// </para>
/// <para>
/// The slider is the browser's own, in the brand's accent color, so that it looks like the platform's and forced
/// colors draw it. The application's script keeps the <c>&lt;output&gt;</c> in step as the thumb moves.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class RangeTagHelper : ComponentTagHelper
{
    private const string Name = "range";

    private const string Slider = "h-5 w-full cursor-pointer accent-accent-fill";

    private const string Row = "flex items-baseline justify-between gap-2 [&>label]:text-sm [&>label]:font-semibold";

    private const string Value = "text-sm font-semibold tabular-nums";

    private const string Scale = "flex justify-between text-xs text-fg-muted tabular-nums";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Slider,
            "row" =>
                Row,
            "value" =>
                Value,
            "scale" =>
                Scale,
            _ =>
                throw new InvalidOperationException(
                    $"A range slider's parts are row, value and scale, or none for the slider, not \"{part}\"."),
        };
    }
}
