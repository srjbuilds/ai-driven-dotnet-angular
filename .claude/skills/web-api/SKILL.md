---
name: web-api
description: REST API design standards — resource naming, HTTP methods/status codes, pagination/filtering/sorting, versioning, idempotency, concurrency, Problem Details error handling, auth, rate limiting, and caching. Use when designing or reviewing any HTTP API surface, regardless of Minimal API vs Controllers.
user-invocable: true
---

# Web API Design Skill

## Resource naming & HTTP methods

- Plural, kebab-case nouns: `/api/v1/purchase-orders`, not `/api/v1/PurchaseOrder`.
- Nesting reflects real ownership, capped at one level for readability:
  `/api/v1/customers/{customerId}/orders`, not deeper chains.
- `GET` (read, no side effects) / `POST` (create, or a non-idempotent action)
  / `PUT` (full replace, idempotent) / `PATCH` (partial update) /
  `DELETE` (remove, idempotent).

## Status codes

| Situation | Code |
|---|---|
| Successful read | 200 |
| Successful create | 201 + `Location` header |
| Successful update with no body to return | 204 |
| Client sent invalid data | 400 (validation) via ProblemDetails |
| Not authenticated | 401 |
| Authenticated but not permitted | 403 |
| Resource doesn't exist | 404 |
| Conflict (e.g., concurrency token mismatch, duplicate unique key) | 409 |
| Unprocessable business rule violation | 422 (or 400 — pick one convention repo-wide) |
| Rate limited | 429 |
| Unexpected server error | 500 via ProblemDetails, no stack trace to the client |

## Pagination, filtering, sorting, searching

```
GET /api/v1/orders?status=pending&sort=-createdAt&page=2&pageSize=25&q=acme
```

- Offset (`page`/`pageSize`) is simplest and fine for admin/UI use cases;
  cursor-based (`?after=<opaque-token>`) is preferable for large or
  frequently-changing collections where page-drift matters. Pick one
  convention per API and stick to it.
- Return pagination metadata in the response body (`{ items, page, pageSize, totalCount }`)
  or in headers (`X-Total-Count`, `Link`) — again, one convention, applied consistently.
- Sort syntax: `sort=field` ascending, `sort=-field` descending, comma-separated
  for multiple fields.

## Versioning

- Version in the URL path (`/api/v1/...`) — simplest to reason about, works
  with all HTTP tooling and API gateways, easy to route on.
- Never make a breaking change to a shipped version's contract; add a new
  version instead. Additive changes (new optional field) don't require a
  version bump.

## Idempotency & concurrency

- For mutating endpoints that might be retried (payments, order submission),
  accept an `Idempotency-Key` header and de-duplicate server-side.
- For updates that must not silently overwrite concurrent changes, use an
  `ETag`/`If-Match` header backed by the entity's EF Core concurrency token
  (see `.claude/skills/entity-framework/SKILL.md`), returning `409 Conflict`
  or `412 Precondition Failed` on mismatch.

## Error handling — RFC 9457 Problem Details

```json
{
  "type": "https://api.acme.com/problems/validation-error",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "traceId": "00-4bf9...-01",
  "errors": { "email": ["Email is required."] }
}
```

Every non-2xx response uses this shape. Include a `traceId` matching the
request's correlation ID so support/engineering can find the corresponding log entry.

## Authentication, authorization, rate limiting, caching

- AuthN/AuthZ enforced at the route-group level (see
  `.claude/skills/aspnetcore/SKILL.md`), never re-implemented per handler.
- Rate limit public/unauthenticated endpoints via
  `Microsoft.AspNetCore.RateLimiting`.
- Cache cacheable `GET` responses with explicit `Cache-Control`/`ETag`
  headers; never cache authenticated, per-user responses at a shared layer
  without keying on identity.

## Correlation IDs & logging

Propagate a correlation/request ID (from `W3C traceparent` or a custom
`X-Correlation-Id` header) through every log line and downstream call for
that request — essential for tracing an issue across services.

## Documentation

Every endpoint should be documented well enough for a client developer to
integrate without reading the implementation — see `.claude/skills/openapi/SKILL.md`
and `templates/api/` for the documentation template.
