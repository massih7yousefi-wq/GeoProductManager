import { Component, OnInit, inject, signal } from '@angular/core';
import { HierarchyService } from '../../core/services/hierarchy.service';
import { Hierarchy } from '../../core/models/hierarchy.model';

@Component({
  selector: 'app-hierarchy',
  standalone: true,
  template: `
    <h2 class="text-primary-soft mb-4">Hierarchy</h2>

    @for (continent of hierarchy(); track continent.id) {
      <div class="glass-card mb-3">
        <div class="hierarchy-node fw-bold" (click)="toggleContinent(continent.id)">
          🌐 {{ continent.name }} ({{ continent.code }})
        </div>
        @if (expandedContinents().has(continent.id)) {
          <div class="ms-4 mt-2">
            @for (country of continent.countries; track country.id) {
              <div class="hierarchy-node" (click)="toggleCountry(country.id)">
                🏳️ {{ country.name }} ({{ country.code }})
              </div>
              @if (expandedCountries().has(country.id)) {
                <div class="ms-4 mt-1">
                  @for (product of country.products; track product.id) {
                    <div class="hierarchy-node">📦 {{ product.name }} ({{ product.code }})</div>
                  } @empty {
                    <div class="text-muted ms-3 mb-2">No products</div>
                  }
                </div>
              }
            } @empty {
              <div class="text-muted ms-3">No countries</div>
            }
          </div>
        }
      </div>
    } @empty {
      <div class="glass-card text-center text-muted">No data yet.</div>
    }
  `
})
export class HierarchyComponent implements OnInit {
  private service = inject(HierarchyService);
  hierarchy = signal<Hierarchy[]>([]);
  expandedContinents = signal(new Set<number>());
  expandedCountries = signal(new Set<number>());

  ngOnInit(): void {
    this.service.getHierarchy().subscribe(res => this.hierarchy.set(res.data));
  }

  toggleContinent(id: number): void {
    const set = new Set(this.expandedContinents());
    if (set.has(id)) set.delete(id);
    else set.add(id);
    this.expandedContinents.set(set);
  }

  toggleCountry(id: number): void {
    const set = new Set(this.expandedCountries());
    if (set.has(id)) set.delete(id);
    else set.add(id);
    this.expandedCountries.set(set);
  }
}
