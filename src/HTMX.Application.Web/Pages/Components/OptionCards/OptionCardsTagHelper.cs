namespace HTMX.Application.Web.Pages.Components.OptionCards;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws option cards as the brand gives them, a few answers to compare: <c>option-cards</c> on the element that holds
/// them, in a fieldset whose legend names the choice, and <c>option-cards="card"</c> on each, which holds a radio button
/// or a checkbox, its label, an optional icon and an optional hint, in that order.
/// </summary>
/// <remarks>
/// <para>
/// The label covers its card with an empty box, so a click anywhere on the card is a click on the label, and the hint
/// stays outside the label: it is the control's description and not part of its name. The card is drawn by what its
/// control is, checked, focused or disabled, and the ring goes round the card rather than the control.
/// </para>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Option cards page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class OptionCardsTagHelper : ComponentTagHelper
{
    private const string Name = "option-cards";

    private const string Cards = "grid grid-cols-[repeat(auto-fit,minmax(min(100%,220px),1fr))] gap-3";

    private const string Card =
        "relative grid grid-cols-[auto_1fr_auto] content-start items-center gap-x-3 gap-y-1 rounded-lg border "
        + "border-line-input bg-surface p-4 not-has-checked:not-has-disabled:hover:bg-surface-hover "
        + "has-checked:border-accent has-checked:bg-accent-subtle forced-colors:has-checked:border-[color:Highlight] "
        + "[&>label]:cursor-pointer [&>label]:font-semibold [&>label]:after:absolute [&>label]:after:inset-0 "
        + "[&>svg]:size-5 [&>svg]:text-icon [&>p]:col-span-2 [&>p]:col-start-2 "
        + "*:focus-visible:outline-none has-focus-visible:outline-2 has-focus-visible:outline-offset-2 "
        + "has-focus-visible:outline-accent forced-colors:has-focus-visible:outline-[color:Highlight] "
        + "has-disabled:border-neutral-line has-disabled:bg-neutral-subtle "
        + "has-disabled:[&>label]:cursor-not-allowed has-disabled:[&>label]:text-fg-disabled";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Cards,
            "card" =>
                Card,
            _ =>
                throw new InvalidOperationException(
                    $"Option cards' part is card, or none for what holds them, not \"{part}\"."),
        };
    }
}
