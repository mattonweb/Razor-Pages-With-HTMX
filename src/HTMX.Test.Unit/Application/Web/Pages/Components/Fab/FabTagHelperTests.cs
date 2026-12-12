namespace HTMX.Test.Unit.Application.Web.Pages.Components.Fab;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Fab;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="FabTagHelper"/> class: the utilities the button,
/// the dial, an action and the room get, the attributes the script and assistive technology read, and that a part the
/// floating action button does not have is refused.
/// </summary>
[TestClass]
public sealed class FabTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each part gets its utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the button.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "fixed", DisplayName = "The button, fixed in the window")]
    [DataRow("", "size-14", DisplayName = "The button, 56px across")]
    [DataRow("", "rounded-full", DisplayName = "The button, round")]
    [DataRow("", "bg-accent-fill", DisplayName = "The button, the accent's fill")]
    [DataRow("", "sm:right-6", DisplayName = "The button, 24px from the right from 640px")]
    [DataRow("", "[&:has(+:popover-open)>svg]:rotate-45", DisplayName = "The button, its plus a cross while open")]
    [DataRow("", "motion-reduce:[&>svg]:transition-none", DisplayName = "The button, turning at once for less motion")]
    [DataRow("dial", "open:flex", DisplayName = "The dial, a column only while open")]
    [DataRow("dial", "[position-area:top_span-left]", DisplayName = "The dial, above the button")]
    [DataRow("dial", "mb-2", DisplayName = "The dial, 8px above the button")]
    [DataRow("action", "rounded-full", DisplayName = "An action, round-ended")]
    [DataRow("action", "shadow-popup", DisplayName = "An action, with a shadow")]
    [DataRow("room", "h-20", DisplayName = "The room, 80px")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FabTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the button is marked for the script that raises a toast above it, and the room is
    /// hidden from assistive technology.
    /// </summary>
    /// <param name="part">The part, or an empty name for the button.</param>
    /// <param name="name">The attribute it should carry.</param>
    /// <param name="value">The attribute's value.</param>
    [TestMethod]
    [DataRow("", "data-bottom-bar", "", DisplayName = "The button, raising a toast above it")]
    [DataRow("room", "aria-hidden", "true", DisplayName = "The room, hidden")]
    public void Process_APart_CarriesItsAttribute(string part, string name, string value)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FabTagHelper(), attribute);
        string? said = output.Attributes.TryGetAttribute(name, out TagHelperAttribute? found)
            ? found.Value?.ToString()
            : null;

        // Assert (Then)
        Assert.AreEqual(
            value,
            said,
            $"The part should carry {name}=\"{value}\".");
    }

    /// <summary>
    /// Unit test to verify that a part the floating action button does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("menu");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new FabTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A floating action button has no part named menu, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the fab attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the button.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("fab")
            : new TagHelperAttribute("fab", new HtmlString(part));
    }

    #endregion Private Methods
}
