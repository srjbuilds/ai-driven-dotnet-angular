# Getting Started

A step-by-step guide to installing Claude Code, wiring this repository's
`.claude/` system into your own .NET + Angular codebase, and extending it
with new rules, skills, agents, or commands as your project grows.

This guide assumes no prior Claude Code experience. If you've already got
Claude Code running, skip to [Step 2](#step-2-get-this-system-into-your-codebase).

---

## Step 1: Install Claude Code

Claude Code is Anthropic's terminal-based (and desktop/IDE) coding agent.
This system's `.claude/` folder only works when Claude Code itself is
installed and running in your project.

### 1.1 Requirements

- **OS**: macOS 13+, Windows 10 1809+/Server 2019+, Ubuntu 20.04+, Debian 10+,
  or Alpine Linux 3.19+
- **Hardware**: 4 GB+ RAM, x64 or ARM64
- **Account**: a Claude Pro, Max, Team, or Enterprise subscription, or an
  Anthropic Console (API credits) account. The free claude.ai plan does not
  include Claude Code access.
- **Internet connection**

### 1.2 Install (pick one)

**macOS, Linux, or WSL** — native install (recommended; auto-updates in the background):

```bash
curl -fsSL https://claude.ai/install.sh | bash
```

**Windows — PowerShell:**

```powershell
irm https://claude.ai/install.ps1 | iex
```

**Windows — CMD:**

```batch
curl -fsSL https://claude.ai/install.cmd -o install.cmd && install.cmd && del install.cmd
```

> On native Windows, also install [Git for Windows](https://git-scm.com/downloads/win)
> (optional but recommended) so Claude Code can use its Bash tool. Without
> it, Claude Code falls back to the PowerShell tool.

**Alternative installers**, if you prefer a package manager:

```bash
# Homebrew (macOS/Linux) — does not auto-update; run `brew upgrade claude-code` periodically
brew install --cask claude-code

# WinGet (Windows) — does not auto-update; run `winget upgrade Anthropic.ClaudeCode` periodically
winget install Anthropic.ClaudeCode

# npm (any OS with Node.js 22+) — legacy path; installs the same native binary underneath.
# Never run this with sudo.
npm install -g @anthropic-ai/claude-code
```

Debian/Ubuntu (`apt`), Fedora/RHEL (`dnf`), and Alpine (`apk`) also have
signed package repositories — see the "Install with Linux package managers"
section of [Claude Code's official setup docs](https://code.claude.com/docs/en/setup)
if you need one of those.

Prefer a GUI over the terminal? Claude Code also ships as a
[desktop app](https://code.claude.com/docs/en/desktop-quickstart) for macOS,
Windows, and Linux, plus VS Code and JetBrains extensions — everything in
this guide (skills, rules, agents, commands) works the same way regardless
of which surface you use, since they're all just files Claude Code reads
from your project.

### 1.3 Verify the install

```bash
claude --version
```

You should see a version number like `2.1.211 (Claude Code)`. If it fails,
run the built-in diagnostic:

```bash
claude doctor
```

`claude doctor` checks your install, PATH, and settings files and reports
any fixes needed — it's the first thing to run if anything below doesn't work.

### 1.4 Authenticate

From inside your project folder:

```bash
claude
```

This opens an interactive session and, on first run, prompts you to log in
through your browser (or, if you've set the `ANTHROPIC_API_KEY` environment
variable, asks you to approve that key instead). You only need to do this once
per machine.

---

## Step 2: Get this system into your codebase

You have two options depending on whether you're starting fresh or adding
this to an existing repository.

### Option A — Starting a brand-new project

```bash
git clone https://github.com/your-org/ai-driven-dotnet-angular.git my-new-project
cd my-new-project
rm -rf .git && git init
```

Then open `.claude/CLAUDE.md` and `README.md` and replace the placeholder
project description with your actual project's name, real solution layout,
and any specifics that differ from the defaults. Everything under
`.claude/rules/`, `.claude/skills/`, `.claude/agents/`, and
`.claude/commands/` works as-is from day one.

### Option B — Adding it to an existing .NET + Angular repository

This is the more common case. From a scratch folder (not inside your real
project yet):

```bash
git clone https://github.com/your-org/ai-driven-dotnet-angular.git /tmp/ai-dev-system
```

Now, from your **existing project's root**:

```bash
# 1. Copy the whole Claude Code configuration folder
cp -r /tmp/ai-dev-system/.claude ./.claude

# 2. Copy the version policy file
cp /tmp/ai-dev-system/VERSION-MATRIX.md .

# 3. Copy templates and examples if you want them (optional, non-.claude content)
cp -r /tmp/ai-dev-system/templates ./templates
cp -r /tmp/ai-dev-system/examples ./examples
```

**If your project already has a `.claude/` folder**, don't blindly
overwrite it — merge instead:

```bash
# Copy in only what you don't already have, file by file or folder by folder:
cp -rn /tmp/ai-dev-system/.claude/rules/*     ./.claude/rules/     # -n: skip existing files
cp -rn /tmp/ai-dev-system/.claude/skills/*    ./.claude/skills/
cp -rn /tmp/ai-dev-system/.claude/agents/*    ./.claude/agents/
cp -rn /tmp/ai-dev-system/.claude/commands/*  ./.claude/commands/
```

Then open your existing `.claude/CLAUDE.md` (if you have one) and manually
merge in the relevant sections from this system's `.claude/CLAUDE.md` —
**don't just overwrite your own root context file**, since it likely already
has real, project-specific facts (build commands, actual folder layout) that
matter more than this template's placeholders.

### 2.1 Confirm Claude Code picked everything up

From your project root:

```bash
claude
```

Then, inside the session, run:

```
/skills
```

You should see all 18 skills from this system listed (`architecture`,
`dotnet`, `csharp`, `aspnetcore`, `minimal-api`, `entity-framework`,
`web-api`, `openapi`, `angular`, `typescript`, `testing`, `security`,
`database`, `docker`, `azure`, `code-review`, `refactoring`,
`documentation`) alongside any built-in ones. Run:

```
/agents
```

to confirm the 9 subagents (`architect`, `dotnet-expert`, `angular-expert`,
`database-expert`, `security-reviewer`, `code-reviewer`, `test-engineer`,
`devops-expert`, `documentation-expert`) are registered. Type `/` on its own
to see the full list of available slash commands, which should include
`/create-api`, `/create-entity`, `/create-feature`,
`/create-angular-feature`, `/create-tests`, `/review-code`,
`/review-security`, `/refactor`, `/create-documentation`, `/create-openapi`,
and `/create-adr`.

Nothing to build, compile, or register manually — Claude Code discovers
everything under `.claude/rules/`, `.claude/skills/`, `.claude/agents/`, and
`.claude/commands/` automatically just by being started inside a folder that
contains them.

### 2.2 Take it for a test drive

Try a few things to see each mechanism in action:

```
Describe our recommended architecture options and why we don't default to microservices.
```
→ Claude answers from `.claude/skills/architecture/SKILL.md`, auto-matched
without you typing a command.

```
/create-entity
```
→ prompts an explicit, developer-triggered workflow.

```
Review this branch for security issues.
```
→ for a small diff, this runs the `code-review`/`security` skills in-thread;
for a large or whole-repo audit, Claude may dispatch to the
`security-reviewer` subagent and return just its findings.

---

## Step 3: Create new files as your project needs them

This system is meant to grow with your codebase. You will very likely need
to add a rule, skill, agent, or command that's specific to your project —
here's exactly how, for each kind.

### 3.1 Adding a new Rule

Use a rule for a short, constraint-shaped fact that should hold whenever it
applies. Create a new file directly — no registration step needed.

```bash
cat > .claude/rules/my-new-rule.md << 'EOF'
---
paths:
  - "src/Payments/**"
---
All payment amounts are represented as `long` cents, never `decimal` dollars,
to avoid floating-point rounding errors in financial calculations.
EOF
```

- Omit the `paths:` frontmatter entirely if the rule should always be loaded
  (only do this for genuinely universal, short facts — see
  `.claude/rules/general.md` for the reasoning).
- Save the file — that's it. Claude Code picks it up the next session (or
  immediately if you're mid-session and the file matches a path you're about
  to touch).

### 3.2 Adding a new Skill

Use a skill for a reusable, multi-step procedure or a body of specialized
knowledge.

```bash
mkdir -p .claude/skills/my-new-skill
cat > .claude/skills/my-new-skill/SKILL.md << 'EOF'
---
name: my-new-skill
description: One or two sentences describing exactly what this skill does and when to use it — this is the ONLY thing Claude sees before deciding whether to trigger it, so be specific.
user-invocable: true
---

# My New Skill

Step-by-step guidance, code examples, and conventions go here. Keep it
under ~150 lines; if you need more depth, add a second file (e.g.
`REFERENCE.md`) in the same folder and link to it from here — see
`.claude/skills/entity-framework/` for an example of this pattern.
EOF
```

Frontmatter options worth knowing:

| Field | Effect |
|---|---|
| `user-invocable: true` (default) | You can trigger it with `/my-new-skill` |
| `user-invocable: false` | Only Claude can trigger it automatically — use for background conventions, not workflows |
| `disable-model-invocation: true` | Only you can trigger it via `/my-new-skill` — use for anything with side effects (deployments, destructive scripts) |

A skill folder can also hold supporting files (templates, scripts, extra
reference docs) alongside `SKILL.md` — see
`.claude/skills/entity-framework/REFERENCE.md` for a real example.

### 3.3 Adding a new Agent

Use an agent only when a task's intermediate steps (a wide search, a big
audit) genuinely shouldn't clutter your main conversation — read
`.claude/agents/README-agent-criteria.md` before adding one, since most
new needs are better served by a skill.

```bash
cat > .claude/agents/my-new-agent.md << 'EOF'
---
name: my-new-agent
description: One or two sentences describing exactly what this agent investigates and when Claude (or you) should dispatch to it.
tools: ["Read", "Grep", "Glob"]
model: sonnet
---

You are a [role]. Apply [which rules/skills to follow]. Search [what, and
how broadly]. Report findings as [format]. Do not modify files (if this
agent should be read-only).
EOF
```

### 3.4 Adding a new Command

Use a command when you want an explicit, developer-triggered workflow that
orchestrates one or more existing skills — a command should not restate
skill content, only point to it.

```bash
cat > .claude/commands/my-new-command.md << 'EOF'
---
name: my-new-command
description: What running /my-new-command does, in one sentence.
disable-model-invocation: true
---

# /my-new-command

1. Apply `.claude/skills/<relevant-skill>/SKILL.md` for [this part].
2. Apply `.claude/skills/<another-skill>/SKILL.md` for [that part].
3. Run tests / build, and report what changed.
EOF
```

### 3.5 A quick sanity check after adding anything

There's no compile step, but it's worth a quick self-check:

- Does the YAML frontmatter start and end with `---` and use valid YAML
  (no tabs, consistent indentation)?
- Does the `description` field actually distinguish this skill/agent from
  every neighboring one? (If two skills both describe themselves as "API
  best practices," Claude may only ever trigger one of them — be specific.)
- Did you duplicate a fact that already lives in another rule/skill? Link to
  it instead — see `CONTRIBUTING.md`'s "one fact, one file" rule.
- Restart your Claude Code session (or run `/skills` / `/agents` again) to
  confirm the new file is discovered.

---

## Step 4: Keep it up to date

- Update `VERSION-MATRIX.md` when you move to a new .NET or Angular major
  version — every rule/skill links there instead of hard-coding numbers, so
  this is normally the only file you need to touch for a version bump.
- Log meaningful additions/changes in `CHANGELOG.md`.
- Periodically run `claude update` (native installs do this automatically in
  the background) to stay current with Claude Code itself — new Claude Code
  releases occasionally add capabilities (like new skill frontmatter fields)
  this system can take advantage of.

---

## Troubleshooting

| Symptom | Likely cause / fix |
|---|---|
| `claude: command not found` | Install didn't complete or PATH wasn't updated — restart your terminal, then run `claude doctor` |
| `/skills` doesn't show this repo's skills | You started `claude` from the wrong directory — it must be your project root (or a subdirectory of it) where `.claude/` lives |
| A skill never triggers automatically | Its `description` frontmatter is too vague, or overlaps with another skill's description — make it more specific to what actually distinguishes it |
| Changes to a rule/skill don't seem to apply | Save the file, then start a new session (`claude`) — mid-session edits to on-demand content apply the next time it's loaded, not retroactively to already-loaded context |
| `npm install -g` fails to update the binary | Avoid mixing npm and native installs — see "Advanced installation options" in [Claude Code's setup docs](https://code.claude.com/docs/en/setup) for how to check for conflicting installs |

For anything not covered here, run `claude doctor` first, then see
Anthropic's official docs: <https://code.claude.com/docs/en/overview>.

---

## Where to go next

- [`README.md`](README.md) — full inventory of every rule, skill, agent, and command in this system.
- [`CONTRIBUTING.md`](CONTRIBUTING.md) — conventions for adding to this system responsibly.
- [`.claude/skills/architecture/SKILL.md`](.claude/skills/architecture/SKILL.md) — start here when kicking off a new module or project.
