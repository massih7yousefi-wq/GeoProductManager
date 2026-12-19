import { Routes } from '@angular/router';
import { LayoutComponent } from './shared/components/layout.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { ContinentsComponent } from './features/continents/continents.component';
import { CountriesComponent } from './features/countries/countries.component';
import { ProductsComponent } from './features/products/products.component';
import { HierarchyComponent } from './features/hierarchy/hierarchy.component';

export const routes: Routes = [
  {
    path: '',
    component: LayoutComponent,
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: DashboardComponent },
      { path: 'continents', component: ContinentsComponent },
      { path: 'countries', component: CountriesComponent },
      { path: 'products', component: ProductsComponent },
      { path: 'hierarchy', component: HierarchyComponent },
    ]
  }
];
