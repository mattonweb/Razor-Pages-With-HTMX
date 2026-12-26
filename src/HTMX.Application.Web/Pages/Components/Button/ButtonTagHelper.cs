namespace HTMX.Application.Web.Pages.Components.Button;

using System;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a button as the brand gives it, from the look its <c>button</c> attribute names: <c>secondary</c>, the
/// default; <c>primary</c>; <c>danger</c>; <c>ghost</c>; or <c>icon</c>, a square ghost button that holds an icon alone
/// and carries an <c>aria-label</c>. On an inverse surface, such as a toast, <c>ghost-inverse</c> and
/// <c>icon-inverse</c> are the ghost and icon looks in its colors. It draws a <c>&lt;button&gt;</c>, a link that looks
/// like a button, or a <c>&lt;span&gt;</c> that stands in for a link with nowhere to go. <c>button-design="soft"</c>
/// draws a primary or a danger button quieter, and <c>"outline"</c> a danger one; <c>button-size="small"</c> or
/// <c>"large"</c> draws any look in a size other than medium. The utilities are written here once rather than on
/// every button, and any class the view gives the element is kept beside them, such as <c>w-full</c> to fill a space.
/// It sits beside the Button page, which shows every option and state, so that the component is one folder.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole, never built from
/// parts. A disabled button, or one marked <c>aria-disabled="true"</c>, does not change under the pointer. A button
/// waiting for the answer to the request it sent, which HTMX marks <c>.htmx-request</c>, or one marked
/// <c>aria-busy="true"</c>, keeps its width, hides its label and shows a spinner, which turns more slowly when the
/// user asks for less motion.
/// </para>
/// <para>
/// A tag helper's bound attributes are public settable properties because Razor sets them; that is the framework's
/// shape, as a page model's bound property is.
/// </para>
/// </remarks>
[HtmlTargetElement("button", Attributes = LookAttributeName)]
[HtmlTargetElement("a", Attributes = LookAttributeName)]
[HtmlTargetElement("span", Attributes = LookAttributeName)]
public sealed class ButtonTagHelper : TagHelper
{
    private const string LookAttributeName = "button";
    private const string DesignAttributeName = "button-design";
    private const string SizeAttributeName = "button-size";

    // What every look shares: the shape and the type, and the disabled and busy states. In forced
    // colors, which draw every text and line in the theme's colors, a disabled button is the theme's gray, and a busy
    // one hides its label in the button's face and turns a gray ring with a highlighted top, all named as the theme's
    // own colors, which the browser leaves as they are.
    private const string Shared =
        "inline-flex cursor-pointer items-center justify-center whitespace-nowrap rounded-sm border "
        + "font-semibold no-underline hover:no-underline "
        + "disabled:cursor-not-allowed disabled:border-neutral-subtle disabled:bg-neutral-subtle "
        + "disabled:text-fg-disabled aria-disabled:cursor-not-allowed aria-disabled:border-neutral-subtle "
        + "aria-disabled:bg-neutral-subtle aria-disabled:text-fg-disabled "
        + "busy:pointer-events-none busy:relative busy:text-transparent busy:after:absolute "
        + "busy:after:animate-spin busy:after:rounded-[50%] busy:after:border-2 "
        + "motion-reduce:busy:after:[animation-duration:2s] "
        + "forced-colors:disabled:border-[color:GrayText] forced-colors:disabled:text-[color:GrayText] "
        + "forced-colors:aria-disabled:border-[color:GrayText] forced-colors:aria-disabled:text-[color:GrayText] "
        + "forced-colors:busy:text-[color:ButtonFace] forced-colors:busy:after:border-[color:GrayText] "
        + "forced-colors:busy:after:border-t-[color:Highlight]";

    // The sizes: the height, an icon inside and its gap, and the spinner; then the padding of a button with a label, or
    // the width of one that holds an icon alone, which is square.
    private const string Medium = "h-control gap-2 [&_svg]:size-[18px] busy:after:size-4";
    private const string MediumLabel = "px-3";
    private const string MediumSquare = "w-control px-0";
    private const string Small = "h-6 gap-1.5 text-xs [&_svg]:size-3.5 busy:after:size-3";
    private const string SmallLabel = "px-2";
    private const string SmallSquare = "w-6 px-0";
    private const string Large = "h-10 gap-2 text-base [&_svg]:size-5 busy:after:size-4";
    private const string LargeLabel = "px-4";
    private const string LargeSquare = "w-10 px-0";

    // The spinner on a light face: a ring in the line color with its top in the accent.
    private const string LightSpinner = "busy:after:border-line busy:after:border-t-accent";

    // The looks: the colors, and what the pointer and the spinner do on each.
    private const string Secondary =
        "border-line-input bg-surface text-fg hover:bg-surface-hover " + LightSpinner;

