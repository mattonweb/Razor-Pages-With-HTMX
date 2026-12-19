namespace HTMX.Application.Web.Pages.Components.Diffs;

using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Diff page, at /components/diff: what changed between two versions of an invented contact, chosen in a form, in
/// the diff that <see cref="DiffTagHelper"/> draws, which sits beside this page, so that the component is one folder.
/// </summary>
/// <remarks>
/// The two versions are in the query string, <c>from</c> and <c>to</c>, so each comparison has its own address. HTMX
/// sends the form as a version changes and asks for the sample's card alone; without HTMX the form's Apply button
/// sends it and the page loads.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string SamplePartial = "_SampleDiff";

    /// <summary>
    /// The query string's key for the version whose values are before.
    /// </summary>
    public const string FromKey = "from";

    /// <summary>
    /// The query string's key for the version whose values are after.
    /// </summary>
    public const string ToKey = "to";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when HTMX asked for the sample's card alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the version whose values are before: the one before the newest unless the address names another.
    /// </summary>
    public int From { get; private set; } = DiffSample.Newest - 1;

    /// <summary>
    /// Gets the version whose values are after: the newest unless the address names another.
    /// </summary>
    public int To { get; private set; } = DiffSample.Newest;

    /// <summary>
    /// Gets what changed between the two versions, as the diff draws it.
    /// </summary>
    public Diff Diff { get; private set; } = Draw(DiffSample.Newest - 1, DiffSample.Newest);

    /// <summary>
    /// Names a version as its option and the diff's headings show it, such as Version 4 (current).
    /// </summary>
    /// <param name="number">The version's number.</param>
    /// <returns>Its name.</returns>
    public static string VersionName(int number)
    {
        string name = "Version " + number.ToString(CultureInfo.InvariantCulture);
        return number == DiffSample.Newest ? name + " (current)" : name;
    }

    /// <summary>
    /// Shows the page, or the sample's card alone when HTMX asked for it, comparing the two versions the query string
    /// names. A number that names no version is passed over for the one the page starts with.
    /// </summary>
    /// <param name="from">The version whose values are before, as sent.</param>
    /// <param name="to">The version whose values are after, as sent.</param>
    /// <returns>The sample's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = FromKey)] int? from, [FromQuery(Name = ToKey)] int? to)
    {
        this.From = from is int before && DiffSample.IsVersion(before) ? before : DiffSample.Newest - 1;
        this.To = to is int after && DiffSample.IsVersion(after) ? after : DiffSample.Newest;
        this.Diff = Draw(this.From, this.To);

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
    /// Makes the diff between two versions, headed by their names.
    /// </summary>
    /// <param name="from">The version whose values are before.</param>
    /// <param name="to">The version whose values are after.</param>
    /// <returns>The diff.</returns>
    private static Diff Draw(int from, int to)
    {
        return new Diff
        {
            Caption = string.Create(
                CultureInfo.InvariantCulture,
                $"What changed from version {from} to version {to}"),
            BeforeHeading = VersionName(from),
            AfterHeading = VersionName(to),
            Changes = DiffSample.Changes(from, to),
        };
    }
}
