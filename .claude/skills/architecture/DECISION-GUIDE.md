# Architecture Decision Guide

| Architecture     | Best for                                      | Complexity | Scalability | Recommended default? |
|---|---|---:|---:|---|
| Layered          | Small internal tools, short-lived apps        | Low        | Medium       | Conditional — fine for small scope, re-evaluate if it grows |
| Clean            | Enterprise line-of-business applications      | Medium     | High         | Yes — default for most new backend services |
| Vertical Slice   | Feature-heavy systems with divergent features | Medium     | High         | Yes — especially when Clean's shared layers feel forced |
| Modular Monolith | Large systems, multiple business domains/teams | High      | High         | Strongly recommended before microservices |
| Microservices    | Distributed systems with real independent-scaling/deployability needs | Very High | Very High | Only when justified — see criteria below |

## Do not default to microservices

Microservices are justified when **at least two** of the following are true
right now, not hypothetically:

- Different parts of the system have genuinely different, conflicting scaling
  profiles (e.g., one workload needs to scale to 100x while others don't).
- Separate teams need to deploy independently on separate schedules without
  coordinating a shared release.
- Regulatory/data-residency requirements force physical separation of a
  specific subsystem.
- An existing Modular Monolith module has outgrown a single deployable's
  operational limits (proven by actual metrics, not speculation).

If none of these are true today, choose Clean Architecture, Vertical Slice,
or a Modular Monolith and revisit later — splitting a well-bounded module out
of a Modular Monolith is far cheaper than un-distributing a premature
microservices system.

## Hybrid approaches (common in practice)

- **Clean Architecture inside each module of a Modular Monolith**: each
  module gets its own `Domain/Application/Infrastructure` split, composed
  together at the `Host` level. Gives you both team/domain boundaries and
  layer discipline within each.
- **Vertical Slice inside a bounded context**: a Modular Monolith module with
  many small, divergent use cases can organize its own internals as vertical
  slices rather than Clean Architecture's layers.
- **Layered as a stepping stone**: a small Layered app that's expected to
  grow can start with a `Domain` folder and DI-based service interfaces even
  before formally adopting Clean Architecture, easing a later migration.
