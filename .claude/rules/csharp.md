---
paths:
  - "**/*.cs"
---
# C# Language Rules

Path-scoped to `.cs` files.

- Target C# 14 language features (see `VERSION-MATRIX.md`) — use primary
  constructors, collection expressions (`[..]`), and the extension member
  syntax where they genuinely improve readability, not just because they're new.
- Prefer `record`/`record class`/`record struct` for immutable data (DTOs,
  value objects, events) over classes with only auto-properties.
- Use pattern matching (`switch` expressions, property patterns) over chains
  of `if/else` when branching on a value's shape.
- Nullable reference types are enforced project-wide (see `dotnet.md`) — do
  not use the null-forgiving operator (`!`) without a one-line comment
  justifying why the compiler is wrong in that specific spot.
- `async`/`await` all the way down: never `.Result`, `.Wait()`, or
  `.GetAwaiter().GetResult()` on a `Task` in non-test, non-`Main` code — this
  risks deadlocks and defeats the purpose of async.
- Use `ConfigureAwait(false)` only in library code without a synchronization
  context; it is unnecessary (and increasingly discouraged) in ASP.NET Core
  app code, which has no sync context by default.
- LINQ: prefer method syntax for simple chains, query syntax for multi-`join`/
  `let` scenarios where it's more readable. Avoid multiple enumeration of the
  same `IEnumerable<T>` — materialize with `.ToList()`/`.ToArray()` when a
  sequence will be iterated more than once.
- File-scoped namespaces (`namespace Foo.Bar;`) everywhere, not the
  block-scoped legacy style.
- Do not use `dynamic`, reflection-heavy patterns, or unsafe code in ordinary
  application code without an explicit, documented reason.
