---
paths:
  - "src/Infrastructure/**"
  - "**/*Configuration.cs"
  - "**/Migrations/**"
---
# Database & EF Core Rules

Path-scoped to the persistence/infrastructure layer.

- Entity configuration lives in `IEntityTypeConfiguration<T>` classes under
  `Infrastructure/Persistence/Configurations/`, never as data annotations
  scattered across the entity class itself (annotations are acceptable only
  for the simplest `[Key]`-equivalent cases in prototypes, not in this codebase).
- Every migration is reviewed for destructive changes before it's applied to
  a shared environment: column/table drops that lose data, non-nullable
  columns added without a default, renames implemented as drop+add instead
  of `RenameColumn`.
- Use `AsNoTracking()` for read-only queries; reserve tracked queries for
  entities you intend to mutate and save in the same unit of work.
- Never build SQL by string concatenation/interpolation with user input —
  parameterize via LINQ/EF Core or `FromSqlInterpolated`, never `FromSqlRaw`
  with concatenated strings.
- Watch for N+1 queries: use `.Include()`/projection (`.Select()`) rather than
  lazy-loading navigation properties inside a loop.
- Every table that needs it has an explicit index defined in its
  configuration class — don't rely on discovering missing indexes in
  production.
- Connection strings and credentials come from configuration/Key Vault, never
  hard-coded or committed, including in test fixtures.
