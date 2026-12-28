namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.ComponentModel.DataAnnotations;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// An appointment's values as its form posts them, and the rules each must pass on its own. The rules that need more
/// than one value, or the records an appointment can name, are <see cref="AppointmentFormModel"/>'s.
/// </summary>
public sealed class AppointmentInput
{
    /// <summary>
    /// Gets or sets what the appointment is about.
    /// </summary>
    [Display(Name = "Title")]
    [Required(ErrorMessage = "Enter a title.")]
    [StringLength(100, ErrorMessage = "Keep the title to 100 characters or fewer.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets how the appointment is held.
    /// </summary>
    [Display(Name = "Kind")]
    [EnumDataType(typeof(AppointmentKind), ErrorMessage = "Choose a visit, a call or a meeting.")]
    public AppointmentKind Kind { get; set; }

    /// <summary>
    /// Gets or sets the day, by the office's calendar, or <see langword="null"/> when the field is left empty.
    /// </summary>
    [Display(Name = "Day")]
    [Required(ErrorMessage = "Choose a day.")]
    public DateOnly? Day { get; set; }

    /// <summary>
    /// Gets or sets when the appointment starts, by the office's clock, or <see langword="null"/> when the field is
    /// left empty.
    /// </summary>
    [Display(Name = "Starts")]
    [Required(ErrorMessage = "Enter when it starts.")]
    public TimeOnly? StartsAt { get; set; }

    /// <summary>
    /// Gets or sets when the appointment ends, by the office's clock, or <see langword="null"/> when the field is left
    /// empty.
    /// </summary>
    [Display(Name = "Ends")]
    [Required(ErrorMessage = "Enter when it ends.")]
    public TimeOnly? EndsAt { get; set; }

    /// <summary>
    /// Gets or sets the organization, as typed: its name, or enough of it to name one.
    /// </summary>
    [Display(Name = "Organization")]
    [Required(ErrorMessage = "Choose an organization.")]
    public string? Organization { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the suggestion chosen, which only tells apart organizations of one name: the text
    /// is what counts.
    /// </summary>
    public long? OrganizationId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the person the appointment is with, or <see langword="null"/> for no one in
    /// particular.
    /// </summary>
    [Display(Name = "Contact")]
    public long? ContactId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user whose appointment it is.
    /// </summary>
    [Display(Name = "Owner")]
    [Required(ErrorMessage = "Choose whose appointment it is.")]
    public long? OwnerId { get; set; }

    /// <summary>
    /// Gets or sets the version the form was filled from, which the form carries in a hidden field, or 0 for a new
    /// appointment.
    /// </summary>
    public int Version { get; set; }
}
