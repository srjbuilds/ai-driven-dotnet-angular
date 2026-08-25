---
paths:
  - "**/*.ts"
---
# TypeScript Rules

Path-scoped to `.ts` files (Angular app code, tooling scripts, etc.).

- `strict: true` in `tsconfig.json` (this is the Angular CLI default for new
  projects — do not relax it).
- No `any` without a `// eslint-disable-next-line` comment explaining why;
  prefer `unknown` plus a type guard when the shape is genuinely unknown.
- Prefer `interface` for object shapes that might be extended/implemented,
  `type` for unions, mapped types, and everything else. Don't prefix
  interfaces with `I` (that's a C# convention leaking into TS).
- Use readonly arrays/tuples (`readonly T[]`, `ReadonlyArray<T>`) for data
  that shouldn't be mutated by callers, and `as const` for literal arrays used
  as a fixed set of values.
- Avoid non-null assertions (`value!`) outside test code; narrow the type
  properly or use optional chaining (`value?.prop`) with a real fallback.
- Discriminated unions over boolean flag soup for representing state
  (`{ status: 'loading' } | { status: 'error'; message: string } | { status: 'success'; data: T }`
  beats `{ isLoading: bool; error?: string; data?: T }`).
