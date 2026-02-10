export interface AuditLog {
  id: string;
  userId: string;
  userName: string;
  action: AuditAction;
  entityType: string;
  entityId: string;
  entityName?: string;
  previousValue?: any;
  newValue?: any;
  timestamp: Date;
  ipAddress?: string;
  userAgent?: string;
}

export enum AuditAction {
  Created = 'Created',
  Updated = 'Updated',
  Deleted = 'Deleted',
  Enabled = 'Enabled',
  Disabled = 'Disabled',
  Toggled = 'Toggled'
}

export interface AuditLogFilter {
  entityId?: string;
  userId?: string;
  action?: AuditAction;
  entityType?: string;
  startDate?: Date;
  endDate?: Date;
  page?: number;
  pageSize?: number;
}

export interface AuditLogResponse {
  logs: AuditLog[];
  totalCount: number;
  page: number;
  pageSize: number;
}
