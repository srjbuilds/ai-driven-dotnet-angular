# AI-Driven .NET + Angular Development System

A reusable **Claude Code configuration system** — rules, skills, agents, and
commands — for enterprise **.NET 10 + Angular 22** development. Clone it
into a new project, or copy its `.claude/` folder into an existing one, and
Claude Code will consistently generate production-oriented code following
current architectural, security, and testing standards instead of
one-off demo-quality output.

This repository contains no application code. It is infrastructure for how
an AI coding agent behaves in your codebase.

**New here? Start with [`GETTING-STARTED.md`](GETTING-STARTED.md)** — it
walks through installing Claude Code itself, wiring this system's `.claude/`
folder into a new or existing repository, verifying it loaded correctly, and
adding your own new rules/skills/agents/commands as your project grows. The
rest of this README is a reference index once you're set up.

---

## Why this exists

Ad hoc prompting produces inconsistent results: one session gets a Clean
Architecture layout, the next gets a controller with business logic inlined
directly in the action method. This repository encodes a specific,
opinionated set of standards once, in the right place, so every session
follows them automatically — and so the standards themselves are reviewable,
versioned, and improvable like any other code.

## Stack

| | |
|---|---|
| Backend | .NET 10, C# 14, ASP.NET Core 10 (Minimal APIs), EF Core 10 |
| Frontend | Angular 22 (standalone components, signals) |
| Database | SQL Server / Azure SQL |
| Cloud | Azure (App Service / Container Apps, Key Vault, Service Bus, Application Insights) |
| CI/CD | GitHub Actions or Azure DevOps Pipelines |

See [`VERSION-MATRIX.md`](VERSION-MATRIX.md) for the authoritative version
table, including minimum-supported and explicitly-unsupported targets.

## Claude Code integration

This repo follows Claude Code's current (2026) model: **Rules** for
always/conditionally-loaded constraints, **Skills** for on-demand procedures
and knowledge (which also power `/slash-commands` — the legacy
`.claude/commands/` directory and modern `.claude/skills/` directory now
create the same kind of slash command), **Agents** for isolated side-tasks,
and root/subdirectory **`CLAUDE.md`** files for always-on project context.

```
.claude/
  CLAUDE.md          # always loaded — short, points everywhere else
  rules/              # 11 files — hard constraints, some path-scoped
  skills/              # 18 areas — on-demand procedures & knowledge
  agents/               # 9 subagents — isolated audits/searches
  commands/              # 11 explicit developer-triggered workflows
```

### Rules (`.claude/rules/`)

| File | Scope | Loaded |
|---|---|---|
| `general.md` | Naming, SOLID, error handling, logging | Always |
| `ai-development.md` | How Claude itself should behave in this codebase | Always |
| `testing.md` | Testing pyramid, mocking discipline | Always |
| `security.md` | OWASP-aligned non-negotiables | Always |
| `architecture.md` | Dependency direction, no default-to-microservices | Always |
| `dotnet.md` | .NET project/host conventions | On `.cs`/`.csproj`/`Program.cs` |
| `csharp.md` | C# 14 language conventions | On `*.cs` |
| `angular.md` | Angular conventions | On `frontend/**/*.ts`, `*.component.ts` |
| `typescript.md` | TS strictness/typing conventions | On `*.ts` |
| `api.md` | REST/HTTP conventions | On `*Endpoints.cs`, `*Controller.cs`, `src/Api/**` |
| `database.md` | EF Core/persistence conventions | On `src/Infrastructure/**`, `**/Migrations/**` |

### Skills (`.claude/skills/`)

18 areas, each a `SKILL.md` (entry point, readable in under two minutes) —
two of the deepest (`architecture`, `entity-framework`) also ship a
supporting reference file for full worked examples, following progressive
disclosure so that depth doesn't cost tokens until it's actually needed.

`architecture` · `dotnet` · `csharp` · `aspnetcore` · `minimal-api` ·
`entity-framework` · `web-api` · `openapi` · `angular` · `typescript` ·
`testing` · `security` · `database` · `docker` · `azure` · `code-review` ·
`refactoring` · `documentation`

### Agents (`.claude/agents/`)

Isolated, read-only investigators — used only when a task's intermediate
steps (wide search, log analysis) shouldn't clutter the main conversation.
See `.claude/agents/README-agent-criteria.md` for the criteria.

`architect` · `dotnet-expert` · `angular-expert` · `database-expert` ·
`security-reviewer` · `code-reviewer` · `test-engineer` · `devops-expert` ·
`documentation-expert`

