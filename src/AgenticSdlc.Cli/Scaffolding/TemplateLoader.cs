using System.Reflection;

namespace AgenticSdlc.Cli.Scaffolding;

/// <summary>
/// Reads embedded template files and substitutes project-specific tokens.
/// Templates live under src/AgenticSdlc.Cli/Templates and are embedded as resources
/// at build time, so the CLI never reaches out to the network to generate a project.
/// </summary>
public static class TemplateLoader
{
    private const string ProjectNameToken = "__PROJECT_NAME__";
    private const string ProjectNameLowerToken = "__PROJECT_NAME_LOWER__";
    private const string ResourceNamespacePrefix = "AgenticSdlc.Cli.Templates.";

    /// <summary>
    /// Loads a template by file name (e.g. "Function.cs.template") and replaces the
    /// project name tokens with the values for the project being scaffolded.
    /// </summary>
    public static string Load(string templateFileName, string projectName)
    {
        var resourceName = ResourceNamespacePrefix + templateFileName;
        var assembly = Assembly.GetExecutingAssembly();

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded template not found: {resourceName}");
        using var reader = new StreamReader(stream);
        var content = reader.ReadToEnd();

        return content
            .Replace(ProjectNameToken, projectName)
            .Replace(ProjectNameLowerToken, projectName.ToLowerInvariant());
    }
}
