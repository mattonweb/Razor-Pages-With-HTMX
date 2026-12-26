namespace HTMX.Application.Web.Pages.Components.Chip;

using System;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a chip as the brand gives it, a label for a state or a kind and never a button, from the tone its <c>chip</c>
/// attribute names: <c>neutral</c>, the default; <c>success</c>; <c>danger</c>; <c>warning</c>; <c>info</c>; or
/// <c>brand</c>. <c>chip-design="outline"</c> or <c>"solid"</c> draws it in a design other than soft,
/// <c>chip-size="small"</c> or <c>"large"</c> in a size other than medium, and <c>chip-dot="false"</c> without its dot,
/// whose place an icon in the chip takes by itself. <c>chip="remove"</c>, on a link or a button inside the chip, draws
/// the x that takes the chip away. Any class the view gives the element is kept beside these.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Chip page, which shows every option, so that the component is one folder.
/// </para>
/// <para>
/// A tag helper's bound attributes are public settable properties because Razor sets them; that is the framework's
/// shape, as a page model's bound property is.
/// </para>
/// </remarks>
[HtmlTargetElement("span", Attributes = ToneAttributeName)]
[HtmlTargetElement("a", Attributes = ToneAttributeName)]
[HtmlTargetElement("button", Attributes = ToneAttributeName)]
public sealed class ChipTagHelper : TagHelper
{
    private const string ToneAttributeName = "chip";
    private const string DesignAttributeName = "chip-design";
    private const string SizeAttributeName = "chip-size";
    private const string DotAttributeName = "chip-dot";

    // What every chip shares: the shape and the weight.
    private const string Shared = "items-center whitespace-nowrap rounded-full border font-semibold";

    // The sizes: the height, the padding, the type, and the size of an icon, which keeps the label's color.
    private const string Medium = "inline-flex h-6 gap-1.5 px-2.5 text-xs [&>svg]:size-3.5";
    private const string Small = "inline-flex h-5 gap-1 px-2 text-xs [&>svg]:size-3";
    private const string Large = "inline-flex h-7 gap-1.5 px-3 text-sm [&>svg]:size-4";

    // The dot before the label, in the label's color, unless an icon takes its place. In forced colors it is a fill,
    // and would take the window's color, so it takes the theme's text color by name.
    private const string Dot =
        "before:rounded-[50%] before:bg-current has-[>svg]:before:hidden "
        + "forced-colors:before:bg-[color:CanvasText]";

    private const string MediumDot = "before:size-2";
    private const string SmallDot = "before:size-1.5";

    // The x that takes the chip away: 20px, and 24px to press, near the chip's round end, in the label's color. Its
    // focus ring is drawn inside it, in that color too, since the accent would be lost on a solid chip.
    private const string Remove =
        "relative -mr-1.5 inline-flex size-5 cursor-pointer items-center justify-center rounded-[50%] border-0 "
        + "bg-transparent p-0 text-current no-underline after:absolute after:-inset-0.5 hover:no-underline "
        + "hover:bg-[color-mix(in_srgb,currentColor_12%,transparent)] focus-visible:rounded-[50%] "
        + "focus-visible:-outline-offset-2 focus-visible:outline-current [&>svg]:size-3.5";

    /// <summary>
    /// Gets or sets the chip's tone: <c>neutral</c>, <c>success</c>, <c>danger</c>, <c>warning</c>, <c>info</c> or
    /// <c>brand</c>; or <c>remove</c>, on the link or button inside a chip that takes it away.
    /// </summary>
    [HtmlAttributeName(ToneAttributeName)]
    public string? Tone { get; set; }

    /// <summary>
    /// Gets or sets the chip's design: <c>soft</c>, the default, <c>outline</c> or <c>solid</c>.
    /// </summary>
    [HtmlAttributeName(DesignAttributeName)]
    public string? Design { get; set; }

    /// <summary>
    /// Gets or sets the chip's size: <c>medium</c>, the default, <c>small</c> or <c>large</c>.
    /// </summary>
    [HtmlAttributeName(SizeAttributeName)]
    public string? Size { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the chip has its dot, which says that it names a state.
    /// </summary>
    [HtmlAttributeName(DotAttributeName)]
    public bool HasDot { get; set; } = true;

    /// <summary>
    /// Gives the element the utilities of the chip's options, or of its Remove.
    /// </summary>
    /// <param name="context">The element as Razor read it.</param>
    /// <param name="output">The element as it will be written.</param>
    /// <exception cref="InvalidOperationException">The chip has no such tone, design or size, or the element is a link
    /// or a button that is not its Remove.</exception>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        string classes = output.TagName == "span" ? this.ChipClasses() : RemoveClasses(this.Tone);
        foreach (string name in classes.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            output.AddClass(name, HtmlEncoder.Default);
        }
    }

