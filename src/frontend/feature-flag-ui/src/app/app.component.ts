import { Component, OnInit, OnDestroy } from '@angular/core';
import { SignalrService, SignalRNotification } from './core/services/signalr.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit, OnDestroy {
  title = 'Feature Flag System';
  private destroy$ = new Subject<void>();

  constructor(
    private signalrService: SignalrService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.signalrService.startConnection()
      .then(() => {
        console.log('SignalR connected');
        this.setupNotifications();
      })
      .catch(err => {
        console.error('Failed to start SignalR connection', err);
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.signalrService.stopConnection();
  }

  private setupNotifications(): void {
    this.signalrService.notification$
      .pipe(takeUntil(this.destroy$))
      .subscribe((notification: SignalRNotification | null) => {
        if (notification) {
          let message = '';
          
          switch (notification.type) {
            case 'FlagCreated':
              message = `Feature flag created`;
              break;
            case 'FlagUpdated':
              message = `Feature flag settings updated`;
              break;
            case 'FlagDeleted':
              message = `Feature flag deleted`;
              break;
            case 'FlagToggled':
              message = `Feature flag toggled`;
              break;
          }

          if (message) {
            this.snackBar.open(message, 'Close', {
              duration: 4000,
              horizontalPosition: 'right',
              verticalPosition: 'top'
            });
          }
        }
      });
  }
}
