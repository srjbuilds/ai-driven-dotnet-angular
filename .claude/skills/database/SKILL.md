---
name: database
description: Database design and operations beyond EF Core specifics — schema design, indexing strategy, SQL Server/Azure SQL configuration, migration/deployment practices, and choosing between relational and other storage. Use for schema design or database-operations questions; for EF Core code patterns see the entity-framework skill.
user-invocable: true
---

# Database Skill

This complements `.claude/skills/entity-framework/SKILL.md` (which covers EF
Core code patterns specifically) with schema-level and operational concerns.

## Schema design

- Normalize by default; denormalize deliberately and only where a measured
  read-performance need justifies it (and document why in an ADR — see
  `.claude/skills/documentation/SKILL.md`).
- Every table has a clear primary key strategy. For new entities, prefer
  `GUID` (specifically version-7 UUIDs, `Guid.CreateVersion7()` in .NET 10,
  which are time-ordered and index-friendly unlike random GUIDs) over
  identity integers when the ID may need to be generated client-side or
  merged across databases; use identity integers for simple, single-database,
  high-volume tables where the extra 8 bytes/row of a GUID matters.
- Model soft-delete (`IsDeleted`/`DeletedAt`) only where audit/recovery
  requirements demand it — prefer a real `DELETE` plus an audit log table for
  most cases, since soft-delete flags leak into every query forever.

## Indexing

- Index every foreign key column and every column used in a `WHERE`/`ORDER BY`
  on a table that will grow beyond a few thousand rows.
- Use composite indexes matching your actual query predicates' column order,
  not one single-column index per column.
- Review query plans for new high-traffic queries before shipping — a missing
  index is often invisible until production data volume exposes it.

## SQL Server / Azure SQL configuration

- Use Azure SQL Database (not a self-managed SQL Server VM) unless there's a
  specific reason (e.g., a legacy feature Azure SQL doesn't support) —
  it removes patching/backup/HA operational burden.
- Enable automatic backups and point-in-time restore (on by default on Azure
  SQL); verify the retention window matches the business's recovery
  requirements, don't just assume the default is sufficient.
- Use Managed Identity for the application's connection to Azure SQL instead
  of a SQL-auth connection string where possible.

## Migrations & deployment

- Migrations are applied as an explicit deployment step (a CI/CD job running
  `dotnet ef database update` or an idempotent SQL script it generates),
  never implicitly on application startup in production — a crash-looping
  pod shouldn't be able to retry a partially-applied schema change.
- Keep migrations backward-compatible with the *previous* application
  version during a rolling deployment: add a new nullable column before code
  that requires it ships; remove an old column only after the code that used
  it is fully retired.

## Choosing storage beyond relational

Relational (SQL Server/Azure SQL) is the default for transactional business
data. Consider alternatives only for a specific fit:
- **Azure Blob Storage** — large binary/file content, not relational rows.
- **Azure Cosmos DB** — genuinely schema-flexible, globally-distributed, or
  extreme-scale document workloads; don't reach for it just for "NoSQL
  flexibility" on ordinary line-of-business data with clear relationships.
- **Redis (Azure Cache for Redis)** — caching and ephemeral session/state
  data, not source-of-truth storage.
