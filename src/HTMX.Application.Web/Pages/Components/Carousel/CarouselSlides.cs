namespace HTMX.Application.Web.Pages.Components.Carousel;

using System.Collections.Generic;

/// <summary>
/// The slides on the Carousel page, a tour of this application, in order.
/// </summary>
public static class CarouselSlides
{
    /// <summary>
    /// Gets every slide, in order.
    /// </summary>
    public static IReadOnlyList<CarouselSlide> All { get; } =
    [
        new CarouselSlide
        {
            Title = "Organizations",
            Text = "Every invented organization, filtered, sorted and paged, each view with an address of its own.",
            Icon = "building",
            Page = "/Organizations/Index",
            LinkText = "Open organizations",
        },
        new CarouselSlide
        {
            Title = "Users",
            Text = "The people who look after the records, and which organizations each one manages.",
            Icon = "users",
            Page = "/Users/Index",
            LinkText = "Open users",
        },
        new CarouselSlide
        {
            Title = "History",
            Text = "Every change to a record is kept, and each version can be compared with the one before it.",
            Icon = "history",
        },
        new CarouselSlide
        {
            Title = "Components",
            Text = "Each component the brand specifies, on a page of its own with the HTMX it uses.",
            Icon = "palette",
            Page = "/Components/Index",
            LinkText = "Open components",
        },
        new CarouselSlide
        {
            Title = "Light and dark",
            Text = "Light, dark or the system's choice, picked in the header and kept for the next visit.",
            Icon = "moon",
            Page = "/Components/ThemeController/Index",
            LinkText = "Open the theme controller",
        },
    ];
}
