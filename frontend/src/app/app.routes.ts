import { Routes } from '@angular/router';
import { HomeComponent } from './features/home/home.component';
import { PropertyDetailsComponent } from './features/property-details/property-details.component';
import { SearchResultsComponent } from './features/search-results/search-results.component';
import { OwnerDashboardComponent } from './features/owner-dashboard/owner-dashboard.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'search', component: SearchResultsComponent },
  { path: 'property/:id', component: PropertyDetailsComponent },
  { path: 'owner-dashboard', component: OwnerDashboardComponent },
  { path: '**', redirectTo: '' }
];
