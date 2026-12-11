namespace HTMX.Application.Web.Pages.Components.RadialProgress;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Radial progress page, at /components/radial-progress: a checklist of invented tasks before a workshop, with a
/// ring above it, drawn by <see cref="RadialProgressTagHelper"/>, which sits beside this page, so that the component
/// is one folder, saying how much of it is done. The tasks done are in the query string, so each is a view with its
/// own address, and the ring is redrawn with the card.
/// </summary>
/// <remarks>
/// Each task's link asks for the page with the task marked done, or not done. HTMX asks for the card alone, replaces
/// it and pushes the address, and the keyboard stays on the link pressed, which keeps its id; without HTMX the link
/// loads the whole page.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The query string name of the tasks done, by their numbers.
    /// </summary>
    public const string DoneKey = "done";

    /// <summary>
    /// The partial view that draws the checklist's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string ChecklistPartial = "_Checklist";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself, and not when it asked for the card alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the numbers of the tasks done, in the checklist's order.
    /// </summary>
    public IReadOnlyList<int> Done { get; private set; } = [];

    /// <summary>
    /// Gets how much of the checklist is done, as a percentage.
    /// </summary>
    public int Percent => RadialProgressTagHelper.PercentOf(this.Done.Count, RadialTasks.All.Count);

    /// <summary>
    /// Gets what the ring stands for in words, such as "2 of 5 tasks done".
    /// </summary>
    public string DoneText => string.Format(
        CultureInfo.CurrentCulture, "{0} of {1} tasks done", this.Done.Count, RadialTasks.All.Count);

    /// <summary>
    /// Names the link that marks a task done or not done.
    /// </summary>
    /// <param name="task">The task.</param>
    /// <returns>The link's id, such as <c>task-10001</c>.</returns>
    public static string ToggleId(RadialTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return "task-" + task.Id.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Says whether a task is done in this view.
    /// </summary>
    /// <param name="task">The task.</param>
    /// <returns><see langword="true"/> when the task is done.</returns>
    public bool IsDone(RadialTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return this.Done.Contains(task.Id);
    }

    /// <summary>
    /// Builds the query string of the view with one task marked the other way: done if it was not, and not done if it
    /// was. With no task done, the query string is empty.
    /// </summary>
    /// <param name="task">The task.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> ToggleRouteValues(RadialTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        bool done = this.IsDone(task);
        int[] next = [.. RadialTasks.All
            .Select(static each => each.Id)
            .Where(id => id == task.Id ? !done : this.Done.Contains(id))];
        if (next.Length == 0)
        {
            return [];
        }

        return new Dictionary<string, string>
        {
            [DoneKey] = string.Join(",", next.Select(static id => id.ToString(CultureInfo.InvariantCulture))),
        };
    }

    /// <summary>
    /// Shows the checklist with the tasks the query string marks done: the card alone when HTMX asked for it, and the
    /// whole page otherwise.
    /// </summary>
    /// <param name="done">The numbers of the tasks done, separated by commas.</param>
    /// <returns>The card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = DoneKey)] string? done)
    {
        this.Done = KnownIds(done);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(ChecklistPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Reads the numbers of the tasks done, keeping only those of tasks there are, each once, in the checklist's order.
    /// </summary>
    /// <param name="done">The numbers, separated by commas, or <see langword="null"/>.</param>
    /// <returns>The numbers.</returns>
    private static IReadOnlyList<int> KnownIds(string? done)
    {
        HashSet<int> named = [.. (done ?? string.Empty)
            .Split(',', StringSplitOptions.TrimEntries)
            .Select(static word => int.TryParse(word, CultureInfo.InvariantCulture, out int id) ? id : 0)];
        return [.. RadialTasks.All.Select(static task => task.Id).Where(named.Contains)];
    }
}
