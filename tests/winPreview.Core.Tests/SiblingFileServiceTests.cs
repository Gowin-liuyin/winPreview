using Microsoft.VisualStudio.TestTools.UnitTesting;
using winPreview.Core.Models;
using winPreview.Core.Services;

namespace winPreview.Core.Tests;

[TestClass]
public class SiblingFileServiceTests
{
    private static string _testDir = null!;

    [ClassInitialize]
    public static void ClassInit(TestContext _)
    {
        _testDir = Path.Combine(Path.GetTempPath(), "wp_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(_testDir);
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        if (Directory.Exists(_testDir)) Directory.Delete(_testDir, true);
    }

    private static SiblingFileService CreateService() => new SiblingFileService();

    [TestMethod]
    public void GetSiblings_OrdersAlphabetically()
    {
        var dir = Path.Combine(_testDir, "ords");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "b.txt"), "b");
        File.WriteAllText(Path.Combine(dir, "a.txt"), "a");
        File.WriteAllText(Path.Combine(dir, "c.txt"), "c");

        var svc = CreateService();
        var current = new PreviewFile(Path.Combine(dir, "b.txt"), FileType.PlainText, "b.txt", 0);
        var siblings = svc.GetSiblings(current);

        Assert.AreEqual(3, siblings.Count);
        Assert.AreEqual("a.txt", siblings[0].DisplayName);
        Assert.AreEqual("b.txt", siblings[1].DisplayName);
    }

    [TestMethod]
    public void GetSiblings_SkipsUnsupportedFiles()
    {
        var dir = Path.Combine(_testDir, "skip");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "a.txt"), "a");
        File.WriteAllText(Path.Combine(dir, "b.zip"), "fake");
        File.WriteAllText(Path.Combine(dir, "c.pdf"), "fake");

        var svc = CreateService();
        var current = new PreviewFile(Path.Combine(dir, "a.txt"), FileType.PlainText, "a.txt", 0);
        var siblings = svc.GetSiblings(current);

        Assert.AreEqual(2, siblings.Count);
        CollectionAssert.DoesNotContain(siblings.Select(f => f.DisplayName).ToList(), "b.zip");
    }

    [TestMethod]
    public void GetIndex_ReturnsCorrectPosition()
    {
        var dir = Path.Combine(_testDir, "idx");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "a.txt"), "a");
        File.WriteAllText(Path.Combine(dir, "b.txt"), "b");
        File.WriteAllText(Path.Combine(dir, "c.txt"), "c");

        var svc = CreateService();
        var current = new PreviewFile(Path.Combine(dir, "b.txt"), FileType.PlainText, "b.txt", 0);
        Assert.AreEqual(1, svc.GetIndex(current));
    }

    [TestMethod]
    public void GetIndex_FileNotInList_ReturnsMinusOne()
    {
        var dir = Path.Combine(_testDir, "noidx");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "a.txt"), "a");
        File.WriteAllText(Path.Combine(dir, "b.txt"), "b");

        var svc = CreateService();
        var current = new PreviewFile(Path.Combine(dir, "x.txt"), FileType.PlainText, "x.txt", 0);
        Assert.AreEqual(-1, svc.GetIndex(current));
    }

    [TestMethod]
    public void GetSiblings_DirectoryDoesNotExist_ReturnsEmpty()
    {
        var svc = CreateService();
        var current = new PreviewFile("/nonexistent/path/a.txt", FileType.PlainText, "a.txt", 0);
        Assert.AreEqual(0, svc.GetSiblings(current).Count);
    }
}
