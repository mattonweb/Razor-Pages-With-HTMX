namespace HTMX.Test.Unit.Application.Web.Pages.Components.Otp;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Otp;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="OtpTagHelper"/> class: the utilities the row of
/// boxes, each box and the input get, the attributes the boxes and the input carry, and that a part the field does
/// not have is refused.
/// </summary>
[TestClass]
public sealed class OtpTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the holder and each part get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "w-fit", DisplayName = "The row, as wide as its boxes")]
    [DataRow("", "auto-cols-[2ch]", DisplayName = "The row, each box two digits wide")]
    [DataRow("", "gap-[0.5ch]", DisplayName = "The row, its boxes half a digit apart")]
    [DataRow("", "has-focus-visible:outline-2", DisplayName = "The row, with the focus ring round it")]
    [DataRow("", "has-focus-visible:[&>span]:border-accent", DisplayName = "The row, its boxes accent when focused")]
    [DataRow("", "[&:has([aria-invalid=true])>span]:border-danger!", DisplayName = "The row, boxes danger if invalid")]
    [DataRow("box", "h-12", DisplayName = "A box, 48px high")]
    [DataRow("box", "border-line-input", DisplayName = "A box, in a form control's border")]
    [DataRow("field", "absolute!", DisplayName = "The input, over the boxes")]
    [DataRow("field", "tracking-[1.5ch]!", DisplayName = "The input, a digit to each box")]
    [DataRow("", "[&>input]:ps-[0.5ch]!", DisplayName = "The input, its first digit in the middle of its box")]
    [DataRow("field", "bg-transparent!", DisplayName = "The input, the boxes showing through")]
    [DataRow("field", "outline-none!", DisplayName = "The input, the row having the ring")]
    [DataRow("first", "rounded-l-sm", DisplayName = "The first box of a half, its left corners rounded")]
    [DataRow("last", "rounded-r-sm", DisplayName = "The last box of a half, its right corners rounded")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new OtpTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that only the boxes are hidden from assistive technology, and only the input carries the
    /// attribute the script finds it by.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="hidden">Whether the part should be hidden.</param>
    /// <param name="hooked">Whether the part should carry <c>data-otp-field</c>.</param>
    [TestMethod]
    [DataRow("", false, false, DisplayName = "The row, neither")]
    [DataRow("box", true, false, DisplayName = "A box, hidden")]
    [DataRow("field", false, true, DisplayName = "The input, found by the script")]
    public void Process_APart_AddsItsAttributes(string part, bool hidden, bool hooked)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new OtpTagHelper(), attribute);
        bool said = output.Attributes.TryGetAttribute("aria-hidden", out TagHelperAttribute? value)
            && value.Value?.ToString() == "true";
        bool found = output.Attributes.ContainsName("data-otp-field");

        // Assert (Then)
        Assert.AreEqual(
            (hidden, hooked),
            (said, found),
            "Only the boxes should be hidden, and only the input carry data-otp-field.");
    }

    /// <summary>
    /// Unit test to verify that the input asks for the keyboard, and names the pattern, of what it takes, and shows
    /// letters in capitals.
    /// </summary>
    /// <param name="takes">What it takes, as the view names it, or <see langword="null"/>.</param>
    /// <param name="keyboard">The keyboard it should ask for.</param>
    /// <param name="pattern">The pattern it should name.</param>
    /// <param name="capitals">Whether it should show capitals.</param>
    [TestMethod]
    [DataRow(null, "numeric", "[0-9]*", false, DisplayName = "Nothing named, digits")]
    [DataRow("digits", "numeric", "[0-9]*", false, DisplayName = "Digits")]
    [DataRow("letters", "text", "[A-Za-z0-9]*", true, DisplayName = "Letters")]
    public void Process_WhatTheFieldTakes_SetsTheKeyboardAndThePattern(
        string? takes,
        string keyboard,
        string pattern,
        bool capitals)
    {
        // Arrange (Given)
        OtpTagHelper helper = new OtpTagHelper { Takes = takes };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, Attribute("field"));
        bool shown = ComponentRuns.ClassesOf(output).Contains("uppercase!");

        // Assert (Then)
        Assert.AreEqual(
            (keyboard, pattern, capitals),
            (output.Attributes["inputmode"].Value.ToString(), output.Attributes["pattern"].Value.ToString(), shown),
            "The input should ask for the keyboard and name the pattern of what it takes.");
    }

    /// <summary>
    /// Unit test to verify that the boxes stand apart unless the holder's layout is halves.
    /// </summary>
    /// <param name="layout">The layout, as the view names it, or <see langword="null"/>.</param>
    /// <param name="utility">The utility the holder should have.</param>
    [TestMethod]
    [DataRow(null, "auto-cols-[2ch]", DisplayName = "No layout named, apart")]
    [DataRow("apart", "auto-cols-[2ch]", DisplayName = "Apart")]
    [DataRow("halves", "auto-cols-[2.5ch]", DisplayName = "In halves")]
    public void Process_ALayout_AddsItsUtilities(string? layout, string utility)
    {
        // Arrange (Given)
        OtpTagHelper helper = new OtpTagHelper { Layout = layout };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, Attribute(string.Empty));
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The holder should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a layout, or a kind of code, the field does not have is refused.
    /// </summary>
    /// <param name="part">The part, or an empty name for the holder.</param>
    [TestMethod]
    [DataRow("", DisplayName = "An unknown layout")]
    [DataRow("field", DisplayName = "An unknown kind of code")]
    public void Process_AnUnknownOption_ThrowsInvalidOperationException(string part)
    {
        // Arrange (Given)
        OtpTagHelper helper = new OtpTagHelper { Layout = "thirds", Takes = "emoji" };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, Attribute(part));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An option the field does not have should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a part the field does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("digit");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new OtpTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A one-time code field has no part named digit, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the attribute that names a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the holder.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("otp")
            : new TagHelperAttribute("otp", new HtmlString(part));
    }

    #endregion Private Methods
}
