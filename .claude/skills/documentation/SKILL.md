---
name: documentation
description: Generating README files, Architecture Decision Records (ADRs), API/OpenAPI documentation, database documentation, architecture/sequence diagrams (Mermaid), deployment docs, and developer onboarding docs. Use when asked to document a feature, decision, or system, or to generate diagrams.
user-invocable: true
---

# Documentation Skill

## Architecture Decision Records (ADRs)

Use one ADR per significant, hard-to-reverse decision (choice of
architecture, choice of messaging technology, a breaking API version bump).
Template (see `templates/documentation/adr-template.md`):

```markdown
# ADR-0007: Use Azure Service Bus for cross-module integration events

## Status
Accepted

## Context
[What situation/forces led to needing a decision here.]

## Decision
[The decision, stated plainly.]

## Consequences
[What becomes easier/harder as a result. Include real trade-offs, not just
upsides.]
```

## API documentation

Rely primarily on OpenAPI (`.claude/skills/openapi/SKILL.md`) as the
source of truth for endpoint-level docs — don't hand-maintain a parallel
Markdown API reference that will drift from the real contract. Use
`docs/api/` only for narrative material OpenAPI can't express (auth flow
walkthroughs, rate-limit policy explanations, versioning policy).

## Diagrams — use Mermaid

```mermaid
sequenceDiagram
    participant SPA as Angular SPA
    participant API as Orders API
    participant DB as Azure SQL
    SPA->>API: POST /api/v1/orders
    API->>API: Validate request
    API->>DB: INSERT Order + OrderItems
    DB-->>API: OK
    API-->>SPA: 201 Created
```

Mermaid renders natively on GitHub and in most doc tooling, stays in version
control as plain text (diffable, reviewable), and doesn't require a separate
diagramming tool license. Use it for sequence diagrams, architecture
component diagrams (`graph TD`), and simple ER diagrams (`erDiagram`).

## README structure (for a real application built on this system)

1. What the service does, in 2–3 sentences.
2. Stack/versions (link to `VERSION-MATRIX.md`, don't duplicate it).
3. Local setup (prereqs, `docker compose up`, migration command).
4. How to run tests.
5. Architecture — one paragraph + a diagram, linking to `docs/architectures/`
   for depth rather than re-explaining it.
6. Deployment — how CI/CD deploys this, and to where.
7. Where to find more — link to relevant skills/docs rather than restating them.

## Developer onboarding & troubleshooting docs

Keep these as living documents in `docs/` updated when something actually
trips up a new developer — don't write a speculative "everything you might
ever need to know" onboarding doc upfront; it goes stale faster than it helps.

## Avoiding duplication (progressive disclosure in documentation)

Every doc file should have exactly one "home" for a given fact. If you're
about to write something that's already stated in a rule, a skill, or
another doc, link to it instead of restating it — duplicated facts drift
apart the first time one copy gets updated and the other doesn't.