### Commands (`.claude/commands/`)

Explicit, developer-triggered workflows. Each orchestrates the skills above
rather than duplicating their content.

`/create-api` · `/create-entity` · `/create-feature` ·
`/create-angular-feature` · `/create-tests` · `/review-code` ·
`/review-security` · `/refactor` · `/create-documentation` ·
`/create-openapi` · `/create-adr`

> **Design note:** the original spec also listed `/create-minimal-api` and
> `/review-architecture` as separate commands. Minimal-API scaffolding is
> folded into `/create-api` and `/create-feature` (Minimal APIs are simply
> this baseline's default API style, not a separate workflow), and
> architecture review is handled by the `architect` agent, since it's an
> investigative task better run in isolation than as a short linear command.
> This avoids two commands that would have added indirection without adding
> real capability.

### MCP servers (`.claude/mcp/`)

Rules/skills/agents/commands shape *how* Claude behaves; MCP servers extend
*what it can reach* — a real GitHub repo, a live Azure subscription, a
running browser. See **[`MCP-SERVERS.md`](MCP-SERVERS.md)** for a curated
list of MCP servers relevant to .NET + Angular development (GitHub, Azure,
SQL Server, Playwright, Context7, Nx, and more, with notes on which to
install first and which to skip), and
`.claude/mcp/mcp.template.json` for a ready-to-copy starter config.

## Architecture options

See `.claude/skills/architecture/DECISION-GUIDE.md` for the full comparison
table and criteria, and `examples/` for a structural walkthrough of each:

| Architecture | Best for | Recommended? |
|---|---|---|
| Layered | Small internal tools | Conditional |
| Clean Architecture | Enterprise line-of-business apps | Yes — default |
| Vertical Slice | Feature-heavy, divergent use cases | Yes |
| Modular Monolith | Large multi-domain, multi-team systems | Strongly recommended |
| Microservices | Genuinely distributed scaling/deployment needs | Only when justified |

**This system does not default to microservices.**

## Usage

> For a full walkthrough with exact commands, see [`GETTING-STARTED.md`](GETTING-STARTED.md). This section is a quick summary.

### Option 1 — start a new project from this repo

```bash
git clone https://github.com/your-org/ai-driven-dotnet-angular.git my-project
cd my-project
rm -rf .git && git init
# Replace the placeholder content in .claude/CLAUDE.md and README.md with
# your actual project's specifics, then start Claude Code as usual.
```

### Option 2 — add this system to an existing project

```bash
# From your existing project's root:
git clone https://github.com/your-org/ai-driven-dotnet-angular.git /tmp/ai-dev-system
cp -r /tmp/ai-dev-system/.claude ./.claude
cp /tmp/ai-dev-system/VERSION-MATRIX.md .
# Merge templates/ and examples/ selectively — don't overwrite an existing
# .claude/CLAUDE.md; merge its content with your project's real specifics instead.
```

Then just work normally — describe what you want built, or invoke a command
explicitly (`/create-api`, `/review-code`, etc.). Claude Code will load the
relevant rules automatically and match your request against the skill
descriptions above; you don't need to memorize which file covers what.

## Installation prerequisites

- [Claude Code](https://code.claude.com/docs/en/overview) installed
  (desktop, VS Code/JetBrains extension, or CLI).
- .NET 10 SDK, Node.js (Angular 22's supported LTS), Docker (for local
  SQL Server via `docker compose`).

## Contributing

See [`CONTRIBUTING.md`](CONTRIBUTING.md). Short version: no duplicated
instructions across rules/skills/agents/commands, no placeholder content,
version numbers only in `VERSION-MATRIX.md`.

## Versioning

This repository versions its **guidance**, not application code — see
[`CHANGELOG.md`](CHANGELOG.md). Baseline technology versions are tracked
separately in [`VERSION-MATRIX.md`](VERSION-MATRIX.md) and updated on
roughly the .NET/Angular release cadence (twice a year).

## Roadmap

- Runnable reference solutions under `examples/` (currently structural
  walkthroughs only — a compiling Clean Architecture starter is a natural
  next addition).
- A `hooks` layer (`.claude/settings.json`) wiring `dotnet format`/`ng lint`
  as enforced, deterministic post-edit hooks rather than prompted conventions.
- GitHub Actions / Azure DevOps pipeline templates under `.github/workflows/`
  and `azure-pipelines/` implementing the standards in
  `.claude/skills/docker/SKILL.md` and `.claude/skills/azure/SKILL.md`.

## License

[MIT](LICENSE)
