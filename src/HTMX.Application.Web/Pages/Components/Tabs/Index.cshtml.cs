namespace HTMX.Application.Web.Pages.Components.Tabs;

using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Tabs page, at /components/tabs: a sample record whose tabs, drawn by <see cref="TabsTagHelper"/>, which sits
/// beside this page, so that the component is one folder, each show one of its sections. The section is in the query
/// string, so each has its own address, and HTMX asks for the record's card alone.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample record's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string SampleRecordPartial = "_SampleRecord";

    /// <summary>
    /// The query string's key for the section the sample record shows.
    /// </summary>
    public const string SectionKey = "section";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own or when HTMX
    /// asked for the sample record alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the section the sample record shows.
    /// </summary>
    public TabsSection Section { get; private set; } = TabsSection.Details;

    /// <summary>
    /// Writes the query string of a tab's link, which names its section, and leaves the first section's out, so that
    /// the page has one address for it.
    /// </summary>
    /// <param name="section">The tab's section.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> SectionRouteValues(TabsSection section)
    {
        Dictionary<string, string> values = [];
        ListQuery.AddUnlessDefault(values, SectionKey, ListQuery.Name(section), ListQuery.Name(TabsSection.Details));
        return values;
    }

    /// <summary>
    /// Shows the page, or the sample record's card alone when HTMX asked for it, with the section the query string
    /// names. A section it does not know falls back to the first, the details.
    /// </summary>
    /// <param name="section">The section, as sent.</param>
    /// <returns>The sample record's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = SectionKey)] string? section)
    {
        this.Section = ListQuery.ParseOrDefault(section, TabsSection.Details);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(SampleRecordPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Says whether a tab's section is the one shown, for its <c>aria-current</c> attribute.
    /// </summary>
    /// <param name="section">The tab's section.</param>
    /// <returns><c>page</c> for the section shown, and <see langword="null"/> for the others, which leaves the
    /// attribute out.</returns>
    public string? AriaCurrent(TabsSection section)
    {
        return section == this.Section ? "page" : null;
    }
}
