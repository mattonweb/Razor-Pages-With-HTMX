namespace HTMX.Test.Unit.Application.Web.Pages.Components.Field;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.Field;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="RequiredControlTagHelper"/> class: that a control
/// the framework found required says so, and that a control that is not, a hidden input, a checkbox, a radio and a
/// control whose view already said are left alone.
/// </summary>
[TestClass]
public sealed class RequiredControlTagHelperTests
{
    #region Private Fields

    // The attribute the framework's tag helpers write on a required control, with the message it would show.
    private static readonly TagHelperAttribute ValidationRequired = new TagHelperAttribute(
        "data-val-required",
        "Enter a name.");

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that a control the framework found required is marked required for assistive technology.
    /// </summary>
    /// <param name="tagName">The control's element.</param>
    /// <param name="type">Its type, or <see langword="null"/> for an element that has none.</param>
    [TestMethod]
    [DataRow("input", "text", DisplayName = "A text box")]
    [DataRow("input", "email", DisplayName = "An email box")]
    [DataRow("input", "date", DisplayName = "A date")]
    [DataRow("input", "number", DisplayName = "A number")]
    [DataRow("input", "file", DisplayName = "A file")]
    [DataRow("select", null, DisplayName = "A select")]
    [DataRow("textarea", null, DisplayName = "A text area")]
    public void Process_RequiredControl_SaysItIsRequired(string tagName, string? type)
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput(tagName, WithType(type, ValidationRequired));

        // Act (When)
        Process(output);

        // Assert (Then)
        Assert.AreEqual(
            "true",
            output.Attributes["aria-required"]?.Value,
            "A required control should say it is required.");
    }

    /// <summary>
    /// Unit test to verify that a control the framework did not find required gains nothing.
    /// </summary>
    [TestMethod]
    public void Process_ControlNotRequired_AddsNothing()
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput("input", new TagHelperAttribute("type", "text"));

        // Act (When)
        Process(output);

        // Assert (Then)
        Assert.IsFalse(
            output.Attributes.ContainsName("aria-required"),
            "A control that is not required should not say it is.");
    }

    /// <summary>
    /// Unit test to verify that a hidden input, a checkbox and a radio are left alone, though the framework wrote the
    /// required attribute on them.
    /// </summary>
    /// <param name="type">The input's type.</param>
    [TestMethod]
    [DataRow("hidden", DisplayName = "A hidden input, which is not read")]
    [DataRow("checkbox", DisplayName = "A checkbox, which always has a value")]
    [DataRow("radio", DisplayName = "A radio, whose group is what is required")]
    public void Process_HiddenCheckboxOrRadio_LeavesItAlone(string type)
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput("input", WithType(type, ValidationRequired));

        // Act (When)
        Process(output);

        // Assert (Then)
        Assert.IsFalse(
            output.Attributes.ContainsName("aria-required"),
            $"An input of type {type} should be left alone.");
    }

    /// <summary>
    /// Unit test to verify that a control whose view gave it <c>aria-required</c> keeps the view's.
    /// </summary>
    [TestMethod]
    public void Process_ViewSaidItsOwn_KeepsTheViews()
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput(
            "input",
            ValidationRequired,
            new TagHelperAttribute("aria-required", "false"));

        // Act (When)
        Process(output);

        // Assert (Then)
        Assert.AreEqual(
            "false",
            output.Attributes["aria-required"]?.Value,
            "A control should keep the aria-required its view gave it.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Puts a control's type first among its attributes, when it has one.
    /// </summary>
    /// <param name="type">The type, or <see langword="null"/> for none.</param>
    /// <param name="attributes">The control's other attributes.</param>
    /// <returns>The attributes, the type first.</returns>
    private static TagHelperAttribute[] WithType(string? type, params TagHelperAttribute[] attributes)
    {
        if (type is null)
        {
            return attributes;
        }

        return attributes.Prepend(new TagHelperAttribute("type", type)).ToArray();
    }

    /// <summary>
    /// Creates a control as the framework's tag helpers left it, with the attributes given.
    /// </summary>
    /// <param name="tagName">The control's element.</param>
    /// <param name="attributes">The attributes already written.</param>
    /// <returns>The control.</returns>
    private static TagHelperOutput CreateOutput(string tagName, params TagHelperAttribute[] attributes)
    {
        return new TagHelperOutput(
            tagName,
            new TagHelperAttributeList(attributes),
            static (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));
    }

    /// <summary>
    /// Runs the tag helper on a control, as Razor would.
    /// </summary>
    /// <param name="output">The control.</param>
    private static void Process(TagHelperOutput output)
    {
        TagHelperContext context = new TagHelperContext(
            new TagHelperAttributeList(),
            new Dictionary<object, object>(),
            "control");
        new RequiredControlTagHelper().Process(context, output);
    }

    #endregion Private Methods
}
