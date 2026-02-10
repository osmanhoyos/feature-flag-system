import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface FlagEnvironmentSetting {
  id: string;
  featureFlagId: string;
  environmentId: string;
  environmentName?: string;
  environmentKey?: string;
  isEnabled: boolean;
  rolloutPercentage: number;
  targetedUserIds?: string[];
  targetedEmails?: string[];
  createdAt?: string;
  updatedAt?: string;
}

export interface CreateOrUpdateSettingRequest {
  isEnabled: boolean;
  rolloutPercentage: number;
  targetedUserIds?: string[];
  targetedEmails?: string[];
}

@Injectable({
  providedIn: 'root'
})
export class FlagSettingsService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getSettingsByFlag(flagId: string): Observable<FlagEnvironmentSetting[]> {
    return this.http.get<FlagEnvironmentSetting[]>(`${this.apiUrl}/flags/${flagId}/environments`);
  }

  createOrUpdateSetting(
    flagId: string,
    environmentId: string,
    request: CreateOrUpdateSettingRequest
  ): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(
      `${this.apiUrl}/flags/${flagId}/environments/${environmentId}/settings`,
      request
    );
  }

  deleteSetting(flagId: string, environmentId: string): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/flags/${flagId}/environments/${environmentId}/settings`
    );
  }
}
