import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FeatureFlagService } from '../../core/services/feature-flag.service';
import { EnvironmentService } from '../../core/services/environment.service';
import { FlagSettingsService } from '../../core/services/flag-settings.service';

@Component({
  selector: 'app-flag-settings',
  templateUrl: './flag-settings.component.html',
  styleUrls: ['./flag-settings.component.scss']
})
export class FlagSettingsComponent implements OnInit {
  flagId: string | null = null;
  flag: any = null;
  environments: any[] = [];
  settings: any = {};

  constructor(
    private route: ActivatedRoute,
    private flagService: FeatureFlagService,
    private environmentService: EnvironmentService,
    private flagSettingsService: FlagSettingsService
  ) {}

  ngOnInit() {
    this.flagId = this.route.snapshot.paramMap.get('id');

    if (this.flagId) {
      this.flagService.getById(this.flagId).subscribe((response: any) => this.flag = response.data || response);
      this.environmentService.getAll().subscribe((response: any) => {
        this.environments = response.items || response;
        this.environments.forEach((env: any) => {
          this.settings[env.id] = { isEnabled: false, rolloutPercentage: 0 };
        });
      });
      this.flagSettingsService.getSettingsByFlag(this.flagId).subscribe((settings: any[]) => {
        settings.forEach((s: any) => {
          this.settings[s.environmentId] = s;
        });
      });
    }
  }

  saveSetting(envId: string) {
    if (!this.flagId) {
      return;
    }
    
    const setting = this.settings[envId];
    this.flagSettingsService.createOrUpdateSetting(this.flagId, envId, setting).subscribe();
  }
}
