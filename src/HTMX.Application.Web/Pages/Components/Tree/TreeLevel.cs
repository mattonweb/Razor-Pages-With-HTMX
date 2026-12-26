namespace HTMX.Application.Web.Pages.Components.Tree;

using System.Collections.Generic;

/// <summary>
/// One level of the Tree view page's folders, which the same view draws at every depth.
/// </summary>
public sealed record TreeLevel
{
    /// <summary>
    /// Gets the folders and files at this level.
    /// </summary>
    required public IReadOnlyList<TreeNode> Nodes { get; init; }

    /// <summary>
    /// Gets the level's name for a screen reader, or <see langword="null"/> for a level inside a folder, which its
    /// folder names.
    /// </summary>
    public string? Label { get; init; }

    /// <summary>
    /// Gets the ids of the folders that are drawn open, what is in them too.
    /// </summary>
    public IReadOnlyList<long> Open { get; init; } = [];
}
