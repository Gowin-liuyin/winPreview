using System.Runtime.InteropServices;
using System.Windows;
using Vanara.PInvoke;

namespace winPreview.Services;

public sealed class HotkeyService : IDisposable
{
    private const int HOTKEY_ID = 9000;
    private const uint MOD_SHIFT = 0x0004;
    private const uint VK_SPACE = 0x20;

    private readonly IntPtr _hwnd;
    private readonly HwndSource _source;
    private bool _disposed;

    public event EventHandler? HotkeyPressed;

    public HotkeyService(Window window)
    {
        var helper = new System.Windows.Interop.WindowInteropHelper(window);
        _hwnd = helper.Handle;
        _source = System.Windows.Interop.HwndSource.FromHwnd(_hwnd);
        _source?.AddHook(WndProc);

        if (!User32.RegisterHotKey(_hwnd, HOTKEY_ID, (User32.HotKeyModifiers)MOD_SHIFT, VK_SPACE))
        {
            System.Diagnostics.Debug.WriteLine("Failed to register hotkey");
        }
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == (int)User32.WindowMessage.WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
        {
            HotkeyPressed?.Invoke(this, EventArgs.Empty);
            handled = true;
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        User32.UnregisterHotKey(_hwnd, HOTKEY_ID);
        _source?.RemoveHook(WndProc);
    }
}
