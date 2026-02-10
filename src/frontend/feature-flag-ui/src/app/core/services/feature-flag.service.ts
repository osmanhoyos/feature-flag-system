import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, BehaviorSubject, tap, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  FeatureFlag,
  CreateFeatureFlagRequest,
  UpdateFeatureFlagRequest,
  ToggleFeatureFlagRequest,
  ApiResponse,
  PagedResponse
} from '../models';

@Injectable({
  providedIn: 'root'
})
export class FeatureFlagService {
  private apiUrl = `${environment.apiUrl}/featureflags`;
  private flagsSubject = new BehaviorSubject<FeatureFlag[]>([]);
  public flags$ = this.flagsSubject.asObservable();

  constructor(private http: HttpClient) {}

  getAll(params?: {
    page?: number;
    pageSize?: number;
    search?: string;
    tagId?: string;
    environmentId?: string;
    isEnabled?: boolean;
  }): Observable<PagedResponse<FeatureFlag>> {
    let httpParams = new HttpParams();
    if (params?.page) httpParams = httpParams.set('page', params.page.toString());
    if (params?.pageSize) httpParams = httpParams.set('pageSize', params.pageSize.toString());
    if (params?.search) httpParams = httpParams.set('search', params.search);
    if (params?.tagId) httpParams = httpParams.set('tagId', params.tagId);
    if (params?.environmentId) httpParams = httpParams.set('environmentId', params.environmentId);
    if (params?.isEnabled !== undefined) httpParams = httpParams.set('isEnabled', params.isEnabled.toString());

    return this.http.get<PagedResponse<FeatureFlag>>(this.apiUrl, { params: httpParams }).pipe(
      tap(response => this.flagsSubject.next(response.items))
    );
  }

  getById(id: string): Observable<ApiResponse<FeatureFlag>> {
    return this.http.get<ApiResponse<FeatureFlag>>(`${this.apiUrl}/${id}`);
  }

  getByKey(key: string): Observable<ApiResponse<FeatureFlag>> {
    return this.http.get<ApiResponse<FeatureFlag>>(`${this.apiUrl}/key/${key}`);
  }

  create(request: CreateFeatureFlagRequest): Observable<ApiResponse<FeatureFlag>> {
    return this.http.post<ApiResponse<FeatureFlag>>(this.apiUrl, request);
  }

  update(id: string, request: UpdateFeatureFlagRequest): Observable<ApiResponse<FeatureFlag>> {
    return this.http.put<ApiResponse<FeatureFlag>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: string): Observable<ApiResponse<void>> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${id}`);
  }

  toggle(id: string, request: ToggleFeatureFlagRequest): Observable<ApiResponse<FeatureFlag>> {
    return this.http.post<ApiResponse<FeatureFlag>>(`${this.apiUrl}/${id}/toggle`, request);
  }

  setRolloutPercentage(id: string, environmentId: string, percentage: number): Observable<ApiResponse<FeatureFlag>> {
    return this.http.post<ApiResponse<FeatureFlag>>(`${this.apiUrl}/${id}/rollout`, {
      environmentId,
      percentage
    });
  }

  evaluate(key: string, userId?: string, attributes?: Record<string, any>): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/evaluate`, {
      key,
      userId,
      attributes
    });
  }

  bulkToggle(ids: string[], isEnabled: boolean): Observable<ApiResponse<void>> {
    return this.http.post<ApiResponse<void>>(`${this.apiUrl}/bulk/toggle`, {
      ids,
      isEnabled
    });
  }

  export(format: 'json' | 'csv'): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/export?format=${format}`, {
      responseType: 'blob'
    });
  }

  import(file: File): Observable<ApiResponse<{ imported: number; failed: number }>> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<ApiResponse<{ imported: number; failed: number }>>(`${this.apiUrl}/import`, formData);
  }

  getTags(): Observable<any[]> {
    return this.http.get<any>(`${environment.apiUrl}/tags`).pipe(
      tap(response => {
        if (response && response.items) {
          return response.items;
        }
        return [];
      }),
      map((response: any) => {
        if (response && Array.isArray(response.items)) {
          return response.items;
        }
        return [];
      })
    );
  }
}
