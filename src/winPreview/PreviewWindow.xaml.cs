using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Windowing;
using Microsoft.Web.WebView2.Core;
using Vanara.PInvoke;
using winPreview.Core.Models;
using winPreview.Core.Services;

namespace winPreview;

public sealed partial class PreviewWindow : Window
{
    private readonly ISiblingFileService _siblings;
    private PreviewFile _current = null!;
    private bool _webReady;

    public PreviewWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;

        _siblings = new SiblingFileService();
        WebView.CoreWebView2Initialized += (_, _) => _webReady = true;

        // Close on Esc.
        KeyDown += (_, e) =>
        {
            if (e.Key == Windows.System.VirtualKey.Escape) Hide();
        };
    }

    public async Task ShowPreviewAsync(PreviewFile file)
    {
        _current = file;
        Title = file.DisplayName;

        if (!_webReady)
        {
            var env = await CoreWebView2Environment.CreateAsync();
            await WebView.EnsureCoreWebView2Async(env);
        }

        var renderer = GetRenderer(file.Type);
        await renderer.RenderAsync(WebView.CoreWebView2!, file);
        Show();
        Activate();
    }

    private static IFileRenderer GetRenderer(FileType type) => type switch
    {
        FileType.Pdf => new PdfRenderer(),
        FileType.Markdown => new MarkdownRenderer(),
        FileType.Code => new CodeRenderer(),
        FileType.Image => new ImageRenderer(),
        FileType.PlainText => new PlainTextRenderer(),
        _ => new PlainTextRenderer()
    };

    public void Navigate(int direction)
    {
        var idx = _siblings.GetIndex(_current);
        if (idx < 0) return;

        var list = _siblings.GetSiblings(_current);
        var next = idx + direction;
        if (next < 0 || next >= list.Count) return;

        _ = ShowPreviewAsync(list[next]);
    }
}
