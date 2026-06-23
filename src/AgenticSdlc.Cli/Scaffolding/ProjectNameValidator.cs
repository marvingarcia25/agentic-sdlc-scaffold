using System.Text.RegularExpressions;

namespace AgenticSdlc.Cli.Scaffolding;

/// <summary>
/// Validates that a project name is safe to use as a C# namespace, file name, and
/// directory name. Keeping this strict avoids generating a project that fails to compile
/// because of an invalid identifier.
/// </summary>
public static class ProjectNameValidator
{
    private static readonly Regex ValidProjectNamePattern = new(
        @"^[A-Za-z][A-Za-z0-9_.]*$", RegexOptions.Compiled);

    public static bool IsValid(string projectName) =>
        !string.IsNullOrWhiteSpace(projectName) && ValidProjectNamePattern.IsMatch(projectName);
}
