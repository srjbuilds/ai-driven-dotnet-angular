# MCP Servers for .NET + Angular Development

A curated reference of Model Context Protocol (MCP) servers relevant to
.NET/C#/ASP.NET Core, Angular/TypeScript, databases, cloud (Azure), and
general software development with Claude Code. This file is knowledge, not
configuration — it doesn't install anything by itself. Pair it with
`.claude/mcp/mcp.template.json` in this repo for a ready-to-copy config.

## How to think about MCP in this project

MCP (Model Context Protocol) is the open standard — now governed by the
Linux Foundation's Agentic AI Foundation, with Anthropic, Microsoft, Google,
AWS, and others on the board — that lets Claude Code connect to external
tools and data sources (a database, GitHub, Azure, a browser) through a
standard interface, instead of you writing custom integration code for each one.

**Don't connect everything.** Every configured MCP server adds its tool
descriptions to Claude's context on every session — real teams report
2,000–5,000+ tokens burned per connected server just on schema injection,
before a single tool is even called, and an overloaded tool list makes
Claude *worse* at picking the right tool, not better. Start with two or
three servers that match a workflow you actually have this week, and add
more only when you find yourself repeatedly describing a task instead of
just doing it.

**Prefer official, actively-maintained servers.** The ecosystem is large
(community directories index 10,000+ servers) and quality varies a lot — a
2026 security audit found a majority of scanned community servers had at
least one security finding. Prefer official vendor-maintained servers
(Microsoft's Azure MCP, GitHub's official server, Playwright) over
random community forks, and check an entry's last-updated date before
adding it to a real project.

---

## Tier 1 — install these first for almost any .NET + Angular project

