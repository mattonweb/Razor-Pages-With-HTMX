namespace HTMX.Application.Web.Pages.Components.SidePanel;

using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Side panel page, at /components/side-panel: invented suppliers in a grid, any one of them shown in the side
/// panel that <see cref="SidePanelTagHelper"/> draws, which sits beside this page, so that the component is one folder.
/// </summary>
/// <remarks>
/// The supplier the panel shows is in the query string, <c>selected</c>, so each panel has its own address, and the
/// page draws the panel open from it. A supplier's name is a link to its own page, which works without script; HTMX
/// asks instead for the sample's card with that supplier's panel, and pushes its address. The panel's close link
/// leads to the page without one.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample's card, with its panel when one is open, alone in answer to HTMX or
    /// within the page.
    /// </summary>
    public const string SamplePartial = "_SampleSuppliers";

    /// <summary>
    /// The query string's key, which holds the id of the supplier the panel shows.
    /// </summary>
    public const string SelectedKey = "selected";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when HTMX asked for the sample's card alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the supplier the panel shows, or <see langword="null"/> when the panel is closed.
    /// </summary>
    public SidePanelSample? Selected { get; private set; }

    /// <summary>
    /// Gets the grid's rows: every supplier, in order of name.
    /// </summary>
    public IReadOnlyList<SidePanelSample> Rows { get; } = SidePanelSamples.All;

    /// <summary>
    /// Writes the id of a supplier's link in the grid, by which the panel names the link that opened it.
    /// </summary>
    /// <param name="sample">The supplier.</param>
    /// <returns>The id, such as supplier-10003.</returns>
    public static string LinkId(SidePanelSample sample)
    {
        return string.Create(CultureInfo.InvariantCulture, $"supplier-{sample.Id}");
    }

    /// <summary>
    /// Shows the page, or the sample's card alone when HTMX asked for it, with the panel open on the supplier the query
    /// string names. An id that names no supplier leaves the panel closed.
    /// </summary>
    /// <param name="selected">The id of the supplier to show, as sent.</param>
    /// <returns>The sample's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = SelectedKey)] int? selected)
    {
        this.Selected = selected is int id ? SidePanelSamples.Find(id) : null;

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(SamplePartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Says whether a supplier is the one the panel shows, for its row.
    /// </summary>
    /// <param name="sample">The supplier.</param>
    /// <returns><see langword="true"/> when the panel shows it.</returns>
    public bool IsSelected(SidePanelSample sample)
    {
        return this.Selected == sample;
    }
}
