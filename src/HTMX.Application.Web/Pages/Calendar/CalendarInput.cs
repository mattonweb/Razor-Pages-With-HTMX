namespace HTMX.Application.Web.Pages.Calendar;

/// <summary>
/// The calendar's query string, as the browser sent it. Every value is optional, and is kept as sent until the page
/// turns it into a view; <see cref="CalendarQuery"/> says how each is written.
/// </summary>
public sealed class CalendarInput
{
    /// <summary>
    /// Gets or sets the month to show, such as <c>2026-12</c>.
    /// </summary>
    public string? Month { get; set; }

    /// <summary>
    /// Gets or sets the kind of appointment to keep, such as <c>visit</c>.
    /// </summary>
    public string? Kind { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user whose appointments to keep.
    /// </summary>
    public long? Owner { get; set; }

    /// <summary>
    /// Gets or sets the organization to keep, as typed: its name, or enough of it to name one.
    /// </summary>
    public string? Organization { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the appointment whose side panel is open.
    /// </summary>
    public long? Appointment { get; set; }

    /// <summary>
    /// Gets or sets the day whose whole list is open, such as <c>2026-12-28</c>.
    /// </summary>
    public string? Day { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the organization whose Calendar tab a form or an action was opened from, which is
    /// where it goes back to. Only the forms' and the actions' addresses have it.
    /// </summary>
    public long? OrganizationTab { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the contact whose Calendar tab a form or an action was opened from, as
    /// <see cref="OrganizationTab"/> is an organization's.
    /// </summary>
    public long? ContactTab { get; set; }
}
