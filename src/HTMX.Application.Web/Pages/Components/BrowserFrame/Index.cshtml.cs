namespace HTMX.Application.Web.Pages.Components.BrowserFrame;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Browser frame page, at /components/browser-frame: two views of this application, its home page and a slide of
/// the Carousel page, each in a frame drawn by <see cref="BrowserFrameTagHelper"/>, which sits beside this page, so
/// that the component is one folder, with its address above it. It needs no HTMX.
/// </summary>
/// <remarks>
/// Each address is built from the host this page was asked for and the view's own path, so that it is the address
/// that shows the view wherever the application runs.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The slide of the Carousel page the second frame shows.
    /// </summary>
    public const int Slide = 2;

    /// <summary>
    /// Gets the slide of the Carousel page the second frame shows.
    /// </summary>
    public static Carousel.CarouselSlide CarouselSlide => Carousel.CarouselSlides.All[Slide - 1];

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the path of the home page.
    /// </summary>
    public string? HomePath => this.Url.Page("/Index");

    /// <summary>
    /// Gets the path of the Carousel page at <see cref="Slide"/>.
    /// </summary>
    public string? CarouselPath => this.Url.Page(
        "/Components/Carousel/Index", Carousel.IndexModel.SlideRouteValues(Slide));

    /// <summary>
    /// Gets the home page's address as a browser shows it, such as <c>localhost:5049/</c>.
    /// </summary>
    public string HomeAddress => this.AddressOf(this.HomePath);

    /// <summary>
    /// Gets the Carousel page's address at <see cref="Slide"/> as a browser shows it, such as
    /// <c>localhost:5049/components/carousel?slide=2</c>.
    /// </summary>
    public string CarouselAddress => this.AddressOf(this.CarouselPath);

    /// <summary>
    /// Shows the page, its heading focused when HTMX loaded it.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }

    /// <summary>
    /// Writes a path as a browser's address bar shows it: the host this page was asked for, then the path.
    /// </summary>
    /// <param name="path">The path, with its query string.</param>
    /// <returns>The address, without its scheme.</returns>
    private string AddressOf(string? path)
    {
        return this.Request.Host.Value + path;
    }
}
