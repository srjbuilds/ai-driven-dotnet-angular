---
paths:
  - "frontend/**/*.ts"
  - "frontend/**/*.html"
  - "**/*.component.ts"
---
# Angular Rules

Path-scoped to the Angular application source.

- Standalone components only for new code (`standalone: true`, or the
  Angular 22 default where standalone no longer needs the flag stated
  explicitly — check the installed CLI version's default). Do not create new
  `NgModule`-based features.
- State: use signals (`signal()`, `computed()`, `effect()`) for component and
  service state in new code. Don't reach for NgRx or manual RxJS
  `BehaviorSubject` state containers unless the feature genuinely needs
  cross-cutting, time-traveling, or heavily-audited state — see
  `.claude/skills/angular/SKILL.md` for the decision guide.
- Use the `inject()` function for dependency injection in new code instead of
  constructor-parameter injection; both work, but `inject()` composes better
  with functional guards/resolvers and signal-based inputs.
- Set `changeDetection: ChangeDetectionStrategy.OnPush` on every new component.
- Use functional route guards/resolvers (`CanActivateFn`, `ResolveFn`), not
  class-based guards, for new code.
- Lazy-load every feature area via `loadChildren`/`loadComponent` in the
  router config — no feature should be eagerly bundled into the main chunk
  unless it's part of the initial shell.
- Forms: Reactive Forms for anything with validation logic; Template-driven
  forms only for the simplest one-or-two-field cases.
- HTTP: all API calls go through a typed data-access service using
  `HttpClient`; components never call `HttpClient` directly.
- Accessibility is not optional: every interactive element needs a
  keyboard path and an accessible name. See `.claude/skills/testing/SKILL.md`
  for a11y testing guidance.