    /// <summary>
    /// Gives the utilities of a link or a button that names the chip, which can only be its Remove.
    /// </summary>
    /// <param name="part">The part, as the view names it.</param>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The element is not the chip's Remove.</exception>
    private static string RemoveClasses(string? part)
    {
        return part == "remove"
            ? Remove
            : throw new InvalidOperationException(
                $"A chip is a span, never a link or a button, which can only be its \"remove\", not \"{part}\".");
    }

    /// <summary>
    /// Gives a tone's colors in the soft design: a line, a subtle fill and a text color.
    /// </summary>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The tone is not one of the six.</exception>
    private static string Soft(string? tone)
    {
        return tone switch
        {
            "neutral" =>
                "border-neutral-line bg-neutral-subtle text-neutral",
            "success" =>
                "border-success-line bg-success-subtle text-success",
            "danger" =>
                "border-danger-line bg-danger-subtle text-danger",
            "warning" =>
                "border-warning-line bg-warning-subtle text-warning",
            "info" =>
                "border-info-line bg-info-subtle text-info",
            "brand" =>
                "border-brand-subtle bg-brand-subtle text-brand-text",
            _ =>
                throw UnknownTone(tone),
        };
    }

    /// <summary>
    /// Gives a tone's colors in the outline design: a border and a text color, on the surface whatever the
    /// chip lies on, such as a hovered row, so that the text keeps its contrast.
    /// </summary>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The tone is not one of the six.</exception>
    private static string Outline(string? tone)
    {
        return tone switch
        {
            "neutral" =>
                "border-neutral bg-surface text-neutral",
            "success" =>
                "border-success bg-surface text-success",
            "danger" =>
                "border-danger bg-surface text-danger",
            "warning" =>
                "border-warning bg-surface text-warning",
            "info" =>
                "border-info bg-surface text-info",
            "brand" =>
                "border-brand-text bg-surface text-brand-text",
            _ =>
                throw UnknownTone(tone),
        };
    }

    /// <summary>
    /// Gives a tone's colors in the solid design: the strong fill, a border of the same color, and the text
    /// that goes on it.
    /// </summary>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The tone is not one of the six.</exception>
    private static string Solid(string? tone)
    {
        return tone switch
        {
            "neutral" =>
                "border-neutral-fill bg-neutral-fill text-on-accent",
            "success" =>
                "border-success-fill bg-success-fill text-on-accent",
            "danger" =>
                "border-danger-fill bg-danger-fill text-on-accent",
            "warning" =>
                "border-warning-fill bg-warning-fill text-on-warning",
            "info" =>
                "border-info-fill bg-info-fill text-on-accent",
            "brand" =>
                "border-brand bg-brand text-on-brand",
            _ =>
                throw UnknownTone(tone),
        };
    }

    /// <summary>
    /// Makes the exception for a tone the chip does not have.
    /// </summary>
    /// <param name="tone">The tone, as the view wrote it.</param>
    /// <returns>The exception.</returns>
    private static InvalidOperationException UnknownTone(string? tone)
    {
        return new InvalidOperationException(
            $"A chip's tone is neutral, success, danger, warning, info or brand, not \"{tone}\".");
    }

    /// <summary>
    /// Gives the utilities of the chip itself: its size, its dot and its colors.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The chip has no such tone, design or size.</exception>
    private string ChipClasses()
    {
        string dot = this.HasDot ? $"{this.DotSize()} {Dot}" : string.Empty;
        return $"{this.SizeClasses()} {Shared} {dot} {this.Colors()}";
    }

    /// <summary>
    /// Gives the utilities of the chip's size.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The chip has no such size.</exception>
    private string SizeClasses()
    {
        return this.Size switch
        {
            null or "medium" =>
                Medium,
            "small" =>
                Small,
            "large" =>
                Large,
            _ =>
                throw new InvalidOperationException(
                    $"A chip's size is small, medium or large, not \"{this.Size}\"."),
        };
    }

    /// <summary>
    /// Gives the size of the chip's dot, which is smaller on a small chip.
    /// </summary>
    /// <returns>The utility.</returns>
    private string DotSize()
    {
        return this.Size == "small" ? SmallDot : MediumDot;
    }

    /// <summary>
    /// Gives the colors of the chip's tone in its design.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The chip has no such tone or design.</exception>
    private string Colors()
    {
        return this.Design switch
        {
            null or "soft" =>
                Soft(this.Tone),
            "outline" =>
                Outline(this.Tone),
            "solid" =>
                Solid(this.Tone),
            _ =>
                throw new InvalidOperationException(
                    $"A chip's design is soft, outline or solid, not \"{this.Design}\"."),
        };
    }
}
