---
name: typescript
description: Idiomatic TypeScript patterns for an Angular 22 codebase — type modeling, discriminated unions, generics, and strict-mode idioms. Use for TypeScript language-level questions distinct from Angular-framework-specific ones.
user-invocable: true
---

# TypeScript Skill

## Modeling state with discriminated unions

```typescript
type LoadState<T> =
  | { status: 'idle' }
  | { status: 'loading' }
  | { status: 'error'; message: string }
  | { status: 'success'; data: T };

function render(state: LoadState<Order[]>) {
  switch (state.status) {
    case 'idle': return 'Not started';
    case 'loading': return 'Loading…';
    case 'error': return `Error: ${state.message}`;
    case 'success': return `${state.data.length} orders`;
  }
}
```

Prefer this over a bag of optional booleans/fields — the compiler enforces
that you've handled every state and prevents impossible combinations
(e.g., `isLoading: true` and `data` both set).

## Narrowing instead of asserting

```typescript
function isOrder(value: unknown): value is Order {
  return typeof value === 'object' && value !== null && 'id' in value && 'total' in value;
}
```

Use type predicates/guards like this over `as Order` casts when the value's
shape genuinely needs runtime verification (e.g., data from `HttpClient`
before your app has validated it against an expected schema).

## Generics — only when they earn their keep

```typescript
export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}
```

Good use of a generic: a genuinely reusable envelope shape. Avoid generic
"utility" types/functions with a single call site — that's premature
abstraction, same as in C# (see `.claude/rules/general.md`).

## Strict-mode idioms

- Prefer `unknown` over `any` for values whose shape you don't yet know, then
  narrow before use.
- Use optional chaining (`?.`) and nullish coalescing (`??`) instead of
  verbose manual null checks, but don't let a chain of `?.` silently swallow
  a bug that should have surfaced (validate the input shape at the boundary
  instead — see the narrowing example above).
- `readonly` on array/object properties that callers shouldn't mutate; return
  new arrays/objects rather than mutating in place, which also plays well
  with `OnPush` change detection and signals.
