---
name: aspnetcore
description: ASP.NET Core 10 hosting, middleware pipeline, authentication/authorization setup, and general web-host configuration. Use for "how do I configure/wire up ASP.NET Core" questions that aren't specifically about Minimal APIs, Web API design, or EF Core.
user-invocable: true
---

# ASP.NET Core 10 Skill

## Composition root (`Program.cs`)

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOrderingModule(builder.Configuration);
builder.Services.AddOpenApi();
builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("OrdersWrite", p => p.RequireRole("OrderManager"));
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.MapOrdersEndpoints();          // extension method defined in the feature/module
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

app.Run();
```

Keep `Program.cs` as a thin composition root — feature/module registration
and endpoint mapping live in extension methods (`AddOrderingModule`,
`MapOrdersEndpoints`) defined near the feature, not inlined here.

## Authentication & authorization

- Use `AddJwtBearer()` (or the appropriate scheme for your identity provider —
  Entra ID via `Microsoft.Identity.Web`) — never hand-roll token validation.
- Define authorization as named policies (`AddAuthorizationBuilder().AddPolicy(...)`)
  and apply them via `.RequireAuthorization("PolicyName")` at the route-group
  level, not scattered role-string checks inside handlers.

## Middleware pipeline order

Exception handling and HTTPS redirection first, then routing, then
authentication, then authorization, then any custom cross-cutting middleware,
then endpoints. Getting this order wrong is one of the most common ASP.NET
Core misconfigurations (e.g., authorization middleware before authentication
means identity is never populated).

## CORS

```csharp
builder.Services.AddCors(o => o.AddPolicy("Default", p =>
    p.WithOrigins("https://app.example.com")
     .AllowAnyHeader()
     .WithMethods("GET", "POST", "PUT", "DELETE")
     .AllowCredentials()));
```

Explicit origin allow-list always — see `.claude/rules/security.md`.

## OpenAPI

Use the built-in `AddOpenApi()`/`MapOpenApi()` (ASP.NET Core's native OpenAPI
document generation) rather than a third-party generator unless the project
has a specific need Swashbuckle/NSwag covers that the built-in generator
doesn't. See `.claude/skills/openapi/SKILL.md` for documentation conventions.
