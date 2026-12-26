namespace HTMX.Test.Unit.Application.Web.Pages.Components;

using System;
using System.Collections.Generic;
using HTMX.Application.Web.Pages.Components;
using HTMX.Application.Web.Pages.Components.CodeSample;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ExampleSource"/> class: the code of an example, read
/// from the view the project embeds.
/// </summary>
[TestClass]
public sealed class ExampleSourceTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that an example's code is its view's lines, as typed, with no empty line at the end.
    /// </summary>
    [TestMethod]
    public void Read_AnExample_GivesItsViewsLines()
    {
        // Arrange (Given)
        ComponentExample example = new ComponentExample { Id = "title", Folder = "Alert", View = "_TitleExample" };

        // Act (When)
        IReadOnlyList<CodeLine> lines = ExampleSource.Read(example);

        // Assert (Then)
        Assert.AreEqual(
            ("<div alert=\"warning\" role=\"status\">", "    <icon name=\"alert\" />", "</div>"),
            (lines[0].Text, lines[1].Text, lines[^1].Text),
            "The code should be the view's lines, their spaces kept.");
    }

    /// <summary>
    /// Unit test to verify that an example with no view is refused, rather than shown with no code.
    /// </summary>
    [TestMethod]
    public void Read_NoSuchView_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        ComponentExample example = new ComponentExample { Id = "none", Folder = "Alert", View = "_NoExample" };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ExampleSource.Read(example);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An example with no view should be refused.");
    }

    #endregion Public Methods
}