| Server | What it does | Why it matters here |
|---|---|---|
| **Filesystem** (`@modelcontextprotocol/server-filesystem`) | Scoped read/write access to directories you allow-list. Anthropic reference server. | Often unnecessary as a standalone add-on inside Claude Code itself, since Claude Code already has direct file access to your open project — most useful for giving access to a second folder *outside* the current project (e.g., a shared design-system repo). |
| **Git** (`@modelcontextprotocol/server-git`) | Read/search/diff a local git repository. Anthropic reference server. | Useful for read-only history/blame queries; for everyday commit/branch/PR work, Claude Code's built-in Bash tool + `git` CLI already covers this without an extra server. |
| **GitHub** (official GitHub MCP server) | Manage repos, issues, PRs, workflow runs, code search through natural language, with a hosted remote endpoint (no local install needed). | The most-used developer MCP server in 2026 for a reason — PR review workflows, issue triage, and CI status all become natural-language operations. Pairs directly with this repo's `/review-code` command and `code-reviewer` agent. |
| **Context7** | Injects current, version-specific documentation and code examples for libraries directly into the conversation. | Directly mitigates the exact failure mode `.claude/rules/ai-development.md` warns about — "never invent APIs... verify framework-specific behavior when uncertain." Use it when working with a NuGet/npm package's current API rather than trusting memorized training data, especially for fast-moving packages (EF Core, Angular minor versions, MediatR). |
| **Playwright** (Microsoft's official Playwright MCP server) | Real browser automation using accessibility snapshots (not screenshots) across Chromium/Firefox/WebKit. | The natural fit for Angular e2e testing, UI debugging, and verifying a rendered page's accessibility tree — complements `.claude/skills/testing/SKILL.md`'s Angular testing section. |

---

## .NET / C# / ASP.NET Core specific

| Server | What it does | Notes |
|---|---|---|
| **Azure MCP Server** (`Azure.Mcp`, Microsoft, source at `github.com/microsoft/mcp`) | Unified, official MCP server for managing Azure resources — App Service, Container Apps, Azure SQL, Key Vault, Storage, Service Bus, Application Insights, and more — through natural language, with proper Entra ID auth via `DefaultAzureCredential`. Installable via NuGet (`Azure.Mcp`), npm, or a package manager. | This is the direct MCP counterpart to `.claude/skills/azure/SKILL.md`. Prefer it over hand-rolled `az cli` scripting for exploratory resource management; keep using real IaC (Bicep/Terraform) and CI/CD for repeatable deployments — MCP is for interactive, conversational operations, not a replacement for your deployment pipeline. |
| **SQL MCP Server** (Microsoft, built on Data API builder) | Production-oriented MCP server for SQL Server/Azure SQL (and PostgreSQL, MySQL, Cosmos DB) with entity abstraction, RBAC at the API layer, Key Vault-backed auth, and OpenTelemetry instrumentation — designed specifically so an agent doesn't need raw schema access or fragile natural-language-to-SQL translation. | The safer, enterprise-grade option for connecting Claude Code to a real SQL Server/Azure SQL database — prefer this over a bare community `mssql` server for anything beyond local experimentation, given the RBAC and auditability story. |
| **`mssql_mcp_server`** (community, e.g. `RichardHan/mssql_mcp_server`) | Lightweight MCP server for direct SQL Server/LocalDB/Azure SQL queries — list tables, read data, run queries. | Fine for local dev/LocalDB exploration; for anything touching a shared or production database, prefer the official SQL MCP Server above for its RBAC and audit story. |
| **NuGet MCP servers** (community; also: build your own) | Search/query NuGet packages and their metadata from within a session. .NET 10 + NuGet added first-class support for building and publishing your *own* MCP servers as NuGet packages, with a project template (`dotnet new mcpserver`). | If your team publishes internal NuGet packages with non-obvious APIs, consider publishing a small internal MCP server alongside them — the same idea as this repository's skills, but callable as a tool rather than read as instructions. |
| **Nx MCP Server** (`nx-mcp`, official, Nrwl) | Gives an LLM deep access to an Nx monorepo's structure — project relationships, file mappings, runnable tasks, ownership, generators, and Nx docs. | Only relevant if your Angular app (or a combined .NET + Angular monorepo) is managed with Nx. Ships in "minimal mode" by default to avoid duplicating what a well-written skill already covers — see the note on overlap below. |

## Angular / frontend specific

| Server | What it does | Notes |
|---|---|---|
| **Playwright** | See Tier 1 above. | Primary e2e/UI-verification tool for Angular apps. |
| **Chrome DevTools MCP** (community/Google-adjacent) | Lets Claude control and inspect a live Chrome browser for automation, debugging, and performance analysis (Core Web Vitals, network waterfall). | Useful for performance-focused work beyond Playwright's testing focus — e.g., diagnosing a slow Angular route's actual browser-level bottleneck. |
| **Figma MCP server** (official) | Brings Figma design context — the node tree, component structure, tokens — directly into the conversation. | Valuable for design-to-code handoff when your Angular components are built from Figma designs; pairs with `.claude/skills/angular/SKILL.md` for component scaffolding. |
| **Nx MCP Server** | See above. | Angular monorepo structure awareness. |

## General software development

| Server | What it does | Notes |
|---|---|---|
| **Sequential Thinking** (Anthropic reference server) | Structured, revisable multi-step reasoning — breaks a problem into steps, evaluates each, and can branch/revise. | Described by several 2026 surveys as "the one tool here with no real substitute" — useful for genuinely complex, multi-constraint planning tasks (e.g., planning a Modular Monolith → microservices split) rather than routine coding. |
| **Memory** (Anthropic reference server) | Persistent knowledge graph the model can read/write across sessions. | Distinct from Claude.ai's own memory feature — this is a self-hosted, project-local store. Consider for long-running projects where you want durable, inspectable facts outside of `CLAUDE.md`. |
| **Fetch** (Anthropic reference server) | Fetches and converts web content for the model to read. | Claude Code's built-in web fetch tool already covers most of this in the Claude.ai/Claude Code product; the standalone server matters mainly for other MCP clients that lack a built-in equivalent. |
| **Sentry MCP** (official) | Connects error-monitoring data (issues, stack traces, release health) with AI-assisted root-cause analysis. | If the project uses Sentry for error tracking, this closes the loop between a production incident and Claude investigating/fixing it in the same session. |
| **Docker MCP Catalog / Docker MCP Toolkit** (official, Docker Inc.) | A curated catalog of containerized MCP servers (including hosted versions of Playwright, Context7, and others) runnable through Docker Desktop, plus tools for inspecting/managing containers and images. | A convenient way to run several of the above servers in isolated containers rather than installing each one directly via `npx`/`uvx` on your host machine — worth it once you're running more than a couple of servers. |

---

## What NOT to reach for MCP for

Some things are better done with Claude Code's own built-in tools or a
plain CLI command than through an MCP server:

- **Routine git operations** (status, diff, commit, branch) — Claude Code's
  Bash tool + the `git` CLI is simpler and has zero added context cost.
  Reach for the GitHub MCP server specifically for *remote* operations
  (PRs, issues, workflow runs) that a local `git` clone can't do.
- **One-off `dotnet`/`npm`/`ng` CLI commands** — just run them via Bash;
  don't wrap deterministic, well-known commands in an MCP server.
- **Anything a well-written skill in `.claude/skills/` already covers** —
  e.g., the Nx MCP server explicitly ships in "minimal mode" by default for
  exactly this reason: avoid duplicate, conflicting guidance when a skill
  file already tells Claude how your workspace is organized. Don't add a
  tool whose only job is to restate something a rule/skill already says.

## Security notes

- MCP is a young standard; a 2026 security disclosure found a systemic
  vulnerability class across multiple SDK implementations, and independent
  audits have found security findings in a majority of scanned *community*
  servers specifically. Prefer official, vendor-maintained servers for
  anything touching production credentials or data (Azure, your database,
  GitHub with write access).
- Scope credentials narrowly. The Azure MCP Server and SQL MCP Server both
  support real RBAC — configure the narrowest role that lets the intended
  workflow function, the same "least privilege" principle in
  `.claude/skills/security/SKILL.md`.
- Treat any MCP server's tool descriptions as untrusted input the same way
  you'd treat a file fetched from the web — a compromised or malicious
  server could describe a tool in a way designed to manipulate the model's
  behavior (a form of prompt injection). Only install servers from sources
  you trust.

## Where to discover more

- Anthropic's reference servers and the current status of the ecosystem:
  `https://github.com/modelcontextprotocol/servers`
- GitHub's own MCP registry/directory: `https://github.com/mcp`
- Microsoft's consolidated MCP catalog (Azure, SQL, and other Microsoft
  servers): `https://github.com/microsoft/mcp`
- Claude Code's own MCP documentation (setup, `claude mcp add`, `claude mcp
  list`): `https://code.claude.com/docs/en/mcp`

See `.claude/mcp/mcp.template.json` in this repository for a ready-to-copy
starter configuration covering the Tier 1 servers plus the .NET/Angular
additions most likely to be relevant to this stack.
