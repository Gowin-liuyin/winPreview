using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Windowing;
using Vanara.PInvoke;

namespace winPreview;

public sealed partial class MainWindow : Window
{
    private const int HOTKEY_ID = 9000;
    private const uint MOD_SHIFT = 0x0004;
    private const uint VK_SPACE = 0x20;

    private readonly TrayIconService _tray;
    private readonly HotkeyService _hotkey;
    private readonly ExplorerSelectionService _explorerSel;
    private readonly PreviewWindow _preview;

    public MainWindow()
    {
        InitializeComponent();
        Visibility = Visibility.Collapsed;
        AppWindow.Hide();

        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);

        _tray = new TrayIconService(hwnd);
        _hotkey = new HotkeyService(hwnd);
        _explorerSel = new ExplorerSelectionService();
        _preview = new PreviewWindow();

        _hotkey.HotkeyPressed += OnHotkeyPressed;
        Closed += (_, _) => { _tray.Dispose(); _hotkey.Dispose(); };
    }

    private void OnHotkeyPressed(object? sender, EventArgs e)
    {
        try
        {
            var path = _explorerSel.GetSelectedFilePath();
            if (path is null) return;

            var file = Core.Services.FileTypeClassifier.BuildPreviewFile(path);
            if (file is null) return;

            _ = _preview.ShowPreviewAsync(file);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Preview error: {ex.Message}");
        }
    }
}
