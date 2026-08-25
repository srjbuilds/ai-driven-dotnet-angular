# Example: Minimal API Style

Illustrative single-file-per-endpoint style, applicable inside any of the
architectures above at the `Api`/presentation layer. Structural walkthrough
only — see `.claude/skills/minimal-api/SKILL.md` for the full code pattern.

```
Api/
  Endpoints/
    OrdersEndpoints.cs      # MapGroup("/api/v1/orders"), all Orders routes
    CustomersEndpoints.cs   # MapGroup("/api/v1/customers")
  Program.cs                 # app.MapOrdersEndpoints(); app.MapCustomersEndpoints();
```

Each `*Endpoints.cs` file defines a route group and its handlers as static
methods delegating to Application-layer handlers (MediatR or direct service
calls) — the endpoint method itself contains no business logic, only
request/response translation and dispatch, per
`.claude/skills/minimal-api/SKILL.md`.
