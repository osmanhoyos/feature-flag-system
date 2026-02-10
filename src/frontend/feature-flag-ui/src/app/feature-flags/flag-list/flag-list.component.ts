import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FeatureFlagService } from '../../core/services/feature-flag.service';

@Component({
  selector: 'app-flag-list',
  templateUrl: './flag-list.component.html',
  styleUrls: ['./flag-list.component.scss']
})
export class FlagListComponent implements OnInit {
  flags: any[] = [];
  loading = true;

  constructor(private flagService: FeatureFlagService, private router: Router) {}

  ngOnInit() {
    this.loadFlags();
  }

  loadFlags() {
    this.flagService.getAll().subscribe((response: any) => {
      this.flags = response.items || response;
      this.loading = false;
    });
  }

  createFlag() {
    this.router.navigate(['/flags/new']);
  }

  editFlag(id: string) {
    this.router.navigate(['/flags', id, 'edit']);
  }

  configureFlag(id: string) {
    this.router.navigate(['/flags', id, 'settings']);
  }

  deleteFlag(id: string) {
    if (confirm('Delete this flag?')) {
      this.flagService.delete(id).subscribe(() => this.loadFlags());
    }
  }
}
