using System.Runtime.InteropServices;
using Vanara.PInvoke;

namespace winPreview;

/// <summary>
/// System tray icon via Shell_NotifyIcon P/Invoke.
/// ponytail: no WPF interop, no third-party tray libs — direct P/Invoke keeps it lean.
/// </summary>
public sealed class TrayIconService : IDisposable
{
    private const int WM_TRAYICON = 0x8001; // WM_APP + 1
    private const int NIM_ADD = 0x00000000;
    private const int NIM_DELETE = 0x00000002;
    private const int NIF_MESSAGE = 0x00000001;
    private const int NIF_ICON = 0x00000002;
    private const int NIF_TIP = 0x00000004;

    private readonly IntPtr _hwnd;
    private bool _disposed;

    public TrayIconService(IntPtr hwnd)
    {
        _hwnd = hwnd;
        AddIcon();
    }

    private void AddIcon()
    {
        var hIcon = User32.LoadImage(IntPtr.Zero, System.Drawing.SystemIcons.Information.Handle,
            User32.ImageType.IMAGE_ICON, 16, 16, User32.LoadImageOptions.LR_SHARED);

        var data = new User32.NOTIFYICONDATA
        {
            cbSize = (uint)Marshal.SizeOf<User32.NOTIFYICONDATA>(),
            hWnd = _hwnd,
            uID = 1,
            uFlags = NIF_ICON | NIF_MESSAGE | NIF_TIP,
            uCallbackMessage = WM_TRAYICON,
            hIcon = hIcon,
            szTip = "winPreview"
        };

        User32.Shell_NotifyIcon(NIM_ADD, data);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        var data = new User32.NOTIFYICONDATA
        {
            cbSize = (uint)Marshal.SizeOf<User32.NOTIFYICONDATA>(),
            hWnd = _hwnd,
            uID = 1
        };
        User32.Shell_NotifyIcon(NIM_DELETE, data);
    }
}
