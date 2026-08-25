# Architecture Documentation

The living, authoritative architecture guidance lives in
`.claude/skills/architecture/SKILL.md` and its `DECISION-GUIDE.md` — it's
kept there (not duplicated here) so Claude Code loads it on demand instead
of it costing tokens in every session.

This folder is for two things that skills aren't a good fit for:

1. **Architecture Decision Records (ADRs)** — one file per significant
   decision, numbered sequentially (`0001-use-clean-architecture.md`,
   `0002-adopt-modular-monolith-for-ordering.md`, ...). Use
   `templates/documentation/adr-template.md` and `/create-adr`.
2. **This project's actual current architecture**, once you fork this system
   into a real codebase — replace this README's generic content with your
   system's real component diagram and module boundaries.

See `examples/` at the repository root for a walkthrough of each supported
architecture style with illustrative folder structures.
