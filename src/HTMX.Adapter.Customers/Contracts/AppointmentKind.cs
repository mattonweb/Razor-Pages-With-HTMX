namespace HTMX.Adapter.Customers.Contracts;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// How an appointment is held, chosen from a short fixed list. Each member's display name is the text a page shows and
/// a filter offers.
/// </summary>
public enum AppointmentKind
{
    /// <summary>
    /// Someone goes to the customer.
    /// </summary>
    [Display(Name = "Visit")]
    Visit,

    /// <summary>
    /// A conversation by telephone or video.
    /// </summary>
    [Display(Name = "Call")]
    Call,

    /// <summary>
    /// People meet, at the office or elsewhere.
    /// </summary>
    [Display(Name = "Meeting")]
    Meeting,
}
