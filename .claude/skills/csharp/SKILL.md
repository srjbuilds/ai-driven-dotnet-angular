---
name: csharp
description: Modern C# 14 language features — records, pattern matching, collection expressions, primary constructors, nullable reference types, LINQ, and async/await idioms. Use for language-level "how do I write this in idiomatic modern C#" questions.
user-invocable: true
---

# C# 14 Language Skill

## Records & primary constructors

```csharp
// Immutable DTO
public sealed record OrderSummaryDto(Guid Id, string CustomerName, decimal Total);

// Entity with a primary constructor (not a record — entities have identity,
// mutable state over time, and EF Core tracking needs; don't make them records)
public class Order(Guid customerId)
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid CustomerId { get; private set; } = customerId;
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;
}
```

Use `record`/`record struct` for DTOs, value objects, and events — anything
whose identity *is* its value. Use ordinary classes for entities, whose
identity persists across state changes.

## Pattern matching

```csharp
public string Describe(Shipment shipment) => shipment switch
{
    { Status: ShipmentStatus.Delivered, DeliveredAt: { } at } => $"Delivered {at:d}",
    { Status: ShipmentStatus.InTransit } => "In transit",
    { Status: ShipmentStatus.Cancelled } => "Cancelled",
    _ => "Unknown"
};
```

Prefer this over chained `if (shipment.Status == ...)` when branching on a
value's shape/state — it's exhaustive-checkable and reads top to bottom.

## Collection expressions

```csharp
int[] scores = [10, 20, 30];
List<string> names = [..existingNames, "New Name"];
ReadOnlySpan<int> span = [1, 2, 3];
```

## Nullable reference types

- Enabled project-wide (see `.claude/rules/dotnet.md`). Model "this can
  legitimately be absent" with `T?`, not with a sentinel value.
- Avoid `!` (null-forgiving) without a one-line comment justifying it; prefer
  narrowing with `is not null` or `ArgumentNullException.ThrowIfNull(value)`
  at a boundary.

## LINQ

- Method syntax for simple chains; query syntax when there are multiple
  `join`/`let` clauses and it reads more clearly top-down.
- Avoid enumerating the same `IEnumerable<T>` multiple times — materialize
  with `.ToList()`/`.ToArray()` first if you need to iterate more than once,
  or you'll silently re-run the underlying query/generator each time.
- Prefer `.Select()` projections that fetch only needed columns over loading
  full entities when you just need a DTO (this also avoids EF Core N+1s —
  see `.claude/skills/entity-framework/SKILL.md`).

## Async/await

- Every I/O-bound method returns `Task`/`Task<T>`/`ValueTask<T>` and is
  awaited all the way up the call stack — never blocked on synchronously
  (see `.claude/rules/csharp.md`).
- Accept and forward a `CancellationToken` on every async method that does I/O.
- Use `ValueTask<T>` only for hot paths verified (via profiling) to
  frequently complete synchronously — `Task<T>` is the right default
  everywhere else.
