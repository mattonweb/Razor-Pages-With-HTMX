namespace HTMX.Application.Web.Pages.Components.BulkBar;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Which of the Bulk bar page's tasks are done and which archived. The sample keeps nothing: the page's address holds
/// both, so the state is made again from it on every request.
/// </summary>
public sealed class BulkBarState
{
    private readonly IReadOnlyList<int> _done;

    private readonly IReadOnlyList<int> _archived;

    /// <summary>
    /// Initializes a new instance of the <see cref="BulkBarState"/> class from the ids an address names, keeping only
    /// the tasks' own, each once, in the order of the tasks.
    /// </summary>
    /// <param name="done">The ids of the tasks done.</param>
    /// <param name="archived">The ids of the tasks archived.</param>
    public BulkBarState(IEnumerable<int> done, IEnumerable<int> archived)
    {
        ArgumentNullException.ThrowIfNull(done);
        ArgumentNullException.ThrowIfNull(archived);
        this._done = Known(done);
        this._archived = Known(archived);
    }

    /// <summary>
    /// Gets the ids of the tasks done, in the order of the tasks.
    /// </summary>
    public IReadOnlyList<int> Done => this._done;

    /// <summary>
    /// Gets the ids of the tasks archived, in the order of the tasks.
    /// </summary>
    public IReadOnlyList<int> Archived => this._archived;

    /// <summary>
    /// Gets the tasks the grid shows: those not archived, in order.
    /// </summary>
    public IReadOnlyList<BulkBarTask> Shown =>
        [.. BulkBarSamples.Tasks.Where(task => !this._archived.Contains(task.Id))];

    /// <summary>
    /// Says whether a task is done.
    /// </summary>
    /// <param name="task">The task.</param>
    /// <returns><see langword="true"/> when it is done.</returns>
    public bool IsDone(BulkBarTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return this._done.Contains(task.Id);
    }

    /// <summary>
    /// Picks, from the ids sent, the tasks an action can change: open tasks to mark done, done ones to reopen, shown
    /// ones to archive and archived ones to restore.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <param name="sent">The ids sent.</param>
    /// <returns>The ids it can change, in the order of the tasks.</returns>
    public IReadOnlyList<int> Changeable(BulkBarAction action, IEnumerable<int> sent)
    {
        HashSet<int> chosen = [.. sent];
        IEnumerable<int> shown = this.Shown.Select(static task => task.Id);
        IEnumerable<int> candidates = action switch
        {
            BulkBarAction.Done =>
                shown.Where(id => !this._done.Contains(id)),
            BulkBarAction.Reopen =>
                shown.Where(this._done.Contains),
            BulkBarAction.Archive =>
                shown,
            _ =>
                this._archived,
        };
        return [.. candidates.Where(chosen.Contains)];
    }

    /// <summary>
    /// Makes the state after an action on some tasks.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <param name="tasks">The ids of the tasks it changes.</param>
    /// <returns>The new state.</returns>
    public BulkBarState After(BulkBarAction action, IReadOnlyList<int> tasks)
    {
        return action switch
        {
            BulkBarAction.Done =>
                new BulkBarState(this._done.Concat(tasks), this._archived),
            BulkBarAction.Reopen =>
                new BulkBarState(this._done.Except(tasks), this._archived),
            BulkBarAction.Archive =>
                new BulkBarState(this._done, this._archived.Concat(tasks)),
            _ =>
                new BulkBarState(this._done, this._archived.Except(tasks)),
        };
    }

    /// <summary>
    /// Keeps the ids that name a task, each once, in the order of the tasks.
    /// </summary>
    /// <param name="ids">The ids.</param>
    /// <returns>The tasks' ids among them.</returns>
    private static IReadOnlyList<int> Known(IEnumerable<int> ids)
    {
        HashSet<int> named = [.. ids];
        return [.. BulkBarSamples.Tasks.Select(static task => task.Id).Where(named.Contains)];
    }
}
