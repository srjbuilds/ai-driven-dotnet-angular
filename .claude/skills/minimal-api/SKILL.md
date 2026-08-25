---
name: minimal-api
description: ASP.NET Core Minimal API patterns — route groups, endpoint definitions, endpoint filters, typed results, validation, and testing. Use when creating or reviewing minimal API endpoints, or when deciding between Minimal APIs and Controllers.
user-invocable: true
---

# Minimal API Skill

Minimal APIs are the default API style for this baseline (see
`VERSION-MATRIX.md`). Use Controllers only when a project has an existing
Controller-based codebase you're extending, or needs a Controller-specific
feature (e.g., certain legacy `ActionFilter`-based cross-cutting infra) —
don't mix both styles for new endpoints in the same feature area.

## Minimal API vs. Controllers

| | Minimal API | Controllers |
|---|---|---|
| Boilerplate | Low | Higher (attributes, base class) |
| Performance | Slightly better (no MVC pipeline overhead) | Fine for most apps |
| Fits Vertical Slice | Very well — one file per endpoint | Less naturally |
| Fits large route surfaces | Needs route groups to stay organized | Naturally organized by controller |
| Model binding conventions | Explicit, in-signature | Attribute-based, more implicit |

Default to Minimal APIs. Reach for Controllers only if the team has a strong
existing investment in MVC filters/conventions.

## Route groups & endpoint definitions

```csharp
public static class OrdersEndpoints
{
    public static IEndpointRouteBuilder MapOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/orders")
                        .WithTags("Orders")
                        .RequireAuthorization();

        group.MapPost("/", CreateOrder)
             .AddEndpointFilter<ValidationFilter<CreateOrderRequest>>()
             .Produces<OrderDto>(StatusCodes.Status201Created)
             .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{orderId:guid}", GetOrderById)
             .Produces<OrderDto>()
             .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<Results<Created<OrderDto>, ValidationProblem>> CreateOrder(
        CreateOrderRequest request,
        ISender sender,
        CancellationToken ct)
    {
        var result = await sender.Send(new CreateOrderCommand(request), ct);
        return TypedResults.Created($"/api/v1/orders/{result.Id}", result);
    }

    private static async Task<Results<Ok<OrderDto>, NotFound>> GetOrderById(
        Guid orderId, ISender sender, CancellationToken ct)
    {
        var order = await sender.Send(new GetOrderByIdQuery(orderId), ct);
        return order is not null ? TypedResults.Ok(order) : TypedResults.NotFound();
    }
}
```

Key points:
- **Typed results** (`Results<Created<T>, ValidationProblem>`, `TypedResults.*`)
  over `IResult`/`Results.Ok(...)` — gives OpenAPI accurate response type
  metadata and compile-time checking of the possible return shapes.
- **Route groups** (`MapGroup`) for shared prefix, tags, and auth policy —
  don't repeat `.RequireAuthorization()` on every single route.

## Endpoint filters for cross-cutting concerns

```csharp
public class ValidationFilter<T> : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var arg = context.Arguments.OfType<T>().FirstOrDefault();
        if (arg is null) return Results.BadRequest();

        var validator = context.HttpContext.RequestServices.GetRequiredService<IValidator<T>>();
        var result = await validator.ValidateAsync(arg);
        return result.IsValid
            ? await next(context)
            : Results.ValidationProblem(result.ToDictionary());
    }
}
```

Use filters for validation, logging, and auth checks that apply to a subset
of routes — global middleware for concerns that apply to every request.

## Testing minimal APIs

Use `WebApplicationFactory<TEntryPoint>` for integration tests against the
real pipeline (see `.claude/skills/testing/SKILL.md`); unit-test the
MediatR handler directly for business-logic-level tests, since the endpoint
delegate itself should contain no logic beyond dispatching to the handler.
