---
name: dotnet
description: Modern .NET 10 platform patterns — dependency injection, configuration/options, middleware, filters, exception handling, logging, background services, health checks, HttpClient/resilience, and performance. Use for platform-level (not language-level, not ASP.NET-specific) .NET questions.
user-invocable: true
---

# .NET Platform Skill

Covers the platform concerns shared across any .NET 10 service. For C#
language features, see `.claude/skills/csharp/`. For ASP.NET Core specifics,
see `.claude/skills/aspnetcore/`.

## Dependency injection

- Register services with the narrowest lifetime that's correct: `Singleton`
  for stateless/thread-safe services, `Scoped` for anything touching a
  per-request `DbContext`, `Transient` for lightweight, stateless, cheap-to-
  construct services.
- Never inject a `Scoped` service into a `Singleton` (captive dependency bug).
  If a singleton needs scoped data, inject `IServiceScopeFactory` and create
  a scope per operation.
- Group related registrations into `IServiceCollection` extension methods
  (`AddOrderingModule()`) rather than one giant `Program.cs`.

## Configuration & the Options pattern

- Bind configuration sections to strongly-typed classes:
  `builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));`
- Validate options at startup with `.ValidateDataAnnotations()` and/or
  `.ValidateOnStart()` so misconfiguration fails fast, not at first use.
- Use `IOptionsSnapshot<T>` for options that can change without a restart
  (rare), `IOptions<T>` otherwise.

## Middleware & endpoint filters

- Order matters: exception handling → HTTPS redirection → routing →
  authentication → authorization → your middleware → endpoints.
- Prefer minimal API **endpoint filters** (`IEndpointFilter`) for
  cross-cutting concerns scoped to specific routes (validation, logging)
  over global middleware when the concern doesn't apply to every request.

## Exception handling

- Use `IExceptionHandler` (registered via `AddExceptionHandler<T>()` +
  `UseExceptionHandler()`) as the single place that turns unhandled
  exceptions into `ProblemDetails` — don't scatter try/catch-to-500 logic
  through individual endpoints.
- Let framework/infrastructure exceptions bubble to this boundary; catch
  specific exceptions only where you can add real value (retry, fallback,
  translate to a domain error).

## Logging

- Use the `ILogger<T>` message-template style: `logger.LogInformation("Order {OrderId} created", orderId);`
  — never string-interpolate values into the message itself.
- Configure structured sinks (e.g. via `Serilog` or `OpenTelemetry` exporters)
  so logs are queryable by field, not just grep-able text.

## Background & hosted services

- `BackgroundService` for long-running in-process work that can tolerate
  being lost on restart/scale-down.
- For anything that must survive a restart or run across multiple instances
  without duplicate execution, use a durable queue (Azure Service Bus,
  Azure Storage Queues) instead of an in-process timer.

## Health checks

- Add `/health/live` (process is up) and `/health/ready` (dependencies —
  database, downstream services — are reachable) via
  `AddHealthChecks().AddDbContextCheck<AppDbContext>()` etc. Container
  orchestrators (Kubernetes, Azure Container Apps) should probe both.

## HttpClient & resilience

- Always create clients via `IHttpClientFactory` (`AddHttpClient<TClient>()`),
  never `new HttpClient()` — avoids socket exhaustion and DNS staleness.
- Add resilience (retry with backoff, circuit breaker, timeout) via
  `Microsoft.Extensions.Http.Resilience`'s standard handler rather than
  hand-rolled retry loops.

## Performance

- Measure with BenchmarkDotNet before optimizing; don't hand-roll `Span<T>`/
  pooling tricks in ordinary business logic on a hunch.
- Prefer `IAsyncEnumerable<T>` for streaming large result sets instead of
  materializing everything into a `List<T>` first.
- Watch allocation-heavy patterns in hot paths (LINQ over large hot-path
  collections, repeated string concatenation) — use `StringBuilder` or
  `string.Create` only where profiling shows it matters.
