using Microsoft.VisualStudio.TestTools.UnitTesting;
using winPreview.Core.Models;
using winPreview.Core.Services;

namespace winPreview.Core.Tests;

[TestClass]
public class FileTypeClassifierTests
{
    private static string _testDir = null!;

    [ClassInitialize]
    public static void ClassInit(TestContext _)
    {
        _testDir = Path.Combine(Path.GetTempPath(), "wp_cls_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(_testDir);
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        if (Directory.Exists(_testDir)) Directory.Delete(_testDir, true);
    }

    [DataTestMethod]
    [DataRow("a.png", FileType.Image)]
    [DataRow("a.PNG", FileType.Image)]
    [DataRow("a.svg", FileType.Image)]
    [DataRow("a.heic", FileType.Image)]
    [DataRow("a.pdf", FileType.Pdf)]
    [DataRow("a.md", FileType.Markdown)]
    [DataRow("a.markdown", FileType.Markdown)]
    [DataRow("a.cs", FileType.Code)]
    [DataRow("a.py", FileType.Code)]
    [DataRow("a.vue", FileType.Code)]
    [DataRow("a.json", FileType.Code)]
    [DataRow("a.txt", FileType.PlainText)]
    [DataRow("a.csv", FileType.PlainText)]
    [DataRow("a.exe", FileType.Unsupported)]
    [DataRow("a.dll", FileType.Unsupported)]
    [DataRow("a.zip", FileType.Unsupported)]
    public void Classify_ReturnsExpectedType(string fileName, FileType expected)
    {
        Assert.AreEqual(expected, FileTypeClassifier.Classify(fileName));
    }

    [TestMethod]
    public void Classify_EmptyString_ReturnsPlainText()
    {
        Assert.AreEqual(FileType.PlainText, FileTypeClassifier.Classify("Makefile"));
    }

    [TestMethod]
    public void BuildPreviewFile_UnsupportedType_ReturnsNull()
    {
        Assert.IsNull(FileTypeClassifier.BuildPreviewFile("test.zip"));
    }

    [TestMethod]
    public void BuildPreviewFile_NullPath_ReturnsNull()
    {
        Assert.IsNull(FileTypeClassifier.BuildPreviewFile(null!));
    }

    [TestMethod]
    public void BuildPreviewFile_NonexistentFile_ReturnsNull()
    {
        // Now requires file to exist — conservative for preview safety.
        Assert.IsNull(FileTypeClassifier.BuildPreviewFile("/nonexistent/file.txt"));
    }

    [TestMethod]
    public void BuildPreviewFile_SupportedType_ReturnsPreviewFile()
    {
        var path = Path.Combine(_testDir, "test.txt");
        File.WriteAllText(path, "hello");

        var result = FileTypeClassifier.BuildPreviewFile(path);
        Assert.IsNotNull(result);
        Assert.AreEqual(FileType.PlainText, result!.Type);
        Assert.AreEqual("test.txt", result.DisplayName);
        Assert.AreEqual(5, result.Size);
    }
}
