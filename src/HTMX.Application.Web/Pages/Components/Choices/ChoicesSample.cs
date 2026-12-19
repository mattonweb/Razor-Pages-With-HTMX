namespace HTMX.Application.Web.Pages.Components.Choices;

using System.Collections.Generic;

/// <summary>
/// An invented meeting room in the Choices page's sample list. A sample has no record page, so its name is plain text
/// rather than a link.
/// </summary>
public sealed record ChoicesSample
{
    /// <summary>
    /// Gets the room's name, the row's title, such as Harbor.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets how many people the room seats, which the title's second line shows.
    /// </summary>
    required public int Seats { get; init; }

    /// <summary>
    /// Gets what the room has, in the order of <see cref="ChoicesSamples.Features"/>.
    /// </summary>
    required public IReadOnlyList<ChoicesFeature> Features { get; init; }
}
