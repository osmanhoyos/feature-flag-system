import { Component } from '@angular/core';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent {
  onMenuToggle(): void {
    // Emit event to toggle sidebar
  }

  onLogout(): void {
    localStorage.removeItem('auth_token');
    // Navigate to login
  }
}
