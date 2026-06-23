namespace AgenticSdlc.Cli.Scaffolding;

/// <summary>
/// A single file to be written when scaffolding a new project: its destination path
/// (relative to the project root), its rendered content, and a one-line description
/// of why it exists. The description is reused by both "agentic-sdlc new" (success output)
/// and "agentic-sdlc list" (preview output), so the two commands never drift apart.
/// </summary>
public sealed record ScaffoldFile(string RelativePath, string Content, string Purpose);
