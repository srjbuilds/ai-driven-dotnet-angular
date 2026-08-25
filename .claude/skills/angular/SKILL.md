---
name: angular
description: Angular 22 patterns — standalone components, signals-based state, dependency injection via inject(), routing/guards, reactive forms, HttpClient/interceptors, lazy loading, change detection, and API integration. Use for building or reviewing Angular features and components.
user-invocable: true
---

# Angular 22 Skill

## Standalone component

```typescript
@Component({
  selector: 'app-order-list',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (orders().length === 0) {
      <p>No orders yet.</p>
    } @else {
      @for (order of orders(); track order.id) {
        <app-order-row [order]="order" />
      }
    }
  `,
})
export class OrderListComponent {
  private readonly ordersService = inject(OrdersService);
  readonly orders = this.ordersService.orders;
}
```

Use the built-in control-flow syntax (`@if`, `@for`, `@switch`) over
`*ngIf`/`*ngFor` structural directives for new templates — it's the current
recommended default and doesn't require importing `CommonModule`.

## Signal-based service state

```typescript
@Injectable({ providedIn: 'root' })
export class OrdersService {
  private readonly http = inject(HttpClient);
  private readonly _orders = signal<Order[]>([]);
  readonly orders = this._orders.asReadonly();
  readonly orderCount = computed(() => this._orders().length);

  async load(): Promise<void> {
    const orders = await firstValueFrom(this.http.get<Order[]>('/api/v1/orders'));
    this._orders.set(orders);
  }
}
```

Expose a readonly signal (`.asReadonly()`) from services; keep the writable
`signal()` private so state changes only happen through explicit service methods.

## Signals vs. RxJS vs. NgRx — decision guide

| Need | Use |
|---|---|
| Simple component/service state, synchronous derived values | Signals (`signal`, `computed`) |
| A single async stream with operators (debounce, switchMap on a search box) | RxJS Observable, converted to a signal via `toSignal()` where consumed in a template |
| Complex, cross-cutting state with time-travel debugging, strict action-based mutation needed by a large team | NgRx (or another Store) |
| One-off HTTP call | Neither — a plain `async`/`await` service method is enough |

Default to signals. Don't introduce NgRx for a feature that a signal-based
service would handle in 20 lines — the operational and learning overhead is
real and should be justified by an actual cross-cutting state need.

## Dependency injection with `inject()`

```typescript
export class OrderDetailComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly ordersService = inject(OrdersService);
}
```

Preferred over constructor injection in new code — composes better with
functional guards/resolvers and works in contexts without a constructor
(e.g. inside `computed()` factory functions at injection time).

## Routing — functional guards & lazy loading

```typescript
export const orderRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./order-list.component').then(m => m.OrderListComponent),
  },
  {
    path: ':id',
    canActivate: [authGuard],
    loadComponent: () => import('./order-detail.component').then(m => m.OrderDetailComponent),
    resolve: { order: orderResolver },
  },
];

export const authGuard: CanActivateFn = () => inject(AuthService).isAuthenticated();
```

Every feature area is lazy-loaded via `loadChildren`/`loadComponent` in the
top-level route config.

## Reactive forms

```typescript
readonly form = this.fb.nonNullable.group({
  email: ['', [Validators.required, Validators.email]],
  displayName: ['', Validators.required],
});
```

Use `FormBuilder.nonNullable` to avoid `| null` leaking into every control's
type. Server-side validation is still mandatory (see `.claude/rules/security.md`)
— client validation is a UX layer, not a security boundary.

## HTTP & interceptors

All API access goes through a typed data-access service (never `HttpClient`
called directly from a component). Cross-cutting concerns (auth token
attachment, error normalization, correlation ID header) go in a functional
`HttpInterceptorFn`, registered via `provideHttpClient(withInterceptors([...]))`.

## Accessibility & change detection

- `ChangeDetectionStrategy.OnPush` on every new component; pair with signals
  (which trigger fine-grained updates) rather than mutating objects in place.
- Every interactive custom element needs a keyboard path and an accessible
  name — see `.claude/skills/testing/SKILL.md` for a11y test guidance.
