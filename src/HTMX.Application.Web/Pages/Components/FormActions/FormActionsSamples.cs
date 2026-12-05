namespace HTMX.Application.Web.Pages.Components.FormActions;

using System;

/// <summary>
/// The invented project the Form action bar page's sample form edits.
/// </summary>
public static class FormActionsSamples
{
    /// <summary>
    /// Gets Atlas, an invented project with a value in every field, so that its form is long enough for the action bar
    /// to stick above the bottom of the window while the form scrolls.
    /// </summary>
    public static FormActionsSample Atlas { get; } = new FormActionsSample
    {
        Name = "Atlas",
        Code = "ATL",
        Lead = "Pat Example",
        Starts = new DateOnly(2027, 3, 1),
        Ends = new DateOnly(2027, 9, 30),
        Summary = "An invented project, which this page edits to show the form action bar. Nothing typed here is kept.",
        Goals = "Show the bar at the end of a long form, sticking above the window's bottom while the form scrolls.",
        Risks = "None worth naming: nothing here is real, and every button in the bar keeps nothing.",
    };
}
