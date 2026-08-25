# Example: Clean Architecture

Illustrative structure for an "Ordering" module built with Clean
Architecture. This is a structural walkthrough, not a runnable solution —
see `.claude/skills/architecture/SKILL.md` for the full pattern and
`.claude/skills/entity-framework/SKILL.md` / `.claude/skills/minimal-api/SKILL.md`
for the code patterns that fill in each layer.

```
src/
  Domain/
    Entities/Order.cs
    Entities/OrderLineItem.cs
    ValueObjects/Money.cs
    Events/OrderCreatedDomainEvent.cs
  Application/
    Features/Orders/CreateOrder/CreateOrderCommand.cs
    Features/Orders/CreateOrder/CreateOrderHandler.cs
    Features/Orders/CreateOrder/CreateOrderValidator.cs
    Features/Orders/GetOrderById/GetOrderByIdQuery.cs
    Abstractions/IOrderRepository.cs   # interface defined here, implemented in Infrastructure
  Infrastructure/
    Persistence/AppDbContext.cs
    Persistence/Configurations/OrderConfiguration.cs
    Repositories/OrderRepository.cs    # implements Application.Abstractions.IOrderRepository
  Api/
    Endpoints/OrdersEndpoints.cs
    Program.cs
```

**Why this fits here:** Orders has a moderate, fairly stable set of use
cases and benefits from a clear, testable separation between business rules
(`Domain`/`Application`) and delivery mechanism (`Api`)/persistence
(`Infrastructure`). This is the right default for most enterprise
line-of-business modules — see the decision guide for when to prefer
Vertical Slice or a Modular Monolith instead.
