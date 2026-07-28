namespace winPreview.Core.Models;

public sealed record PreviewFile(string FullPath, FileType Type, string DisplayName, long Size)
{
    public string Directory => System.IO.Path.GetDirectoryName(FullPath) ?? string.Empty;
}
