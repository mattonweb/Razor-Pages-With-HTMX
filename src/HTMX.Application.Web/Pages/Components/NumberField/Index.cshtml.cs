namespace HTMX.Application.Web.Pages.Components.NumberField;

using System.Globalization;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Number field page, at /components/number-field: each kind of number field as an example with its code, drawn by
/// <see cref="NumberFieldTagHelper"/>, which sits beside this page, so that the component is one folder. One example
/// prices seats in an invented workshop, whose number is in the query string, and keeps nothing.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The fewest seats that can be booked.
    /// </summary>
    public const int FewestSeats = 1;

    /// <summary>
    /// The most seats that can be booked.
    /// </summary>
    public const int MostSeats = 20;

    // What one invented seat costs, in dollars.
    private const int SeatPrice = 45;

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the number of seats as it was sent, or two when none was.
    /// </summary>
    public string Seats { get; private set; } = "2";

    /// <summary>
    /// Gets what the seats cost, or <see langword="null"/> when so many cannot be booked.
    /// </summary>
    public string? Total { get; private set; }

    /// <summary>
    /// Shows the page with the seats' price. HTMX takes the field out of the same page.
    /// </summary>
    /// <param name="seats">The number of seats, or <see langword="null"/>. It is read as text, so that what is not a
    /// number comes back as it was typed.</param>
    public void OnGet(string? seats)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        if (this.Request.Query.ContainsKey(nameof(seats)))
        {
            this.Seats = seats ?? string.Empty;
        }

        if (int.TryParse(this.Seats, NumberStyles.None, CultureInfo.InvariantCulture, out int count)
            && count is >= FewestSeats and <= MostSeats)
        {
            this.Total = (count * SeatPrice).ToString("$#,0", CultureInfo.InvariantCulture);
        }
    }
}
