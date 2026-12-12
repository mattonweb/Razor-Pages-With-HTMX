namespace HTMX.Application.Web.Pages.Components.Carousel;

using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Carousel page, at /components/carousel: a tour of this application, one slide at a time, in a carousel drawn
/// by <see cref="CarouselTagHelper"/>, which sits beside this page, so that the component is one folder. The slide
/// shown is in the query string, so each is a view with its own address.
/// </summary>
/// <remarks>
/// Previous, Next and the dots ask for the page at another slide. HTMX asks for the carousel alone and morphs it into
/// the one on the page, so that the link pressed keeps the keyboard and the frame stays, its new slide read out.
/// Without HTMX the links load the whole page.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The query string name of the slide shown, counted from 1.
    /// </summary>
    public const string SlideKey = "slide";

    /// <summary>
    /// The partial view that draws the carousel, alone in answer to HTMX or within the page.
    /// </summary>
    public const string TourPartial = "_Tour";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself, and not when it asked for the carousel alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the number of the slide shown, from 1 to the number of slides.
    /// </summary>
    public int Number { get; private set; } = 1;

    /// <summary>
    /// Gets the slide shown.
    /// </summary>
    public CarouselSlide Slide => CarouselSlides.All[this.Number - 1];

    /// <summary>
    /// Gets the number of the slide Previous goes to: the one before, or the last from the first.
    /// </summary>
    public int Previous => this.Number == 1 ? CarouselSlides.All.Count : this.Number - 1;

    /// <summary>
    /// Gets the number of the slide Next goes to: the one after, or the first from the last.
    /// </summary>
    public int Next => this.Number == CarouselSlides.All.Count ? 1 : this.Number + 1;

    /// <summary>
    /// Gets where the slide shown is, such as "2 of 5", which names it.
    /// </summary>
    public string Place => string.Format(
        CultureInfo.CurrentCulture, "{0} of {1}", this.Number, CarouselSlides.All.Count);

    /// <summary>
    /// Builds the query string of the view at a slide.
    /// </summary>
    /// <param name="number">The slide's number.</param>
    /// <returns>The query string's values: none for the first slide.</returns>
    public static Dictionary<string, string> SlideRouteValues(int number)
    {
        if (number <= 1)
        {
            return [];
        }

        return new Dictionary<string, string> { [SlideKey] = number.ToString(CultureInfo.InvariantCulture) };
    }

    /// <summary>
    /// Names a slide's dot by the slide's number and title.
    /// </summary>
    /// <param name="number">The slide's number.</param>
    /// <returns>The dot's name, such as "Slide 2: Users".</returns>
    public static string DotLabel(int number)
    {
        return string.Format(
            CultureInfo.CurrentCulture, "Slide {0}: {1}", number, CarouselSlides.All[number - 1].Title);
    }

    /// <summary>
    /// Gives a slide's dot its id, which it keeps when the carousel is drawn again.
    /// </summary>
    /// <param name="number">The slide's number.</param>
    /// <returns>The id, such as <c>carousel-slide-2</c>.</returns>
    public static string DotId(int number)
    {
        return "carousel-slide-" + number.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Shows a slide: the carousel alone when HTMX asked for it, and the whole page otherwise.
    /// </summary>
    /// <param name="slide">The slide's number, counted from 1; one out of range is the nearest there is.</param>
    /// <returns>The carousel for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = SlideKey)] int? slide)
    {
        this.Number = Math.Clamp(slide ?? 1, 1, CarouselSlides.All.Count);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(TourPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }
}
