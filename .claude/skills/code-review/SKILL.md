---
name: code-review
description: Structured code review covering correctness, architecture, security, performance, maintainability, SOLID, error handling, logging, testing, naming, API design, database access, Angular architecture, and accessibility, with severity-tagged findings. Use when asked to review a diff, PR, or piece of code.
user-invocable: true
disable-model-invocation: false
---

# Code Review Skill

Review the current diff (or the code the user points to) against the
checklist below, in order. Report findings with a severity tag; do not tag
purely stylistic preferences as CRITICAL or HIGH.

## Severity levels

- **CRITICAL** — will cause incorrect behavior, a security vulnerability, or
  data loss/corruption in production.
- **HIGH** — likely to cause a bug, a significant maintainability or
  performance problem, or violates an established rule in `.claude/rules/`.
- **MEDIUM** — a real improvement, but not urgent; the code works correctly
  as-is.
- **LOW** — minor readability/consistency nit.
- **SUGGESTION** — optional idea, not a problem with the current code.

## Checklist

1. **Correctness** — does the code do what it claims to? Check edge cases
   (empty collections, null/optional values, boundary values) and off-by-one
   errors.
2. **Architecture** — does it respect the project's dependency direction
   (`.claude/rules/architecture.md`)? Does it belong in the layer/feature it
   was added to?
3. **Security** — check against `.claude/skills/security/SKILL.md`: secrets,
   input validation, authZ/authN, SQL/XSS injection surfaces.
4. **Performance** — obvious N+1 queries, unnecessary full-table scans,
   unbounded collections loaded into memory, unnecessary synchronous
   blocking on async work.
5. **Maintainability** — is intent clear without excessive comments compensating
   for unclear code? Is duplication introduced that already exists elsewhere?
6. **SOLID** — see `.claude/rules/general.md`'s pragmatic interpretation; flag
   genuine violations, not every theoretically-purer alternative.
7. **Error handling** — are exceptions handled at the right layer? Any
   swallowed exceptions? Consistent with `.claude/rules/general.md`.
8. **Logging** — structured, no secrets/PII, appropriate level (not logging
   routine operations at `Error`, not staying silent on real failures).
9. **Testing** — does new logic have tests? Do the tests assert behavior, not
   implementation detail?
10. **Naming** — consistent with `.claude/rules/general.md`'s conventions.
11. **API design** — check against `.claude/skills/web-api/SKILL.md` for any
    HTTP surface changes.
12. **Database access** — check against `.claude/rules/database.md` and
    `.claude/skills/entity-framework/SKILL.md` for any persistence changes.
13. **Angular architecture** — standalone/signals conventions, OnPush,
    typed HTTP access, per `.claude/skills/angular/SKILL.md`.
14. **Accessibility** — for any UI change, keyboard/ARIA/contrast basics per
    `.claude/skills/testing/SKILL.md`.

## Output format

```
## Code Review Findings

### CRITICAL
- [file:line] Description and why it's critical, with a concrete fix suggestion.

### HIGH
...

### MEDIUM
...

### LOW / SUGGESTION
...

## Summary
One or two sentences: is this safe to merge as-is, with fixes, or does it
need rework?
```

Do not silently fix issues while reviewing unless explicitly asked to — a
review reports findings; applying fixes is a separate, explicit step.
