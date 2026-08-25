---
name: create-api
description: Scaffold a new API endpoint end to end (DTO, validator, handler, minimal API route, OpenAPI metadata, tests) for the requested feature.
disable-model-invocation: true
---

# /create-api

Explicit, developer-triggered workflow. When invoked:

1. Inspect the existing project to identify the architecture in use
   (Clean Architecture / Vertical Slice / Modular Monolith — see
   `.claude/skills/architecture/SKILL.md`) and follow its existing layout
   exactly; do not introduce a different structure.
2. Apply `.claude/skills/web-api/SKILL.md` and `.claude/skills/minimal-api/SKILL.md`
   for the endpoint shape, and `.claude/skills/entity-framework/SKILL.md` if
   the endpoint needs new persistence.
3. Add OpenAPI metadata per `.claude/skills/openapi/SKILL.md`.
4. Add tests per `.claude/skills/testing/SKILL.md` (handler unit test +
   endpoint integration test).
5. Run `dotnet build` and the relevant test subset; fix any failures before
   reporting completion.
6. Report exactly which files were created/changed and any assumption made
   about the feature's requirements.

This command orchestrates the skills above — it does not restate their content.
