# Architecture Rules

Always loaded (short — architecture affects almost everything).

- Respect the dependency direction of the project's chosen architecture.
  In Clean Architecture: `Domain` depends on nothing; `Application` depends
  on `Domain`; `Infrastructure` and `Api` depend on `Application`/`Domain`,
  never the reverse.
- Don't mix architectural styles within the same solution without an explicit
  decision recorded as an ADR (see `.claude/skills/documentation/SKILL.md`).
- Don't default to microservices. Check
  `.claude/skills/architecture/SKILL.md`'s decision table — most
  line-of-business applications are better served by Clean Architecture,
  Vertical Slice, or a Modular Monolith.
- Cross-module/cross-service communication uses well-defined contracts
  (integration events, versioned API contracts) — never a direct reference
  into another module's/service's internal types or database.
- A new abstraction (interface, base class, generic layer) needs at least
  two real call sites or a concrete near-term second one — not "we might
  need this later."
