import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DashboardComponent } from './dashboard/dashboard.component';
import { FlagListComponent } from './flag-list/flag-list.component';
import { FlagFormComponent } from './flag-form/flag-form.component';
import { FlagSettingsComponent } from './flag-settings/flag-settings.component';
import { AuditComponent } from './audit/audit.component';
import { EnvironmentsComponent } from './environments/environments.component';

const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'dashboard', component: DashboardComponent },
  { path: 'list', component: FlagListComponent },
  { path: 'new', component: FlagFormComponent },
  { path: ':id/edit', component: FlagFormComponent },
  { path: ':id/settings', component: FlagSettingsComponent },
  { path: 'audit', component: AuditComponent },
  { path: 'environments', component: EnvironmentsComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class FeatureFlagsRoutingModule {}
