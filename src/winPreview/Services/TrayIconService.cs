using System.Windows;
using System.Windows.Forms;
using Drawing = System.Drawing;

namespace winPreview.Services;

public sealed class TrayIconService : IDisposable
{
    private readonly NotifyIcon _icon;

    public TrayIconService(Func<Window> getMainWindow)
    {
        _icon = new NotifyIcon
        {
            Icon = Drawing.SystemIcons.Information,
            Visible = true,
            Text = "winPreview"
        };

        var menu = new ContextMenuStrip();
        menu.Items.Add("Show", (_, _) => getMainWindow().Show());
        menu.Items.Add("Exit", (_, _) => System.Windows.Application.Current.Shutdown());
        _icon.ContextMenuStrip = menu;

        _icon.DoubleClick += (_, _) =>
        {
            var w = getMainWindow();
            w.Show();
            w.Activate();
        };
    }

    public void Dispose() => _icon.Dispose();
}
