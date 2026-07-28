using winPreview.Core.Models;

namespace winPreview.Core.Services;

public static class FileTypeClassifier
{
    private static readonly HashSet<string> ImageExt = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp", ".ico", ".svg", ".tiff", ".tif", ".heic", ".heif", ".avif"
    };

    private static readonly HashSet<string> CodeExt = new(StringComparer.OrdinalIgnoreCase)
    {
        ".cs", ".js", ".ts", ".jsx", ".tsx", ".py", ".java", ".c", ".cpp", ".h", ".hpp",
        ".go", ".rs", ".rb", ".php", ".swift", ".kt", ".kts", ".scala", ".m", ".mm",
        ".css", ".scss", ".less", ".html", ".htm", ".xml", ".json", ".yaml", ".yml",
        ".sql", ".sh", ".bash", ".zsh", ".ps1", ".bat", ".cmd",
        ".vue", ".svelte", ".razor", ".cshtml", ".fs", ".fsx", ".fsi",
        ".toml", ".ini", ".cfg", ".conf", ".env", ".lock",
        ".diff", ".patch", ".log"
    };

    private static readonly HashSet<string> PlainTextExt = new(StringComparer.OrdinalIgnoreCase)
    {
        ".txt", ".text", ".csv", ".tsv", ".srt", ".ass", ".vtt",
        ".gitignore", ".gitattributes", ".editorconfig", ".dockerignore",
        ".http", ".rest", ".pom"
    };

    public static FileType Classify(string filePath)
    {
        var ext = System.IO.Path.GetExtension(filePath);
        if (string.IsNullOrEmpty(ext)) return FileType.PlainText;

        if (string.Equals(ext, ".pdf", StringComparison.OrdinalIgnoreCase)) return FileType.Pdf;
        if (string.Equals(ext, ".md", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(ext, ".markdown", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(ext, ".mdown", StringComparison.OrdinalIgnoreCase)) return FileType.Markdown;
        if (ImageExt.Contains(ext)) return FileType.Image;
        if (CodeExt.Contains(ext)) return FileType.Code;
        if (PlainTextExt.Contains(ext)) return FileType.PlainText;

        return FileType.Unsupported;
    }

    public static PreviewFile? BuildPreviewFile(string fullPath)
    {
        if (string.IsNullOrWhiteSpace(fullPath)) return null;

        var type = Classify(fullPath);
        if (type == FileType.Unsupported) return null;

        var info = new FileInfo(fullPath);
        // Only return a result if the file actually exists — avoids phantom previews.
        if (!info.Exists) return null;

        return new PreviewFile(fullPath, type, info.Name, info.Length);
    }
}
