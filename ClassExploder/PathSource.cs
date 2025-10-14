using System.IO.Abstractions;
using TruePath;

namespace ClassExploder;

public class PathSource : ISource
{
    private readonly AbsolutePath _source;
    private readonly IFileSystem _fileSystem;

    public PathSource(AbsolutePath source) : this(source,new FileSystem())
    {
    }

    public PathSource(AbsolutePath source, IFileSystem fileSystem)
    {
        _source = source;
        _fileSystem = fileSystem;
    }

    public async Task<string> Source() => await _fileSystem.File.ReadAllTextAsync(_source.Value);
}