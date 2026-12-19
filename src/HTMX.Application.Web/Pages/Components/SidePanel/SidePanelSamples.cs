namespace HTMX.Application.Web.Pages.Components.SidePanel;

using System.Collections.Generic;
using System.Linq;

/// <summary>
/// The Side panel page's invented suppliers, in order of name.
/// </summary>
public static class SidePanelSamples
{
    /// <summary>
    /// Gets every supplier, in order of name.
    /// </summary>
    public static IReadOnlyList<SidePanelSample> All { get; } =
    [
        Supplier(10001, "Example Freight", "Active", "freight@example.com", "555-0101", "North quay", "Pat Example"),
        Supplier(10004, "Mockup Metals", "Archived", "metals@example.com", null, "South quay", "Sam Sample"),
        Supplier(10003, "Placeholder Parts", "Pending", "parts@example.com", "555-0103", "North quay", "Sam Sample"),
        Supplier(10002, "Sample Supplies", "Active", "supplies@example.com", "555-0102", "East yard", "Pat Example"),
        Supplier(10005, "Test Timber", "Active", "timber@example.com", "555-0105", "East yard", "Casey Mockup"),
    ];

    /// <summary>
    /// Finds a supplier by its id.
    /// </summary>
    /// <param name="id">The id.</param>
    /// <returns>The supplier, or <see langword="null"/> when no supplier has that id.</returns>
    public static SidePanelSample? Find(int id)
    {
        return All.FirstOrDefault(sample => sample.Id == id);
    }

    /// <summary>
    /// Makes one supplier.
    /// </summary>
    /// <param name="id">Its id.</param>
    /// <param name="name">Its name.</param>
    /// <param name="status">Its status.</param>
    /// <param name="email">Its email address.</param>
    /// <param name="phone">Its phone number, if it has one.</param>
    /// <param name="site">Its site.</param>
    /// <param name="lead">Who looks after it.</param>
    /// <returns>The supplier.</returns>
    private static SidePanelSample Supplier(
        int id,
        string name,
        string status,
        string email,
        string? phone,
        string site,
        string lead)
    {
        return new SidePanelSample
        {
            Id = id,
            Name = name,
            Status = status,
            Email = email,
            Phone = phone,
            Site = site,
            Lead = lead,
        };
    }
}
