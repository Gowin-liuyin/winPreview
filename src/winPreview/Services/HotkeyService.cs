using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Vanara.PInvoke;

namespace winPreview.Services;

public sealed class HotkeyService : IDisposable
{
    private const int WM_KEYDOWN = 0x0100;
    private const uint VK_SPACE = 0x20;

    private HwndSource? _source;
    private User32.HookProc? _proc;
    private User32.SafeHHOOK? _hook;
    private bool _disposed;

    public event EventHandler? HotkeyPressed;

    public HotkeyService(Window window)
    {
        var helper = new WindowInteropHelper(window);
        _source = HwndSource.FromHwnd(helper.Handle);
        if (_source == null)
        {
            // Window not ready yet — wait for SourceInitialized.
            window.SourceInitialized += (_, _) =>
            {
                _source = HwndSource.FromHwnd(helper.Handle);
                InstallHook();
            };
        }
        else
        {
            InstallHook();
        }
    }

    private void InstallHook()
    {
        _source?.AddHook(WndProc);
        _proc = HookCallback;
        // Low-level hook: hMod = module containing the callback = current process.
        var hMod = Kernel32.GetModuleHandle(null);
        _hook = User32.SetWindowsHookEx(User32.HookType.WH_KEYBOARD_LL, _proc, hMod, 0);
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN)
        {
            var vkCode = Marshal.ReadInt32(lParam);
            if (vkCode == VK_SPACE && IsExplorerFileListFocused())
            {
                _ = Application.Current?.Dispatcher.BeginInvoke(
                    new Action(() => HotkeyPressed?.Invoke(this, EventArgs.Empty)));
            }
        }
        return User32.CallNextHookEx(_hook, nCode, wParam, lParam);
    }

    private static string GetWindowClassName(HWND hwnd)
    {
        var sb = new System.Text.StringBuilder(256);
        User32.GetClassName(hwnd, sb, sb.Capacity);
        return sb.ToString();
    }

    private static bool IsExplorerFileListFocused()
    {
        var hwnd = User32.GetForegroundWindow();
        if (hwnd == HWND.NULL) return false;

        if (GetWindowClassName(hwnd) != "CabinetWClass")
            return false;

        var focused = User32.GetFocus();
        if (focused == HWND.NULL) return false;
        return GetWindowClassName(focused) == "DirectUIHWND";
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _source?.RemoveHook(WndProc);
        _hook?.Dispose();
        GC.KeepAlive(_proc);
    }
}
