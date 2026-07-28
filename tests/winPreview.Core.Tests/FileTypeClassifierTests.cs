using winPreview.Core.Models;
using winPreview.Core.Services;

namespace winPreview.Core.Tests;

public class FileTypeClassifierTests
{
    [Theory]
    [InlineData("a.png", FileType.Image)]
    [InlineData("a.PNG", FileType.Image)]
    [InlineData("a.svg", FileType.Image)]
    [InlineData("a.heic", FileType.Image)]
    [InlineData("a.pdf", FileType.Pdf)]
    [InlineData("a.md", FileType.Markdown)]
    [InlineData("a.markdown", FileType.Markdown)]
    [InlineData("a.cs", FileType.Code)]
    [InlineData("a.py", FileType.Code)]
    [InlineData("a.vue", FileType.Code)]
    [InlineData("a.json", FileType.Code)]
    [InlineData("a.txt", FileType.PlainText)]
    [InlineData("a.csv", FileType.PlainText)]
    [InlineData("a.exe", FileType.Unsupported)]
    [InlineData("a.dll", FileType.Unsupported)]
    [InlineData("a.zip", FileType.Unsupported)]
    public void Classify_ReturnsExpectedType(string fileName, FileType expected)
    {
        Assert.Equal(expected, FileTypeClassifier.Classify(fileName));
    }

    [Fact]
    public void Classify_EmptyString_ReturnsPlainText()
    {
        Assert.Equal(FileType.PlainText, FileTypeClassifier.Classify("Makefile"));
    }

    [Fact]
    public void BuildPreviewFile_UnsupportedType_ReturnsNull()
    {
        Assert.Null(FileTypeClassifier.BuildPreviewFile("test.zip"));
    }

    [Fact]
    public void BuildPreviewFile_NullPath_ReturnsNull()
    {
        Assert.Null(FileTypeClassifier.BuildPreviewFile(null!));
    }

    [Fact]
    public void BuildPreviewFile_SupportedType_ReturnsPreviewFile()
    {
        var temp = Path.GetTempFileName();
        try
        {
            File.WriteAllText(temp, "hello");
            var result = FileTypeClassifier.BuildPreviewFile(temp);
            Assert.NotNull(result);
            Assert.Equal(FileType.PlainText, result!.Type);
            Assert.Equal(new FileInfo(temp).Name, result.DisplayName);
        }
        finally
        {
            File.Delete(temp);
        }
    }
}
