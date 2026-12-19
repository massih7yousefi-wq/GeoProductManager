import { Component, OnInit, inject, signal } from '@angular/core';
import { ContinentService } from '../../core/services/continent.service';
import { CountryService } from '../../core/services/country.service';
import { ProductService } from '../../core/services/product.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  template: `
    <h2 class="text-primary-soft mb-4">Dashboard</h2>
    <div class="row g-4">
      <div class="col-md-4">
        <div class="glass-card text-center">
          <div style="font-size: 2.5rem;">🌐</div>
          <h5 class="text-primary-soft">Continents</h5>
          <p class="fs-1 fw-bold text-primary-soft mb-0">{{ continentCount() }}</p>
        </div>
      </div>
      <div class="col-md-4">
        <div class="glass-card text-center">
          <div style="font-size: 2.5rem;">🏳️</div>
          <h5 class="text-primary-soft">Countries</h5>
          <p class="fs-1 fw-bold text-primary-soft mb-0">{{ countryCount() }}</p>
        </div>
      </div>
      <div class="col-md-4">
        <div class="glass-card text-center">
          <div style="font-size: 2.5rem;">📦</div>
          <h5 class="text-primary-soft">Products</h5>
          <p class="fs-1 fw-bold text-primary-soft mb-0">{{ productCount() }}</p>
        </div>
      </div>
    </div>
  `
})
export class DashboardComponent implements OnInit {
  private continentService = inject(ContinentService);
  private countryService = inject(CountryService);
  private productService = inject(ProductService);

  continentCount = signal(0);
  countryCount = signal(0);
  productCount = signal(0);

  ngOnInit(): void {
    this.continentService.getAll().subscribe({
      next: res => this.continentCount.set(res.data.length),
      error: err => console.error('Continents error:', err)
    });
    this.countryService.getAll().subscribe({
      next: res => this.countryCount.set(res.data.length),
      error: err => console.error('Countries error:', err)
    });
    this.productService.getAll().subscribe({
      next: res => this.productCount.set(res.data.length),
      error: err => console.error('Products error:', err)
    });
  }
}
