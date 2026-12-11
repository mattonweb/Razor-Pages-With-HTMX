namespace HTMX.Test.Unit.Application.Web.Pages.Components.Indicator;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Indicator;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndicatorTagHelper"/> class: the utilities the
/// holder, the badge and the dot get, that the badge and the dot are hidden from assistive technology, and that a part
/// the indicator does not have is refused.
/// </summary>
[TestClass]
public sealed class IndicatorTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the holder and each part get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "relative", DisplayName = "The holder, for the badge to sit on")]
    [DataRow("badge", "absolute", DisplayName = "The badge, over the holder")]
    [DataRow("badge", "-translate-y-1/2", DisplayName = "The badge, centered on the corner")]
    [DataRow("badge", "min-w-5", DisplayName = "The badge, at least 20px wide")]
    [DataRow("badge", "bg-accent-fill", DisplayName = "The badge, in the accent color")]
    [DataRow("badge", "border-surface", DisplayName = "The badge, parted by the surface's color")]
    [DataRow("dot", "size-2.5", DisplayName = "The dot, 10px")]
    [DataRow("dot", "bg-danger-fill", DisplayName = "The dot, in the danger color")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new IndicatorTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the badge and the dot are hidden from assistive technology, and the holder is not.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="hidden">Whether it should be hidden.</param>
    [TestMethod]
    [DataRow("", false, DisplayName = "The holder, read")]
    [DataRow("badge", true, DisplayName = "The badge, hidden")]
    [DataRow("dot", true, DisplayName = "The dot, hidden")]
    public void Process_APart_IsHiddenOnlyWhenItIsTheMark(string part, bool hidden)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new IndicatorTagHelper(), attribute);
        bool said = output.Attributes.TryGetAttribute("aria-hidden", out TagHelperAttribute? value)
            && value.Value?.ToString() == "true";

        // Assert (Then)
        Assert.AreEqual(
            hidden,
            said,
            "Only the badge and the dot should be hidden from assistive technology.");
    }

    /// <summary>
    /// Unit test to verify that a part the indicator does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("ring");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new IndicatorTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An indicator's parts are badge and dot, so ring should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the indicator attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the holder.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("indicator")
            : new TagHelperAttribute("indicator", new HtmlString(part));
    }

    #endregion Private Methods
}
