namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// What the form that moves an appointment sends. The appointment keeps its length, so the form asks for no end.
/// </summary>
public sealed class MoveInput
{
    /// <summary>
    /// Gets or sets the day to move it to.
    /// </summary>
    [Display(Name = "Day")]
    [Required(ErrorMessage = "Choose a day.")]
    public DateOnly? Day { get; set; }

    /// <summary>
    /// Gets or sets the time it starts there.
    /// </summary>
    [Display(Name = "Starts")]
    [Required(ErrorMessage = "Enter when it starts.")]
    public TimeOnly? StartsAt { get; set; }

    /// <summary>
    /// Gets or sets the version the form was filled from, so that a move is never made from an appointment changed since.
    /// </summary>
    public int Version { get; set; }
}
