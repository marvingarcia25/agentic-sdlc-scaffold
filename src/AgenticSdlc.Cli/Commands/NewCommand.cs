using AgenticSdlc.Cli.Scaffolding;

namespace AgenticSdlc.Cli.Commands;

/// <summary>
/// Implements "agentic-sdlc new &lt;ProjectName&gt; [--output &lt;dir&gt;] [--force]":
/// generates a new golden-path project on disk and prints the resulting file tree.
/// </summary>
public static class NewCommand
{
    public static int Run(string projectName, string outputDirectory, bool force)
    {
        if (!ProjectNameValidator.IsValid(projectName))
        {
            Console.Error.WriteLine(
                $"Error: '{projectName}' is not a valid project name. " +
                "Use letters, digits, '.' or '_', starting with a letter.");
            return 1;
        }

        var projectDirectory = Path.Combine(outputDirectory, projectName);

        if (Directory.Exists(projectDirectory) && Directory.EnumerateFileSystemEntries(projectDirectory).Any() && !force)
        {
            Console.Error.WriteLine(
                $"Error: '{projectDirectory}' already exists and is not empty. Use --force to overwrite.");
            return 1;
        }

        Directory.CreateDirectory(projectDirectory);

        var files = ScaffoldDefinition.Build(projectName);
        var writtenPaths = ScaffoldGenerator.WriteToDisk(projectDirectory, files);

        PrintSuccess(projectName, projectDirectory, writtenPaths);
        return 0;
    }

    private static void PrintSuccess(string projectName, string projectDirectory, IReadOnlyList<string> writtenPaths)
    {
        Console.WriteLine($"Created {projectName} at {projectDirectory}");
        Console.WriteLine();
        Console.WriteLine("Files generated:");
        foreach (var path in writtenPaths)
        {
            Console.WriteLine($"  {path}");
        }

        Console.WriteLine();
        Console.WriteLine("Next steps:");
        Console.WriteLine($"  cd {projectDirectory}");
        Console.WriteLine("  dotnet build");
        Console.WriteLine("  dotnet test");
    }
}
