---
name: create-openapi
description: Add or improve OpenAPI documentation metadata for the specified endpoint(s).
disable-model-invocation: true
---

# /create-openapi

Runs `.claude/skills/openapi/SKILL.md` against the specified endpoint(s):
summary, description, every possible response status declared via
`Produces<T>`/`ProducesProblem`, and at least one realistic example. Verify
the declared response types actually match the handler's real return type
before reporting completion.
