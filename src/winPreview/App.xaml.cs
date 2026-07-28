using System.Windows;
using winPreview.Services;

namespace winPreview;

public partial class App : Application
{
    private TrayIconService? _tray;
    private HotkeyService? _hotkey;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var mainWindow = new MainWindow();
        mainWindow.Show();
        mainWindow.Hide();

        _tray = new TrayIconService(() => mainWindow);
        _hotkey = new HotkeyService(mainWindow);
        _hotkey.HotkeyPressed += (_, _) =>
        {
            var svc = new ExplorerSelectionService();
            var path = svc.GetSelectedFilePath();
            if (path is null) return;

            var file = Core.Services.FileTypeClassifier.BuildPreviewFile(path);
            if (file is null) return;

            mainWindow.Dispatcher.InvokeAsync(() => mainWindow.ShowPreview(file));
        };
    }

    private void OnExit(object sender, ExitEventArgs e)
    {
        _hotkey?.Dispose();
        _tray?.Dispose();
    }
}
