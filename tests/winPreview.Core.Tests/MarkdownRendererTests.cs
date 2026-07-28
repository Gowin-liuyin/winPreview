using Microsoft.VisualStudio.TestTools.UnitTesting;
using winPreview.Core.Services;

namespace winPreview.Core.Tests;

[TestClass]
public class MarkdownRendererTests
{
    private readonly IMarkdownRenderer _sut = new MarkdigRenderer();

    [TestMethod]
    public void Render_Heading_WrapsInH1()
    {
        var html = _sut.Render("# Title");
        StringAssert.Contains(html, "<h1");
        StringAssert.Contains(html, "Title");
    }

    [TestMethod]
    public void Render_CodeBlock_WrapsInPreCode()
    {
        var html = _sut.Render("```csharp\nvar x = 1;\n```");
        StringAssert.Contains(html, "<pre>");
        StringAssert.Contains(html, "<code");
    }

    [TestMethod]
    public void Render_Table_ProducesTableMarkup()
    {
        var md = "| a | b |\n|---|---|\n| 1 | 2 |";
        var html = _sut.Render(md);
        StringAssert.Contains(html, "<table>");
    }

    [TestMethod]
    public void Render_ScriptTag_IsStripped()
    {
        // Security boundary: script tags must be removed from output.
        var html = _sut.Render("<script>alert(1)</script>");
        Assert.IsFalse(html.Contains("<script>"));
    }

    [TestMethod]
    public void Render_ScriptTag_WithAttributes_IsStripped()
    {
        var html = _sut.Render("<script type=\"text/javascript\">xss()</script>");
        Assert.IsFalse(html.Contains("<script"));
    }

    [TestMethod]
    public void Render_BenignHtml_Preserved()
    {
        // <b>, <i>, <div> should still work — only script is stripped.
        var html = _sut.Render("<b>bold</b>");
        StringAssert.Contains(html, "<b>bold</b>");
    }

    [TestMethod]
    public void Render_ReturnsFullHtmlDocument()
    {
        var html = _sut.Render("hello");
        StringAssert.Contains(html, "<!DOCTYPE html>");
        StringAssert.Contains(html, "</html>");
    }
}
