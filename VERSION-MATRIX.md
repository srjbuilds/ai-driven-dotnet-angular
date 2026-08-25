# Version Matrix

This file is the single source of truth for technology versions used across
this repository's rules, skills, agents, and templates. Every other file
should reference this document rather than hard-coding version numbers.
Update this file, and this file alone, when the baseline changes.

## Required baseline (all new code must target this)

| Technology       | Required version                        | Notes |
|---|---|---|
| .NET             | .NET 10 (LTS)                            | Released Nov 2025; supported through Nov 2028 |
| C#               | C# 14                                    | Ships with .NET 10 SDK |
| ASP.NET Core     | 10.0                                     | Minimal APIs are the default API style |
| Entity Framework Core | 10.0                                | Targets .NET 10 |
| Angular          | 22                                        | Standalone-only; NgModules considered legacy |
| TypeScript       | Version bundled with Angular 22 CLI      | Do not manually pin an older TS version |
| Node.js          | Current Active LTS supported by Angular 22 | Check `@angular/cli` peer dependency at install time |
| SQL Server       | Current supported version (2022+)        | Or Azure SQL Database |
| Docker           | Current stable Docker Engine + Compose v2 | |

## Recommended (default choice unless the project has a reason not to)

| Decision | Recommendation |
|---|---|
| API style | Minimal APIs (see `.claude/skills/minimal-api/`) |
| Architecture | Clean Architecture or Vertical Slice (see `.claude/skills/architecture/`) |
| Frontend state | Angular Signals (not NgRx, not manual RxJS state) |
| ORM | EF Core with `IEntityTypeConfiguration<T>` |
| Auth | OpenID Connect via a managed identity provider (Entra ID, Auth0, etc.) |
| Hosting | Azure Container Apps or Azure App Service |
| CI/CD | GitHub Actions (default) or Azure DevOps Pipelines (enterprise/regulated) |

## Minimum supported (acceptable in an existing codebase; do not start new projects here)

| Technology | Minimum |
|---|---|
| .NET | .NET 8 (LTS) |
| Angular | 17 (first standalone-stable major) |
| SQL Server | 2019 |

## Explicitly unsupported / do not generate

- .NET Framework (4.x) — do not generate new code targeting it.
- AngularJS (1.x) — unrelated framework, not a valid target.
- Angular NgModules for **new** feature code — legacy pattern, standalone only.
- EF Core `Database.EnsureCreated()` in any environment other than local dev/tests — use migrations.

## How Claude Code should use this file

- Any skill or rule that states a version should link here instead of repeating a number.
- If a user's installed SDK/CLI version is older than the required baseline, flag it explicitly
  rather than silently downgrading generated code to match.
- Revisit this file roughly twice a year (aligned with .NET's November release cadence and
  Angular's ~6-month major cadence) rather than letting version references drift across files.
