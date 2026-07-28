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
        var showItem = new ToolStripMenuItem("Show");
        showItem.Click += (_, _) => getMainWindow().Show();
        var exitItem = new ToolStripMenuItem("Exit");
        exitItem.Click += (_, _) => System.Windows.Application.Current.Shutdown();
        menu.Items.Add(showItem);
        menu.Items.Add(exitItem);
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
