namespace HTMX.Application.Web.Pages.Components.Field;

using System;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Marks a required control the way the brand asks, so that it says it is required: <c>aria-required="true"</c>,
/// which a screen reader announces with the control's name. A control is required when the framework's own tag helpers
/// gave it <c>data-val-required</c>, which they write for <c>[Required]</c> and for a value that cannot be empty, and
/// by which the field's tag helper draws its asterisk; they run at the order -1000, and this one at the default, 0,
/// after them.
/// </summary>
/// <remarks>
/// <para>
/// It says so in ARIA rather than with the <c>required</c> attribute, which would have the browser refuse to send a
/// form with the control empty, so that the server could not answer with its own messages, as each form here does,
/// with HTMX and without it.
/// </para>
/// <para>
/// A hidden input, a checkbox and a radio are left alone: a hidden input is not read; a checkbox for a
/// <see cref="bool"/> carries the attribute though it always has a value; and what is required of a radio is its
/// group, not the radio. A control whose view gave it <c>aria-required</c> keeps the view's.
/// </para>
/// <para>
/// It is half of what the brand's field asks of a required control, so it sits beside the field's tag helper, which
/// draws the other half, the asterisk, for sight alone, and beside the Field page, whose sample form shows both.
/// </para>
/// </remarks>
[HtmlTargetElement("input", Attributes = ForAttributeName)]
[HtmlTargetElement("select", Attributes = ForAttributeName)]
[HtmlTargetElement("textarea", Attributes = ForAttributeName)]
public sealed class RequiredControlTagHelper : TagHelper
{
    private const string ForAttributeName = "asp-for";
    private const string AriaRequired = "aria-required";
    private const string ValidationRequired = "data-val-required";

    // The kinds of input that are left alone, whatever the framework wrote on them.
    private static readonly string[] LeftAlone = ["hidden", "checkbox", "radio"];

    /// <summary>
    /// Marks the control required when the framework's tag helpers found its field required, and leaves it alone
    /// otherwise.
    /// </summary>
    /// <param name="context">The element as Razor read it.</param>
    /// <param name="output">The element as it will be written.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        TagHelperAttributeList attributes = output.Attributes;
        if (!attributes.ContainsName(ValidationRequired)
            || attributes.ContainsName(AriaRequired)
            || IsLeftAlone(attributes))
        {
            return;
        }

        attributes.SetAttribute(AriaRequired, "true");
    }

    /// <summary>
    /// Says whether the control is a kind of input that is left alone: hidden, a checkbox or a radio.
    /// </summary>
    /// <param name="attributes">The control's attributes.</param>
    /// <returns><see langword="true"/> when the control is one of those kinds.</returns>
    private static bool IsLeftAlone(TagHelperAttributeList attributes)
    {
        if (!attributes.TryGetAttribute("type", out TagHelperAttribute? type))
        {
            return false;
        }

        string? kind = Convert.ToString(type.Value, CultureInfo.InvariantCulture);
        return LeftAlone.Contains(kind, StringComparer.OrdinalIgnoreCase);
    }
}
