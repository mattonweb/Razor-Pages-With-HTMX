namespace HTMX.Test.Unit.Application.Web.Pages.Components.Switch;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Switch;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="SwitchTagHelper"/> class: the utilities the
/// switch and its label get, that a part it does not have is refused, and that it takes away the required mark.
/// </summary>
[TestClass]
public sealed class SwitchTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the switch and its label get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the switch itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "w-9", DisplayName = "The track, 36px wide")]
    [DataRow("", "h-5", DisplayName = "The track, 20px high")]
    [DataRow("", "rounded-full", DisplayName = "The track, fully rounded")]
    [DataRow("", "appearance-none", DisplayName = "The track, free of the browser's own look")]
    [DataRow("", "bg-line-input", DisplayName = "The track, in the input border's color when off")]
    [DataRow("", "checked:bg-accent-fill", DisplayName = "The track, in the accent when on")]
    [DataRow("", "before:size-4", DisplayName = "The knob, 16px")]
    [DataRow("", "before:top-0.5", DisplayName = "The knob, 2px inside the track")]
    [DataRow("", "checked:before:translate-x-4", DisplayName = "The knob, slid 16px when on")]
    [DataRow("", "forced-colors:border", DisplayName = "The track, a border in forced colors")]
    [DataRow(
        "",
        "forced-colors:checked:bg-[color:Highlight]",
        DisplayName = "The track, the highlight in forced colors when on")]
    [DataRow("label", "min-h-control", DisplayName = "The label, at least as high as a control")]
    [DataRow("label", "gap-2", DisplayName = "The label, its text 8px after the track")]
    [DataRow("label", "cursor-pointer", DisplayName = "The label, the click target")]
    [DataRow("", "disabled:bg-neutral-line", DisplayName = "The track, disabled and off")]
    [DataRow("", "disabled:checked:bg-fg-disabled", DisplayName = "The track, disabled and on")]
    [DataRow("label", "has-disabled:text-fg-disabled", DisplayName = "The label of a disabled switch")]
    [DataRow("hint", "pl-11", DisplayName = "The hint, in line with the label's text")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("switch")
            : new TagHelperAttribute("switch", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SwitchTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the switch does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("switch", new HtmlString("knob"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new SwitchTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The knob is drawn by the switch itself, not a part, so knob should be refused.");
    }

    /// <summary>
    /// Unit test to verify that the switch takes away the required mark ASP.NET gives a <c>bool</c>, and the
    /// <c>data-val</c> with it when nothing else is left to validate, but leaves another rule and its label alone.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the switch itself.</param>
    /// <param name="other">Another validation rule on the element, or an empty name for none.</param>
    /// <param name="expected">The validation attributes left, in order.</param>
    [TestMethod]
    [DataRow("", "", "", DisplayName = "The switch, with only the required mark")]
    [DataRow("", "data-val-range", "data-val,data-val-range", DisplayName = "The switch, with another rule")]
    [DataRow("label", "", "data-val,data-val-required", DisplayName = "The label, left alone")]
    public void Process_ValidationAttributes_TakesAwayTheRequiredMark(string part, string other, string expected)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("switch")
            : new TagHelperAttribute("switch", new HtmlString(part));
        TagHelperAttribute[] validation = other.Length == 0
            ? [new TagHelperAttribute("data-val", "true"), new TagHelperAttribute("data-val-required", "Required.")]
            :
            [
                new TagHelperAttribute("data-val", "true"),
                new TagHelperAttribute("data-val-required", "Required."),
                new TagHelperAttribute(other, "Out of range."),
            ];

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SwitchTagHelper(), attribute, validation);
        string left = string.Join(
            ",",
            output.Attributes
                .Where(static found => found.Name.StartsWith("data-val", StringComparison.Ordinal))
                .Select(static found => found.Name));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            left,
            "The switch should lose its required mark, and data-val with it when no other rule is left.");
    }

    /// <summary>
    /// Unit test to verify that the switch runs after ASP.NET's input tag helper, which runs at 0, so that the
    /// validation attributes it writes are there to take away.
    /// </summary>
    [TestMethod]
    public void Order_Always_RunsAfterTheInputTagHelper()
    {
        // Arrange (Given)
        SwitchTagHelper helper = new SwitchTagHelper();

        // Act (When)
        int order = helper.Order;

        // Assert (Then)
        Assert.IsGreaterThan(
            0,
            order,
            "The switch should run after the input tag helper.");
    }

    #endregion Public Methods
}
