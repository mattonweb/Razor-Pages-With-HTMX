namespace HTMX.Application.Web.Pages.Components.Choices;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws choices as the brand gives them, several values from a short fixed list: <c>choices</c> on the row that holds
/// them, 8px apart and wrapping, and <c>choices="choice"</c> on each label, a pill 28px high around its checkbox and
/// text, which is accented while its checkbox is checked. <c>choices="list"</c> stacks them instead, and
/// <c>choices="item"</c> on each then holds a checkbox, its label and an optional hint.
/// </summary>
/// <remarks>
/// Each pill is a label around a real checkbox, so the checkbox keeps all it does: the keyboard, the form and what a
/// screen reader says of it. The pill is drawn by what its checkbox is: <c>has-checked:</c> accents it, and the focus
/// ring goes round the pill rather than the box, taken away from the checkbox and drawn on the label that holds it.
/// In forced colors the pill keeps its border and the checkbox shows its check, and the ring takes the theme's
/// highlight. Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits
/// beside the Choices page, so that the component is one folder; the base class it shares with the other components
/// stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class ChoicesTagHelper : ComponentTagHelper
{
    private const string Name = "choices";

    private const string Row = "flex flex-wrap gap-2";

    private const string Choice = "inline-flex h-7 cursor-pointer items-center gap-1.5 rounded-full border "
        + "border-line-input px-3 text-sm has-checked:border-accent has-checked:bg-accent-subtle "
        + "has-checked:text-accent *:focus-visible:outline-none has-focus-visible:outline-2 "
        + "has-focus-visible:outline-offset-2 has-focus-visible:outline-accent "
        + "forced-colors:has-focus-visible:outline-[color:Highlight]";

    private const string List = "grid gap-2";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Row,
            "choice" =>
                Choice,
            "list" =>
                List,
            "item" =>
                StackedOption.Utilities,
            _ =>
                throw new InvalidOperationException(
                    $"Choices' part is choice, list or item, or none for the row itself, not \"{part}\"."),
        };
    }
}
