using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;
using winPreview.Core.Models;
using winPreview.Core.Services;
using winPreview.Rendering;

namespace winPreview;

public partial class MainWindow : Window
{
    private readonly ISiblingFileService _siblings = new SiblingFileService();
    private PreviewFile _current = null!;
    private bool _webReady;

    public MainWindow()
    {
        InitializeComponent();
        WebView.CoreWebView2InitializationCompleted += (_, _) => _webReady = true;
    }

    public async void ShowPreview(PreviewFile file)
    {
        _current = file;
        Title = $"winPreview - {file.DisplayName}";
        StatusText.Text = file.FullPath;

        if (!_webReady)
        {
            await WebView.EnsureCoreWebView2Async();
        }

        var renderer = FileRendererFactory.Get(file.Type);
        await renderer.RenderAsync(WebView.CoreWebView2!, file);

        Show();
        Activate();
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { Hide(); return; }
        if (e.Key == Key.Left) Navigate(-1);
        if (e.Key == Key.Right) Navigate(1);
    }

    private void Navigate(int direction)
    {
        var idx = _siblings.GetIndex(_current);
        if (idx < 0) return;
        var list = _siblings.GetSiblings(_current);
        var next = idx + direction;
        if (next < 0 || next >= list.Count) return;
        ShowPreview(list[next]);
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        WebView.Dispose();
    }
}
