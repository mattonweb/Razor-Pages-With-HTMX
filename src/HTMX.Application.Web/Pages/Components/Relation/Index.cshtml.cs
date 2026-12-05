namespace HTMX.Application.Web.Pages.Components.Relation;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Relation field page, at /components/relation: an invented project's lead, chosen in a picker, in the box that
/// <see cref="RelationTagHelper"/>, which sits beside this page, draws, so that the component is one folder. The lead
/// is in the query string, so each choice has its own address, and HTMX asks for the sample's card alone.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample field's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string SampleFieldPartial = "_SampleField";

    /// <summary>
    /// The query string's key for the lead, which the picker's radios send.
    /// </summary>
    public const string LeadKey = "lead";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own or when HTMX
    /// asked for the sample's card alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the field's button, Change or Choose, takes the focus: when HTMX asked for the
    /// sample's card alone, as the picker's Choose does, so that the keyboard is back where it was before the picker
    /// opened, since the picker it was in is gone.
    /// </summary>
    public bool ButtonFocused { get; private set; }

    /// <summary>
    /// Gets the person the field names as the lead, or <see langword="null"/> when nobody is chosen.
    /// </summary>
    public RelationSample? Lead { get; private set; }

    /// <summary>
    /// Shows the page, or the sample's card alone when HTMX asked for it, with the lead the query string names. An
    /// identifier that names nobody leaves the lead unchosen. An archived person stays the lead, as a field that chose
    /// them before they were archived does, though the picker no longer lists them.
    /// </summary>
    /// <param name="lead">The lead's identifier, as sent, if any.</param>
    /// <returns>The sample's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = LeadKey)] long? lead)
    {
        this.Lead = RelationSamples.Find(lead);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            this.ButtonFocused = true;
            return this.Partial(SampleFieldPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Says whether a person's radio in the picker is checked: the lead's, when the lead is one the picker lists.
    /// </summary>
    /// <param name="person">The person.</param>
    /// <returns><see langword="true"/> for the lead.</returns>
    public bool IsChosen(RelationSample person)
    {
        return person == this.Lead;
    }

    /// <summary>
    /// Says whether a person's radio takes the keyboard when the picker opens: the lead's, or the first radio when the
    /// picker does not list the lead, so that the keyboard starts in the list rather than on Close.
    /// </summary>
    /// <param name="person">The person.</param>
    /// <returns><see langword="true"/> for the radio the picker opens on.</returns>
    public bool OpensOn(RelationSample person)
    {
        bool leadListed = this.Lead is { Archived: false };
        return leadListed ? this.IsChosen(person) : person == RelationSamples.Choices[0];
    }
}
