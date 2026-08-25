---
name: create-feature
description: Scaffold a complete backend feature (command/query, handler, validator, endpoint, tests) following the project's existing architecture, end to end.
disable-model-invocation: true
---

# /create-feature

Broader than `/create-api` — use when the request spans a full use case, not
just a single route.

1. Identify the architecture in use (`.claude/skills/architecture/SKILL.md`)
   and place new files exactly where that architecture's convention says
   (e.g. a new `Features/<Feature>/<UseCase>/` folder for Vertical Slice, or
   `Application/Features/<Feature>/` for Clean Architecture).
2. Create the command/query + handler (`.claude/skills/aspnetcore/SKILL.md`
   for wiring, `.claude/skills/csharp/SKILL.md` for idiomatic types).
3. Add validation (`.claude/skills/web-api/SKILL.md`).
4. Add persistence changes if needed (`.claude/skills/entity-framework/SKILL.md`).
5. Add the endpoint (`.claude/skills/minimal-api/SKILL.md`) with OpenAPI
   metadata (`.claude/skills/openapi/SKILL.md`).
6. Add tests (`.claude/skills/testing/SKILL.md`).
7. Build, run tests, report results and files touched.
