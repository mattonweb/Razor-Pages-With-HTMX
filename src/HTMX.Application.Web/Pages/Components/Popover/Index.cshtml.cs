namespace HTMX.Application.Web.Pages.Components.Popover;

using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.SidePanel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Popover page, at /components/popover: a supplier's details fetched as they are opened, a filter, and each side
/// of the button, drawn by <see cref="PopoverTagHelper"/>, which sits beside this page, so that the component is one
/// folder. The suppliers are the Side panel page's, and the filter is in the query string.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws a supplier's details, which the popover asks for as it first opens.
    /// </summary>
    public const string SupplierPartial = "_Supplier";

    /// <summary>
    /// The handler that answers with a supplier's details.
    /// </summary>
    public const string SupplierHandler = "Supplier";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the sites the filter offers, in order.
    /// </summary>
    public IReadOnlyList<string> Sites { get; } =
        [.. SidePanelSamples.All.Select(supplier => supplier.Site).Distinct().Order()];

    /// <summary>
    /// Gets the sites chosen; none chosen filters nothing.
    /// </summary>
    public IReadOnlyList<string> Chosen { get; private set; } = [];

    /// <summary>
    /// Gets the suppliers at the sites chosen, in order of name.
    /// </summary>
    public IReadOnlyList<SidePanelSample> Suppliers { get; private set; } = SidePanelSamples.All;

    /// <summary>
    /// Shows the page, its list filtered as the query string says. HTMX takes the list out of the same page.
    /// </summary>
    /// <param name="site">The sites chosen. One that no supplier has is left out.</param>
    public void OnGet(string[]? site)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Chosen = [.. this.Sites.Intersect(site ?? [])];
        if (this.Chosen.Any())
        {
            this.Suppliers = [.. SidePanelSamples.All.Where(supplier => this.Chosen.Contains(supplier.Site))];
        }
    }

    /// <summary>
    /// Answers the popover with a supplier's details. Only HTMX asks; without it the popover links to their page.
    /// </summary>
    /// <param name="id">The supplier's id.</param>
    /// <returns>The details, or 404 when no supplier has that id.</returns>
    public IActionResult OnGetSupplier(int id)
    {
        return SidePanelSamples.Find(id) is SidePanelSample supplier
            ? this.Partial(SupplierPartial, supplier)
            : this.NotFound();
    }
}
