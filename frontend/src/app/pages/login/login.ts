import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../../services/auth';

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
    private auth: Auth
  ) {}

  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }

  onSubmit(event: Event): void {
    event.preventDefault();

    this.message = '';
    this.isLoading = true;

    this.auth.login({
      email: this.email,
      password: this.password
    }).subscribe({
      next: (response) => {
        this.isLoading = false;

        if (
          response.user.role !== 'field_staff' &&
          response.user.role !== 'admin' &&
          response.user.role !== 'planner'
        ) {
          this.message = 'Your account has an unrecognized role.';
          return;
        }

        sessionStorage.setItem('token', response.token);
        sessionStorage.setItem('user', JSON.stringify(response.user));

        if (response.user.role === 'field_staff') {
          this.router.navigateByUrl('/technician');
        } else {
          this.router.navigateByUrl('/dashboard');
        }
      },

      error: (error) => {
        this.isLoading = false;
        this.message =
          error.error?.title || 'Invalid email or password.';
      }
    });
  }
}