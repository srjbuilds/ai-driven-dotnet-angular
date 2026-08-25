---
name: create-documentation
description: Generate documentation (README section, ADR, diagram, or onboarding doc) for the specified feature or decision, following this project's documentation conventions.
disable-model-invocation: true
---

# /create-documentation

Runs `.claude/skills/documentation/SKILL.md`. Ask (or infer from context)
which artifact is needed — README section, ADR, Mermaid diagram, or
onboarding note — and use the matching template from `templates/documentation/`.
Before writing, check whether the fact being documented already has a home
elsewhere (a rule, a skill, `VERSION-MATRIX.md`) and link to it instead of
duplicating it.
