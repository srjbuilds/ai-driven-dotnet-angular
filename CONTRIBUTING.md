# Contributing

This repository is a Claude Code configuration system (rules, skills, agents,
commands) for .NET 10 + Angular 22 development, not an application. Contributions
should improve the guidance Claude Code follows, not add application features.

## Ground rules

1. **One fact, one file.** If you're duplicating a sentence you wrote in a rule
   into a skill (or vice versa), stop — link to the other file instead.
2. **Rules stay short and constraint-shaped.** If your addition reads like a
   procedure ("first do X, then do Y, then do Z"), it belongs in a skill, not
   a rule. See `.claude/rules/general.md` for the reasoning.
3. **Skills follow progressive disclosure.** `SKILL.md` is the entry point and
   should be readable in under two minutes. Move deep reference material
   (exhaustive code samples, edge-case tables) into a supporting file in the
   same skill folder and link to it from `SKILL.md`.
4. **No placeholder content.** Every file merged into `main` must contain real,
   usable guidance — no `TODO`, no `<add content here>`.
5. **Version numbers live in `VERSION-MATRIX.md` only.** Reference it; don't
   repeat specific version numbers inline in rules/skills/agents.
6. **Test your changes against a real prompt.** Before opening a PR, run the
   relevant `/command` or describe a task that should trigger your skill in an
   actual Claude Code session and confirm it activates and produces sane output.

## Adding a new skill

1. Create `.claude/skills/<skill-name>/SKILL.md` with YAML frontmatter:
   `name`, `description` (this is what Claude matches against — be specific),
   and optionally `user-invocable` / `disable-model-invocation`.
2. Keep the body under ~150 lines. If it needs to be longer, split reference
   material into a same-folder supporting file.
3. Add a line for it in the relevant section of `README.md`'s skill table.
4. If it should be triggerable as an explicit workflow, add a thin file in
   `.claude/commands/` that references it (see `.claude/commands/create-api.md`
   for the pattern) — don't duplicate the skill's content into the command.

## Adding a new rule

1. Ask: does this apply to *most* work in this codebase, or only work touching
   specific paths? If the latter, add a `paths:` frontmatter glob.
2. Keep it to constraints, not workflows.

## Adding a new agent

Only add an agent if the task genuinely benefits from an isolated context
window (large search/audit whose intermediate steps you don't want cluttering
the main conversation). If the task should be visible and steerable step by
step, it's a skill, not an agent. See `.claude/agents/README-agent-criteria.md`.

## Pull request checklist

- [ ] No duplicated instructions across rules/skills/agents/commands
- [ ] No contradictions with existing rules (search before adding)
- [ ] Version references point to `VERSION-MATRIX.md`, not hard-coded numbers
- [ ] `SKILL.md` frontmatter is valid YAML with `name` and `description`
- [ ] Commands reference real, existing skills
- [ ] Agents reference real, existing skills/rules if they mention any
