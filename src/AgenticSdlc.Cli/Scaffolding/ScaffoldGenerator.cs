namespace AgenticSdlc.Cli.Scaffolding;

/// <summary>
/// Writes a scaffold definition to disk under a target project directory.
/// </summary>
public static class ScaffoldGenerator
{
    /// <summary>
    /// Writes every file in <paramref name="files"/> under <paramref name="projectDirectory"/>,
    /// creating parent directories as needed. Returns the relative paths written, in order.
    /// </summary>
    public static IReadOnlyList<string> WriteToDisk(string projectDirectory, IReadOnlyList<ScaffoldFile> files)
    {
        var writtenPaths = new List<string>(files.Count);

        foreach (var file in files)
        {
            var fullPath = Path.Combine(projectDirectory, file.RelativePath);
            var directory = Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(fullPath, file.Content);
            writtenPaths.Add(file.RelativePath);
        }

        return writtenPaths;
    }
}
