namespace HTMX.Application.Web.Pages.Components.RangeSlider;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a range slider as the brand gives it, a number chosen by moving along a scale: <c>range</c> on the
/// <c>&lt;input type="range"&gt;</c>, <c>range="row"</c> on the element that holds its label and the value chosen,
/// <c>range="value"</c> on the <c>&lt;output&gt;</c> that shows the value, and <c>range="scale"</c> on the element
/// under the slider that holds its lowest and highest values, or <c>range="marks"</c> on one that holds a value for
/// each step. A range from one value to another is <c>range="pair"</c>, around <c>range="span"</c>, the
/// <c>&lt;svg&gt;</c> whose line shows what lies between, and two sliders, each <c>range="thumb"</c>.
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
/// <para>
/// No browser has a slider with two thumbs, so a pair is two sliders over one track. Each loses the browser's look and
/// lets the pointer through, but for its thumb, which takes it. The line between them is placed by its attributes, as
/// percentages, since the page's security policy refuses a style in the markup; it stops 8px short of each end of the
/// track, half a thumb, so that a percentage of it is where the middle of the thumb stands. The script keeps one thumb
/// from passing the other, finding the pair by <c>data-range-pair</c>, and puts the lower one on top, with
/// <c>data-raised</c>, where it is past the middle, so that two thumbs at the highest value can be parted.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class RangeTagHelper : ComponentTagHelper
{
    private const string Name = "range";

    // A text field's border and padding would keep the thumb from the ends of the track, and off its marks.
    private const string Slider = "h-5 w-full cursor-pointer border-0 p-0 accent-accent-fill";

    private const string Row = "flex items-baseline justify-between gap-2 [&>label]:text-sm [&>label]:font-semibold";

    private const string Value = "text-sm font-semibold tabular-nums";

    private const string Scale = "flex justify-between text-xs text-fg-muted tabular-nums";

    // A mark is no wider than its line, so that the first and the last stand under the middle of the thumb, which stops
    // half its width, 8px, short of the slider's ends.
    private const string Marks =
        "flex justify-between px-2 text-xs text-fg-muted tabular-nums [&>span]:flex [&>span]:w-0 [&>span]:flex-col "
        + "[&>span]:items-center [&>span]:before:h-1 [&>span]:before:w-px [&>span]:before:bg-line-input "
        + "forced-colors:[&>span]:before:bg-[color:CanvasText]";

    // The two sliders lie over one track, which the holder draws.
    private const string Pair =
        "relative h-5 before:absolute before:inset-x-0 before:top-2 before:h-1 before:rounded-full "
        + "before:bg-line-input forced-colors:before:bg-[color:CanvasText]";

    private const string Span =
        "absolute inset-y-0 left-2 h-full w-[calc(100%_-_16px)] overflow-visible [&>line]:stroke-accent-fill "
        + "[&>line]:stroke-4 forced-colors:[&>line]:stroke-[color:Highlight]";

    // One of the pair's sliders: nothing shows or takes the pointer but its thumb, which has the focus ring. Each
    // browser names the thumb its own way, and a rule that lists both is refused whole, so each is written alone.
    private const string Thumb =
        "pointer-events-none absolute inset-0 m-0 h-5 w-full appearance-none border-0 bg-transparent p-0 outline-none "
        + "data-[raised=true]:z-1 "
        + "[&::-webkit-slider-thumb]:pointer-events-auto [&::-webkit-slider-thumb]:size-4 "
        + "[&::-webkit-slider-thumb]:cursor-pointer [&::-webkit-slider-thumb]:appearance-none "
        + "[&::-webkit-slider-thumb]:rounded-full [&::-webkit-slider-thumb]:bg-accent-fill "
        + "focus-visible:[&::-webkit-slider-thumb]:outline-2 focus-visible:[&::-webkit-slider-thumb]:outline-offset-2 "
        + "focus-visible:[&::-webkit-slider-thumb]:outline-accent "
        + "forced-colors:[&::-webkit-slider-thumb]:bg-[color:Highlight] "
        + "forced-colors:[&::-webkit-slider-thumb]:forced-color-adjust-none "
        + "[&::-moz-range-thumb]:pointer-events-auto [&::-moz-range-thumb]:size-4 "
        + "[&::-moz-range-thumb]:cursor-pointer [&::-moz-range-thumb]:rounded-full [&::-moz-range-thumb]:border-0 "
        + "[&::-moz-range-thumb]:bg-accent-fill focus-visible:[&::-moz-range-thumb]:outline-2 "
        + "focus-visible:[&::-moz-range-thumb]:outline-offset-2 focus-visible:[&::-moz-range-thumb]:outline-accent "
        + "forced-colors:[&::-moz-range-thumb]:bg-[color:Highlight] "
        + "forced-colors:[&::-moz-range-thumb]:forced-color-adjust-none";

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
            "marks" =>
                Marks,
            "pair" =>
                Pair,
            "span" =>
                Span,
            "thumb" =>
                Thumb,
            _ =>
                throw new InvalidOperationException(
                    "A range slider's parts are row, value, scale, marks, pair, span and thumb, or none for the "
                    + $"slider, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The script keeps the pair's thumbs in order, and the line between them is decoration.
        if (part == "pair")
        {
            output.Attributes.SetAttribute("data-range-pair", string.Empty);
        }
        else if (part == "span")
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
