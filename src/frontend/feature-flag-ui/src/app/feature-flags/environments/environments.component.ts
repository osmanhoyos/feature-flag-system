import { Component, OnInit } from '@angular/core';
import { EnvironmentService } from '../../core/services/environment.service';

@Component({
  selector: 'app-environments',
  templateUrl: './environments.component.html',
  styleUrls: ['./environments.component.scss']
})
export class EnvironmentsComponent implements OnInit {
  environments: any[] = [];
  loading = true;

  constructor(private envService: EnvironmentService) {}
  
  ngOnInit() {
    this.envService.getAll().subscribe((response: any) => {
      this.environments = response.items || response;
      this.loading = false;
    });
  }
}
