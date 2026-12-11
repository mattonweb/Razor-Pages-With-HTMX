namespace HTMX.Application.Web.Pages.Components.Stack;

using System.Collections.Generic;

/// <summary>
/// The tips on the Stack page, read one at a time, in order.
/// </summary>
public static class StackTips
{
    /// <summary>
    /// Gets every tip, in order.
    /// </summary>
    public static IReadOnlyList<StackTip> All { get; } =
    [
        new StackTip
        {
            Title = "Every view has an address",
            Text = "A filter, a page of a list or a tip like this one is in the address, so it can be shared and kept.",
        },
        new StackTip
        {
            Title = "Back goes back",
            Text = "Each view HTMX draws is pushed to the browser's history, so Back and Forward step through them.",
        },
        new StackTip
        {
            Title = "Nothing needs script",
            Text = "With script turned off every link and form still works; HTMX only makes them quicker.",
        },
        new StackTip
        {
            Title = "The keyboard comes first",
            Text = "When part of a page is drawn again, the keyboard stays where it was or goes where the work goes on.",
        },
        new StackTip
        {
            Title = "The data is invented",
            Text = "Every organization, contact and user here is made up, and the database starts afresh each time.",
        },
    ];
}
