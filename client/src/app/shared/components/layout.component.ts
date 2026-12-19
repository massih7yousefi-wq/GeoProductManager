import { Component } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <div class="d-flex" style="min-height: 100vh;">
      <nav class="sidebar-glass p-3" style="width: 250px;">
        <h4 class="mb-4 text-primary-soft fw-bold">🌍 GeoProduct</h4>
        <ul class="nav flex-column">
          <li class="nav-item"><a class="nav-link" routerLink="/dashboard" routerLinkActive="active">📊 Dashboard</a></li>
          <li class="nav-item"><a class="nav-link" routerLink="/continents" routerLinkActive="active">🌐 Continents</a></li>
          <li class="nav-item"><a class="nav-link" routerLink="/countries" routerLinkActive="active">🏳️ Countries</a></li>
          <li class="nav-item"><a class="nav-link" routerLink="/products" routerLinkActive="active">📦 Products</a></li>
          <li class="nav-item"><a class="nav-link" routerLink="/hierarchy" routerLinkActive="active">🌳 Hierarchy</a></li>
        </ul>
      </nav>
      <div class="flex-grow-1">
        <header class="glass m-3 p-3">
          <h5 class="mb-0 text-primary-soft">GeoProduct Manager</h5>
        </header>
        <main class="p-4">
          <router-outlet />
        </main>
      </div>
    </div>
  `
})
export class LayoutComponent {}
