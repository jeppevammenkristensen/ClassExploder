using System.Collections.ObjectModel;
using System.IO.Abstractions;
using AutoSpectre;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Spectre.Console;
using TruePath;

namespace ClassExploder;

[AutoSpectreForm]
public class Runner
{
    private readonly IFileSystem _fileSystem;
    public ISource Source { get; }
    public AbsolutePath OutputDirectory { get; }
    public CompilationUnitSyntax CompilationUnitSyntax { get; set; }

    public Runner(ISource source, AbsolutePath outputDirectory) : this(source, outputDirectory, new FileSystem())
    {
    }

    public Runner(ISource source, AbsolutePath outputDirectory, IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
        Source = source;
        OutputDirectory = outputDirectory;
    }
    
    [TaskStep]
    public void DisplayIntro(IAnsiConsole console)
    {
        console.Write(new FigletText("Importing"));
        console.MarkupLineInterpolated($"[green]Source path [/] [bold]{Source}[/]");
        console.MarkupLineInterpolated($"[green]Output directory[/] [bold]{OutputDirectory}[/]");
    }

    [TaskStep(StatusText = "Loading and parsing C# file", UseStatus = true)]
    public async Task LoadCSharpFile(IAnsiConsole console)
    {
        console.MarkupLine("[green]Opening source[/]");
        var result = await Source.Source();
        CompilationUnitSyntax = SyntaxFactory.ParseCompilationUnit(result);
    }

    [TaskStep(StatusText = "Splitting into files", UseStatus = true)]
    public async Task SplitIntoFiles(IAnsiConsole console)
    {
        var walker = new CSharpFileWalker(OutputDirectory, console, _fileSystem);
        // walker.CreatedFiles.TypedCollectionChanged += async (sender, args) =>
        // {
        //     if (args.NewItems is {Count: > 0} outputFiles)
        //     {
        //         foreach (var outputFile in outputFiles)    
        //         {
        //             _fileSystem.Directory.CreateDirectory(outputFile.Item1.Parent!.Value.Value);
        //             await _fileSystem.File.WriteAllTextAsync(outputFile.Item1.Value, outputFile.Item2);
        //             console.MarkupLine($"[green]Created file[/] [bold]{outputFile.Item1}[/]");
        //         }
        //     }
        //     
        // };
        walker.Visit(CompilationUnitSyntax);

        foreach (var file in walker.CreatedFiles.Where(x =>
                     x.Modification is FileModification.Changed or FileModification.New))
        {
            if (file.Modification is FileModification.Changed)
            {
                console.MarkupLineInterpolated($"[yellow]Updated {file.Path.Value}[/]");
            }
            else if (file.Modification is FileModification.New)
            {
                console.MarkupLineInterpolated($"[green]Created {file.Path.Value}[/]");
            }
            
            await _fileSystem.File.WriteAllTextAsync(file.Path.Value, file.Content);
        }
        
        console.MarkupLineInterpolated($"[green]{walker.CreatedFiles.Count} files in total[/] [bold]{OutputDirectory} [/]");
        AddedFiles = walker.CreatedFiles.Select(x => x.Path).ToHashSet();
    }

    public HashSet<AbsolutePath> AddedFiles { get; private set; }

    [TaskStep(StatusText = "Removing deleted files", UseStatus = true)]
    public void RemoveDeletedFiles(IAnsiConsole console)
    {
        var allFiles = _fileSystem.Directory.GetFiles(OutputDirectory.Value, "*.cs", SearchOption.AllDirectories)
            .Select(AbsolutePath.Create).ToHashSet();
        foreach (var absolutePath in allFiles.Except(AddedFiles))
        {
            console.MarkupLineInterpolated($"[yellow]Removing file[/] [bold]{absolutePath}[/]");
            _fileSystem.File.Delete(absolutePath.Value);
        }
        
        // Find empty directories
        DeleteEmptyDirs(OutputDirectory, console);
    }
    
    private void DeleteEmptyDirs(AbsolutePath dir, IAnsiConsole console)
    {
        try
        {
            foreach (var d in Directory.EnumerateDirectories(dir.Value))
            {
                DeleteEmptyDirs(AbsolutePath.Create(d), console);
            }

            var entries = Directory.EnumerateFileSystemEntries(dir.Value);

            if (!entries.Any())
            {
                try
                {
                    console.MarkupLineInterpolated($"[yellow]Removing directory[/] [bold]{dir}[/]");
                    Directory.Delete(dir.Value);
                }
                catch (UnauthorizedAccessException)
                {
                    console.MarkupLine("[red]Not authorized to delete directory[/]");
                }
                catch (DirectoryNotFoundException)
                {
                    console.MarkupLine("[red]Directory was not found[/]");
                }
            }
        }
        catch (UnauthorizedAccessException)
        {
            console.MarkupLine("[red]Not authorized to access directory[/]");
        }
    }
    
}