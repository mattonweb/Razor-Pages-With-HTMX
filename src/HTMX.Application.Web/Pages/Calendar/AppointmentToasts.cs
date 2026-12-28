namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// Makes the toast that says an appointment was saved: with a warning when its owner has another at that time, and with
/// a link to it on the calendar, which may be showing another month or leave it out.
/// </summary>
public static class AppointmentToasts
{
    /// <summary>
    /// Says which other appointments an owner has in a period.
    /// </summary>
    /// <param name="appointments">Reads the owner's appointments.</param>
    /// <param name="saved">The appointment just saved, which is not another.</param>
    /// <param name="period">When it is.</param>
    /// <param name="owner">Whose it is.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The words, or <see langword="null"/> when the owner has no other then.</returns>
    public static async Task<string?> FindOverlapAsync(
        IAppointmentService appointments,
        AppointmentId saved,
        OfficePeriod period,
        UserReference owner,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        ArgumentNullException.ThrowIfNull(owner);
        AppointmentCollectionRequest sameTime = new AppointmentCollectionRequest
        {
            Period = period,
            Owner = owner.Id,
        };
        AppointmentSummary[] found = await appointments.ListAsync(sameTime, cancellationToken).ConfigureAwait(false);
        AppointmentSummary[] others = Array.FindAll(found, other => other.Id != saved);
        return others.Length == 0 ? null : AppointmentMessages.Overlap(owner.Name.Value, others);
    }

    /// <summary>
    /// Makes the toast.
    /// </summary>
    /// <param name="message">What was done.</param>
    /// <param name="overlap">The owner's other appointments then, in words, or <see langword="null"/> for none.</param>
    /// <param name="address">Where the appointment shows on the calendar, or <see langword="null"/> for no link.</param>
    /// <returns>The toast.</returns>
    public static Toast Create(string message, string? overlap, string? address)
    {
        return new Toast
        {
            Message = overlap is null ? message : $"{message} {overlap}",
            Tone = overlap is null ? ToastTone.Neutral : ToastTone.Warning,
            LinkText = address is null ? null : "Show it",
            LinkAddress = address,
        };
    }
}
