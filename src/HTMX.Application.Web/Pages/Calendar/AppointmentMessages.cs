namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The words for what became of saving an appointment: what the toast says, and why a save was refused.
/// </summary>
public static class AppointmentMessages
{
    /// <summary>
    /// What a day the calendar never shows is refused with.
    /// </summary>
    public const string DayRefused = "Choose a day from 2000 to 2099.";

    /// <summary>
    /// What a delete of an appointment that is not there answers.
    /// </summary>
    public const string AlreadyDeleted = "That appointment was already deleted.";

    /// <summary>
    /// Says that an appointment was moved, and to when.
    /// </summary>
    /// <param name="title">The appointment's title.</param>
    /// <param name="period">When it is now.</param>
    /// <returns>The words.</returns>
    public static string Moved(AppointmentTitle title, OfficePeriod period)
    {
        return $"\u201c{title.Value}\u201d moved to {AppointmentTimes.InWords(period)}.";
    }

    /// <summary>
    /// Says that another save reached an appointment while it was being moved.
    /// </summary>
    /// <param name="editor">Who saved it.</param>
    /// <returns>The words.</returns>
    public static string MoveOvertaken(UserReference editor)
    {
        ArgumentNullException.ThrowIfNull(editor);
        return $"{editor.Name.Value} saved this appointment while you were moving it. Check when it is now, then press "
            + "Move again if it should still move.";
    }

    /// <summary>
    /// Says what became of a delete.
    /// </summary>
    /// <param name="outcome">What the delete answered.</param>
    /// <param name="title">The appointment's title.</param>
    /// <returns>The words.</returns>
    public static string Deleted(AppointmentOutcome outcome, AppointmentTitle title)
    {
        return outcome switch
        {
            AppointmentOutcome.Saved =>
                $"\u201c{title.Value}\u201d deleted.",
            AppointmentOutcome.NotFound =>
                AlreadyDeleted,
            _ =>
                $"\u201c{title.Value}\u201d has changed since the page was shown, so it wasn't deleted. Check it, then "
                    + "try again.",
        };
    }

    /// <summary>
    /// Says what became of a delete's Undo.
    /// </summary>
    /// <param name="outcome">What the restore answered.</param>
    /// <param name="appointment">The appointment, or <see langword="null"/> when it could not come back.</param>
    /// <returns>The words.</returns>
    public static string Restored(AppointmentOutcome outcome, AppointmentSingleResponse? appointment)
    {
        if (appointment is null)
        {
            return "That appointment can't be brought back.";
        }

        string back = outcome == AppointmentOutcome.Saved ? "is back" : "is already";
        string when = AppointmentTimes.InWords(appointment.Period);
        return $"\u201c{appointment.Title.Value}\u201d {back} on the calendar, on {when}.";
    }

    /// <summary>
    /// Writes the toast's message for an appointment that was saved. It says when the appointment is, since the calendar
    /// may be showing another month or leave it out.
    /// </summary>
    /// <param name="isNew">Whether it was added, rather than changed.</param>
    /// <param name="saved">The values saved.</param>
    /// <returns>The message.</returns>
    public static string Saved(bool isNew, AppointmentValues saved)
    {
        ArgumentNullException.ThrowIfNull(saved);
        string done = isNew ? "added" : "saved";
        return $"\u201c{saved.Title.Value}\u201d {done} for {AppointmentTimes.InWords(saved.Period)}.";
    }

    /// <summary>
    /// Writes the warning that the owner has other appointments at the same time. Two at once can be meant, so nothing
    /// was refused.
    /// </summary>
    /// <param name="owner">The owner's name.</param>
    /// <param name="others">The other appointments, at least one, earliest first.</param>
    /// <returns>The warning, which names the first and counts the rest.</returns>
    public static string Overlap(string owner, IReadOnlyList<AppointmentSummary> others)
    {
        ArgumentNullException.ThrowIfNull(others);
        AppointmentSummary first = others[0];
        string start = AppointmentTimes.TimeOf(first.Period.Start);
        string end = AppointmentTimes.TimeOf(first.Period.End);
        string more = others.Count == 1 ? string.Empty : $", and {others.Count - 1} more";
        return $"{owner} also has \u201c{first.Title.Value}\u201d then, {start} to {end}{more}.";
    }

    /// <summary>
    /// Says that another save reached the appointment first.
    /// </summary>
    /// <param name="editor">Who saved it, who may be the same user, from another tab.</param>
    /// <returns>The message above the form.</returns>
    public static string Overtaken(UserReference editor)
    {
        ArgumentNullException.ThrowIfNull(editor);
        return $"{editor.Name.Value} saved this appointment while you were editing it. Your changes are still here, and "
            + "the saved values are shown under the fields that differ. Save again only if yours should replace theirs.";
    }
}
