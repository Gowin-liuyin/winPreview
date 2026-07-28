using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Microsoft.Windows.AppLifecycle;
using Vanara.PInvoke;

namespace winPreview;

public partial class App : Application
{
    private MainWindow? _mainWindow;

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        var instance = AppInstance.FindOrRegisterIsSingleInstance("winPreview-single-instance");
        if (!instance.IsCurrent)
        {
            instance.RedirectActivationToAsync(args).AsTask().Wait();
            Process.GetCurrentProcess().Kill();
            return;
        }

        instance.Activated += OnInstanceActivated;
        _mainWindow = new MainWindow();
        _mainWindow.Activate();
    }

    private void OnInstanceActivated(object? sender, AppActivationArguments e)
    {
        _mainWindow?.Activate();
    }
}
