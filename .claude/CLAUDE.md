# AI Development Engineering System — .NET 10 + Angular 22

This file is the always-loaded ambient context for every Claude Code session
in this repository (or in any project that vendors this `.claude/` folder).
Keep it short — it costs tokens in every single session regardless of task.
Deep material lives in `.claude/skills/` and loads only when relevant.

## What this repository is

A reusable Claude Code configuration system for enterprise .NET + Angular
development. It is not an application. If you cloned this into an actual
project, delete this sentence and replace the sections below with your
project's real specifics (solution name, actual folder layout, real CI
pipeline names).

## Baseline stack

See `VERSION-MATRIX.md` for the authoritative version table. In short:
.NET 10 / C# 14 / ASP.NET Core 10 / EF Core 10 on the backend; Angular 22
(standalone components, signals) on the frontend; SQL Server/Azure SQL;
Azure for hosting; GitHub Actions or Azure DevOps for CI/CD.

## How to navigate this system

- **`.claude/rules/`** — hard constraints and conventions. Some are always
  loaded, some are path-scoped (only load when you touch matching files).
  Read `.claude/rules/general.md` first.
- **`.claude/skills/`** — procedural and knowledge skills, loaded on demand
  (by you via `/skill-name`, or automatically by Claude when the task matches
  a skill's description). Browse `.claude/skills/*/SKILL.md` for the index.
- **`.claude/agents/`** — isolated subagents for audits/deep search that
  shouldn't clutter the main conversation. Use sparingly.
- **`.claude/commands/`** — explicit, developer-triggered workflows (e.g.
  `/create-api`). Each command orchestrates one or more skills; it does not
  duplicate their content.
- **`docs/`** — narrative documentation and decision guides that are too
  long or too rarely needed to justify a rule/skill, and are meant for humans
  reading the repo on GitHub as much as for Claude.
- **`templates/`** — copy-paste starting points (entity + configuration pair,
  Angular feature skeleton, OpenAPI doc block, ADR template).
- **`examples/`** — architecture-level walkthroughs of each supported style.
- **`MCP-SERVERS.md`** — which MCP servers to connect for this stack
  (GitHub, Azure, SQL Server, Playwright, Context7, Nx) and which tasks are
  better left to a plain CLI command instead.

## Non-negotiables (see `.claude/rules/ai-development.md` for the full list)

- Inspect existing code and follow its established architecture before adding
  anything new. Don't introduce a second pattern for something the codebase
  already does one way.
- Never fabricate a framework API, NuGet/npm package, or CLI flag. If unsure
  whether something exists in .NET 10 / Angular 22, say so and check rather
  than guessing.
- Prefer the smallest correct change over a rewrite.
- Security defaults are not optional for the sake of shorter sample code —
  see `.claude/skills/security/SKILL.md`.

## Architecture decision (read before creating a new project)

Do not default to microservices or to a specific architecture without
checking `.claude/skills/architecture/SKILL.md` and its decision table first.
Clean Architecture and Vertical Slice are the default recommendations for
most enterprise line-of-business apps; Modular Monolith for large multi-team
domains; Microservices only when the decision table's criteria are actually met.
