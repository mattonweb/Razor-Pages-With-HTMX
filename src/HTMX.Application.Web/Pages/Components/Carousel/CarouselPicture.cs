namespace HTMX.Application.Web.Pages.Components.Carousel;

/// <summary>
/// A picture in the Carousel page's examples: its title, its caption and the file that holds it.
/// </summary>
public sealed record CarouselPicture
{
    /// <summary>
    /// Gets the picture's title, such as "The harbor".
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets what the caption says.
    /// </summary>
    required public string Text { get; init; }

    /// <summary>
    /// Gets the address of the picture's file, from the application's root, such as "~/images/harbor.svg".
    /// </summary>
    required public string File { get; init; }
}
