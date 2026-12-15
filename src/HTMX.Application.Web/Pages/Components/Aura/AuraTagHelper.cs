namespace HTMX.Application.Web.Pages.Components.Aura;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws an aura as the brand gives it, a light that runs around the border of one card or one button:
/// <c>aura</c> on an element that holds a card, or <c>aura="control"</c> on one that holds a button.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Aura page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The ring is the holder's own background, a conic gradient in the accent color, showing in the 2px of padding around
/// the element it holds, whose own background covers the rest. The gradient starts from <c>--aura-angle</c>, which
/// the theme in Styles/app.css registers as an angle and turns in its <c>aura</c> animation, which runs only while the
/// pointer is over the holder or the keyboard is in it, and never under reduced motion.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class AuraTagHelper : ComponentTagHelper
{
    private const string Name = "aura";

    // The ring: 2px of the holder's gradient around what it holds, a head in the accent color fading over its tail.
    // Forced colors draw no background image, so the ring is left out there in every browser alike.
    private const string Ring =
        "p-0.5 [background-image:conic-gradient(from_var(--aura-angle),transparent_225deg,var(--accent))] "
        + "forced-colors:[background-image:none]";

    // The turn: only while the pointer is over the holder or the keyboard is in it, and never under reduced motion.
    private const string Turn =
        "motion-safe:hover:animate-aura motion-safe:[&:has(:focus-visible)]:animate-aura";

    // Around a card, whose corners are --radius-lg: the holder fills its place, and the card fills the holder.
    private const string AroundCard =
        "grid rounded-[calc(var(--radius-lg)+2px)]";

    // Around a button, whose corners are --radius-sm: the holder stands in the line of text, the size of the button.
    private const string AroundControl =
        "inline-grid rounded-[calc(var(--radius-sm)+2px)]";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                AroundCard + " " + Ring + " " + Turn,
            "control" =>
                AroundControl + " " + Ring + " " + Turn,
            _ =>
                throw new InvalidOperationException(
                    $"An aura's variant is control, or none for a card, not \"{part}\"."),
        };
    }
}
