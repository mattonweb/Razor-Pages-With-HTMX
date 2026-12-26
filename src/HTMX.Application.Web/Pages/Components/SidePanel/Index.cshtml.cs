namespace HTMX.Application.Web.Pages.Components.SidePanel;

using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Side panel page, at /components/side-panel: invented suppliers in a grid, any one of them shown in the side
/// panel that <see cref="SidePanelTagHelper"/> draws, which sits beside this page, so that the component is one folder;
/// and a modal panel that holds a form.
/// </summary>
/// <remarks>
/// The supplier the panel shows is in the query string, <c>selected</c>, so each panel has its own address, and the
/// page draws the panel open from it. A supplier's name is a link to its own page, which works without script; HTMX
/// asks instead for the sample's card with that supplier's panel, and pushes its address. The panel's close link
/// leads to the page without one. The modal panel's form asks for another supplier; the page checks it and keeps
/// nothing.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample's card, with its panel when one is open, alone in answer to HTMX or
    /// within the page.
    /// </summary>
    public const string SamplePartial = "_SuppliersExample";

    /// <summary>
    /// The query string's key, which holds the id of the supplier the panel shows.
    /// </summary>
    public const string SelectedKey = "selected";

    /// <summary>
    /// The partial view that draws the button and the modal panel, alone in answer to HTMX or within the page.
    /// </summary>
    public const string RequestPartial = "_RequestExample";

    /// <summary>
    /// The partial view that answers HTMX when the request passes: the panel, closed, and the toast.
    /// </summary>
    public const string RequestedPartial = "_Requested";

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string RequestTarget = "#supplier-request";

    /// <summary>
    /// Gets or sets the modal panel's form, as the browser posted it.
    /// </summary>
    [BindProperty]
    public SupplierRequestInput Input { get; set; } = new SupplierRequestInput();

    /// <summary>
    /// Gets a value indicating whether the request was refused, so that its panel is drawn open.
    /// </summary>
    public bool RequestRefused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the button that opens the modal panel takes the focus: after HTMX sent a request
    /// that passed.
    /// </summary>
    public bool OpenerFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says the request was sent, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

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
        this.Toast = TempDataToasts.Take(this.TempData, RequestTarget);
        return this.Page();
    }

    /// <summary>
    /// Checks the request, and keeps nothing. A refused one is answered with 422 and its panel, still open. One that
    /// passes is answered with the panel closed and a toast with HTMX, and with a redirect back to the page without it.
    /// </summary>
    /// <returns>The panel, the page, or the redirect.</returns>
    public IActionResult OnPost()
    {
        if (!this.ModelState.IsValid)
        {
            this.RequestRefused = true;
            this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return HtmxAnswers.PartOrPage(this, RequestPartial);
        }

        Toast toast = new Toast { Message = $"Request for {this.Input.Name} checked. Nothing was saved." };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        // The panel morphs, which would keep it open and what was typed, so this answer replaces it instead.
        HtmxHeaders.SwapAs(this.Response, "outerHTML");
        this.ModelState.Clear();
        this.Input = new SupplierRequestInput();
        this.OpenerFocused = true;
        this.Toast = toast;
        return this.Partial(RequestedPartial, this);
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
