using Markdig;
using winPreview.Core.Models;

namespace winPreview.Core.Services;

public interface IMarkdownRenderer
{
    string Render(string markdown);
}

public sealed class MarkdigRenderer : IMarkdownRenderer
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .UseEmojiAndSmiley()
        .Build();

    public string Render(string markdown)
    {
        var html = Markdown.ToHtml(markdown, Pipeline);
        return WrapHtml(html);
    }

    private static string WrapHtml(string body) =>
        $"<!DOCTYPE html><html><head><meta charset=\"utf-8\"><style>" +
        $"body{{font-family:-apple-system,'Segoe UI',system-ui,sans-serif;padding:24px;max-width:900px;margin:0 auto;line-height:1.6;color:#1f2328}}" +
        $"pre{{background:#f6f8fa;padding:12px;border-radius:6px;overflow-x:auto}}" +
        $"code{{font-family:'Cascadia Code','Fira Code',Consolas,monospace;font-size:.9em}}" +
        $"img{{max-width:100%}}table{{border-collapse:collapse}}" +
        $"td,th{{border:1px solid #d0d7de;padding:6px 12px}}" +
        $"</style></head><body>{body}</body></html>";
}
