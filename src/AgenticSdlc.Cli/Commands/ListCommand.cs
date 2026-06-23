using AgenticSdlc.Cli.Scaffolding;

namespace AgenticSdlc.Cli.Commands;

/// <summary>
/// Implements "agentic-sdlc list": previews the file tree "new" would generate,
/// with a one-line purpose per file, without writing anything to disk.
/// </summary>
public static class ListCommand
{
    private const string SampleProjectName = "MyProject";

    public static int Run()
    {
        var files = ScaffoldDefinition.Build(SampleProjectName);

        Console.WriteLine($"agentic-sdlc new <ProjectName> generates (paths shown for '{SampleProjectName}'):");
        Console.WriteLine();

        foreach (var file in files)
        {
            Console.WriteLine($"  {file.RelativePath}");
            Console.WriteLine($"    {file.Purpose}");
        }

        return 0;
    }
}
