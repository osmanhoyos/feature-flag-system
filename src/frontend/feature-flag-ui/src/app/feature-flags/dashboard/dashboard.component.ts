import { Component, OnInit } from '@angular/core';
import { FeatureFlagService } from '../../core/services/feature-flag.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  totalFlags = 0;
  activeFlags = 0;
  loading = true;

  constructor(private flagService: FeatureFlagService) {}

  ngOnInit() {
    this.flagService.getAll().subscribe((response: any) => {
      const flags = response.items || response;
      this.totalFlags = flags.length;
      this.activeFlags = flags.filter((f: any) => f.isActive).length;
      this.loading = false;
    });
  }
}
