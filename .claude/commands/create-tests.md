---
name: create-tests
description: Add missing tests for the specified code (backend or frontend) following this project's testing pyramid and mocking guidance.
disable-model-invocation: true
---

# /create-tests

1. Identify whether the target is .NET or Angular code and apply the
   relevant half of `.claude/skills/testing/SKILL.md`.
2. Prefer unit tests for pure logic; add an integration test only where the
   behavior genuinely depends on a real database/HTTP boundary.
3. Do not mock the project's own data layer just to avoid a database in a
   unit test — either use a fake at the handler level or write a real
   integration test (see the "what to mock" section of the testing skill).
4. Run the new tests and report pass/fail and coverage of the specific
   scenarios addressed (happy path + at least one edge case per public
   behavior touched).
