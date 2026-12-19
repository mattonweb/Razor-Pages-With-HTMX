namespace HTMX.Application.Web.Pages.Components.Choices;

using System.Collections.Generic;

/// <summary>
/// The Choices page's invented sample: what a meeting room may have, and the rooms, in order of name.
/// </summary>
public static class ChoicesSamples
{
    private static readonly ChoicesFeature Screen = new ChoicesFeature { Key = "screen", Name = "Screen" };

    private static readonly ChoicesFeature Whiteboard = new ChoicesFeature { Key = "whiteboard", Name = "Whiteboard" };

    private static readonly ChoicesFeature Video = new ChoicesFeature { Key = "video", Name = "Video calls" };

    private static readonly ChoicesFeature StepFree =
        new ChoicesFeature { Key = "step-free", Name = "Step-free access" };

    /// <summary>
    /// Gets what a room may have, the sample's choices, in the order they are shown.
    /// </summary>
    public static IReadOnlyList<ChoicesFeature> Features { get; } = [Screen, Whiteboard, Video, StepFree];

    /// <summary>
    /// Gets every room, in order of name. No room has everything, so choosing all four shows the empty state.
    /// </summary>
    public static IReadOnlyList<ChoicesSample> Rooms { get; } =
    [
        new ChoicesSample { Name = "Harbor", Seats = 8, Features = [Screen, Video, StepFree] },
        new ChoicesSample { Name = "Lantern", Seats = 4, Features = [Whiteboard] },
        new ChoicesSample { Name = "Orchard", Seats = 12, Features = [Screen, Whiteboard, Video] },
        new ChoicesSample { Name = "Quarry", Seats = 6, Features = [Whiteboard, StepFree] },
        new ChoicesSample { Name = "Summit", Seats = 20, Features = [Screen, Video] },
        new ChoicesSample { Name = "Willow", Seats = 2, Features = [StepFree] },
    ];
}
