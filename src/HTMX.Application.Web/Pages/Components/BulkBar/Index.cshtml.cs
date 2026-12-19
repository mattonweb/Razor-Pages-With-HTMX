namespace HTMX.Application.Web.Pages.Components.BulkBar;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Bulk bar page, at /components/bulk-bar: invented tasks in a grid with a selection column, and the bulk bar
/// that <see cref="BulkBarTagHelper"/> draws, which sits beside this page, so that the component is one folder. Its
/// actions work, but the sample keeps nothing: which tasks are done and which archived is in the page's address.
/// </summary>
/// <remarks>
/// Each action posts the boxes checked to a handler at the address of the grid it was pressed on. HTMX gets the
/// sample's card and a toast with Undo, and the new address is pushed; without HTMX the post redirects to the new
/// address, the toast waiting in TempData for one page.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample's card, within the page or in an action's answer.
    /// </summary>
    public const string SamplePartial = "_SampleTasks";

    /// <summary>
    /// The partial view an action answers HTMX with: the sample's card and a toast.
    /// </summary>
    public const string ActedPartial = "_SampleActed";

    /// <summary>
    /// The name each row's box sends its task's id by.
    /// </summary>
    public const string TaskKey = "task";

    /// <summary>
    /// The query string's key for the tasks done, one value each.
    /// </summary>
    public const string DoneKey = "done";

    /// <summary>
    /// The query string's key for the tasks archived, one value each.
    /// </summary>
    public const string ArchivedKey = "archived";

    /// <summary>
    /// The id of the Start over link, which the empty grid offers once every task is archived, by which the page knows
    /// that the link sent a request.
    /// </summary>
    public const string StartOverId = "sample-start-over";

    // The page's address, which its route gives it.
    private const string Address = "/components/bulk-bar";

    // The element an action's answer, and its toast's Undo, replace.
    private const string Target = "#sample-tasks";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the sample's heading takes the focus, as it does after an action with HTMX: the
    /// bar and the button pressed are gone, since no row is checked in the card the answer drew.
    /// </summary>
    public bool SampleFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says what an action did, if one was just taken.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Gets which tasks are done and which archived.
    /// </summary>
    public BulkBarState State { get; private set; } = new BulkBarState([], []);

    /// <summary>
    /// Writes the sample's address for a state, or the address of one of its handlers.
    /// </summary>
    /// <param name="state">Which tasks are done and which archived.</param>
    /// <param name="handler">The handler the address names, or <see langword="null"/> for the page.</param>
    /// <returns>The address, such as /components/bulk-bar?done=10002.</returns>
    public static string AddressOf(BulkBarState state, string? handler = null)
    {
        ArgumentNullException.ThrowIfNull(state);
        List<KeyValuePair<string, string?>> query = [];
        if (handler is not null)
        {
            query.Add(new KeyValuePair<string, string?>("handler", handler));
        }

        query.AddRange(state.Done.Select(static id => Pair(DoneKey, id)));
        query.AddRange(state.Archived.Select(static id => Pair(ArchivedKey, id)));
        return Address + QueryString.Create(query).ToUriComponent();
    }

    /// <summary>
    /// Shows the page, with the toast an action without HTMX left, or the sample's card alone when HTMX asked for it,
    /// in the state the address names.
    /// </summary>
    /// <param name="done">The ids of the tasks done.</param>
    /// <param name="archived">The ids of the tasks archived.</param>
    /// <returns>The sample's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = DoneKey)] int[]? done, [FromQuery(Name = ArchivedKey)] int[]? archived)
    {
        this.State = new BulkBarState(done ?? [], archived ?? []);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            // Start over is not in the card its answer draws, so the keyboard goes to the sample's heading.
            this.SampleFocused = HtmxHeaders.IsSentBy(this.Request, StartOverId);
            return this.Partial(SamplePartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, Target);
        return this.Page();
    }

    /// <summary>
    /// Marks the tasks checked done.
    /// </summary>
    /// <param name="task">The ids of the tasks checked.</param>
    /// <param name="done">The ids of the tasks done, from the address of the grid it was pressed on.</param>
    /// <param name="archived">The ids of the tasks archived, from the same address.</param>
    /// <returns>The sample's card and a toast, a redirect, or 400 Bad Request.</returns>
    public IActionResult OnPostDone(
        [FromForm(Name = TaskKey)] int[]? task,
        [FromQuery(Name = DoneKey)] int[]? done,
        [FromQuery(Name = ArchivedKey)] int[]? archived)
    {
        return this.Act(BulkBarAction.Done, task, new BulkBarState(done ?? [], archived ?? []));
    }

    /// <summary>
    /// Opens the tasks checked again.
    /// </summary>
    /// <param name="task">The ids of the tasks checked.</param>
    /// <param name="done">The ids of the tasks done, from the address of the grid it was pressed on.</param>
    /// <param name="archived">The ids of the tasks archived, from the same address.</param>
    /// <returns>The sample's card and a toast, a redirect, or 400 Bad Request.</returns>
    public IActionResult OnPostReopen(
        [FromForm(Name = TaskKey)] int[]? task,
        [FromQuery(Name = DoneKey)] int[]? done,
        [FromQuery(Name = ArchivedKey)] int[]? archived)
    {
        return this.Act(BulkBarAction.Reopen, task, new BulkBarState(done ?? [], archived ?? []));
    }

    /// <summary>
    /// Archives the tasks checked, which takes them out of the grid.
    /// </summary>
    /// <param name="task">The ids of the tasks checked.</param>
    /// <param name="done">The ids of the tasks done, from the address of the grid it was pressed on.</param>
    /// <param name="archived">The ids of the tasks archived, from the same address.</param>
    /// <returns>The sample's card and a toast, a redirect, or 400 Bad Request.</returns>
    public IActionResult OnPostArchive(
        [FromForm(Name = TaskKey)] int[]? task,
        [FromQuery(Name = DoneKey)] int[]? done,
        [FromQuery(Name = ArchivedKey)] int[]? archived)
    {
        return this.Act(BulkBarAction.Archive, task, new BulkBarState(done ?? [], archived ?? []));
    }

    /// <summary>
    /// Puts archived tasks back in the grid, as an archive's Undo does; the tasks are in its address, not a form.
    /// </summary>
    /// <param name="task">The ids of the tasks to restore.</param>
    /// <param name="done">The ids of the tasks done, from the address of the grid the archive was pressed on.</param>
    /// <param name="archived">The ids of the tasks archived, from the same address.</param>
    /// <returns>The sample's card and a toast, a redirect, or 400 Bad Request.</returns>
    public IActionResult OnPostRestore(
        [FromQuery(Name = TaskKey)] int[]? task,
        [FromQuery(Name = DoneKey)] int[]? done,
        [FromQuery(Name = ArchivedKey)] int[]? archived)
    {
        return this.Act(BulkBarAction.Restore, task, new BulkBarState(done ?? [], archived ?? []));
    }

    /// <summary>
    /// Writes the address of an action's Undo: the opposite action, on the same tasks, from the state it left.
    /// </summary>
    /// <param name="next">The state the action left.</param>
    /// <param name="action">The action.</param>
    /// <param name="tasks">The ids of the tasks it changed.</param>
    /// <returns>The address Undo posts to.</returns>
    private static string UndoAddress(BulkBarState next, BulkBarAction action, IReadOnlyList<int> tasks)
    {
        string handler = action switch
        {
            BulkBarAction.Done =>
                nameof(BulkBarAction.Reopen),
            BulkBarAction.Reopen =>
                nameof(BulkBarAction.Done),
            BulkBarAction.Archive =>
                nameof(BulkBarAction.Restore),
            _ =>
                nameof(BulkBarAction.Archive),
        };
        QueryString ids = QueryString.Create(tasks.Select(static id => Pair(TaskKey, id)));
        return AddressOf(next, handler) + "&" + ids.ToUriComponent()[1..];
    }

    /// <summary>
    /// Says what an action did, for its toast.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <param name="count">How many tasks it changed.</param>
    /// <returns>The toast's message, such as "Archived 2 tasks.".</returns>
    private static string Said(BulkBarAction action, int count)
    {
        string verb = action switch
        {
            BulkBarAction.Done =>
                "Marked {0} done.",
            BulkBarAction.Reopen =>
                "Reopened {0}.",
            BulkBarAction.Archive =>
                "Archived {0}.",
            _ =>
                "Restored {0}.",
        };
        string tasks = count == 1 ? "1 task" : count.ToString(CultureInfo.InvariantCulture) + " tasks";
        return string.Format(CultureInfo.InvariantCulture, verb, tasks);
    }

    /// <summary>
    /// Makes one pair of the query string.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <param name="id">The task's id.</param>
    /// <returns>The pair.</returns>
    private static KeyValuePair<string, string?> Pair(string key, int id)
    {
        return new KeyValuePair<string, string?>(key, id.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Takes an action on the tasks sent that it can change: answers HTMX with the sample's card and a toast whose Undo
    /// takes the opposite action on the same tasks, and pushes the new address, or redirects to it without HTMX. When
    /// it can change none of them, as when the page is out of date, the action is refused.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <param name="sent">The ids sent.</param>
    /// <param name="state">The state of the grid it was pressed on.</param>
    /// <returns>The sample's card and a toast, a redirect, or 400 Bad Request.</returns>
    private IActionResult Act(BulkBarAction action, int[]? sent, BulkBarState state)
    {
        IReadOnlyList<int> tasks = state.Changeable(action, sent ?? []);
        if (tasks.Count == 0)
        {
            return this.BadRequest();
        }

        BulkBarState next = state.After(action, tasks);
        Toast toast = new Toast
        {
            Message = Said(action, tasks.Count),
            UndoAction = UndoAddress(next, action, tasks),
            UndoTarget = Target,
        };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.Redirect(AddressOf(next));
        }

        HtmxHeaders.PushAddress(this.Response, AddressOf(next));
        this.State = next;
        this.Toast = toast;
        this.SampleFocused = true;
        return this.Partial(ActedPartial, this);
    }
}
