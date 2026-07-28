namespace winPreview.Services;

public sealed class ExplorerSelectionService
{
    public string? GetSelectedFilePath()
    {
        try
        {
            var shellType = Type.GetTypeFromProgID("Shell.Application");
            if (shellType is null) return null;
            var shell = Activator.CreateInstance(shellType);
            var windows = shellType.InvokeMember("Windows",
                System.Reflection.BindingFlags.InvokeMethod, null, shell, null);

            if (windows is not System.Collections.IEnumerable enumerable)
                return null;

            foreach (var window in enumerable)
            {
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
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Explorer selection error: {ex.Message}");
        }

        return null;
    }
}