    private const string Primary =
        "border-accent-fill bg-accent-fill text-on-accent hover:border-accent-fill-hover "
        + "hover:bg-accent-fill-hover active:bg-accent-fill-active "
        + "busy:after:border-[color-mix(in_srgb,var(--on-accent)_40%,transparent)] busy:after:border-t-on-accent";

    private const string Danger =
        "border-danger-fill bg-danger-fill text-on-accent hover:border-danger-fill-hover "
        + "hover:bg-danger-fill-hover " + LightSpinner;

    private const string Ghost =
        "border-transparent bg-transparent text-icon hover:bg-surface-hover " + LightSpinner;

    // The quieter designs of primary and danger. The soft ones show their border under the pointer, rather than another
    // fill, so the text keeps its contrast.
    private const string SoftPrimary =
        "border-accent-subtle bg-accent-subtle text-accent hover:border-accent " + LightSpinner;

    private const string SoftDanger =
        "border-danger-subtle bg-danger-subtle text-danger hover:border-danger " + LightSpinner;

    private const string OutlineDanger =
        "border-danger bg-surface text-danger hover:bg-danger-subtle " + LightSpinner;

    // On an inverse surface: the accent or the surface's own text, washed with that text under the pointer.
    private const string GhostInverse =
        "border-transparent bg-transparent text-accent-on-inverse "
        + "hover:bg-[color-mix(in_srgb,var(--on-inverse)_12%,transparent)] " + LightSpinner;

    private const string IconInverse =
        "border-transparent bg-transparent text-on-inverse "
        + "hover:bg-[color-mix(in_srgb,var(--on-inverse)_12%,transparent)] " + LightSpinner;

    /// <summary>
    /// Gets or sets the button's look: <c>secondary</c>, <c>primary</c>, <c>danger</c>, <c>ghost</c> or <c>icon</c>,
    /// or on an inverse surface <c>ghost-inverse</c> or <c>icon-inverse</c>.
    /// </summary>
    [HtmlAttributeName(LookAttributeName)]
    public string? Look { get; set; }

    /// <summary>
    /// Gets or sets the button's design: <c>solid</c>, the default; <c>soft</c>, for a primary or a danger button; or
    /// <c>outline</c>, for a danger one.
    /// </summary>
    [HtmlAttributeName(DesignAttributeName)]
    public string? Design { get; set; }

    /// <summary>
    /// Gets or sets the button's size: <c>medium</c>, the default, <c>small</c> or <c>large</c>.
    /// </summary>
    [HtmlAttributeName(SizeAttributeName)]
    public string? Size { get; set; }

    /// <summary>
    /// Gives the element the utilities of its size, look and design.
    /// </summary>
    /// <param name="context">The element as Razor read it.</param>
    /// <param name="output">The element as it will be written.</param>
    /// <exception cref="InvalidOperationException">The button has no such look or size, or the look has no such
    /// design.</exception>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        string classes = $"{Shared} {this.SizeClasses()} {this.Colors()}";
        foreach (string name in classes.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            output.AddClass(name, HtmlEncoder.Default);
        }
    }

    /// <summary>
    /// Gives the colors of a look in its usual design.
    /// </summary>
    /// <param name="look">The look, as the view names it.</param>
    /// <returns>The look's utilities.</returns>
    /// <exception cref="InvalidOperationException">The look is not one of the seven.</exception>
    private static string ColorsOf(string? look)
    {
        return look switch
        {
            "secondary" =>
                Secondary,
            "primary" =>
                Primary,
            "danger" =>
                Danger,
            "ghost" or "icon" =>
                Ghost,
            "ghost-inverse" =>
                GhostInverse,
            "icon-inverse" =>
                IconInverse,
            _ =>
                throw new InvalidOperationException(
                    "A button's look is secondary, primary, danger, ghost, icon, ghost-inverse or icon-inverse, "
                    + $"not \"{look}\"."),
        };
    }

    /// <summary>
    /// Gives the colors of the button's look in its design.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The button has no such look, or the look no such design.</exception>
    private string Colors()
    {
        return (this.Look, this.Design) switch
        {
            (_, null or "solid") =>
                ColorsOf(this.Look),
            ("primary", "soft") =>
                SoftPrimary,
            ("danger", "soft") =>
                SoftDanger,
            ("danger", "outline") =>
                OutlineDanger,
            _ =>
                throw new InvalidOperationException(
                    "A primary button may be soft, and a danger button soft or outline; "
                    + $"no \"{this.Look}\" button is \"{this.Design}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities of the button's size, square when it holds an icon alone.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The button has no such size.</exception>
    private string SizeClasses()
    {
        bool square = this.Look is "icon" or "icon-inverse";
        return this.Size switch
        {
            null or "medium" =>
                Medium + " " + (square ? MediumSquare : MediumLabel),
            "small" =>
                Small + " " + (square ? SmallSquare : SmallLabel),
            "large" =>
                Large + " " + (square ? LargeSquare : LargeLabel),
            _ =>
                throw new InvalidOperationException(
                    $"A button's size is small, medium or large, not \"{this.Size}\"."),
        };
    }
}
