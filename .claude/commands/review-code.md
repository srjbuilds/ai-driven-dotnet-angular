---
name: review-code
description: Run the full structured code-review checklist against the current diff or specified files.
disable-model-invocation: true
---

# /review-code

Runs `.claude/skills/code-review/SKILL.md` against the current diff (or the
files/PR specified). For a large diff/branch where reading every file in the
main thread would be excessive, dispatch to the `code-reviewer` subagent
(`.claude/agents/code-reviewer.md`) instead and return its summary. Use the
severity scale and output format defined in the code-review skill exactly —
do not invent a different format for this command.
