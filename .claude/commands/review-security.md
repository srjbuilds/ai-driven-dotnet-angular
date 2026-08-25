---
name: review-security
description: Run a focused security audit against the current diff or specified files/module, using OWASP-aligned criteria.
disable-model-invocation: true
---

# /review-security

Runs `.claude/skills/security/SKILL.md`'s checklist against the current diff
or specified scope. For a wide, multi-file audit (an entire module or the
whole repo) rather than a single diff, dispatch to the `security-reviewer`
subagent (`.claude/agents/security-reviewer.md`) instead and return its
findings. Always use the CRITICAL/HIGH/MEDIUM/LOW severity scale from
`.claude/skills/code-review/SKILL.md` for consistency.
