---
name: openapi
description: Generating and writing high-quality OpenAPI documentation for ASP.NET Core Minimal APIs — summaries, response types, examples, and schema annotations. Use when adding OpenAPI metadata to endpoints or reviewing API documentation completeness.
user-invocable: true
---

# OpenAPI Documentation Skill

## Setup

```csharp
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title = "Acme Ordering API";
        document.Info.Version = "v1";
        document.Info.Description = "Order management for the Acme platform.";
        return Task.CompletedTask;
    });
});
// ...
app.MapOpenApi(); // exposes /openapi/v1.json
```

Use ASP.NET Core's built-in OpenAPI generation (`AddOpenApi`/`MapOpenApi`) as
the default. Reach for Swashbuckle only if the project needs a feature the
built-in generator doesn't yet cover (check current docs — this changes
release to release) or needs the bundled Swagger UI specifically.

## Annotating an endpoint

```csharp
group.MapPost("/", CreateOrder)
     .WithName("CreateOrder")
     .WithSummary("Creates a new order")
     .WithDescription("Creates an order for the given customer and line items. " +
                       "Returns 201 with the created order and its location.")
     .Produces<OrderDto>(StatusCodes.Status201Created)
     .ProducesValidationProblem()
     .ProducesProblem(StatusCodes.Status404NotFound)
     .WithOpenApi(op =>
     {
         op.RequestBody.Content["application/json"].Example =
             new OpenApiExample { Value = /* example CreateOrderRequest JSON */ };
         return op;
     });
```

## What every documented endpoint needs

1. A one-line `WithSummary` (shows in tooling lists) and a fuller
   `WithDescription` (shows in the expanded view).
2. Every possible response status code declared via `.Produces<T>(code)`/
   `.ProducesProblem(code)` — undocumented possible responses are the most
   common OpenAPI completeness gap.
3. At least one realistic request/response example — schemas alone rarely
   convey enough for a client developer to get started quickly.
4. Auth requirements visible (via the security scheme configured globally,
   applied automatically to routes under `.RequireAuthorization()`).

## Keeping docs accurate over time

- Treat a `Produces<T>` mismatch with the handler's real return type as a
  bug, not a documentation nitpick — client codegen tools trust it literally.
- Regenerate/commit any client SDKs derived from the OpenAPI document as
  part of the same PR that changes the contract, not as a separate follow-up
  that can drift.
