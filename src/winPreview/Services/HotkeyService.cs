using System.Runtime.InteropServices;
using Vanara.PInvoke;

namespace winPreview;

/// <summary>
/// Shift+Space hotkey via low-level keyboard hook on a dedicated STA thread.
/// ponytail: WH_KEYBOARD_LL needs a classic message pump — WinUI 3's DispatcherQueue doesn't provide one.
/// </summary>
public sealed class HotkeyService : IDisposable
{
    private const uint VK_SPACE = 0x20;

    private Thread? _thread;
    private User32.SafeHHOOK _hook;
    private User32.HookProc? _proc;
    private bool _disposed;
    private readonly ManualResetEventSlim _ready = new(false);

    public event EventHandler? HotkeyPressed;

    public HotkeyService(IntPtr hwnd)
    {
        _thread = new Thread(() => RunPump())
        {
            IsBackground = true,
            Name = "winPreview.Hotkey"
        };
        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
        _ready.Wait();
    }

    private void RunPump()
    {
        _proc = HookCallback;
        _hook = User32.SetWindowsHookEx(User32.LowLevelHookType.WH_KEYBOARD_LL, _proc,
            User32.GetModuleHandle(null), 0);
        _ready.Set();

        while (User32.GetMessage(out var msg, IntPtr.Zero, 0, 0))
        {
            User32.TranslateMessage(ref msg);
            User32.DispatchMessage(ref msg);
        }
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && wParam == (IntPtr)User32.WindowMessage.WM_KEYDOWN)
        {
            var vk = Marshal.ReadInt32(lParam);
            if (vk == VK_SPACE && IsExplorerForeground() && IsShiftPressed())
            {
                HotkeyPressed?.Invoke(this, EventArgs.Empty);
            }
        }
        return User32.CallNextHookEx(_hook, nCode, wParam, lParam);
    }

    private static bool IsShiftPressed() =>
        (User32.GetAsyncKeyState(0x10) & 0x8000) != 0;

    private static bool IsExplorerForeground()
    {
        User32.GetForegroundWindow(out var hwnd);
        if (hwnd == IntPtr.Zero) return false;
        User32.GetClassName(hwnd, out var className, 256);
        return string.Equals(className, "CabinetWClass", StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        User32.PostThreadMessage(_thread!.ManagedThreadId, User32.WindowMessage.WM_QUIT, IntPtr.Zero, IntPtr.Zero);
        _hook.Dispose();
    }
}
