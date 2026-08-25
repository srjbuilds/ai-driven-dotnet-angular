---
paths:
  - "src/**/*Endpoints.cs"
  - "src/**/*Controller.cs"
  - "src/Api/**"
---
# API Design Rules

Path-scoped to the API/presentation layer.

- Resource-oriented, plural, kebab-case routes (`/api/orders/{orderId}/line-items`),
  never RPC-style verbs in the URL.
- Use the correct HTTP method and status code: `POST` → `201 Created` +
  `Location` header for resource creation, `PUT` for full replace, `PATCH`
  for partial update, `DELETE` → `204 No Content`. Don't return `200 OK` for
  everything.
- All error responses use RFC 9457 `ProblemDetails` (`Results.Problem(...)` /
  `Results.ValidationProblem(...)`), including a stable `type`/`title` and,
  where useful, a `traceId` matching the request's correlation ID.
- Version routes explicitly (`/api/v1/...`) using `Asp.Versioning` — never
  make a breaking change to an existing version's contract.
- Validate every request DTO before it reaches domain/application logic
  (FluentValidation, or minimal API endpoint filters wrapping it).
- Support pagination on every collection endpoint (cursor or offset — pick
  one convention repo-wide) — never return an unbounded list.
- Authentication/authorization is enforced at the route/group level
  (`.RequireAuthorization(...)`), not re-implemented ad hoc per handler.
- Every public endpoint has OpenAPI metadata (summary, response types,
  example) sufficient to generate usable client docs — see
  `.claude/skills/openapi/SKILL.md`.
- Idempotency: mutating endpoints that might be retried by a client (payments,
  order creation) accept an idempotency key and de-duplicate on it.
