# Security Policy

## Scope

This repository contains Claude Code configuration (markdown rules, skills,
agents, commands, and templates) intended to steer AI-assisted development.
It does not contain a running application or service, so there is no deployed
attack surface in the traditional sense. The relevant security concerns are:

1. **Prompt injection via project content.** Rules/skills are read as trusted
   instructions. If you fork this repo into a project, be aware that any
   `CLAUDE.md`/rule/skill content is treated as instructions by Claude Code —
   don't merge untrusted third-party content into `.claude/` without review.
2. **Guidance accuracy.** The security skill (`.claude/skills/security/SKILL.md`)
   and security rule (`.claude/rules/security.md`) are the canonical sources
   for what "secure by default" means in generated code. If you find guidance
   here that would lead to insecure code (e.g., permissive CORS examples,
   secrets in appsettings.json, disabled certificate validation), that is a
   security bug in this repository and should be reported and fixed like one.

## Reporting a vulnerability or unsafe guidance

Open a GitHub issue tagged `security`, or, for anything you'd rather not post
publicly (e.g., a subtle guidance flaw that could get replicated across many
downstream projects before it's fixed), contact the maintainers listed in
`README.md` directly.

## What "secure by default" means in this repo's generated code

Every skill that produces authentication, authorization, data access, or
input-handling code must default to:

- Parameterized queries / EF Core (never raw string-concatenated SQL)
- Secrets from a vault (Azure Key Vault / environment / user-secrets in dev),
  never committed to source or hard-coded in `appsettings.json`
- HTTPS-only, HSTS enabled in production
- Least-privilege managed identities over shared connection-string secrets where Azure is the target
- Explicit CORS allow-lists, never `AllowAnyOrigin()` combined with credentials
- Output encoding on anything rendered in Angular templates (Angular's default
  sanitization must not be bypassed with `bypassSecurityTrust*` without a
  documented reason)

See `.claude/skills/security/SKILL.md` for the full standard.
