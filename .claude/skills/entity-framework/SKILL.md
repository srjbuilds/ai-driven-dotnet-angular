---
name: entity-framework
description: EF Core 10 entity creation, IEntityTypeConfiguration setup, migrations, query performance (tracking vs no-tracking, N+1 prevention, compiled queries), and transaction/concurrency handling. Use for anything involving entities, DbContext, migrations, or EF Core query design.
user-invocable: true
---

# Entity Framework Core Skill

Entry point only — full code examples for entity + configuration pairs live
in `REFERENCE.md` in this folder; load it when you need the full worked
example rather than the summary below.

## Entity creation checklist

1. Define the entity as a plain class in `Domain/Entities/` — no EF Core
   attributes, no `virtual` navigation properties "just for laziness," no
   public parameterless constructor unless EF strictly requires it (EF Core
   10 can materialize via private constructors + backing fields when configured).
2. Model relationships with real navigation properties reflecting the domain,
   not just foreign key scalar properties.
3. Apply nullability accurately: a required relationship is a non-nullable
   reference; an optional one is nullable. Don't make everything nullable
   "to be safe" — that pushes null-checking into every consumer.
4. Do **not** put `[Required]`/`[MaxLength]`/`[ForeignKey]` data annotations
   on the entity. All configuration goes in a separate
   `IEntityTypeConfiguration<T>` (see next section) — see `.claude/rules/database.md`.

## Entity configuration (the required pattern)

```
Domain/
  Entities/
    Customer.cs
Infrastructure/
  Persistence/
    Configurations/
      CustomerConfiguration.cs
```

Every entity gets its own `IEntityTypeConfiguration<T>` file. `AppDbContext`
registers them all in one line:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
```

Never add configuration calls directly inside `OnModelCreating` for
individual entities — that defeats the purpose of the pattern (one file per
entity, easy to find, easy to review).

See `REFERENCE.md` for a full `Customer` entity + configuration example
covering keys, required fields, string lengths, indexes, relationships, and
seed data.

## DbContext & migrations

- One `AppDbContext` per bounded context/module (in a Modular Monolith, each
  module typically has its own).
- Generate migrations with
  `dotnet ef migrations add <Name> -p src/Infrastructure -s src/Api`.
- Review every generated migration by hand before applying it to a shared
  environment — see `.claude/rules/database.md` for the destructive-change
  checklist.
- Apply migrations via a dedicated startup/deployment step
  (`dbContext.Database.MigrateAsync()` in a one-shot job, or a CI/CD
  migration stage) — never `EnsureCreated()` outside local dev/tests.

## Query performance

- **Tracking vs. no-tracking**: default to `.AsNoTracking()` for anything
  read-only (API `GET` handlers, reports). Only use tracked queries when
  you're going to call `SaveChangesAsync()` on the same entities.
- **N+1 prevention**: use `.Include()` for navigation properties you'll
  access, or better, project directly to a DTO with `.Select()` so EF Core
  generates one efficient query instead of loading full entity graphs.
- **Compiled queries** (`EF.CompileAsyncQuery(...)`) are a targeted
  optimization for extremely hot, simple, frequently-repeated queries —
  don't reach for them by default; profile first.
- **Transactions**: `SaveChangesAsync()` already wraps a single call in a
  transaction; use `dbContext.Database.BeginTransactionAsync()` explicitly
  only when multiple `SaveChangesAsync()` calls (or multiple DbContexts)
  must commit atomically together.
- **Concurrency**: add a `RowVersion`/`[Timestamp]` (`byte[]`) concurrency
  token on entities that face concurrent updates, and handle
  `DbUpdateConcurrencyException` explicitly at the application boundary.

## Specification/query object pattern (optional)

For read-heavy modules with many query variations on the same aggregate, a
Specification pattern (a small `Specification<T>` object composing
`Where`/`Include`/`OrderBy` expressions) can keep query logic testable and
reusable without over-abstracting into a generic repository. Use it only
when you have several genuinely reused query shapes — not preemptively.
