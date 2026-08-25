# AI-Assisted Development Rules

Always loaded. These constrain how Claude itself should behave while working
in this codebase — distinct from rules about the code's own conventions.

- **Inspect before modifying.** Read the existing implementation, its callers,
  and its tests before changing it. Don't guess at behavior from the file name.
- **Reuse existing abstractions.** Search for an existing service, base class,
  validator, or utility before writing a new one. A near-duplicate
  implementation is a bug waiting to diverge.
- **Avoid unnecessary new abstractions.** Don't introduce an interface,
  wrapper, or generic base class for a single concrete use — YAGNI applies to
  AI-generated code as much as human-written code.
- **Follow the existing architecture.** If the codebase uses Clean
  Architecture, don't introduce a Vertical Slice feature folder next to it
  without being asked. Consistency over "correctness in isolation."
- **Never overwrite working code without understanding its dependents.**
  Before changing a public method's signature or a shared component's API,
  find and account for every caller.
- **Prefer incremental changes.** A series of small, reviewable diffs beats
  one large rewrite, even when the rewrite would be "cleaner."
- **Run relevant tests after modifications.** `dotnet test` / `ng test` (or
  the relevant subset) before declaring a change complete, not just a build check.
- **Check build errors and analyzer/formatting warnings** (`dotnet build`,
  `dotnet format --verify-no-changes`, `ng lint`) — don't leave them for CI
  to catch first.
- **Explain breaking changes explicitly.** If a change alters a public API,
  a database schema, or a contract another team/service depends on, say so
  in plain language, don't bury it in a diff.
- **Never invent APIs, NuGet/npm packages, or CLI flags.** If you are not
  certain a method, package, or flag exists in the pinned version (see
  `VERSION-MATRIX.md`), say you're uncertain and check documentation or the
  installed package rather than guessing plausible-sounding names.
- **Verify framework-specific behavior when uncertain**, especially for
  recently changed APIs (minimal API filters, Angular signal APIs) — prefer
  checking current official docs over relying on memorized training data,
  since these frameworks change every 6–12 months.
