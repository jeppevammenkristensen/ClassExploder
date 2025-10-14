using CSBuilder;

namespace ClassExploder;

public class StringSource : ISource
{
    private readonly CSharpFileBuilder _builder;

    public StringSource(CSharpFileBuilder builder)
    {
        _builder = builder;
    }
    
    public Task<string> Source()
    {
        return Task.FromResult(_builder.Build());
    }
}