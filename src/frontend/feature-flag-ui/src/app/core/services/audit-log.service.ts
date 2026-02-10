import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuditLog, AuditLogFilter, AuditLogResponse, ApiResponse } from '../models';

@Injectable({
  providedIn: 'root'
})
export class AuditLogService {
  private apiUrl = `${environment.apiUrl}/auditlogs`;

  constructor(private http: HttpClient) {}

  getAll(filter?: AuditLogFilter): Observable<AuditLogResponse> {
    let params = new HttpParams();

    if (filter?.entityId) params = params.set('entityId', filter.entityId);
    if (filter?.userId) params = params.set('userId', filter.userId);
    if (filter?.action) params = params.set('action', filter.action);
    if (filter?.entityType) params = params.set('entityType', filter.entityType);
    if (filter?.startDate) params = params.set('startDate', filter.startDate.toISOString());
    if (filter?.endDate) params = params.set('endDate', filter.endDate.toISOString());
    if (filter?.page) params = params.set('page', filter.page.toString());
    if (filter?.pageSize) params = params.set('pageSize', filter.pageSize.toString());

    return this.http.get<AuditLogResponse>(this.apiUrl, { params });
  }

  getById(id: string): Observable<ApiResponse<AuditLog>> {
    return this.http.get<ApiResponse<AuditLog>>(`${this.apiUrl}/${id}`);
  }

  getByEntityId(entityId: string, page?: number, pageSize?: number): Observable<AuditLogResponse> {
    let params = new HttpParams().set('entityId', entityId);
    if (page) params = params.set('page', page.toString());
    if (pageSize) params = params.set('pageSize', pageSize.toString());

    return this.http.get<AuditLogResponse>(this.apiUrl, { params });
  }

  getByUserId(userId: string, page?: number, pageSize?: number): Observable<AuditLogResponse> {
    let params = new HttpParams().set('userId', userId);
    if (page) params = params.set('page', page.toString());
    if (pageSize) params = params.set('pageSize', pageSize.toString());

    return this.http.get<AuditLogResponse>(this.apiUrl, { params });
  }

  export(filter?: AuditLogFilter, format: 'json' | 'csv' = 'json'): Observable<Blob> {
    let params = new HttpParams().set('format', format);

    if (filter?.entityId) params = params.set('entityId', filter.entityId);
    if (filter?.userId) params = params.set('userId', filter.userId);
    if (filter?.action) params = params.set('action', filter.action);
    if (filter?.entityType) params = params.set('entityType', filter.entityType);
    if (filter?.startDate) params = params.set('startDate', filter.startDate.toISOString());
    if (filter?.endDate) params = params.set('endDate', filter.endDate.toISOString());

    return this.http.get(`${this.apiUrl}/export`, { params, responseType: 'blob' });
  }
}
