# When to use an agent instead of a skill

This is not itself an agent file (no `name`/`description` frontmatter) — it's
the criteria every agent in this folder was checked against before being added.

Use a **subagent** only when the task genuinely benefits from an isolated
context window: a search/audit/analysis whose intermediate steps (reading
dozens of files, trying several queries, sifting through logs) would clutter
the main conversation and aren't individually worth reviewing — only the
final summary matters.

Use a **skill** instead when you want the procedure to run visibly, step by
step, in the main thread, so the developer can steer or interrupt it.

Each agent below has one clear responsibility and does not restate the full
content of the rules/skills it relies on — it references them, the same way
a command references the skills it orchestrates. Keep agents thin: knowledge
that lives only inside an agent file is invisible to everyone (and every
other Claude session) that isn't specifically dispatching to that agent.
