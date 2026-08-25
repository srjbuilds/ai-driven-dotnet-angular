# Example: Modular Monolith

Illustrative structure for a system with two genuinely separate business
domains — Ordering and Catalog — deployed as a single application.
Structural walkthrough only.

```
src/
  Modules/
    Ordering/
      Ordering.Domain/
      Ordering.Application/
      Ordering.Infrastructure/       # owns its own DB schema/connection
      Ordering.Api/                  # exposes only Ordering's endpoints
      Ordering.IntegrationEvents/    # events other modules can subscribe to
    Catalog/
      Catalog.Domain/
      Catalog.Application/
      Catalog.Infrastructure/
      Catalog.Api/
  Host/
    Program.cs   # composes both modules' DI registrations and endpoint maps
```

Each module gets Clean Architecture internally (a common hybrid — see
`.claude/skills/architecture/SKILL.md`). Ordering reacting to a Catalog
price change happens via an integration event
(`Catalog.IntegrationEvents.PriceChangedEvent` → an in-process handler in
`Ordering`), never via `Ordering` code referencing `Catalog.Infrastructure`
types directly.

**Why this fits here:** Two teams can own Ordering and Catalog
independently, with real boundaries and independent schemas, without paying
the operational cost of separate deployments/services — the strongly
recommended stepping stone before (if ever) splitting into real microservices.
