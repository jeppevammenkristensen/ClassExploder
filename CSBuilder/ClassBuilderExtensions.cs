namespace CSBuilder;

public static class ClassBuilderExtensions
{
    public static CSharpFileBuilder AddNamespace(this CSharpFileBuilder source, string namespaceName, Action<CSharpFileBuilder> builder)
    {
        return source.Block($"namespace {namespaceName}", builder);
    }
}