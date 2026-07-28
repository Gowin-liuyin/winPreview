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
    private readonly Func<string, bool> _dirExists;

    public SiblingFileService() : this(Directory.EnumerateFiles, Directory.Exists) { }

    public SiblingFileService(Func<string, IEnumerable<string>> enumerate, Func<string, bool> dirExists)
    {
        _enumerate = enumerate;
        _dirExists = dirExists;
    }

    public IReadOnlyList<PreviewFile> GetSiblings(PreviewFile current)
    {
        if (!_dirExists(current.Directory)) return Array.Empty<PreviewFile>();

        return _enumerate(current.Directory)
            .Select(p => FileTypeClassifier.BuildPreviewFile(p))
            .Where(f => f is not null)
            .Cast<PreviewFile>()
            .OrderBy(f => f.FullPath, StringComparer.OrdinalIgnoreCase)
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
