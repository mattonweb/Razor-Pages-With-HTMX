namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// How the pages show each kind of appointment: in words, and with an icon and a tone.
/// </summary>
public static class AppointmentKinds
{
    /// <summary>
    /// Gets the kinds, in the order the calendar's filter offers them.
    /// </summary>
    public static IReadOnlyList<AppointmentKind> All { get; } =
        [AppointmentKind.Visit, AppointmentKind.Call, AppointmentKind.Meeting];

    /// <summary>
    /// Names a kind, such as "Visit".
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns>Its name.</returns>
    public static string Name(AppointmentKind kind)
    {
        return kind switch
        {
            AppointmentKind.Visit =>
                "Visit",
            AppointmentKind.Call =>
                "Call",
            AppointmentKind.Meeting =>
                "Meeting",
            _ =>
                throw Unknown(kind),
        };
    }

    /// <summary>
    /// Gives the icon that stands for a kind.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The icon's name in the sprite.</returns>
    public static string Icon(AppointmentKind kind)
    {
        return kind switch
        {
            AppointmentKind.Visit =>
                "building",
            AppointmentKind.Call =>
                "phone",
            AppointmentKind.Meeting =>
                "users",
            _ =>
                throw Unknown(kind),
        };
    }

    /// <summary>
    /// Gives the tone that shows a kind, a chip's and an event calendar line's alike.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The tone.</returns>
    public static string Tone(AppointmentKind kind)
    {
        return kind switch
        {
            AppointmentKind.Visit =>
                "success",
            AppointmentKind.Call =>
                "info",
            AppointmentKind.Meeting =>
                "brand",
            _ =>
                throw Unknown(kind),
        };
    }

    /// <summary>
    /// Makes the exception for a kind the pages do not know, such as one added since.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The exception to throw.</returns>
    private static ArgumentOutOfRangeException Unknown(AppointmentKind kind)
    {
        return new ArgumentOutOfRangeException(nameof(kind), kind, "The pages show visits, calls and meetings.");
    }
}
