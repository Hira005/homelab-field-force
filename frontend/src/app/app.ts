import { Component } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs';
import { AuthService } from './services/auth.service';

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
  constructor(private router: Router, private authService: AuthService) {
    this.updateTitle();
    this.router.events.pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => this.updateTitle());
  }

  logout(): void {
    this.authService.logout();
    this.router.navigateByUrl('/login');
  }

  private updateTitle(): void {
    const path = this.router.url.split('?')[0].replace('/', '');
    this.isLoginPage = path === 'login' || path === '';
    this.isTechnicianPage = path === 'technician' || path.startsWith('technician/');
    const titles: Record<string, string> = {
      '': 'Sign in', login: 'Sign in', dashboard: 'Dashboard',
      staff: 'Staff', patients: 'Patients', sites: 'Sites',
      jobs: 'Jobs & Visits', schedule: 'Schedule', history: 'Job History', map: 'Live Map'
    };
    this.currentPage = titles[path] ?? 'Dashboard';
  }
}

