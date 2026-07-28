using winPreview.Core.Models;
using winPreview.Core.Services;

namespace winPreview.Core.Tests;

public class SiblingFileServiceTests
{
    [Fact]
    public void GetSiblings_OrdersAlphabetically()
    {
        var files = new Dictionary<string, string[]>
        {
            ["/tmp"] = new[] { "/tmp/b.txt", "/tmp/a.txt", "/tmp/c.txt" }
        };
        var svc = CreateService(files);

        var current = new PreviewFile("/tmp/b.txt", FileType.PlainText, "b.txt", 0);
        var siblings = svc.GetSiblings(current);

        Assert.Equal(3, siblings.Count);
        Assert.Equal("a.txt", siblings[0].DisplayName);
        Assert.Equal("b.txt", siblings[1].DisplayName);
    }

    [Fact]
    public void GetSiblings_SkipsUnsupportedFiles()
    {
        var files = new Dictionary<string, string[]>
        {
            ["/tmp"] = new[] { "/tmp/a.txt", "/tmp/b.zip", "/tmp/c.pdf" }
        };
        var svc = CreateService(files);

        var current = new PreviewFile("/tmp/a.txt", FileType.PlainText, "a.txt", 0);
        var siblings = svc.GetSiblings(current);

        Assert.Equal(2, siblings.Count);
        Assert.DoesNotContain(siblings, f => f.DisplayName == "b.zip");
    }

    [Fact]
    public void GetIndex_ReturnsCorrectPosition()
    {
        var files = new Dictionary<string, string[]>
        {
            ["/tmp"] = new[] { "/tmp/a.txt", "/tmp/b.txt", "/tmp/c.txt" }
        };
        var svc = CreateService(files);

        var current = new PreviewFile("/tmp/b.txt", FileType.PlainText, "b.txt", 0);
        Assert.Equal(1, svc.GetIndex(current));
    }

    [Fact]
    public void GetIndex_FileNotInList_ReturnsMinusOne()
    {
        var files = new Dictionary<string, string[]>
        {
            ["/tmp"] = new[] { "/tmp/a.txt", "/tmp/b.txt" }
        };
        var svc = CreateService(files);

        var current = new PreviewFile("/tmp/x.txt", FileType.PlainText, "x.txt", 0);
        Assert.Equal(-1, svc.GetIndex(current));
    }

    [Fact]
    public void GetSiblings_DirectoryDoesNotExist_ReturnsEmpty()
    {
        var svc = new SiblingFileService(_ => Array.Empty<string>());
        var current = new PreviewFile("/nonexistent/path/a.txt", FileType.PlainText, "a.txt", 0);
        Assert.Empty(svc.GetSiblings(current));
    }

    private static SiblingFileService CreateService(Dictionary<string, string[]> files) =>
        new SiblingFileService(dir => files.GetValueOrDefault(dir) ?? Array.Empty<string>());
}
