
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  email = '';
  password = '';
  showPassword = false;
  message = '';
  isLoading = false;

  constructor(
    private router: Router,
    private authService: AuthService
  ) {}

  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }

  onSubmit(event: Event): void {
    event.preventDefault();

    if (this.isLoading) return;

    const email = this.email.trim();

    if (!email || !this.password.trim()) {
      this.message = 'Please enter both email and password.';
      return;
    }

    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
      this.message = 'Please enter a valid email address.';
      return;
    }

    this.message = '';
    this.isLoading = true;

    this.authService.login({
      email,
      password: this.password
    }).subscribe({
      next: (response) => {
        this.isLoading = false;

        const role = response.user.role;

        if (
          role !== 'field_staff' &&
          role !== 'admin' &&
          role !== 'planner'
        ) {
          this.message = 'This account does not have portal access.';
          return;
        }

        sessionStorage.setItem('token', response.token);
        sessionStorage.setItem('user', JSON.stringify(response.user));

        if (role === 'field_staff') {
          this.router.navigateByUrl('/technician');
        } else {
          this.router.navigateByUrl('/dashboard');
        }
      },

      error: (error) => {
        this.isLoading = false;
        this.message = error.error?.title
          || error.error?.message
          || 'Invalid email or password. Please try again.';
      }
    });
  }
}
