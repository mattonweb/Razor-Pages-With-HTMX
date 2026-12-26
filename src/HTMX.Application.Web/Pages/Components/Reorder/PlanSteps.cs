namespace HTMX.Application.Web.Pages.Components.Reorder;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// The steps of the invented day, and the two ways their order changes.
/// </summary>
public static class PlanSteps
{
    /// <summary>
    /// Gets the steps, in the order they start in.
    /// </summary>
    public static IReadOnlyList<PlanStep> All { get; } =
    [
        new PlanStep { Id = 10001, Title = "Load the van", About = "Alex Placeholder, 15 minutes" },
        new PlanStep { Id = 10002, Title = "Set up the room", About = "Everyone, half an hour" },
        new PlanStep { Id = 10003, Title = "Test the sound", About = "Jordan Demo, 10 minutes" },
        new PlanStep { Id = 10004, Title = "Welcome the guests", About = "Pat Example, from 9:30" },
        new PlanStep { Id = 10005, Title = "Serve lunch", About = "Sam Sample, at noon" },
    ];

    /// <summary>
    /// Puts the steps in the order given. An id no step has is left out, and a step not named comes after those that
    /// are, so that whatever is sent, every step is there once.
    /// </summary>
    /// <param name="ids">The ids, in order.</param>
    /// <returns>The steps.</returns>
    public static IReadOnlyList<PlanStep> InOrder(IEnumerable<long> ids)
    {
        return
        [
            .. ids.Concat(All.Select(static step => step.Id))
                .Distinct()
                .Select(static id => All.FirstOrDefault(step => step.Id == id))
                .OfType<PlanStep>(),
        ];
    }

    /// <summary>
    /// Moves a step one place up or down. One that is already first or last stays.
    /// </summary>
    /// <param name="steps">The steps.</param>
    /// <param name="id">The id of the step to move.</param>
    /// <param name="by">-1 for up, or 1 for down.</param>
    /// <returns>The steps after it.</returns>
    public static IReadOnlyList<PlanStep> Move(IReadOnlyList<PlanStep> steps, long id, int by)
    {
        ArgumentNullException.ThrowIfNull(steps);
        List<PlanStep> moved = [.. steps];
        int from = moved.FindIndex(step => step.Id == id);
        if (from < 0)
        {
            return steps;
        }

        PlanStep step = moved[from];
        moved.RemoveAt(from);
        moved.Insert(Math.Clamp(from + by, 0, moved.Count), step);
        return moved;
    }
}
