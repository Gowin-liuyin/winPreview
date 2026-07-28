using System.Runtime.InteropServices;

namespace winPreview;

/// <summary>
/// Gets the first selected file path from the foreground Explorer window.
/// ponytail: COM interop — no UI Automation, no MS shell APIs. Single-purpose, no caching.
/// </summary>
public sealed class ExplorerSelectionService
{
    public string? GetSelectedFilePath()
    {
        try
        {
            // Late-bound COM to avoid adding interop assemblies.
            var shellType = Type.GetTypeFromProgID("Shell.Application");
            if (shellType is null) return null;
            var shell = Activator.CreateInstance(shellType);
            var windows = shellType.InvokeMember("Windows",
                System.Reflection.BindingFlags.InvokeMethod, null, shell, null);

            if (windows is not System.Collections.IEnumerable enumerable)
                return null;

            foreach (var window in enumerable)
            {
                var locationName = window.GetType().InvokeMember("LocationName",
                    System.Reflection.BindingFlags.GetProperty, null, window, null) as string;

                var document = window.GetType().InvokeMember("Document",
                    System.Reflection.BindingFlags.GetProperty, null, window, null);

                if (document is null) continue;

                var selectedItems = document.GetType().InvokeMember("SelectedItems",
                    System.Reflection.BindingFlags.InvokeMethod, null, document, null);

                if (selectedItems is not System.Collections.IEnumerable items) continue;

                foreach (var item in items)
                {
                    var path = item.GetType().InvokeMember("Path",
                        System.Reflection.BindingFlags.GetProperty, null, item, null) as string;
                    if (!string.IsNullOrEmpty(path))
                        return path;
                }
            }
        }
        catch (COMException)
        {
            // Explorer tab may be in a state that doesn't support folder view — ignore.
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Explorer selection error: {ex.Message}");
        }

        return null;
    }
}
