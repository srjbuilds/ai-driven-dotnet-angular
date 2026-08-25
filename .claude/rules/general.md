# General Engineering Rules

Always loaded. These are cross-cutting conventions that apply regardless of
which layer or language you're touching. Language/framework-specific rules
live in their own files (`dotnet.md`, `csharp.md`, `angular.md`, etc.).

## What belongs in a rule vs. a skill

- A **rule** states a constraint that should hold true every time it applies:
  "handlers validate input before touching the domain," "no secrets in
  source control." It is short and does not walk through steps.
- A **skill** is a procedure: "here is the exact sequence to scaffold a new
  endpoint." If you're about to write "first... then... then..." in this
  file, that content belongs in `.claude/skills/`, not here.

## Naming conventions

- C#: `PascalCase` for types/members/public members, `camelCase` for locals
  and parameters, `_camelCase` for private fields, `IPascalCase` for
  interfaces. No Hungarian notation, no `m_` prefixes.
- TypeScript/Angular: `camelCase` for variables/functions, `PascalCase` for
  classes/types/interfaces (no `I` prefix — that's a C#-ism, not a TS one),
  `kebab-case` for file names and selectors.
- Resources/routes: plural, kebab-case nouns (`/api/order-items`), never verbs
  in the path (`/api/getOrders` is wrong).

## SOLID, applied pragmatically

- Prefer composition over inheritance by default.
- A class/service having "one reason to change" is the practical test for
  Single Responsibility — not a fixed line-count limit.
- Depend on abstractions at architectural seams (e.g., Application → 
  Infrastructure) — not on every single class internally. Interfaces created
  "just in case" with exactly one implementation are a smell, not a virtue;
  see `.claude/skills/refactoring/SKILL.md` for when to introduce one.

## Error handling

- Never swallow exceptions silently. Catch only what you can meaningfully
  handle, log or rethrow the rest.
- Domain/Application layers throw domain-specific exceptions; the API layer
  translates them to RFC 9457 `ProblemDetails` responses. See `api.md`.
- Angular: surface user-facing errors through a consistent error-handling
  service/interceptor, not ad hoc `try/catch` scattered through components.

## Logging

- Use structured logging (`ILogger<T>` with message templates, not string
  interpolation into the log message) so fields stay queryable.
- Never log secrets, tokens, connection strings, or full PII payloads.
- Include a correlation ID on every request-scoped log line.

## Testing expectations

- New business logic ships with tests in the same PR — not "added later."
- Tests validate behavior, not implementation details (avoid over-mocking
  internal collaborators just to assert a method was called).
- See `.claude/skills/testing/SKILL.md` for the pyramid and mocking guidance.

## Architecture constraints

- Respect the dependency direction of whichever architecture the project uses
  (see `architecture.md` and `.claude/skills/architecture/SKILL.md`). Domain
  never references Infrastructure or the API layer.
- Don't introduce a new architectural pattern into an existing codebase
  without discussing it — consistency beats "the theoretically better pattern
  applied inconsistently."
