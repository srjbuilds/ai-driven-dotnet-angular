# Example: Microservices

Illustrative structure for when the Modular Monolith's Ordering module has
actually outgrown a single deployable — proven by real scaling/deployment
needs, per the criteria in `.claude/skills/architecture/DECISION-GUIDE.md`.
Structural walkthrough only.

```
services/
  ordering-service/
    src/ (its own Domain/Application/Infrastructure/Api, own database)
    Dockerfile
  catalog-service/
    src/
    Dockerfile
  shared/
    contracts/           # versioned API/event contracts both services agree on
```

Communication: `ordering-service` calls `catalog-service` via a versioned
HTTP API (or subscribes to `catalog-service`'s events over Azure Service
Bus) — never via a shared database or direct in-process reference. Each
service has its own database (database-per-service). Distributed tracing
(OpenTelemetry → Application Insights, see `.claude/skills/azure/SKILL.md`)
is wired in from day one so a request spanning both services can be followed
end to end. Resilience (retry/circuit breaker via
`Microsoft.Extensions.Http.Resilience`) wraps every cross-service call.

**Why this is the exception, not the default:** this structure pays a real,
ongoing cost (network calls where there used to be method calls, eventual
consistency, two deployments to coordinate, two databases to keep
consistent). Only adopt it once the Modular Monolith example's boundaries
have proven insufficient for an actual, current operational need.
