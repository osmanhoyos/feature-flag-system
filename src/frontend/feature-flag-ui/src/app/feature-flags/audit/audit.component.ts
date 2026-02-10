import { Component, OnInit } from '@angular/core';
import { AuditLogService } from '../../core/services/audit-log.service';

@Component({
  selector: 'app-audit',
  templateUrl: './audit.component.html',
  styleUrls: ['./audit.component.scss']
})
export class AuditComponent implements OnInit {
  logs: any[] = [];
  loading = true;

  constructor(private auditService: AuditLogService) {}
  
  ngOnInit() {
    this.auditService.getAll().subscribe((response: any) => {
      this.logs = response.items || response;
      this.loading = false;
    });
  }
}
