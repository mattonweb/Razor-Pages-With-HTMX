namespace HTMX.Adapter.Customers.Extensions;

using System.Linq;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The adapter's extension method for <see cref="PhoneNumbers"/>: the first of them, which a list shows and sorts by.
/// </summary>
/// <remarks>
/// The numbers are stored in one column as a JSON array, so in a query Entity Framework turns the method into SQLite's
/// <c>json_extract</c>, which reads the array's first item. That is how this database holds them, so the method lives
/// in the adapter and is internal.
/// </remarks>
internal static class PhoneNumbersExtensions
{
    /// <summary>
    /// Gives the first number, the one to try first.
    /// </summary>
    /// <param name="numbers">The numbers.</param>
    /// <returns>The number as written, or <see langword="null"/> when there is none.</returns>
    public static string? FirstNumber(this PhoneNumbers numbers)
    {
        return numbers.Values.Length == 0 ? null : numbers.Values[0].Value;
    }
}
