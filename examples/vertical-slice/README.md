# Example: Vertical Slice Architecture

Illustrative structure for the same "Ordering" capability, organized as
vertical slices instead. Structural walkthrough only.

```
Features/
  Orders/
    CreateOrder/
      CreateOrderCommand.cs
      CreateOrderHandler.cs
      CreateOrderValidator.cs
      CreateOrderEndpoint.cs
      CreateOrderHandlerTests.cs
    CancelOrder/
      CancelOrderCommand.cs
      CancelOrderHandler.cs
      CancelOrderEndpoint.cs
      CancelOrderHandlerTests.cs
    GetOrderById/
      GetOrderByIdQuery.cs
      GetOrderByIdHandler.cs
      GetOrderByIdEndpoint.cs
Domain/
  Entities/Order.cs   # still shared — only the per-use-case code is duplicated by design
```

**Why this fits here:** `CreateOrder` and `CancelOrder` have very different
validation rules, side effects, and response shapes — forcing them through a
shared `OrderService` abstraction (as Clean Architecture's layering tends to
encourage) would create an interface that fits neither well. Each slice owns
everything about its use case, so a change to `CancelOrder` can't
accidentally affect `CreateOrder`.
