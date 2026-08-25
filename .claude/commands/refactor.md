---
name: refactor
description: Safely refactor the specified code following this project's refactoring procedure — behavior-preserving unless a change is explicitly requested.
disable-model-invocation: true
---

# /refactor

Runs `.claude/skills/refactoring/SKILL.md`'s process:

1. Confirm test coverage exists for the current behavior before changing
   anything; add characterization tests first if it doesn't, or flag the risk.
2. Make the smallest change that achieves the stated refactoring goal.
3. Run tests after each meaningful step.
4. Confirm no public API/contract changed unless the user explicitly asked
   for that — call it out clearly if a change of that kind seems warranted
   but wasn't requested.
5. Report exactly what changed and confirm all tests still pass.
