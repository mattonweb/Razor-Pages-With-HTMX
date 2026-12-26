namespace HTMX.Application.Web.Pages.Components.Reorder;

using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;

/// <summary>
/// The Reorder list page, at /components/reorder: a list whose order the user sets, by dragging a row or by its Move up
/// and Move down buttons, drawn by <see cref="ReorderTagHelper"/>, which sits beside this page, so that the component
/// is one folder.
/// </summary>
/// <remarks>
/// The form posts every row's id in the order the rows stand in, so a drag and a button are one handler. The order goes
/// into the address, with HTMX and by the redirect without it, and is kept nowhere else.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that answers HTMX: the form in its new order, and a toast.
    /// </summary>
    public const string MovedPartial = "_Moved";

    private const string PageName = "/Components/Reorder/Index";

    // Where the id of the button pressed without HTMX waits for the page the post redirects to.
    private const string FocusTempDataKey = "ReorderFocus";

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string ToastTarget = "#plan-form";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the steps, in their order.
    /// </summary>
    public IReadOnlyList<PlanStep> Steps { get; private set; } = PlanSteps.All;

    /// <summary>
    /// Gets the id of the button that takes the keyboard, or <see langword="null"/>. HTMX puts the keyboard back on the
    /// button pressed by itself, by its id.
    /// </summary>
    public string? FocusedId { get; private set; }

    /// <summary>
    /// Gets the toast that says what moved, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Shows the page, the steps in the order the address gives.
    /// </summary>
    /// <param name="step">The steps' ids, in order.</param>
    public void OnGet(long[]? step)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Steps = PlanSteps.InOrder(step ?? []);
        this.Toast = TempDataToasts.Take(this.TempData, ToastTarget);
        this.FocusedId = this.TempData[FocusTempDataKey] as string;
    }

    /// <summary>
    /// Puts the steps in the order they were dragged into, or moves the one whose button was pressed.
    /// </summary>
    /// <param name="step">The steps' ids, in the order the rows stand in.</param>
    /// <param name="moved">The id of the step dragged, or <see langword="null"/>.</param>
    /// <param name="up">The id of the step to move up, or <see langword="null"/>.</param>
    /// <param name="down">The id of the step to move down, or <see langword="null"/>.</param>
    /// <returns>The form and a toast for HTMX, or a redirect to the page in the new order.</returns>
    public IActionResult OnPostMove(long[]? step, long? moved, long? up, long? down)
    {
        long id = up ?? down ?? moved ?? 0;
        int by = (up, down) switch
        {
            (not null, _) =>
                -1,
            (_, not null) =>
                1,
            _ =>
                0,
        };
        this.Steps = PlanSteps.Move(PlanSteps.InOrder(step ?? []), id, by);
        Toast toast = new Toast { Message = this.Say(id) };
        RouteValueDictionary order = new RouteValueDictionary
        {
            ["step"] = this.Steps.Select(static each => ListQuery.Number(each.Id)).ToArray(),
        };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            this.TempData[FocusTempDataKey] = $"{(by < 0 ? "up" : "down")}-{id}";
            return this.RedirectToPage(PageName, null, order);
        }

        this.Toast = toast;
        HtmxHeaders.ReplaceAddress(this.Response, this.Url.Page(PageName, order) ?? string.Empty);
        return this.Partial(MovedPartial, this);
    }

    /// <summary>
    /// Says where a step now stands.
    /// </summary>
    /// <param name="id">The step's id.</param>
    /// <returns>The sentence.</returns>
    private string Say(long id)
    {
        int position = this.Steps.TakeWhile(step => step.Id != id).Count();
        return position == this.Steps.Count
            ? "Nothing moved."
            : $"{this.Steps[position].Title} is now {position + 1} of {this.Steps.Count}. Nothing was kept.";
    }
}
