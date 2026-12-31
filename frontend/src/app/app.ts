import { Component } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  currentPage = 'Sign in';
  isLoginPage = false;
  isTechnicianPage = false;
  constructor(private router: Router) {
    this.updateTitle();
    this.router.events.pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => this.updateTitle());
  }

  private updateTitle(): void {
    const path = this.router.url.split('?')[0].replace('/', '');
    this.isLoginPage = path === 'login' || path === '';
    this.isTechnicianPage = path === 'technician' || path.startsWith('technician/');
    const titles: Record<string, string> = {
      '': 'Sign in', login: 'Sign in', dashboard: 'Dashboard',
      staff: 'Staff', patients: 'Patients', sites: 'Sites',
      jobs: 'Jobs & Visits', schedule: 'Schedule', history: 'Job History'
    };
    this.currentPage = titles[path] ?? 'Dashboard';
  }
}
