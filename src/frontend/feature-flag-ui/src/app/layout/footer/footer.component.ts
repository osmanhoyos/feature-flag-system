import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  template: `
    <footer class="app-footer">
      <p>&copy; Unosquare Feature Flag System. All rights reserved.</p>
    </footer>
  `,
  styles: [`
    .app-footer {
      padding: 16px;
      text-align: center;
      background-color: #f5f5f5;
      border-top: 1px solid #e0e0e0;
      margin-top: auto;

      p {
        margin: 0;
        color: #666;
        font-size: 14px;
      }
    }
  `]
})
export class FooterComponent {}
