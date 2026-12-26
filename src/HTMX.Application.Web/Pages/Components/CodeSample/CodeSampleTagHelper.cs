namespace HTMX.Application.Web.Pages.Components.CodeSample;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a code sample as the brand gives it, lines of code or commands in a frame under a head: <c>code-sample</c> on
/// the frame; <c>code-sample="head"</c> on the head, <c>code-sample="title"</c> on what it says the lines are, and
/// <c>code-sample="status"</c> on where "Copied" shows; <c>code-sample="code"</c> on the <c>pre</c> that holds the
/// lines, <c>code-sample="lines"</c> on the <c>code</c> inside it, <c>code-sample="line"</c> or
/// <c>code-sample="marked"</c> on each line, and <c>code-sample="prompt"</c> on a line's prompt. A value to copy that
/// is a field rather than lines, such as a link to share, has <c>code-sample="field"</c> on the element around the
/// control, its Copy and its status, and <c>code-sample="value"</c> on the control.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Code sample page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// Each line is a block that keeps its own spaces, while the <c>pre</c> and the <c>code</c> collapse theirs, so that
/// the white space a view writes between the lines draws nothing. The <c>pre</c> scrolls sideways and takes the
/// keyboard, as a region the view names by the head. The frame, each line and each prompt get <c>data-</c>
/// attributes, which the application's script finds them by to copy the lines without their prompts.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class CodeSampleTagHelper : ComponentTagHelper
{
    private const string Name = "code-sample";

    // No wider than its place, even as an item of a grid or a flex row, which would otherwise widen it to its longest
    // line, so that the lines scroll inside it rather than the window sideways.
    private const string Frame = "block min-w-0 rounded-lg border border-line bg-page";

    private const string Head = "flex items-center gap-2 border-b border-line py-1 pr-1 pl-3 text-xs font-semibold "
        + "text-fg-muted";

    private const string Title = "mr-auto min-w-0 wrap-anywhere";

    private const string Status = "font-normal";

    // The pre's own corners clip a marked line's background at the frame's bottom.
    private const string Code = "overflow-x-auto whitespace-normal rounded-b-lg px-4 py-3 font-mono text-sm";

    // As wide as the longest line, and at least the frame, so that a marked line's background crosses it whole.
    private const string Lines = "inline-block min-w-full";

    // Each line reaches across the pre's padding, so that a marked one's background fills the frame's width.
    private const string Line = "-mx-4 block whitespace-pre pr-4 pl-4";

    private const string Marked = "-mx-4 block whitespace-pre border-l-2 border-accent bg-accent-subtle pr-4 pl-3.5";

    private const string Prompt = "mr-3 inline-block w-[3ch] text-right text-fg-muted select-none";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Frame,
            "head" =>
                Head,
            "title" =>
                Title,
            "status" =>
                Status,
            "code" =>
                Code,
            "lines" =>
                Lines,
            "line" =>
                Line,
            "marked" =>
                Marked,
            "prompt" =>
                Prompt,
            "field" or "value" =>
                string.Empty,
            _ =>
                throw new InvalidOperationException(
                    "A code sample's parts are head, title, status, code, lines, line, marked, prompt, field and "
                    + $"value, or none for its frame, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The script finds the sample, its lines and their prompts by these; a class is for looks only.
        if (part is null or "field")
        {
            output.Attributes.SetAttribute("data-code-sample", string.Empty);
        }
        else if (part is "line" or "marked")
        {
            output.Attributes.SetAttribute("data-code-line", string.Empty);
        }
        else if (part == "value")
        {
            output.Attributes.SetAttribute("data-code-value", string.Empty);
        }
        else if (part == "prompt")
        {
            output.Attributes.SetAttribute("data-prompt", string.Empty);
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
        else if (part == "status")
        {
            output.Attributes.SetAttribute("role", "status");
        }
        else if (part == "code")
        {
            output.Attributes.SetAttribute("tabindex", "0");
            output.Attributes.SetAttribute("role", "region");
        }
    }
}
