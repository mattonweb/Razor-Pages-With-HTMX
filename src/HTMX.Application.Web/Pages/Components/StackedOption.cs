namespace HTMX.Application.Web.Pages.Components;

/// <summary>
/// The utilities of one stacked option, a radio button or a checkbox before its label with a hint under the label, which
/// the radio group and stacked choices draw alike.
/// </summary>
/// <remarks>
/// The hint is outside the label, so that it is the control's description and not part of its name. Tailwind finds the
/// class names it generates by reading this file, so each is written out whole.
/// </remarks>
internal static class StackedOption
{
    /// <summary>
    /// The utilities of the element that holds the control, its label and its hint.
    /// </summary>
    internal const string Utilities =
        "grid grid-cols-[auto_1fr] items-center gap-x-2 [&>label]:cursor-pointer [&>label]:py-0.5 [&>p]:col-start-2 "
        + "has-disabled:[&>label]:cursor-not-allowed has-disabled:[&>label]:text-fg-disabled";
}
