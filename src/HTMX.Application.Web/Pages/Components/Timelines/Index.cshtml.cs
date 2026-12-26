namespace HTMX.Application.Web.Pages.Components.Timelines;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

/// <summary>
/// The Timeline page, at /components/timeline: an invented depot's versions, newest first, in the timeline that
/// <see cref="TimelineTagHelper"/> draws, which sits beside this page, so that the component is one folder. Rolling
/// back works as it does on a record's History tab, but the sample keeps nothing: each roll-back is a version number
/// in the page's address, from which <see cref="TimelineSample"/> makes the versions again. An example shows the same
/// component as an activity log, <see cref="ActivityLog"/>, whose older events Show more adds.
/// </summary>
/// <remarks>
/// A roll-back posts to the RollBack handler at the address of the timeline it was pressed on. HTMX gets the sample's
/// card with the new version at the top and a toast with Undo, and the new address is pushed; without HTMX the post
/// redirects to the new address, the toast waiting in TempData for one page.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample's card, within the page or in a roll-back's answer.
    /// </summary>
    public const string SamplePartial = "_SampleTimeline";

    /// <summary>
    /// The partial view a roll-back answers HTMX with: the sample's card and a toast.
    /// </summary>
    public const string RolledBackPartial = "_SampleRolledBack";

    /// <summary>
    /// The query string's key, which holds one value for each roll-back made: the version it went back to.
    /// </summary>
    public const string BackKey = "back";

    /// <summary>
    /// The view of the activity log, alone in answer to HTMX or within the page.
    /// </summary>
    public const string ActivityExample = "_ActivityExample";

    // The query string's key for how many of the log's events show.
    private const string ShownKey = "shown";

    // The page's address, which its route gives it.
    private const string Address = "/components/timeline";

    // The element a roll-back's answer, and its toast's Undo, replace.
    private const string Target = "#sample-timeline";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the sample's heading takes the focus, as it does after a roll-back with HTMX:
    /// the dialog and the button that opened it are gone with the card the answer replaced.
    /// </summary>
    public bool SampleFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says what a roll-back did, if one was just made.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Gets or sets how many of the activity log's events the query string asks for.
    /// </summary>
    [BindProperty(SupportsGet = true, Name = ShownKey)]
    public int? Shown { get; set; }

    /// <summary>
    /// Gets how many of the activity log's events show: four at first, and never more than there are.
    /// </summary>
    public int EventsShown => Math.Clamp(this.Shown ?? ActivityLog.Step, ActivityLog.Step, ActivityLog.All.Count);

    /// <summary>
    /// Gets the number of the first event Show more added, which takes the keyboard, or <see langword="null"/> when the
    /// page was loaded whole.
    /// </summary>
    public int? FirstAdded { get; private set; }

    /// <summary>
    /// Gets the page's address with the log's next events, at the first of them, keeping the sample's roll-backs.
    /// </summary>
    public string MoreAddress => WithShown(AddressOf(this.Kept), this.EventsShown + ActivityLog.Step)
        + "#event-" + Number(this.EventsShown + 1);

    /// <summary>
    /// Gets the address HTMX asks for the log alone, with its next events.
    /// </summary>
    public string MoreRequest =>
        WithShown(AddressOf(this.Kept, "Activity"), this.EventsShown + ActivityLog.Step);

    /// <summary>
    /// Gets the roll-backs made to the sample, in order.
    /// </summary>
    public IReadOnlyList<int> Kept { get; private set; } = [];

    /// <summary>
    /// Gets the sample's versions as the timeline draws them.
    /// </summary>
    public Timeline Timeline { get; private set; } = Draw([]);

    /// <summary>
    /// Writes the sample's address after its roll-backs, one <c>back</c> value each, in order.
    /// </summary>
    /// <param name="kept">The roll-backs made, in order.</param>
    /// <param name="handler">The handler the address names, or <see langword="null"/> for the page.</param>
    /// <returns>The address, such as /components/timeline?back=2.</returns>
    public static string AddressOf(IReadOnlyList<int> kept, string? handler = null)
    {
        List<KeyValuePair<string, string?>> query = [];
        if (handler is not null)
        {
            query.Add(new KeyValuePair<string, string?>("handler", handler));
        }

        query.AddRange(kept.Select(static to => new KeyValuePair<string, string?>(BackKey, Number(to))));
        return Address + QueryString.Create(query).ToUriComponent();
    }

    /// <summary>
    /// Shows the sample after the roll-backs its address names, with the toast a roll-back without HTMX left.
    /// </summary>
    /// <param name="back">The version each roll-back went back to, in order.</param>
    public void OnGet([FromQuery(Name = BackKey)] int[]? back)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, Target);
        this.Kept = TimelineSample.Kept(back ?? []);
        this.Timeline = Draw(this.Kept);
    }

    /// <summary>
    /// Answers HTMX with the activity log alone, its next events showing and the keyboard on the first of them.
    /// </summary>
    /// <param name="back">The version each roll-back went back to, which the log's links keep.</param>
    /// <returns>The log.</returns>
    public IActionResult OnGetActivity([FromQuery(Name = BackKey)] int[]? back)
    {
        this.Kept = TimelineSample.Kept(back ?? []);
        this.FirstAdded = ((this.EventsShown - 1) / ActivityLog.Step * ActivityLog.Step) + 1;
        return this.Partial(ActivityExample, this);
    }

    /// <summary>
    /// Rolls the sample back to an earlier version, as a new version: answers HTMX with the sample's card and a toast,
    /// and pushes the new address, or redirects to it without HTMX. A roll-back the sample cannot make, or one made
    /// from a version that is no longer the current one, is refused.
    /// </summary>
    /// <param name="to">The version to go back to.</param>
    /// <param name="version">The version the timeline showed as current.</param>
    /// <param name="back">The roll-backs already made, from the address of the timeline it was pressed on.</param>
    /// <returns>The sample's card and a toast, a redirect, or 400 Bad Request.</returns>
    public IActionResult OnPostRollBack(int to, int version, [FromQuery(Name = BackKey)] int[]? back)
    {
        IReadOnlyList<int> kept = TimelineSample.Kept(back ?? []);
        if (version != TimelineSample.Current(kept).Value || !TimelineSample.CanRollBack(kept, to))
        {
            return this.BadRequest();
        }

        int[] next = [.. kept, to];

        // Undo rolls back again, to the version this one replaced, from the version the roll-back made.
        string? undo = TimelineSample.CanRollBack(next, version)
            ? AddressOf(next, "RollBack") + $"&to={Number(version)}&version={Number(version + 1)}"
            : null;
        Toast toast = new Toast
        {
            Message = $"Rolled back to version {to}, as version {version + 1}. Only the address keeps it.",
            UndoAction = undo,
            UndoTarget = Target,
        };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.Redirect(AddressOf(next));
        }

        HtmxHeaders.PushAddress(this.Response, AddressOf(next));
        this.Timeline = Draw(next);
        this.Toast = toast;
        this.SampleFocused = true;
        return this.Partial(RolledBackPartial, this);
    }

    /// <summary>
    /// Makes the timeline of the sample after its roll-backs, whose roll-backs post to the address that names them.
    /// </summary>
    /// <param name="kept">The roll-backs made, in order.</param>
    /// <returns>The timeline.</returns>
    private static Timeline Draw(IReadOnlyList<int> kept)
    {
        return new Timeline
        {
            RecordName = TimelineSample.NameNow(kept),
            Current = TimelineSample.Current(kept),
            Entries = RecordChanges.Entries(TimelineSample.NewestFirst(kept), active: true),
            RollBackAction = AddressOf(kept, "RollBack"),
            Target = Target,
        };
    }

    /// <summary>
    /// Adds how many of the log's events show to an address.
    /// </summary>
    /// <param name="address">The address, with or without a query string.</param>
    /// <param name="shown">How many events.</param>
    /// <returns>The address with both.</returns>
    private static string WithShown(string address, int shown)
    {
        return QueryHelpers.AddQueryString(address, ShownKey, Number(shown));
    }

    /// <summary>
    /// Writes a version number for the address.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <returns>Its figures.</returns>
    private static string Number(int number)
    {
        return number.ToString(CultureInfo.InvariantCulture);
    }
}
