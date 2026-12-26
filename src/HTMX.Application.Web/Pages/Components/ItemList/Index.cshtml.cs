namespace HTMX.Application.Web.Pages.Components.ItemList;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.Grid;
using HTMX.Application.Web.Pages.Components.SidePanel;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// The List page, at /components/list: items that are each read on their own, drawn by <see cref="ListTagHelper"/>,
/// which sits beside this page, so that the component is one folder. Its HTMX section ends with a list that grows as
/// its last item comes into view: the active organizations by name, ten at first and up to a hundred.
/// </summary>
/// <remarks>
/// The growing list is <see cref="GrowingListModel"/>'s, which holds the handler and keeps how many items show in the
/// address, <c>?shown=20</c>. The last item asks for the next ten as it comes into view, and they take no keyboard,
/// since the user did not ask for them; a status line says what came. Load more, in the pager at the head of the list,
/// adds ten as well, and its first new item takes the keyboard. The examples' two forms keep nothing: each says in a
/// toast what it was sent. The supplier whose details show is in the query string.
/// </remarks>
public sealed class IndexModel : GrowingListModel
{
    /// <summary>
    /// The partial view the invitation answers HTMX with: its form and a toast.
    /// </summary>
    public const string InvitedPartial = "_Invited";

    /// <summary>
    /// The partial view the settings answer HTMX with: their form and a toast.
    /// </summary>
    public const string SettingsPartial = "_SettingsSaved";

    // The query string's name for the supplier whose details show.
    private const string SupplierKey = "supplier";

    // Where the choices sent without HTMX wait for the page the post redirects to.
    private const string InvitedTempDataKey = "ListInvited";
    private const string SettingsTempDataKey = "ListSettings";

    // The element a toast's Undo would replace; the samples' toasts have none.
    private const string ToastTarget = "#invite-form";

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="organizations">Reads the organizations the growing list shows.</param>
    public IndexModel(IOrganizationService organizations)
        : base(organizations)
    {
    }

    /// <summary>
    /// Gets or sets the number of the supplier whose details show, from the query string.
    /// </summary>
    [BindProperty(SupportsGet = true, Name = SupplierKey)]
    public int? SupplierId { get; set; }

    /// <summary>
    /// Gets the supplier whose details show: the one the address names, or the first.
    /// </summary>
    public SidePanelSample Supplier => SidePanelSamples.Find(this.SupplierId ?? 0) ?? SidePanelSamples.All[0];

    /// <summary>
    /// Gets the people chosen to be invited, by their ids.
    /// </summary>
    public IReadOnlyList<long> Invited { get; private set; } = [GridSamples.All[0].Id];

    /// <summary>
    /// Gets the settings that are on, by their names.
    /// </summary>
    public IReadOnlyList<string> SettingsOn { get; private set; } = ["weekly"];

    /// <summary>
    /// Gets the toast that says what a form did, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <inheritdoc/>
    protected override string PageName => "/Components/ItemList/Index";

    /// <inheritdoc/>
    protected override string AnswerPartial => "_GrowingAnswer";

    /// <summary>
    /// Writes the address that shows a supplier's details.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <returns>The address.</returns>
    public string? SupplierAddress(SidePanelSample supplier)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return this.Url.Page(
            this.PageName,
            new Dictionary<string, string> { [SupplierKey] = ListQuery.Number(supplier.Id) });
    }

    /// <summary>
    /// Says who was invited, and invites nobody.
    /// </summary>
    /// <param name="person">The ids of the people chosen. One nobody has is left out.</param>
    /// <returns>The form and a toast for HTMX, or a redirect back to the page.</returns>
    public IActionResult OnPostInvite(long[]? person)
    {
        this.Invited = [.. GridSamples.All.Select(static sample => sample.Id).Intersect(person ?? [])];
        string said = this.Invited.Count switch
        {
            0 =>
                "Nobody was chosen.",
            1 =>
                "1 person chosen. No invitation was sent.",
            _ =>
                $"{this.Invited.Count} people chosen. No invitation was sent.",
        };
        this.TempData[InvitedTempDataKey] = string.Join(',', this.Invited.Select(ListQuery.Number));
        return this.Answer(InvitedPartial, said);
    }

    /// <summary>
    /// Says how many settings are on, and keeps nothing.
    /// </summary>
    /// <param name="on">The names of the settings turned on. One no setting has is left out.</param>
    /// <returns>The form and a toast for HTMX, or a redirect back to the page.</returns>
    public IActionResult OnPostSettings(string[]? on)
    {
        this.SettingsOn = [.. ListSettings.All.Select(static setting => setting.Name).Intersect(on ?? [])];
        this.TempData[SettingsTempDataKey] = string.Join(',', this.SettingsOn);
        return this.Answer(
            SettingsPartial,
            $"Saved: {this.SettingsOn.Count} of {ListSettings.All.Count} settings on. Nothing was kept.");
    }

    /// <summary>
    /// Reads what a form sent without HTMX left before its redirect: its choices and its toast.
    /// </summary>
    protected override void PreparePage()
    {
        this.Toast = TempDataToasts.Take(this.TempData, ToastTarget);
        if (this.TempData[InvitedTempDataKey] is string invited)
        {
            this.Invited = [.. GridSamples.All
                .Select(static sample => sample.Id)
                .Where(id => invited.Split(',').Contains(ListQuery.Number(id), StringComparer.Ordinal))];
        }

        if (this.TempData[SettingsTempDataKey] is string settings)
        {
            this.SettingsOn = [.. ListSettings.All
                .Select(static setting => setting.Name)
                .Intersect(settings.Split(','))];
        }
    }

    /// <summary>
    /// Answers a form: HTMX with the form as it was sent and a toast, and the browser on its own with a redirect back
    /// to the page, which shows both.
    /// </summary>
    /// <param name="partial">The partial view that draws the form and the toast.</param>
    /// <param name="message">What the toast says.</param>
    /// <returns>The partial or the redirect.</returns>
    private IActionResult Answer(string partial, string message)
    {
        Toast toast = new Toast { Message = message };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        // The answer shows the choices itself, so none waits for a page.
        this.TempData.Remove(InvitedTempDataKey);
        this.TempData.Remove(SettingsTempDataKey);
        this.Toast = toast;
        return this.Partial(partial, this);
    }
}
