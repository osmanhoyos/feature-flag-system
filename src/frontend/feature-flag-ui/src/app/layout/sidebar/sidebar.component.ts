import { Component } from '@angular/core';

interface MenuItem {
  label: string;
  icon: string;
  route: string;
}

@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.scss']
})
export class SidebarComponent {
  menuItems: MenuItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/flags/dashboard' },
    { label: 'Feature Flags', icon: 'flag', route: '/flags/list' },
    { label: 'Environments', icon: 'dns', route: '/flags/environments' },
    { label: 'Audit Log', icon: 'history', route: '/flags/audit' }
  ];
}
