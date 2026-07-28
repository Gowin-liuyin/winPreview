using winPreview.Core.Services;
using Xunit;

namespace winPreview.Core.Tests;

public class MarkdownRendererTests
{
    private readonly IMarkdownRenderer _sut = new MarkdigRenderer();

    [Fact]
    public void Render_Heading_WrapsInH1()
    {
        var html = _sut.Render("# Title");
        Assert.Contains("<h1", html);
        Assert.Contains("Title", html);
    }

    [Fact]
    public void Render_CodeBlock_WrapsInPreCode()
    {
        var html = _sut.Render("```csharp\nvar x = 1;\n```");
        Assert.Contains("<pre>", html);
        Assert.Contains("<code", html);
    }

    [Fact]
    public void Render_Table_ProducesTableMarkup()
    {
        var md = "| a | b |\n|---|---|\n| 1 | 2 |";
        var html = _sut.Render(md);
        Assert.Contains("<table>", html);
    }

    [Fact]
    public void Render_HttpUrl_IsEscaped()
    {
        var html = _sut.Render("<script>alert(1)</script>");
        Assert.DoesNotContain("<script>", html);
    }

    [Fact]
    public void Render_ReturnsFullHtmlDocument()
    {
        var html = _sut.Render("hello");
        Assert.Contains("<!DOCTYPE html>", html);
        Assert.Contains("</html>", html);
    }
}
