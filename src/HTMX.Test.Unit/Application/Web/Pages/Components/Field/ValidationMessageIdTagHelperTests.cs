namespace HTMX.Test.Unit.Application.Web.Pages.Components.Field;

using System.Collections.Generic;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.Field;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ValidationMessageIdTagHelper"/> class: the
/// <c>id</c> it gives a field's message, built from the field's full name as the framework builds a control's, so that
/// <see cref="InvalidControlTagHelper"/> names the same one.
/// </summary>
[TestClass]
public sealed class ValidationMessageIdTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a message's <c>id</c> is its field's full name with each character an <c>id</c> may
    /// not hold made an underscore, as the framework makes a control's, then <c>-error</c>.
    /// </summary>
    /// <param name="fullName">The field's full name.</param>
    /// <param name="expected">The message's <c>id</c>.</param>
    [TestMethod]
    [DataRow("Input.Name", "Input_Name-error", DisplayName = "A field of the form's input")]
    [DataRow("Input.PhoneNumbers", "Input_PhoneNumbers-error", DisplayName = "A list's one message")]
    [DataRow("Lines[2].Quantity", "Lines_2__Quantity-error", DisplayName = "A field of a row, by its index")]
    public void IdFor_FullName_BuildsTheControlsIdThenError(string fullName, string expected)
    {
        // Arrange (Given)

        // Act (When)
        string id = ValidationMessageIdTagHelper.IdFor(fullName);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            id,
            "The message's id should be built from the field's full name.");
    }

    /// <summary>
    /// Unit test to verify that the message gets the <c>id</c> of its field's full name, the view's prefix included,
    /// so that a field drawn in a partial for one row of several has a message of its own.
    /// </summary>
    /// <param name="prefix">The view's field prefix, empty for none.</param>
    /// <param name="field">The field's name, as <c>asp-validation-for</c> gives it.</param>
    /// <param name="expected">The message's <c>id</c>.</param>
    [TestMethod]
    [DataRow("", "Input.Name", "Input_Name-error", DisplayName = "No prefix")]
    [DataRow("Lines[2]", "Quantity", "Lines_2__Quantity-error", DisplayName = "A row's prefix")]
    public void Process_FieldNamed_WritesTheMessagesId(string prefix, string field, string expected)
    {
        // Arrange (Given)
        EmptyModelMetadataProvider metadata = new EmptyModelMetadataProvider();
        ViewDataDictionary viewData = new ViewDataDictionary(metadata, new ModelStateDictionary());
        viewData.TemplateInfo.HtmlFieldPrefix = prefix;
        ModelExplorer explorer = metadata.GetModelExplorerForType(typeof(string), model: null);
        ValidationMessageIdTagHelper helper = new ValidationMessageIdTagHelper
        {
            For = new ModelExpression(field, explorer),
            ViewContext = new ViewContext { HttpContext = new DefaultHttpContext(), ViewData = viewData },
        };
        TagHelperContext context = new TagHelperContext(
            new TagHelperAttributeList(),
            new Dictionary<object, object>(),
            "message");
        TagHelperOutput output = new TagHelperOutput(
            "span",
            new TagHelperAttributeList(),
            static (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

        // Act (When)
        helper.Process(context, output);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            output.Attributes["id"]?.Value?.ToString(),
            "The message should get the id of its field's full name.");
    }

    #endregion Public Methods
}
