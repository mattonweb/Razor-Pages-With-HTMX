namespace HTMX.Application.Web.Pages.Components.Stat;

using System.Collections.Generic;

/// <summary>
/// The invented figures the Stat page shows, four for each period, in the same order in each.
/// </summary>
public static class StatSamples
{
    private static readonly IReadOnlyList<StatSample> Week =
    [
        new StatSample { Label = "New organizations", Figure = 3, Before = 2 },
        new StatSample { Label = "Contacts added", Figure = 11, Before = 11 },
        new StatSample { Label = "Notes written", Figure = 24, Before = 31 },
        new StatSample { Label = "Open requests", Figure = 5, Before = 4 },
    ];

    private static readonly IReadOnlyList<StatSample> Month =
    [
        new StatSample { Label = "New organizations", Figure = 12, Before = 9 },
        new StatSample { Label = "Contacts added", Figure = 47, Before = 41 },
        new StatSample { Label = "Notes written", Figure = 96, Before = 110 },
        new StatSample { Label = "Open requests", Figure = 5, Before = 7 },
    ];

    private static readonly IReadOnlyList<StatSample> Year =
    [
        new StatSample { Label = "New organizations", Figure = 131, Before = 118 },
        new StatSample { Label = "Contacts added", Figure = 512, Before = 468 },
        new StatSample { Label = "Notes written", Figure = 1180, Before = 1032 },
        new StatSample { Label = "Open requests", Figure = 5, Before = 12 },
    ];

    /// <summary>
    /// Gives the figures for a period.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <returns>Its four figures.</returns>
    public static IReadOnlyList<StatSample> For(StatPeriod period)
    {
        return period switch
        {
            StatPeriod.Week =>
                Week,
            StatPeriod.Year =>
                Year,
            _ =>
                Month,
        };
    }
}
