# Testing Rules

Always loaded (short, and relevant to nearly every change).

- New business logic ships with tests in the same change, not as a follow-up.
- Favor the testing pyramid: many fast unit tests, a smaller number of
  integration tests (real EF Core against a test database/Testcontainers),
  very few end-to-end tests. Don't invert this by mocking everything down to
  a trivial unit test that verifies nothing.
- Don't mock what you don't own only to assert an interaction happened;
  assert on observable behavior/state instead.
- Angular: test components through their public template/output, not by
  reaching into private fields; test signal-based services by asserting on
  the signal's value after an action, not by spying on internal calls.
- Flaky tests are bugs. Fix or delete them — don't leave a `[Skip]`/`xit`
  with no tracked follow-up.
- See `.claude/skills/testing/SKILL.md` for concrete pyramid guidance, what to
  mock and what not to, and Testcontainers setup.
