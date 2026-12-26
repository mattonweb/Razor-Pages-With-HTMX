namespace HTMX.Application.Web.Pages.Components.Carousel;

using System.Collections.Generic;

/// <summary>
/// The pictures in the Carousel page's examples, drawn for this application, in order.
/// </summary>
public static class CarouselPictures
{
    /// <summary>
    /// Gets every picture, in order.
    /// </summary>
    public static IReadOnlyList<CarouselPicture> All { get; } =
    [
        new CarouselPicture
        {
            Title = "The harbor",
            Text = "Boats leave from the north quay until dusk.",
            File = "~/images/harbor.svg",
        },
        new CarouselPicture
        {
            Title = "The depot",
            Text = "Two doors, one van, open from half past seven.",
            File = "~/images/depot.svg",
        },
        new CarouselPicture
        {
            Title = "The workshop",
            Text = "Every tool has its place on the wall.",
            File = "~/images/workshop.svg",
        },
    ];
}
