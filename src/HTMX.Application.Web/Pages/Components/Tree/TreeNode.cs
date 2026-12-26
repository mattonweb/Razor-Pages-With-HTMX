namespace HTMX.Application.Web.Pages.Components.Tree;

using System.Collections.Generic;

/// <summary>
/// One folder or file of the Tree view page's samples.
/// </summary>
public sealed record TreeNode
{
    /// <summary>
    /// Gets the id.
    /// </summary>
    required public long Id { get; init; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets a file's size, such as "120 KB", or <see langword="null"/> for a folder.
    /// </summary>
    public string? Size { get; init; }

    /// <summary>
    /// Gets what is in a folder, or nothing for a file.
    /// </summary>
    public IReadOnlyList<TreeNode> Children { get; init; } = [];
}
