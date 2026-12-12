namespace HTMX.Application.Web.Pages.Components.Carousel;

/// <summary>
/// A slide on the Carousel page, in a tour of this application: a picture drawn from an icon, a caption, and a link
/// to where it leads, if it leads anywhere.
/// </summary>
public sealed record CarouselSlide
{
    /// <summary>
    /// Gets the slide's title, such as "Organizations".
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets what the slide says.
    /// </summary>
    required public string Text { get; init; }

    /// <summary>
    /// Gets the name of the icon in the sprite that the picture is drawn from, such as "building".
    /// </summary>
    required public string Icon { get; init; }

    /// <summary>
    /// Gets the page the slide leads to, such as "/Organizations/Index", or <see langword="null"/> when it leads
    /// nowhere.
    /// </summary>
    public string? Page { get; init; }

    /// <summary>
    /// Gets the words of the link to <see cref="Page"/>, such as "Open organizations".
    /// </summary>
    public string? LinkText { get; init; }
}
