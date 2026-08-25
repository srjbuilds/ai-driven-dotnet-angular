---
paths:
  - "**/*.csproj"
  - "**/*.sln"
  - "src/**/*.cs"
  - "**/Program.cs"
---
# .NET Platform Rules

Path-scoped to .NET project/source files — stays out of context during
Angular-only or docs-only work.

- Target `net10.0` in every `.csproj` (see `VERSION-MATRIX.md`); do not
  multi-target older TFMs unless the project explicitly needs to ship a
  library for consumers still on .NET 8/9.
- Enable `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>`
  in every project. Do not suppress nullable warnings with blanket pragmas.
- Use the minimal hosting model (`WebApplication.CreateBuilder`) — never the
  old `Startup.cs` split unless working in a legacy codebase that already uses it.
- Configuration: bind strongly-typed options via `IOptions<T>`/`IOptionsSnapshot<T>`,
  not `IConfiguration["Key"]` string lookups scattered through business code.
- Dependency injection: constructor injection only. No service locator pattern
  (`IServiceProvider.GetService` reached for from arbitrary business code).
- Use `CancellationToken` on every async method that does I/O, and pass it
  through end-to-end — don't create a `CancellationToken.None` inside a method
  that received a real token as a parameter.
- Prefer `IHttpClientFactory`-created named/typed clients over `new HttpClient()`.
- Background work: use `IHostedService`/`BackgroundService` for long-running
  in-process work; use a proper queue (Azure Service Bus, etc.) for anything
  that must survive a restart or scale across instances.
- Add health check endpoints (`/health/live`, `/health/ready`) to every service
  that will run in a container/orchestrator.
- Performance: measure before optimizing (BenchmarkDotNet for anything
  micro-benchmark-worthy); don't hand-roll object pooling or `Span<T>` tricks
  in ordinary business logic where the JIT/GC already perform adequately.
