using winPreview.Core;

namespace winPreview.Rendering;

public static class FileRendererFactory
{
    public static IFileRenderer Get(FileType type) => type switch
    {
        FileType.Pdf => new PdfRenderer(),
        FileType.Markdown => new MarkdownRenderer(),
        FileType.Code => new CodeRenderer(),
        FileType.Image => new ImageRenderer(),
        FileType.PlainText => new PlainTextRenderer(),
        _ => new PlainTextRenderer()
    };
}
