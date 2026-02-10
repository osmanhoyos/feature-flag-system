import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SharedModule } from '../shared/shared.module';
import { FeatureFlagsRoutingModule } from './feature-flags-routing.module';

import { DashboardComponent } from './dashboard/dashboard.component';
import { FlagListComponent } from './flag-list/flag-list.component';
import { FlagFormComponent } from './flag-form/flag-form.component';
import { FlagSettingsComponent } from './flag-settings/flag-settings.component';
import { AuditComponent } from './audit/audit.component';
import { EnvironmentsComponent } from './environments/environments.component';

@NgModule({
  declarations: [
    DashboardComponent,
    FlagListComponent,
    FlagFormComponent,
    FlagSettingsComponent,
    AuditComponent,
    EnvironmentsComponent
  ],
  imports: [
    CommonModule,
    SharedModule,
    FeatureFlagsRoutingModule
  ]
})
export class FeatureFlagsModule {}
