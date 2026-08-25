---
name: architecture
description: Chooses and applies an enterprise .NET architecture (Clean Architecture, Vertical Slice, Modular Monolith, Microservices, Layered, or Hybrid). Use when starting a new project/module, or when asked which architecture to use, how to structure a solution, or how to enforce layering.
user-invocable: true
---

# Architecture Skill

This skill helps you choose and apply an architecture — it does not replace
`.claude/rules/architecture.md` (the always-on constraints); it's the
deeper knowledge you load when actively making a structural decision.

## Step 1: Decide which architecture fits

Don't default to Clean Architecture out of habit or to Microservices out of
hype. Check `DECISION-GUIDE.md` in this folder for the full comparison table
and criteria. Short version:

- **Layered** — small internal tools, short-lived apps. Simple, but tends to
  accumulate a bloated "Business" layer over time.
- **Clean Architecture** — the default for most enterprise line-of-business
  apps. Clear dependency direction, highly testable, works well with CQRS.
- **Vertical Slice** — feature-heavy systems where features vary a lot from
  each other; avoids the "shared abstraction that fits no feature well"
  problem of strict layering.
- **Modular Monolith** — large systems with genuinely separate business
  domains, multiple teams, but not (yet) a deployment/scaling reason to go
  distributed. Strongly recommended over jumping straight to microservices.
- **Microservices** — only when independent deployability, independent
  scaling, or team-topology boundaries are a real, current requirement — not
  a speculative future one. The distributed-systems tax (network calls,
  eventual consistency, observability, deployment complexity) is real and
  paid on day one.
- **Hybrid** — Clean Architecture *inside* each module of a Modular Monolith,
  or Vertical Slice *inside* each bounded context, is common and often the
  best of both — see `DECISION-GUIDE.md`.

## Step 2: Clean Architecture layout (the most common choice)

```
src/
  Domain/           # entities, value objects, domain events, domain services
                     # — no dependencies on anything else in the solution
  Application/      # use cases (CQRS commands/queries + handlers via MediatR),
                     # interfaces for infrastructure concerns (IRepository, IEmailSender),
                     # DTOs, validators, mapping
  Infrastructure/    # EF Core DbContext + configurations, external service
                     # clients, implementations of Application's interfaces
  Api/               # minimal API endpoints, composition root (Program.cs),
                     # OpenAPI, auth, middleware
```

Dependency direction: `Api` → `Application` + `Infrastructure` → `Domain`.
`Infrastructure` implements interfaces *defined in* `Application` (dependency
inversion) — `Application` never references `Infrastructure` directly.

Use CQRS (MediatR `ICommand`/`IQuery` + handlers) inside `Application` when
read and write models genuinely diverge (complex reporting queries vs. simple
writes) — not as a blanket rule for every single operation. A repository
abstraction is optional in this architecture: EF Core's `DbContext` already
is a unit-of-work/repository; add a repository interface only when you need
to substitute the data source in tests or truly abstract EF Core away.

## Step 3: Vertical Slice layout

```
Features/
  Orders/
    CreateOrder/
      CreateOrderCommand.cs
      CreateOrderHandler.cs
      CreateOrderValidator.cs
      CreateOrderEndpoint.cs
      CreateOrderTests.cs
    GetOrderById/
      GetOrderByIdQuery.cs
      GetOrderByIdHandler.cs
      GetOrderByIdEndpoint.cs
```

Each feature owns everything it needs, top to bottom. Shared domain
entities/value objects still live in a `Domain/` folder referenced by all
features; only the per-feature request/response/handler/endpoint code is
duplicated-by-design across slices. Prefer this over Clean Architecture when
features have little in common with each other and a shared layered
abstraction would just be a thin, unhelpful pass-through.

## Step 4: Modular Monolith layout

```
src/
  Modules/
    Ordering/
      Ordering.Domain/
      Ordering.Application/
      Ordering.Infrastructure/
      Ordering.Api/            # exposes only this module's endpoints
    Catalog/
      Catalog.Domain/ ...
  Host/                        # composes all modules into one deployable app
```

- Each module owns its own database schema (or its own database entirely) —
  no cross-module joins or shared tables.
- Modules communicate via in-process integration events (a lightweight
  mediator/event bus) or well-defined internal contracts — never by
  referencing another module's internal types directly.
- This gives you most of microservices' boundary discipline without the
  distributed-systems operational cost; it's the recommended stepping stone
  before (if ever) splitting into real services.

## Step 5: Microservices — only if justified

If the decision table justifies it: each service owns its own database
(database-per-service), communicates via versioned API contracts and/or
asynchronous messaging (Azure Service Bus, etc.), and needs distributed
tracing/observability (see `.claude/skills/azure/SKILL.md`) and resilience
(retries, circuit breakers via `Microsoft.Extensions.Http.Resilience`) from
day one, not bolted on later. Avoid distributed transactions; use the Saga
pattern or eventual consistency with compensating actions instead.

## Testing implications

Whatever architecture you choose, keep `Domain`/`Application` testable in
isolation (no database, no HTTP) and push integration-heavy tests to a
smaller, slower test suite. See `.claude/skills/testing/SKILL.md`.
