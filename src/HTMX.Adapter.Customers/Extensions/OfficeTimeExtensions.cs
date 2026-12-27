namespace HTMX.Adapter.Customers.Extensions;

using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The adapter's extension methods for <see cref="OfficeTime"/>: how office times order, so that a query can ask for
/// the appointments that overlap a period.
/// </summary>
/// <remarks>
/// As for <see cref="ContactIdExtensions"/>, Entity Framework turns each one into a plain comparison on the bare column
/// in a query, as <see cref="Data.ComparisonTranslations"/> teaches it; in memory they compare the dates.
/// </remarks>
internal static class OfficeTimeExtensions
{
    /// <summary>
    /// Says whether one time is earlier than another.
    /// </summary>
    /// <param name="left">The first time.</param>
    /// <param name="right">The second time.</param>
    /// <returns><see langword="true"/> when the first is earlier.</returns>
    public static bool IsLessThan(this OfficeTime left, OfficeTime right)
    {
        return left.Value < right.Value;
    }

    /// <summary>
    /// Says whether one time is later than another.
    /// </summary>
    /// <param name="left">The first time.</param>
    /// <param name="right">The second time.</param>
    /// <returns><see langword="true"/> when the first is later.</returns>
    public static bool IsGreaterThan(this OfficeTime left, OfficeTime right)
    {
        return left.Value > right.Value;
    }

    /// <summary>
    /// Says whether one time is earlier than another or the same.
    /// </summary>
    /// <param name="left">The first time.</param>
    /// <param name="right">The second time.</param>
    /// <returns><see langword="true"/> when the first is earlier or the same.</returns>
    public static bool IsLessThanOrEqualTo(this OfficeTime left, OfficeTime right)
    {
        return left.Value <= right.Value;
    }

    /// <summary>
    /// Says whether one time is later than another or the same.
    /// </summary>
    /// <param name="left">The first time.</param>
    /// <param name="right">The second time.</param>
    /// <returns><see langword="true"/> when the first is later or the same.</returns>
    public static bool IsGreaterThanOrEqualTo(this OfficeTime left, OfficeTime right)
    {
        return left.Value >= right.Value;
    }
}
