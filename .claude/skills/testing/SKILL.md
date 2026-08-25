---
name: testing
description: Testing strategy and patterns for .NET (unit, integration with Testcontainers, API testing, mocking, test data builders, architecture tests) and Angular (component, service, HTTP, routing testing). Use when writing tests, deciding what to mock, or reviewing test coverage/quality.
user-invocable: true
---

# Testing Skill

## The testing pyramid

```
        /\        End-to-end (few) — full stack, real browser, slow
       /  \       Integration (some) — real DB/HTTP, in-process host
      /----\      Unit (many) — pure logic, no I/O, fast
```

Most tests should be unit tests against `Domain`/`Application` logic with no
database or HTTP involved. Integration tests verify the seams (EF Core
mapping, HTTP contract). End-to-end tests cover only the handful of critical
user journeys — they're valuable but expensive and flaky-prone, so keep the count small.

## .NET unit testing

```csharp
public class CreateOrderHandlerTests
{
    [Fact]
    public async Task Handle_ValidRequest_CreatesOrderWithLineItems()
    {
        var repository = new FakeOrderRepository();
        var handler = new CreateOrderHandler(repository);
        var command = new CreateOrderCommand(CustomerId: Guid.CreateVersion7(),
            Items: [new OrderItemRequest(SkuId: "SKU-1", Quantity: 2)]);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Equal(2, result.LineItemCount);
        Assert.True(repository.Contains(result.Id));
    }
}
```

- Use xUnit as the default test framework.
- Assert on observable outcomes (returned DTO, repository state via a fake),
  not on "was this internal method called" unless verifying an interaction
  genuinely is the behavior under test (e.g., "an email was queued").
- Use test data builders for entities with many constructor arguments, so
  each test only specifies what's relevant to it:

```csharp
var order = new OrderBuilder().WithCustomer(customerId).WithItem("SKU-1", qty: 2).Build();
```

## .NET integration testing

- Use `WebApplicationFactory<TEntryPoint>` to host the real app in-process
  and hit it via `HttpClient`.
- Use Testcontainers (`Testcontainers.MsSql` or similar) to spin up a real
  SQL Server instance for the test run rather than mocking `DbContext` or
  using SQLite as a stand-in — SQLite's SQL dialect differs enough from SQL
  Server to hide real bugs.
- Reset/seed the database per test class (or per test, if the suite can
  tolerate the cost) rather than sharing mutable state across tests.

## What to mock, and what not to

- **Mock**: external systems you don't control in tests (third-party payment
  gateway, email provider, another team's downstream API).
- **Don't mock**: your own `DbContext`/repository in a unit test just to
  avoid a database — either don't test that layer at the unit level (test
  the handler with a fake repository instead) or write an integration test
  with a real database. Mocking your own data layer tends to test the mock,
  not the code.
- **Architecture tests**: use a tool like `NetArchTest` to assert dependency
  direction (`Domain` has no dependency on `Infrastructure`) automatically in
  CI, rather than relying on code review alone to catch violations.

## Angular testing

- **Component tests**: render via `TestBed`, assert on the rendered DOM/
  emitted outputs — not on private fields.

```typescript
it('shows empty state when there are no orders', () => {
  const fixture = TestBed.createComponent(OrderListComponent);
  fixture.componentRef.setInput('orders', []);
  fixture.detectChanges();
  expect(fixture.nativeElement.textContent).toContain('No orders yet');
});
```

- **Service tests**: for signal-based services, assert on the signal's value
  after calling a method — no special signal-testing API is needed since
  reading a signal is synchronous.
- **HTTP tests**: use `HttpTestingController` (via `provideHttpClientTesting()`)
  to assert on requests made and flush controlled responses — never hit a
  real network in unit tests.
- **Routing tests**: use `RouterTestingHarness` to verify guards/resolvers
  and navigation outcomes without a real browser.

## Accessibility testing

Automated a11y checks (e.g. `axe-core` integrated into component or e2e
tests) catch missing labels/contrast issues cheaply; pair with a manual
keyboard-navigation pass for anything genuinely interactive/custom.
