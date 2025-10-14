using System.Diagnostics;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Spectre.Console;

namespace CSBuilder;

public class CSharpFileBuilder
{
    private readonly StringBuilder _stringBuilder = new();
    private CSharpFileBuilder()
    {
        
    }

    public static CSharpFileBuilder Create(string? initialText = null)
    {
        var builder = new CSharpFileBuilder();
        
        if (initialText != null)
        {
            builder.WriteLine(initialText);
        }

        return builder;
    }
    
    public CSharpFileBuilder WriteLine(string text)
    {
        _stringBuilder.AppendLine(text);
        return this;
    }

    public CSharpFileBuilder AddEmptyLine(int count = 1)
    {
        count = count < 1 ? 1 : count;

        for (int i = 0; i < count; i++)
        {
            _stringBuilder.AppendLine();
        }

        return this;
    }

    public CSharpFileBuilder Block(Action<CSharpFileBuilder> builderAction)
    {
        this.WriteLine("{");

        builderAction(this);

        this.WriteLine("}");
        return this;
    }
    
    public CSharpFileBuilder Block(string prefix, Action<CSharpFileBuilder> builderAction)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prefix);
        WriteLine(prefix);

        return Block(builderAction);
    }   

    public string Build()
    {
        var compliationUnt = SyntaxFactory.ParseCompilationUnit(_stringBuilder.ToString());

        if (compliationUnt.ContainsDiagnostics)
        {
            foreach (var diagnostic in compliationUnt.GetDiagnostics().Distinct())
            {
                AnsiConsole.MarkupLineInterpolated($"[red]{diagnostic.GetMessage()}[/]");
            }
            
        }
        
        return compliationUnt.NormalizeWhitespace().ToFullString();
    }

    public override string ToString()
    {
        return Build();
    }
}