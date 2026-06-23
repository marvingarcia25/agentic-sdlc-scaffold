namespace AgenticSdlc.Cli.Scaffolding;

/// <summary>
/// Defines every file the golden-path scaffold generates for a given project name.
/// This is the single source of truth for both "agentic-sdlc new" (writes the files)
/// and "agentic-sdlc list" (previews the file tree) — they call the same method here
/// so the preview can never drift from what actually gets generated.
/// </summary>
public static class ScaffoldDefinition
{
    public static IReadOnlyList<ScaffoldFile> Build(string projectName)
    {
        string Load(string templateFileName) => TemplateLoader.Load(templateFileName, projectName);

        return new List<ScaffoldFile>
        {
            new($"{projectName}.sln", Load("sln.txt"),
                "Solution file tying the Function app and test project together."),

            new($"src/{projectName}.csproj", Load("FunctionProject.csproj.txt"),
                "Azure Functions (.NET 8 isolated) project file."),
            new("src/Program.cs", Load("ProgramTemplate.txt"),
                "Function host startup: registers the rate limiter and binds RateLimitOptions from config."),
            new("src/host.json", Load("host.json.txt"),
                "Azure Functions host configuration, including Application Insights sampling."),
            new("src/local.settings.json", Load("local.settings.json.txt"),
                "Local-only settings (storage emulator, rate limit tiers) — never deployed, gitignored."),
            new("src/Functions/HelloFunction.cs", Load("FunctionTemplate.txt"),
                "Starter HTTP-triggered endpoint demonstrating the rate-limit-first pattern."),
            new("src/RateLimiting/IRateLimiter.cs", Load("IRateLimiterTemplate.txt"),
                "Rate limiter contract every HTTP-triggered function depends on."),
            new("src/RateLimiting/RateLimitOptions.cs", Load("RateLimitOptionsTemplate.txt"),
                "Per-tier (free/standard/premium) request limits, bound from configuration."),
            new("src/RateLimiting/ApiKeyTierRateLimiter.cs", Load("ApiKeyTierRateLimiterTemplate.txt"),
                "In-memory fixed-window rate limiter keyed by API key tier (starter implementation)."),

            new($"tests/{projectName}.Tests.csproj", Load("TestProject.csproj.txt"),
                "xUnit test project referencing the Function app."),
            new("tests/RateLimiting/ApiKeyTierRateLimiterTests.cs", Load("HelloFunctionTestsTemplate.txt"),
                "Starter tests proving the rate limiter allows requests within tier limits and rejects beyond them."),

            new(".github/workflows/ci.yml", Load("ci.yml.txt"),
                "CI pipeline: restore, build, and test on every push and pull request."),
            new("Dockerfile", Load("Dockerfile.txt"),
                "Multi-stage build producing a deployable container image for the Function app."),
            new("k8s/deployment.yaml", Load("deployment.yaml.txt"),
                "Kubernetes Deployment and Service with resource limits and health probes."),

            new(".claude/agents/planning.md", Load("agent-planning.md.txt"),
                "Planning agent: scopes a feature request into a plan before code is written."),
            new(".claude/agents/implementation.md", Load("agent-implementation.md.txt"),
                "Implementation agent: writes code against an approved plan."),
            new(".claude/agents/qa.md", Load("agent-qa.md.txt"),
                "QA agent: verifies the implementation with evidence (build/test output)."),
            new(".claude/agents/code-review.md", Load("agent-code-review.md.txt"),
                "Code review agent: checks readability, scope, and SOLID adherence."),
            new(".claude/agents/security-review.md", Load("agent-security-review.md.txt"),
                "Security review agent: checks auth, secrets, and rate-limit bypass risk."),
            new(".claude/agents/deployment.md", Load("agent-deployment.md.txt"),
                "Deployment agent: owns CI/CD, Docker, and Kubernetes correctness."),
            new(".claude/agents/observability.md", Load("agent-observability.md.txt"),
                "Observability agent: ensures production issues are diagnosable from logs/metrics."),

            new("CLAUDE.md", Load("CLAUDE.md.txt"),
                "Project-specific guidance for AI agents working in this repo."),
            new("README.md", Load("ProjectReadme.md.txt"),
                "Public-facing README: what the project is, how to build, test, and deploy it."),
            new(".gitignore", Load("ProjectGitignore.txt"),
                "Standard .NET gitignore, plus local.settings.json to keep local secrets out of git."),
        };
    }
}
