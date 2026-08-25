---
name: refactoring
description: Safe refactoring procedures — SOLID cleanup, duplicate-code removal, large class/method decomposition, dependency cleanup, performance refactoring, and legacy .NET/Angular modernization. Use when asked to refactor, clean up, decompose, or modernize existing code.
user-invocable: true
---

# Refactoring Skill

**Ground rule: preserve behavior unless the user explicitly asks for a
behavior change.** A refactor that changes what the code does is a feature
change wearing a refactor's clothes — call it out explicitly if one seems
warranted, don't do it silently under a "refactor" request.

## Process for any refactor

1. Confirm there are tests covering the current behavior of the code you're
   about to change. If there aren't, either add characterization tests first
   or explicitly flag the risk before proceeding.
2. Make the smallest change that achieves the goal; commit/checkpoint
   logically separable steps rather than one large diff.
3. Run the test suite after each meaningful step, not just at the end.
4. Confirm no public API/contract changed unless that was the explicit goal —
   if it did, call it out (see `.claude/rules/ai-development.md`).

## SOLID cleanup

- Extract a method/class only when you can point to the specific violated
  principle and the concrete benefit (e.g., "this class now has two reasons
  to change: X and Y — splitting it means Y can change without retesting X").
- Don't introduce an interface for a class with exactly one implementation
  and no near-term second one purely in the name of "depending on abstractions."

## Duplicate code removal

- Before extracting a shared helper, confirm the duplicated logic is
  conceptually the same thing, not just textually similar — two pieces of
  code that happen to look alike but represent different business rules
  will diverge again the moment one rule changes, and a premature shared
  abstraction makes that divergence harder, not easier.

## Large class / method decomposition

- Split along genuine seams (distinct responsibilities, distinct rates of
  change) — not by an arbitrary line count.
- For a large method, look for named, cohesive sub-steps (`ValidateInput`,
  `CalculateTotal`, `PersistOrder`) and extract those as private methods (or
  separate classes if they have their own dependencies) rather than
  arbitrarily chopping at line boundaries.

## Dependency cleanup

- Remove unused constructor parameters/injected services when you find them
  — don't leave dead injection points "in case they're needed later."
- Break circular dependencies by identifying which direction the dependency
  should actually flow (usually: extract the shared piece both sides need
  into a third component they both depend on).

## Performance refactoring

- Profile first (see `.claude/skills/dotnet/SKILL.md`'s performance section)
  — refactor the measured hot path, not a guessed one.
- Prefer algorithmic/query-shape fixes (add an index, fix an N+1, avoid
  materializing an unnecessarily large collection) over micro-optimizations;
  they usually deliver more with less risk.

## Legacy modernization

- **.NET**: migrating from .NET Framework/older .NET requires re-checking
  every third-party package for a modern, actively-maintained equivalent —
  don't assume an old package still applies; check `VERSION-MATRIX.md` for
  the target and current package documentation.
- **Angular**: migrating NgModule-based code to standalone is mechanical but
  should be done module-by-module with tests passing at each step, not as
  one giant conversion — use `ng generate @angular/core:standalone` as a
  starting point, then verify behavior, don't trust the automated migration blindly.
