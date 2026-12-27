namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// What became of a request to create, change, delete or restore an appointment. Each is an answer the caller expects
/// and shows; none is an error.
/// </summary>
/// <remarks>
/// The other records have an outcome type for each action, because they are archived before they are deleted. An
/// appointment is deleted in one step and can be brought back, so one type covers all four.
/// </remarks>
public enum AppointmentOutcome
{
    /// <summary>
    /// The appointment was created, changed, deleted or restored, as asked.
    /// </summary>
    Saved,

    /// <summary>
    /// The appointment already holds the values sent, or is already on the calendar as a restore asked, so nothing was
    /// saved.
    /// </summary>
    Unchanged,

    /// <summary>
    /// No appointment has the identifier: it never existed, or it has been deleted.
    /// </summary>
    NotFound,

    /// <summary>
    /// Another save reached the appointment after the version the request started from, so nothing was saved over it.
    /// </summary>
    Overtaken,

    /// <summary>
    /// The appointment would not end on the day it starts.
    /// </summary>
    SpansDays,

    /// <summary>
    /// The organization chosen is archived or does not exist. An appointment keeps an organization archived since.
    /// </summary>
    OrganizationUnavailable,

    /// <summary>
    /// The contact chosen is archived, does not exist, or belongs to another organization. An appointment keeps a
    /// contact who was archived or has moved since.
    /// </summary>
    ContactUnavailable,

    /// <summary>
    /// The owner chosen is archived or does not exist. An appointment keeps an owner archived since.
    /// </summary>
    OwnerUnavailable,
}
