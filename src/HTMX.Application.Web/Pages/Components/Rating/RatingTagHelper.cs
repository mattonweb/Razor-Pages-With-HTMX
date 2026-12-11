namespace HTMX.Application.Web.Pages.Components.Rating;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a rating as the brand gives it, a score from one to five: <c>rating</c> on the row that holds five radio
/// buttons, each out of sight, and after each its label, <c>rating="star"</c>, which holds a <c>star</c> icon. A score
/// that cannot be changed is <c>rating="shown"</c> on a span with the image role, holding five stars, each
/// <c>rating="on"</c> or <c>rating="off"</c>.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Rating page, which shows a rating to choose and one shown, so that the component is one folder; the base class it
/// shares with the other components stays in TagHelpers.
/// </para>
/// <para>
/// The stylesheet fills the stars from the radios alone, so it needs no script: while a radio in the row is checked,
/// every star is filled, except those after the checked radio's own label. The focus ring is drawn round the label
/// after the radio that has the focus, since the radio itself is out of sight.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class RatingTagHelper : ComponentTagHelper
{
    private const string Name = "rating";

    private const string Row = "group/rating flex gap-1";

    private const string Star =
        "cursor-pointer rounded-sm text-icon [&>svg]:size-6 group-has-[:checked]/rating:text-warning "
        + "group-has-[:checked]/rating:[&>svg]:fill-current [input:checked+label~&]:text-icon! "
        + "[input:checked+label~&]:[&>svg]:fill-none! [input:focus-visible+&]:outline-2 "
        + "[input:focus-visible+&]:outline-offset-2 [input:focus-visible+&]:outline-accent";

    private const string Shown = "inline-flex gap-0.5 align-middle [&_svg]:size-5";

    private const string On = "text-warning [&>svg]:fill-current";

    private const string Off = "text-icon";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Row,
            "star" =>
                Star,
            "shown" =>
                Shown,
            "on" =>
                On,
            "off" =>
                Off,
            _ =>
                throw new InvalidOperationException(
                    $"A rating's parts are star, shown, on and off, or none for the row, not \"{part}\"."),
        };
    }
}
