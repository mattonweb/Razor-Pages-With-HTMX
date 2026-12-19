namespace HTMX.Application.Web.Pages.Components.SidePanel;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// An invented supplier's own page, at /components/side-panel/{id}: where its name in the Side panel page's grid leads
/// without script, and where the panel's Open full record goes.
/// </summary>
public sealed class RecordModel : PageModel
{
    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the supplier the page shows.
    /// </summary>
    public SidePanelSample? Supplier { get; private set; }

    /// <summary>
    /// Shows the supplier's page.
    /// </summary>
    /// <param name="id">The supplier's id, from the address.</param>
    /// <returns>The page, or 404 when no supplier has that id.</returns>
    public IActionResult OnGet(int id)
    {
        this.Supplier = SidePanelSamples.Find(id);
        if (this.Supplier is null)
        {
            return this.NotFound();
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }
}
