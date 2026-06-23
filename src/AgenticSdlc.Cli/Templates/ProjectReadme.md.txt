# __PROJECT_NAME__

A .NET 8 isolated-process Azure Function, scaffolded from the
[agentic-sdlc-scaffold](https://github.com/marvingarcia25/agentic-sdlc-scaffold) golden path.

## What's included
- `src/` — the Function app, with an `IRateLimiter` checked on every HTTP-triggered endpoint, keyed by the `x-api-key` header and per-tier limits in configuration.
- `tests/` — xUnit tests for the rate limiter.
- `.github/workflows/ci.yml` — build and test on every push and pull request.
- `Dockerfile` — containerized build for the Function app.
- `k8s/deployment.yaml` — a Kubernetes Deployment and Service with resource limits and health probes.
- `.claude/agents/` — role definitions for a 7-agent SDLC cast (planning, implementation, QA, code review, security review, deployment, observability).

## Getting started

```bash
dotnet build
dotnet test
```

Run locally with the Azure Functions Core Tools:

```bash
cd src
func start
```

Then call the starter endpoint:

```bash
curl -H "x-api-key: demo-key" http://localhost:7071/api/hello
```

## Rate limiting
Limits are configured per tier in `local.settings.json` (local) or app settings (deployed),
under the `RateLimiting` section. The starter ships three tiers: `free`, `standard`, `premium`.
Replace `ApiKeyTierRateLimiter.ResolveTier` with a real lookup against your API key store.

## Deploying
Build and run the container:

```bash
docker build -t __PROJECT_NAME_LOWER__ .
docker run -p 8080:80 __PROJECT_NAME_LOWER__
```

Apply the Kubernetes manifest:

```bash
kubectl apply -f k8s/deployment.yaml
```
