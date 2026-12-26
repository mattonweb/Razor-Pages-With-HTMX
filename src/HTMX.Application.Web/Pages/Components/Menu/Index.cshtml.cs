namespace HTMX.Application.Web.Pages.Components.Menu;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.SidePanel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Menu page, at /components/menu: each kind of menu as an example with its code, drawn by
/// <see cref="MenuTagHelper"/>, which sits beside this page, so that the component is one folder.
/// </summary>
/// <remarks>
/// Two of the menus post the item pressed, which the server names in a toast and does nothing else with. One chooses
/// what a table of invented suppliers shows, which is in the query string.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The value of <c>show</c> that shows the status column.
    /// </summary>
    public const string StatusColumn = "status";

    /// <summary>
    /// The value of <c>show</c> that shows the site column.
    /// </summary>
    public const string SiteColumn = "site";

    /// <summary>
    /// The value of <c>sort</c> that sorts by name, as the table does at first.
    /// </summary>
    public const string ByName = "name";

    /// <summary>
    /// The value of <c>sort</c> that sorts by site.
    /// </summary>
    public const string BySite = "site";

    /// <summary>
    /// The partial view that answers HTMX when an item is pressed: its example, the menu closed, and the toast.
    /// </summary>
    public const string PressedPartial = "_Pressed";

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string MenuTarget = "#contact-actions";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the button that opens the menu takes the focus: after HTMX sent an item of it.
    /// </summary>
    public bool OpenerFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the item pressed is the split button's.
    /// </summary>
    public bool IsSplit { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the table shows the suppliers' status.
    /// </summary>
    public bool ShowsStatus { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether the table shows the suppliers' site.
    /// </summary>
    public bool ShowsSite { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether the table is sorted by site, rather than by name.
    /// </summary>
    public bool SortedBySite { get; private set; }

    /// <summary>
    /// Gets the table's suppliers, in their order.
    /// </summary>
    public IReadOnlyList<SidePanelSample> Suppliers { get; private set; } = SidePanelSamples.All;

    /// <summary>
    /// Gets the toast that names the item pressed, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Shows the page, the table as the query string has it, and the toast an item pressed without HTMX left before
    /// its redirect.
    /// </summary>
    /// <param name="show">The columns to show beside the name. A form whose boxes are all clear sends none.</param>
    /// <param name="sort">The order, which the form always sends; without it the table is as it is at first.</param>
    public void OnGet(string[]? show, string? sort)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, MenuTarget);
        if (sort is null)
        {
            return;
        }

        string[] columns = show ?? [];
        this.ShowsStatus = columns.Contains(StatusColumn, StringComparer.Ordinal);
        this.ShowsSite = columns.Contains(SiteColumn, StringComparer.Ordinal);
        this.SortedBySite = string.Equals(sort, BySite, StringComparison.Ordinal);
        if (this.SortedBySite)
        {
            this.Suppliers = [.. SidePanelSamples.All.OrderBy(supplier => supplier.Site, StringComparer.Ordinal)];
        }
    }

    /// <summary>
    /// Says which item was pressed, and changes nothing.
    /// </summary>
    /// <param name="choice">The item, as its button names it.</param>
    /// <param name="split">Whether it is the split button's.</param>
    /// <returns>The item's example and a toast for HTMX, or a redirect back to the page.</returns>
    public IActionResult OnPost(string? choice, bool split)
    {
        Toast toast = new Toast { Message = MessageOf(choice) };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        this.IsSplit = split;
        this.OpenerFocused = true;
        this.Toast = toast;
        return this.Partial(PressedPartial, this);
    }

    /// <summary>
    /// Says what a press did, for an item the menus have.
    /// </summary>
    /// <param name="choice">The item, as sent.</param>
    /// <returns>The toast's message.</returns>
    private static string MessageOf(string? choice)
    {
        string done = choice switch
        {
            "edit" =>
                "Edit",
            "duplicate" =>
                "Duplicate",
            "delete" =>
                "Delete permanently",
            "send" =>
                "Send",
            "send-tomorrow" =>
                "Send tomorrow at 8:00",
            "save-draft" =>
                "Save as a draft",
            _ =>
                "Nothing",
        };
        return $"{done} was pressed. Nothing was changed.";
    }
}
