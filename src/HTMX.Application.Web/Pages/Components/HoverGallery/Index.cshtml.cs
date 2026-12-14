namespace HTMX.Application.Web.Pages.Components.HoverGallery;

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Carousel;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Hover gallery page, at /components/hover-gallery: the Carousel page's first four slides as pictures in one
/// frame, the one shown chosen by where the pointer is, drawn by <see cref="HoverGalleryTagHelper"/>, which sits beside
/// this page, so that the component is one folder. It needs no HTMX and no script.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// How many of the Carousel page's slides the gallery shows: four, the most a hover gallery holds.
    /// </summary>
    public const int Shown = 4;

    /// <summary>
    /// Gets the slides the gallery shows, in order.
    /// </summary>
    public static IReadOnlyList<CarouselSlide> Slides { get; } = [.. CarouselSlides.All.Take(Shown)];

    /// <summary>
    /// Gets the gallery's name, which names all its pictures, such as "The tour's first four slides: Organizations,
    /// Users, History and Components".
    /// </summary>
    public static string Label => string.Format(
        CultureInfo.InvariantCulture,
        "The tour's first four slides: {0} and {1}",
        string.Join(", ", Slides.Take(Shown - 1).Select(static slide => slide.Title)),
        Slides[Shown - 1].Title);

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Shows the page, its heading focused when HTMX loaded it.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }
}
