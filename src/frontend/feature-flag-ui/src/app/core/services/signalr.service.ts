import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject, Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface SignalRNotification {
  type: 'FlagUpdated' | 'FlagCreated' | 'FlagDeleted' | 'FlagToggled';
  data: any;
  timestamp: Date;
}

@Injectable({
  providedIn: 'root'
})
export class SignalrService {
  private hubConnection: signalR.HubConnection | null = null;
  private connectionStatusSubject = new BehaviorSubject<boolean>(false);
  private notificationSubject = new BehaviorSubject<SignalRNotification | null>(null);

  public connectionStatus$ = this.connectionStatusSubject.asObservable();
  public notification$ = this.notificationSubject.asObservable();

  constructor() {}

  startConnection(): Promise<void> {
    if (this.hubConnection?.state === signalR.HubConnectionState.Connected) {
      return Promise.resolve();
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(environment.signalrUrl, {
        skipNegotiation: true,
        transport: signalR.HttpTransportType.WebSockets
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .configureLogging(environment.enableDebugLog ? signalR.LogLevel.Information : signalR.LogLevel.Warning)
      .build();

    this.setupEventHandlers();

    return this.hubConnection
      .start()
      .then(() => {
        console.log('SignalR Connected');
        this.connectionStatusSubject.next(true);
      })
      .catch(err => {
        console.error('SignalR Connection Error: ', err);
        this.connectionStatusSubject.next(false);
        throw err;
      });
  }

  stopConnection(): Promise<void> {
    if (!this.hubConnection) {
      return Promise.resolve();
    }

    return this.hubConnection
      .stop()
      .then(() => {
        console.log('SignalR Disconnected');
        this.connectionStatusSubject.next(false);
      });
  }

  private setupEventHandlers(): void {
    if (!this.hubConnection) return;

    // Backend events
    this.hubConnection.on('FlagChanged', (flagKey: string, isEnabled: boolean) => {
      this.notificationSubject.next({
        type: 'FlagToggled',
        data: { key: flagKey, isEnabled },
        timestamp: new Date()
      });
    });

    this.hubConnection.on('FlagCreated', (flagKey: string) => {
      this.notificationSubject.next({
        type: 'FlagCreated',
        data: { key: flagKey },
        timestamp: new Date()
      });
    });

    this.hubConnection.on('FlagDeleted', (flagKey: string) => {
      this.notificationSubject.next({
        type: 'FlagDeleted',
        data: { key: flagKey },
        timestamp: new Date()
      });
    });

    this.hubConnection.on('FlagSettingChanged', (data: any) => {
      this.notificationSubject.next({
        type: 'FlagUpdated',
        data,
        timestamp: new Date()
      });
    });

    // Legacy events (keep for compatibility)
    this.hubConnection.on('FeatureFlagUpdated', (data: any) => {
      this.notificationSubject.next({
        type: 'FlagUpdated',
        data,
        timestamp: new Date()
      });
    });

    this.hubConnection.on('FeatureFlagCreated', (data: any) => {
      this.notificationSubject.next({
        type: 'FlagCreated',
        data,
        timestamp: new Date()
      });
    });

    this.hubConnection.on('FeatureFlagDeleted', (data: any) => {
      this.notificationSubject.next({
        type: 'FlagDeleted',
        data,
        timestamp: new Date()
      });
    });

    this.hubConnection.on('FeatureFlagToggled', (data: any) => {
      this.notificationSubject.next({
        type: 'FlagToggled',
        data,
        timestamp: new Date()
      });
    });

    this.hubConnection.onreconnecting((error) => {
      console.warn('SignalR Reconnecting...', error);
      this.connectionStatusSubject.next(false);
    });

    this.hubConnection.onreconnected((connectionId) => {
      console.log('SignalR Reconnected', connectionId);
      this.connectionStatusSubject.next(true);
    });

    this.hubConnection.onclose((error) => {
      console.error('SignalR Connection Closed', error);
      this.connectionStatusSubject.next(false);
    });
  }

  subscribeToFeatureFlag(flagId: string): Promise<void> {
    if (!this.hubConnection || this.hubConnection.state !== signalR.HubConnectionState.Connected) {
      return Promise.reject('Not connected');
    }

    return this.hubConnection.invoke('SubscribeToFeatureFlag', flagId);
  }

  unsubscribeFromFeatureFlag(flagId: string): Promise<void> {
    if (!this.hubConnection || this.hubConnection.state !== signalR.HubConnectionState.Connected) {
      return Promise.reject('Not connected');
    }

    return this.hubConnection.invoke('UnsubscribeFromFeatureFlag', flagId);
  }

  subscribeToEnvironment(environmentId: string): Promise<void> {
    if (!this.hubConnection || this.hubConnection.state !== signalR.HubConnectionState.Connected) {
      return Promise.reject('Not connected');
    }

    return this.hubConnection.invoke('SubscribeToEnvironment', environmentId);
  }
}
