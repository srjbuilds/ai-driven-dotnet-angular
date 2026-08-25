---
name: create-entity
description: Create a new domain entity with its EF Core configuration, migration, and tests, following this project's Infrastructure layer conventions.
disable-model-invocation: true
---

# /create-entity

1. Apply `.claude/skills/entity-framework/SKILL.md` (entity + separate
   `IEntityTypeConfiguration<T>`, per `.claude/rules/database.md`).
2. Generate the migration and review it for destructive operations before
   presenting it (see the checklist in `.claude/rules/database.md`).
3. Add a unit test for any entity-level invariant/factory method, and an
   integration test verifying the mapping round-trips correctly against a
   real database (per `.claude/skills/testing/SKILL.md`).
4. Report the new entity, its configuration file, the migration file, and
   confirm the migration was reviewed for destructive changes.
