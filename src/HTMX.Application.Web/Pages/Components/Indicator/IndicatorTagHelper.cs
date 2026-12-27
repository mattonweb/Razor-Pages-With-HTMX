namespace HTMX.Application.Web.Pages.Components.Indicator;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws an indicator as the brand gives it, a count, a word or a dot pinned to a corner of another element:
/// <c>indicator</c> on the holder around the element it marks, or <c>indicator="round"</c> when that element is a
/// circle, <c>indicator="badge"</c> on the element holding the
/// count, <c>indicator="word"</c> on one holding a short word such as "New", and <c>indicator="dot"</c> on an empty
/// element for a state with no number. <c>indicator-corner="top-left"</c>, <c>"bottom-right"</c> or
/// <c>"bottom-left"</c> pins it to a corner other than the top right, and <c>indicator-tone</c> gives it a tone other
/// than its own: the accent for a badge or a word, and danger for a dot.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Indicator page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The badge, the word and the dot are centered 2px inside the holder's corner, whatever their width, or, on a round
/// holder, on the edge of its circle, which leaves the corner by 14.6% of its width. Their 2px border in the surface's
/// color parts them from what they mark and keeps their shape in forced colors. All three are hidden from assistive
/// technology, which hears what they say in words that the view puts beside the element.
/// </para>
/// <para>
/// The corner and the tone are bound attributes, public and settable because Razor sets them; that is the framework's
/// shape, as a page model's bound property is.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class IndicatorTagHelper : ComponentTagHelper
{
    private const string Name = "indicator";
    private const string CornerAttributeName = "indicator-corner";
    private const string ToneAttributeName = "indicator-tone";

    private const string Holder = "relative inline-flex shrink-0 ";

    // How far inside the holder's corner a mark's center is: 2px, or on the edge of a circle the holder's size.
    private const string Square = Holder + "[--mark-inset:2px]";
    private const string Round = Holder + "[--mark-inset:14.6%]";

    // What all three marks share. Their corner and their color come after it.
    private const string Mark = "pointer-events-none absolute rounded-full border-2 border-surface ";

    private const string Pill = Mark + "inline-flex h-5 min-w-5 items-center justify-center whitespace-nowrap text-xs "
        + "font-semibold tabular-nums ";

    private const string Badge = Pill + "px-1 ";

    private const string Word = Pill + "px-2 ";

    private const string Dot = Mark + "size-2.5 ";

    /// <summary>
    /// Gets or sets the corner of the holder the mark is pinned to: <c>top-right</c>, the default, <c>top-left</c>,
    /// <c>bottom-right</c> or <c>bottom-left</c>.
    /// </summary>
    [HtmlAttributeName(CornerAttributeName)]
    public string? Corner { get; set; }

    /// <summary>
    /// Gets or sets the mark's tone: <c>accent</c>, the default of a badge or a word; <c>danger</c>, the default of a
    /// dot; <c>success</c>; <c>warning</c>; <c>info</c>; or <c>neutral</c>.
    /// </summary>
    [HtmlAttributeName(ToneAttributeName)]
    public string? Tone { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null or "round" when (this.Corner ?? this.Tone) is not null =>
                throw new InvalidOperationException(
                    "An indicator's corner and tone belong on its badge, word or dot, not on its holder."),
            null =>
                Square,
            "round" =>
                Round,
            "badge" =>
                Badge + this.CornerClasses() + FillClasses(this.Tone),
            "word" =>
                Word + this.CornerClasses() + FillClasses(this.Tone),
            "dot" =>
                Dot + this.CornerClasses() + DotClass(this.Tone),
            _ =>
                throw new InvalidOperationException(
                    "An indicator's parts are badge, word and dot, or none or round for its holder, "
                    + $"not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The figures, the word or the dot alone mean little to a screen reader, which hears the view's words instead.
        bool isHolder = part is null or "round";
        if (!isHolder)
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }

    /// <summary>
    /// Gives the strong fill of a badge's or a word's tone, and the text that goes on it.
    /// </summary>
    /// <param name="tone">The tone, as the view names it, or <see langword="null"/> for the accent.</param>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The indicator has no such tone.</exception>
    private static string FillClasses(string? tone)
    {
        return tone switch
        {
            null or "accent" =>
                "bg-accent-fill text-on-accent",
            "danger" =>
                "bg-danger-fill text-on-accent",
            "success" =>
                "bg-success-fill text-on-accent",
            "warning" =>
                "bg-warning-fill text-on-warning",
            "info" =>
                "bg-info-fill text-on-accent",
            "neutral" =>
                "bg-neutral-fill text-on-accent",
            _ =>
                throw UnknownTone(tone),
        };
    }

    /// <summary>
    /// Gives the color of a dot's tone: its text color, as a status dot's is, which stands out on the page by itself.
    /// </summary>
    /// <param name="tone">The tone, as the view names it, or <see langword="null"/> for danger.</param>
    /// <returns>The utility.</returns>
    /// <exception cref="InvalidOperationException">The indicator has no such tone.</exception>
    private static string DotClass(string? tone)
    {
        return tone switch
        {
            null or "danger" =>
                "bg-danger",
            "accent" =>
                "bg-accent",
            "success" =>
                "bg-success",
            "warning" =>
                "bg-warning",
            "info" =>
                "bg-info",
            "neutral" =>
                "bg-neutral",
            _ =>
                throw UnknownTone(tone),
        };
    }

    /// <summary>
    /// Makes the exception for a tone the indicator does not have.
    /// </summary>
    /// <param name="tone">The tone, as the view wrote it.</param>
    /// <returns>The exception.</returns>
    private static InvalidOperationException UnknownTone(string tone)
    {
        return new InvalidOperationException(
            $"An indicator's tone is accent, danger, success, warning, info or neutral, not \"{tone}\".");
    }

    /// <summary>
    /// Gives the utilities that center the mark just inside its corner.
    /// </summary>
    /// <returns>The utilities, with a space after them.</returns>
    /// <exception cref="InvalidOperationException">The holder has no such corner.</exception>
    private string CornerClasses()
    {
        return this.Corner switch
        {
            null or "top-right" =>
                "top-(--mark-inset) right-(--mark-inset) translate-x-1/2 -translate-y-1/2 ",
            "top-left" =>
                "top-(--mark-inset) left-(--mark-inset) -translate-x-1/2 -translate-y-1/2 ",
            "bottom-right" =>
                "bottom-(--mark-inset) right-(--mark-inset) translate-x-1/2 translate-y-1/2 ",
            "bottom-left" =>
                "bottom-(--mark-inset) left-(--mark-inset) -translate-x-1/2 translate-y-1/2 ",
            _ =>
                throw new InvalidOperationException(
                    "An indicator's corner is top-right, top-left, bottom-right or bottom-left, "
                    + $"not \"{this.Corner}\"."),
        };
    }
}
