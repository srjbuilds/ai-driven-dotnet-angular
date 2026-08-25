---
name: create-angular-feature
description: Scaffold a new Angular feature (standalone component, signal-based service, lazy-loaded route, tests) following this project's folder-by-feature conventions.
disable-model-invocation: true
---

# /create-angular-feature

1. Apply `.claude/skills/angular/SKILL.md`: standalone component, `OnPush`,
   signal-based state, `inject()`, functional guards/resolvers as needed.
2. Wire the data-access service using `HttpClient` per the same skill
   (component never calls `HttpClient` directly).
3. Register the route via `loadComponent`/`loadChildren` for lazy loading.
4. Add component and service tests per `.claude/skills/testing/SKILL.md`.
5. Run `ng lint` and the relevant test subset; fix failures before reporting.
6. Report files created/changed.
