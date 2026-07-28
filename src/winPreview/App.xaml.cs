using System.Windows;
using Microsoft.Web.WebView2.Core;
using winPreview.Services;

namespace winPreview;

public partial class App : Application
{
    private TrayIconService? _tray;
    private HotkeyService? _hotkey;
    private MainWindow? _mainWindow;
    private ExplorerSelectionService? _explorerSel;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            var version = CoreWebView2Environment.GetAvailableBrowserVersionString();
            if (string.IsNullOrEmpty(version))
            {
                MessageBox.Show(
                    "WebView2 Runtime is not installed.\n\n" +
                    "Download from: https://developer.microsoft.com/en-us/microsoft-edge/webview2/",
                    "winPreview", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
                return;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "WebView2 Runtime check failed:\n" + ex.Message,
                "winPreview", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
            return;
        }

        _mainWindow = new MainWindow();
        _tray = new TrayIconService(() => _mainWindow!);
        _explorerSel = new ExplorerSelectionService();

        _mainWindow.SourceInitialized += (_, _) =>
        {
            _hotkey = new HotkeyService(_mainWindow);
            _hotkey.HotkeyPressed += (_, _) =>
            {
                var path = _explorerSel!.GetSelectedFilePath();
                if (path is null) return;

                var file = Core.Services.FileTypeClassifier.BuildPreviewFile(path);
                if (file is null) return;

                _mainWindow!.Dispatcher.InvokeAsync(() => _mainWindow.ShowPreview(file));
            };
        };

        _mainWindow.Show();
        _mainWindow.Hide();
    }

    private void OnExit(object sender, ExitEventArgs e)
    {
        _hotkey?.Dispose();
        _tray?.Dispose();
    }
}
