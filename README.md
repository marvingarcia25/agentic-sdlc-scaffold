# agentic-sdlc-scaffold

A .NET 8 CLI that generates a new project pre-wired with the "agentic sdlc" guardrails
for the [Agentic SDLC Studio](https://agentic-sdlc-studio-o685u.azurewebsites.net/)
reference architecture — so teams start from a compliant baseline instead of having to
remember to add rate limiting, CI, tests, and agent role definitions after the fact.

Companion projects:
- **Showcase** (interactive walkthrough of the 7-agent dev lifecycle): https://agentic-sdlc-studio-o685u.azurewebsites.net/
- **Reference template repo**: https://github.com/marvingarcia25/agentic-sdlc-reference

## What it does

`agentic-sdlc new <ProjectName>` scaffolds a new directory containing:

| Path | Why it exists |
|---|---|
| `src/*.csproj`, `*.sln` | A .NET 8 isolated-process Azure Function, ready to build. |
| `src/Functions/HelloFunction.cs` | Starter HTTP-triggered endpoint demonstrating the rate-limit-first pattern — every endpoint checks `IRateLimiter` before running business logic. |
| `src/RateLimiting/*.cs` | An `IRateLimiter` contract and an in-memory, per-tier (free/standard/premium) implementation keyed by the `x-api-key` header. Swap the in-memory store for Redis before running multiple instances. |
| `tests/*.csproj` | An xUnit test project with starter tests for the rate limiter, so "tested by default" isn't optional. |
| `.github/workflows/ci.yml` | Build + test on every push and pull request. No secrets required — it stays green out of the box. |
| `Dockerfile` | Multi-stage build producing a deployable container image. |
| `k8s/deployment.yaml` | A Kubernetes Deployment + Service with resource limits and health probes already set, not left as an exercise. |
| `.claude/agents/*.md` | Role definitions for the 7-agent SDLC cast (planning, implementation, QA, code review, security review, deployment, observability) used in the showcase, so a coding agent dropped into this repo already knows its lane. |
| `CLAUDE.md`, `README.md`, `.gitignore` | Project-specific agent guidance and onboarding docs, generated with the real project name substituted in. |

Each guardrail exists because it's the thing that's easy to skip under deadline pressure —
rate limiting, tests, and CI are wired in from commit zero instead of being a follow-up ticket.

## Install

### Option A — from a local pack (no NuGet feed required)

```bash
git clone https://github.com/marvingarcia25/agentic-sdlc-scaffold.git
cd agentic-sdlc-scaffold
dotnet pack -c Release -o ./nupkg
dotnet tool install --global --add-source ./nupkg AgenticSdlc.Cli
```

### Option B — build and run from source

```bash
git clone https://github.com/marvingarcia25/agentic-sdlc-scaffold.git
cd agentic-sdlc-scaffold
dotnet build -c Release
dotnet run --project src/AgenticSdlc.Cli -- list
```

## Usage

```bash
# Preview the file tree "new" will generate, with a one-line purpose per file
agentic-sdlc list

# Scaffold a new project in the current directory
agentic-sdlc new JohnDoesApi

# Scaffold into a specific directory, overwriting if it already exists
agentic-sdlc new JohnDoesApi --output ./services --force

agentic-sdlc --help
agentic-sdlc --version
```

After generating a project:

```bash
cd JohnDoesApi
dotnet build
dotnet test
```

## How it works

Templates live under `src/AgenticSdlc.Cli/Templates/` and are embedded as resources at
build time — `agentic-sdlc new` never reaches out to the network to generate a project.
The project name you pass in is substituted into namespaces, the `.csproj`/`.sln` files,
Kubernetes manifest labels, and the generated README/CLAUDE.md.

`agentic-sdlc list` and `agentic-sdlc new` share a single source of truth
(`ScaffoldDefinition.Build`), so the preview can never drift from what actually gets written
to disk.

## Building and testing this CLI

```bash
dotnet build -c Release
dotnet run --project src/AgenticSdlc.Cli -- new SampleSvc --output /tmp/smoke-test
cd /tmp/smoke-test/SampleSvc && dotnet build && dotnet test
```
