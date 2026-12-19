import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../../core/services/product.service';
import { CountryService } from '../../core/services/country.service';
import { Product } from '../../core/models/product.model';
import { Country } from '../../core/models/country.model';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [FormsModule],
  template: `
    <h2 class="text-primary-soft mb-4">Products</h2>

    <div class="glass-card mb-4">
      <h5 class="text-primary-soft">{{ editingId ? 'Edit Product' : 'New Product' }}</h5>
      <div class="row g-2">
        <div class="col-md-3">
          <input class="form-control" placeholder="Code" [(ngModel)]="form.code" />
        </div>
        <div class="col-md-3">
          <input class="form-control" placeholder="Name" [(ngModel)]="form.name" />
        </div>
        <div class="col-md-3">
          <select class="form-select" [(ngModel)]="form.countryId">
            <option [ngValue]="0" disabled>Select Country</option>
            @for (c of countries(); track c.id) {
              <option [ngValue]="c.id">{{ c.name }}</option>
            }
          </select>
        </div>
        <div class="col-md-3">
          <button class="btn btn-glass-primary w-100" (click)="save()">{{ editingId ? 'Update' : 'Create' }}</button>
        </div>
      </div>
      @if (message()) {
        <div class="alert mt-3 mb-0" [class.alert-success]="success()" [class.alert-danger]="!success()">{{ message() }}</div>
      }
    </div>

    <div class="table-glass">
      <table class="table mb-0">
        <thead>
          <tr><th>Code</th><th>Name</th><th>Country</th><th>Actions</th></tr>
        </thead>
        <tbody>
          @for (p of products(); track p.id) {
            <tr>
              <td>{{ p.code }}</td>
              <td>{{ p.name }}</td>
              <td>{{ p.countryName }}</td>
              <td>
                <button class="btn btn-sm btn-glass me-1" (click)="edit(p)">Edit</button>
                <button class="btn btn-sm btn-glass text-danger" (click)="remove(p)">Delete</button>
              </td>
            </tr>
          } @empty {
            <tr><td colspan="4" class="text-center text-muted py-4">No products yet.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class ProductsComponent implements OnInit {
  private service = inject(ProductService);
  private countryService = inject(CountryService);
  products = signal<Product[]>([]);
  countries = signal<Country[]>([]);
  form = { code: '', name: '', countryId: 0 };
  editingId: number | null = null;
  message = signal('');
  success = signal(true);

  ngOnInit(): void {
    this.load();
    this.countryService.getAll().subscribe(res => this.countries.set(res.data));
  }

  load(): void {
    this.service.getAll().subscribe(res => this.products.set(res.data));
  }

  save(): void {
    if (!this.form.countryId) {
      this.message.set('Please select a country.');
      this.success.set(false);
      return;
    }
    if (this.editingId) {
      this.service.update(this.editingId, this.form).subscribe(res => {
        this.message.set(res.message || 'Updated');
        this.success.set(res.success);
        this.reset();
        this.load();
      });
    } else {
      this.service.create(this.form).subscribe(res => {
        this.message.set(res.message || 'Created');
        this.success.set(res.success);
        this.reset();
        this.load();
      });
    }
  }

  edit(p: Product): void {
    this.editingId = p.id;
    this.form = { code: p.code, name: p.name, countryId: p.countryId };
  }

  remove(p: Product): void {
    if (!confirm(`Delete "${p.name}"?`)) return;
    this.service.delete(p.id).subscribe(res => {
      this.message.set(res.message || '');
      this.success.set(res.success);
      this.load();
    });
  }

  reset(): void {
    this.editingId = null;
    this.form = { code: '', name: '', countryId: 0 };
  }
}
