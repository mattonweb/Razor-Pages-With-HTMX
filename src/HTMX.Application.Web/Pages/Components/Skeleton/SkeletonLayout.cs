namespace HTMX.Application.Web.Pages.Components.Skeleton;

/// <summary>
/// What a ready-made skeleton layout is to draw: the model of <c>_ListSkeleton</c>, <c>_CardSkeleton</c> and
/// <c>_GridSkeleton</c>, each of which reads the parts that apply to it.
/// </summary>
public sealed record SkeletonLayout
{
    /// <summary>
    /// Gets how many rows a list or a grid draws, or how many lines a card's body does: the number the page expects, so
    /// that little moves when the content arrives.
    /// </summary>
    public int Count { get; init; } = 3;

    /// <summary>
    /// Gets how many columns a grid draws.
    /// </summary>
    public int Columns { get; init; } = 3;

    /// <summary>
    /// Gets a value indicating whether a card has a picture's block across its top.
    /// </summary>
    public bool HasPicture { get; init; }
}
