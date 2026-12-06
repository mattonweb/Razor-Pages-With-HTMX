namespace HTMX.Test.Unit.Application.Web.Pages.Components.EmptyState;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.EmptyState;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="EmptyStateTagHelper"/> class: the utilities the
/// element gets, which reach its icon, its heading, its sentence and its action, that a class the view wrote is kept
/// and the attribute taken away, and that a part, which the empty state does not have, is refused.
/// </summary>
[TestClass]
public sealed class EmptyStateTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the empty state gets the utilities that draw the element and its parts.
    /// </summary>
    /// <param name="utility">One of the empty state's utilities.</param>
    [TestMethod]
    [DataRow("justify-items-center", DisplayName = "The element, its parts centered")]
    [DataRow("gap-2", DisplayName = "The element, its parts 8px apart")]
    [DataRow("py-8", DisplayName = "The element, 32px above and below")]
    [DataRow("px-4", DisplayName = "The element, 16px at the sides")]
    [DataRow("[&>svg]:size-10", DisplayName = "The icon, 40px")]
    [DataRow("[&>svg]:stroke-[1.5]", DisplayName = "The icon, drawn with a thinner line")]
    [DataRow("[&>svg]:text-fg-disabled", DisplayName = "The icon, in the color of disabled text")]
    [DataRow("[&>:is(h2,h3)]:text-base", DisplayName = "The heading, at either level")]
    [DataRow("[&>:is(h2,h3)]:leading-tight", DisplayName = "The heading, on a heading's leading")]
    [DataRow("[&>p]:text-fg-muted", DisplayName = "The sentence, muted")]
    [DataRow("[&>a]:mt-2", DisplayName = "The action, 8px further down")]
    public void Process_NoValue_AddsTheEmptyStatesUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("empty-state");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new EmptyStateTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The empty state should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the empty state keeps the class the view gave it and leaves its attribute out of the
    /// page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("empty-state");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "border-t");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new EmptyStateTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("[&>svg]:size-10");
        bool kept = classes.Contains("border-t");
        bool attributeLeft = output.Attributes.ContainsName("empty-state");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The empty state should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part is refused, since the empty state has none, rather than drawn as the element.
    /// </summary>
    [TestMethod]
    public void Process_AnyPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("empty-state", new HtmlString("heading"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new EmptyStateTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The empty state has no parts, so a part should be refused.");
    }

    #endregion Public Methods
}
