namespace HTMX.Application.Web.Pages.Components.RadioGroup;

using System.Collections.Generic;

/// <summary>
/// A way to deliver the Radio group page's invented order.
/// </summary>
public sealed record DeliveryOption
{
    /// <summary>
    /// Gets the ways there are, the one chosen from the start first.
    /// </summary>
    public static IReadOnlyList<DeliveryOption> All { get; } =
    [
        new DeliveryOption
        {
            Key = "standard",
            Name = "Standard",
            Hint = "Three to five days, $4.00.",
            Total = "$46.00",
        },
        new DeliveryOption
        {
            Key = "express",
            Name = "Express",
            Hint = "The next working day, $12.00.",
            Total = "$54.00",
        },
        new DeliveryOption
        {
            Key = "collect",
            Name = "Collect it",
            Hint = "From the depot, from tomorrow. Free.",
            Total = "$42.00",
        },
    ];

    /// <summary>
    /// Gets the value its radio button sends.
    /// </summary>
    required public string Key { get; init; }

    /// <summary>
    /// Gets its label.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets when the order arrives and what that costs.
    /// </summary>
    required public string Hint { get; init; }

    /// <summary>
    /// Gets what the order comes to, delivered this way.
    /// </summary>
    required public string Total { get; init; }
}
