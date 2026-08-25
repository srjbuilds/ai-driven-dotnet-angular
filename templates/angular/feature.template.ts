// TEMPLATE — copy into frontend/src/app/features/<feature>/
// See .claude/skills/angular/SKILL.md for the full pattern this is drawn from.

import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface ReplaceWithModel {
  id: string;
}

@Injectable({ providedIn: 'root' })
export class ReplaceWithFeatureService {
  private readonly http = inject(HttpClient);
  private readonly _items = signal<ReplaceWithModel[]>([]);
  readonly items = this._items.asReadonly();
  readonly count = computed(() => this._items().length);

  async load(): Promise<void> {
    const items = await firstValueFrom(this.http.get<ReplaceWithModel[]>('/api/v1/replace-with-resource'));
    this._items.set(items);
  }
}

@Component({
  selector: 'app-replace-with-feature',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (service.items().length === 0) {
      <p>No items yet.</p>
    } @else {
      @for (item of service.items(); track item.id) {
        <div>{{ item.id }}</div>
      }
    }
  `,
})
export class ReplaceWithFeatureComponent {
  readonly service = inject(ReplaceWithFeatureService);
}
