using System.IO;
using Microsoft.Web.WebView2.Core;
using winPreview.Core.Models;
using winPreview.Core.Services;

namespace winPreview.Rendering;

public interface IFileRenderer
{
    Task RenderAsync(CoreWebView2 view, PreviewFile file);
}

public sealed class PdfRenderer : IFileRenderer
{
    public Task RenderAsync(CoreWebView2 view, PreviewFile file)
    {
        view.Navigate(new Uri(file.FullPath).AbsoluteUri);
        return Task.CompletedTask;
    }
}

public sealed class MarkdownRenderer : IFileRenderer
{
    private readonly IMarkdownRenderer _inner = new MarkdigRenderer();

    public Task RenderAsync(CoreWebView2 view, PreviewFile file)
    {
        var md = ReadFileWithLimit(file.FullPath);
        view.NavigateToString(_inner.Render(md));
        return Task.CompletedTask;
    }

    private static string ReadFileWithLimit(string path, long maxBytes = 10_000_000)
    {
        var info = new FileInfo(path);
        if (info.Exists && info.Length > maxBytes)
            return $"# File too large\n\nFile size: {info.Length:N0} bytes (limit: {maxBytes:N0})";
        return System.IO.File.ReadAllText(path);
    }
}

public sealed class CodeRenderer : IFileRenderer
{
    public async Task RenderAsync(CoreWebView2 view, PreviewFile file)
    {
        var code = ReadFileWithLimit(file.FullPath);
        var lang = DetectLanguage(file.FullPath);
        view.NavigateToString(MonacoHost.GetHtml(code, lang));
    }

    private static string ReadFileWithLimit(string path, long maxBytes = 10_000_000)
    {
        var info = new FileInfo(path);
        if (info.Exists && info.Length > maxBytes)
            return $"// File too large: {info.Length:N0} bytes (limit: {maxBytes:N0})";
        return System.IO.File.ReadAllText(path);
    }

    private static string DetectLanguage(string path) =>
        System.IO.Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".cs" or ".cshtml" or ".razor" => "csharp",
            ".js" or ".mjs" or ".cjs" => "javascript",
            ".ts" => "typescript",
            ".jsx" => "javascriptreact",
            ".tsx" => "typescriptreact",
            ".py" => "python",
            ".java" => "java",
            ".c" or ".h" => "c",
            ".cpp" or ".hpp" or ".cc" => "cpp",
            ".go" => "go",
            ".rs" => "rust",
            ".rb" => "ruby",
            ".php" => "php",
            ".swift" => "swift",
            ".kt" or ".kts" => "kotlin",
            ".html" or ".htm" or ".vue" or ".svelte" => "html",
            ".css" => "css",
            ".scss" => "scss",
            ".json" => "json",
            ".xml" => "xml",
            ".sql" => "sql",
            ".sh" or ".bash" or ".zsh" => "shell",
            ".ps1" => "powershell",
            ".yaml" or ".yml" => "yaml",
            ".toml" => "toml",
            ".md" => "markdown",
            _ => "plaintext"
        };
}

public sealed class ImageRenderer : IFileRenderer
{
    public Task RenderAsync(CoreWebView2 view, PreviewFile file)
    {
        var escaped = System.Net.WebUtility.HtmlEncode(file.FullPath);
        var uri = new Uri(escaped).AbsoluteUri;
        view.NavigateToString(
            "<!DOCTYPE html><html><head><style>" +
            "body{margin:0;display:flex;align-items:center;justify-content:center;height:100vh;background:#1e1e1e}" +
            "img{max-width:100%;max-height:100%;object-fit:contain}" +
            "</style></head><body><img src=\"" + uri + "\" /></body></html>");
        return Task.CompletedTask;
    }
}

public sealed class PlainTextRenderer : IFileRenderer
{
    public Task RenderAsync(CoreWebView2 view, PreviewFile file)
    {
        var text = ReadFileWithLimit(file.FullPath);
        var escaped = System.Net.WebUtility.HtmlEncode(text);
        view.NavigateToString(
            "<!DOCTYPE html><html><head><style>" +
            "body{font-family:'Cascadia Code',Consolas,monospace;padding:24px;white-space:pre-wrap;word-break:break-word}" +
            "</style></head><body>" + escaped + "</body></html>");
        return Task.CompletedTask;
    }

    private static string ReadFileWithLimit(string path, long maxBytes = 10_000_000)
    {
        var info = new FileInfo(path);
        if (info.Exists && info.Length > maxBytes)
            return $"[File too large: {info.Length:N0} bytes]";
        return System.IO.File.ReadAllText(path);
    }
}
