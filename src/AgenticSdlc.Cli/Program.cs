using AgenticSdlc.Cli.Commands;

const string ToolVersion = "1.0.0";

return RunCli(args);

static int RunCli(string[] args)
{
    if (args.Length == 0)
    {
        PrintUsage();
        return 1;
    }

    if (HasHelpFlag(args))
    {
        PrintUsage();
        return 0;
    }

    if (HasVersionFlag(args))
    {
        Console.WriteLine(ToolVersion);
        return 0;
    }

    return args[0] switch
    {
        "new" => RunNewCommand(args),
        "list" => ListCommand.Run(),
        _ => HandleUnknownCommand(args[0])
    };
}

static int RunNewCommand(string[] args)
{
    var positionalArgs = args.Skip(1).Where(a => !a.StartsWith("--")).ToArray();

    if (positionalArgs.Length == 0)
    {
        Console.Error.WriteLine("Error: 'new' requires a project name. Usage: agentic-sdlc new <ProjectName>");
        return 1;
    }

    var projectName = positionalArgs[0];
    var outputDirectory = ReadOptionValue(args, "--output") ?? Directory.GetCurrentDirectory();
    var force = args.Contains("--force");

    return NewCommand.Run(projectName, outputDirectory, force);
}

static int HandleUnknownCommand(string commandName)
{
    Console.Error.WriteLine($"Error: unknown command '{commandName}'.");
    PrintUsage();
    return 1;
}

static string? ReadOptionValue(string[] args, string optionName)
{
    var optionIndex = Array.IndexOf(args, optionName);
    var hasValueAfterOption = optionIndex >= 0 && optionIndex + 1 < args.Length;
    return hasValueAfterOption ? args[optionIndex + 1] : null;
}

static bool HasHelpFlag(string[] args) => args.Contains("--help") || args.Contains("-h");

static bool HasVersionFlag(string[] args) => args.Contains("--version") || args.Contains("-v");

static void PrintUsage()
{
    Console.WriteLine("""
        agentic-sdlc - golden-path scaffold generator for the Agentic SDLC reference architecture

        Usage:
          agentic-sdlc new <ProjectName> [--output <dir>] [--force]
              Scaffold a new .NET 8 Azure Function project pre-wired with rate limiting,
              CI, tests, Docker, Kubernetes, and the 7-agent Claude cast.

              --output <dir>   Directory to create the project in (default: current directory)
              --force          Overwrite an existing, non-empty directory

          agentic-sdlc list
              Show the file tree "new" generates, with a one-line purpose per file.

          agentic-sdlc --help, -h       Show this help text
          agentic-sdlc --version, -v    Show the tool version

        Examples:
          agentic-sdlc new PaymentsApi
          agentic-sdlc new PaymentsApi --output ./services --force
          agentic-sdlc list
        """);
}
