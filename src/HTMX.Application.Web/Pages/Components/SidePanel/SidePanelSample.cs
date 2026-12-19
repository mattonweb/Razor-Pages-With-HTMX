namespace HTMX.Application.Web.Pages.Components.SidePanel;

/// <summary>
/// One of the Side panel page's invented suppliers, as its row, its side panel and its own page show it.
/// </summary>
public sealed record SidePanelSample
{
    /// <summary>
    /// Gets the supplier's id, which its page's address and its row's link carry.
    /// </summary>
    required public int Id { get; init; }

    /// <summary>
    /// Gets the supplier's name.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the supplier's status, such as Active.
    /// </summary>
    required public string Status { get; init; }

    /// <summary>
    /// Gets the tone of the status's chip: success while active, warning while pending, and neutral once archived.
    /// </summary>
    public string Tone => this.Status switch
    {
        "Active" =>
            "success",
        "Pending" =>
            "warning",
        _ =>
            "neutral",
    };

    /// <summary>
    /// Gets the address orders go to.
    /// </summary>
    required public string Email { get; init; }

    /// <summary>
    /// Gets the phone number, or <see langword="null"/> when none was given, which reads "Not set".
    /// </summary>
    public string? Phone { get; init; }

    /// <summary>
    /// Gets the site the supplier delivers to.
    /// </summary>
    required public string Site { get; init; }

    /// <summary>
    /// Gets the person who looks after the supplier.
    /// </summary>
    required public string Lead { get; init; }
}
