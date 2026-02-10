import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-error-display',
  template: `
    <div class="error-container" *ngIf="error">
      <mat-icon class="error-icon">error_outline</mat-icon>
      <div class="error-content">
        <h3 class="error-title">{{ title || 'Error' }}</h3>
        <p class="error-message">{{ error }}</p>
        <button 
          *ngIf="showRetry" 
          mat-stroked-button 
          color="primary" 
          (click)="onRetry()">
          Try Again
        </button>
      </div>
    </div>
  `,
  styles: [`
    .error-container {
      display: flex;
      align-items: flex-start;
      padding: 16px;
      background-color: #ffebee;
      border-left: 4px solid #f44336;
      border-radius: 4px;
      margin: 16px 0;
    }

    .error-icon {
      color: #f44336;
      margin-right: 16px;
      font-size: 32px;
      width: 32px;
      height: 32px;
    }

    .error-content {
      flex: 1;
    }

    .error-title {
      margin: 0 0 8px 0;
      color: #c62828;
      font-size: 16px;
      font-weight: 500;
    }

    .error-message {
      margin: 0 0 12px 0;
      color: #b71c1c;
    }
  `]
})
export class ErrorDisplayComponent {
  @Input() error?: string;
  @Input() title?: string;
  @Input() showRetry = false;
  @Input() retryCallback?: () => void;

  onRetry(): void {
    if (this.retryCallback) {
      this.retryCallback();
    }
  }
}
