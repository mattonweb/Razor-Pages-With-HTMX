namespace HTMX.Application.Web.Pages.Components.Grid;

using System;

/// <summary>
/// An invented person in the Grid page's sample grids, as the brand's reference image draws them. A sample has no
/// record page, so its title is plain text rather than a link.
/// </summary>
public sealed record GridSample
{
    /// <summary>
    /// Gets the sample's identifier, which names its row's menu and its selection box.
    /// </summary>
    required public long Id { get; init; }

    /// <summary>
    /// Gets the sample's name, the row's title, such as Pat Example.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the sample's email address, at a domain kept for examples, which the title's second line shows.
    /// </summary>
    required public string Email { get; init; }

    /// <summary>
    /// Gets the group the sample belongs to, such as Group A.
    /// </summary>
    required public string Group { get; init; }

    /// <summary>
    /// Gets the sample's status, which its chip shows, and which mutes its row when it is archived.
    /// </summary>
    required public GridSampleStatus Status { get; init; }

    /// <summary>
    /// Gets the day the sample last changed.
    /// </summary>
    required public DateOnly Updated { get; init; }

    /// <summary>
    /// Gets how many items the sample has, the grid's column of numbers.
    /// </summary>
    required public int Items { get; init; }
}
