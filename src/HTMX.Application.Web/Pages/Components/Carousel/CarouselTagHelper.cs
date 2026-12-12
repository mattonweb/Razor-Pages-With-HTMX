namespace HTMX.Application.Web.Pages.Components.Carousel;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a carousel as the brand gives it, a few pictures shown one at a time in the same frame: <c>carousel</c> on
/// the region that holds it, such as its card; <c>carousel="slides"</c> on the frame the slide is shown in, and
/// <c>carousel="slide"</c> on the slide, with <c>carousel="picture"</c> on its picture; <c>carousel="controls"</c> on
/// the row of Previous, the dots and Next, <c>carousel="dots"</c> on the dots, and <c>carousel="dot"</c> on each dot's
/// link. The dot of the slide shown says <c>aria-current="true"</c>, which draws it.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Carousel page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The region draws nothing of its own, so it can be a card, and says it is a carousel. The frame is a polite live
/// region, so that a slide put in it while it stays on the page is read out, and the slide is a group that says it is
/// a slide; the view names it by where it is, such as "2 of 5". The picture is decoration, hidden from assistive
/// technology, since the caption says what the slide is.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class CarouselTagHelper : ComponentTagHelper
{
    private const string Name = "carousel";

    private const string Slide = "grid gap-3";

    // As wide as the carousel, 16:9 and 256px high at most, drawn by its border so that forced colors keep its frame,
    // with the icon inside it at 64px, which outweighs the icon's own size.
    private const string Picture =
        "flex aspect-video max-h-64 w-full items-center justify-center rounded-lg border border-line "
        + "bg-accent-subtle text-accent [&_svg]:size-16";

    private const string Controls = "flex items-center justify-center gap-1";

    private const string Dots = "flex items-center";

    // A 24px target holding a 10px circle drawn by its border; the slide shown fills it. In forced colors the fill is
    // gone, so the slide shown takes the theme's highlight, by name, and adjusts no colors.
    private const string Dot =
        "flex size-6 items-center justify-center rounded-sm hover:no-underline "
        + "before:block before:size-2.5 before:rounded-[50%] before:border before:border-line-input "
        + "hover:before:border-accent "
        + "aria-[current=true]:before:border-accent-fill aria-[current=true]:before:bg-accent-fill "
        + "forced-colors:aria-[current=true]:before:border-[color:Highlight] "
        + "forced-colors:aria-[current=true]:before:bg-[color:Highlight] "
        + "forced-colors:aria-[current=true]:forced-color-adjust-none";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null or "slides" =>
                string.Empty,
            "slide" =>
                Slide,
            "picture" =>
                Picture,
            "controls" =>
                Controls,
            "dots" =>
                Dots,
            "dot" =>
                Dot,
            _ =>
                throw new InvalidOperationException(
                    "A carousel's parts are slides, slide, picture, controls, dots and dot, or none for its region, "
                    + $"not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part is null)
        {
            output.Attributes.SetAttribute("aria-roledescription", "carousel");
        }
        else if (part == "slides")
        {
            output.Attributes.SetAttribute("aria-live", "polite");
        }
        else if (part == "slide")
        {
            output.Attributes.SetAttribute("role", "group");
            output.Attributes.SetAttribute("aria-roledescription", "slide");
        }
        else if (part == "picture")
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
