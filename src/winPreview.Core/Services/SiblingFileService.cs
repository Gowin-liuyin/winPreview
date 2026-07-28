using winPreview.Core.Models;

namespace winPreview.Core.Services;

public interface ISiblingFileService
{
    IReadOnlyList<PreviewFile> GetSiblings(PreviewFile current);
    int GetIndex(PreviewFile current);
}

public sealed class SiblingFileService : ISiblingFileService
{
    private readonly Func<string, IEnumerable<string>> _enumerate;

    public SiblingFileService() : this(Directory.EnumerateFiles) { }

    public SiblingFileService(Func<string, IEnumerable<string>> enumerate)
    {
        _enumerate = enumerate;
    }

    public IReadOnlyList<PreviewFile> GetSiblings(PreviewFile current)
    {
        if (!Directory.Exists(current.Directory)) return Array.Empty<PreviewFile>();

        return _enumerate(current.Directory)
            .Select(p => FileTypeClassifier.BuildPreviewFile(p))
            .Where(f => f is not null)
            .Cast<PreviewFile>()
            .OrderBy(f => f.FullName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public int GetIndex(PreviewFile current)
    {
        var siblings = GetSiblings(current);
        for (var i = 0; i < siblings.Count; i++)
        {
            if (string.Equals(siblings[i].FullPath, current.FullPath, StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }
}
