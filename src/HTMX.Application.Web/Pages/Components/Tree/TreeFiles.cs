namespace HTMX.Application.Web.Pages.Components.Tree;

using System.Collections.Generic;
using System.Linq;

/// <summary>
/// The invented folders and files the Tree view page's samples show.
/// </summary>
public static class TreeFiles
{
    /// <summary>
    /// Gets the folders and files that are in no folder.
    /// </summary>
    public static IReadOnlyList<TreeNode> All { get; } =
    [
        new TreeNode
        {
            Id = 10001,
            Name = "Harbor Lane",
            Children =
            [
                new TreeNode
                {
                    Id = 10002,
                    Name = "Drawings",
                    Children =
                    [
                        new TreeNode { Id = 10003, Name = "Ground floor.svg", Size = "84 KB" },
                        new TreeNode { Id = 10004, Name = "Upper floor.svg", Size = "71 KB" },
                        new TreeNode
                        {
                            Id = 10005,
                            Name = "Old versions",
                            Children =
                            [
                                new TreeNode { Id = 10006, Name = "Ground floor, first.svg", Size = "60 KB" },
                                new TreeNode { Id = 10007, Name = "Upper floor, first.svg", Size = "58 KB" },
                            ],
                        },
                    ],
                },
                new TreeNode
                {
                    Id = 10008,
                    Name = "Letters",
                    Children =
                    [
                        new TreeNode { Id = 10009, Name = "Invitation.docx", Size = "22 KB" },
                        new TreeNode { Id = 10010, Name = "Reminder.docx", Size = "19 KB" },
                    ],
                },
                new TreeNode { Id = 10011, Name = "Budget.xlsx", Size = "36 KB" },
            ],
        },
        new TreeNode
        {
            Id = 10012,
            Name = "Quay House",
            Children =
            [
                new TreeNode { Id = 10013, Name = "Floor plan.svg", Size = "90 KB" },
                new TreeNode { Id = 10014, Name = "Key list.xlsx", Size = "12 KB" },
            ],
        },
        new TreeNode { Id = 10015, Name = "Read me.txt", Size = "2 KB" },
    ];

    /// <summary>
    /// Gets every folder and file, each before what is in it.
    /// </summary>
    public static IEnumerable<TreeNode> Every => All.SelectMany(WithAllInIt);

    /// <summary>
    /// Finds the folder with an id.
    /// </summary>
    /// <param name="id">The id.</param>
    /// <returns>The folder, or <see langword="null"/> when no folder has the id.</returns>
    public static TreeNode? FindFolder(long id)
    {
        return Every.FirstOrDefault(node => node.Id == id && node.Children.Count > 0);
    }

    private static IEnumerable<TreeNode> WithAllInIt(TreeNode node)
    {
        return node.Children.SelectMany(WithAllInIt).Prepend(node);
    }
}
