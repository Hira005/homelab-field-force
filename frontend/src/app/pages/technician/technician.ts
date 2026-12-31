
import { Component, ChangeDetectorRef } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { JobService, Job } from './job.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-technician',
  standalone: true,
  imports: [DatePipe, RouterLink],
  templateUrl: './technician.html',
  styleUrl: './technician.css'
})
export class Technician {
  technicianName = JSON.parse(
  sessionStorage.getItem('user') || '{}'
).fullName || 'Technician';

  onDuty = false;
  isDutyLoading = false;

  today = new Date();

  jobs: Job[] = [];
  isLoading = false;
  errorMessage = '';

  locationMessage = '';

  constructor(
  private jobService: JobService,
  private authService: AuthService,
  private router: Router,
  private cdr: ChangeDetectorRef
) {
  this.loadJobs();
}
logout(): void {
  this.authService.logout();
  this.router.navigateByUrl('/login');
}

  toggleDuty(): void {
    this.isDutyLoading = true;
    this.errorMessage = '';

    this.jobService.updateDuty(!this.onDuty).subscribe({
      next: (response) => {
        this.onDuty = response.onDuty;
        this.isDutyLoading = false;

        if (!this.onDuty) {
          this.locationMessage = '';
        }

        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Unable to update duty status.';
        this.isDutyLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  shareLocation(): void {
    if (!navigator.geolocation) {
      this.locationMessage =
        'Location sharing is not supported by your browser.';
      return;
    }

    if (!this.onDuty) {
      this.locationMessage =
        'Please turn on duty before sharing your location.';
      return;
    }

    this.locationMessage = 'Requesting location permission...';

    navigator.geolocation.getCurrentPosition(
      (position) => {
        const { latitude, longitude, accuracy } = position.coords;

        this.jobService.sendLocation(
          latitude,
          longitude,
          accuracy
        ).subscribe({
          next: () => {
            this.locationMessage = 'Location shared successfully.';
            this.cdr.markForCheck();
          },
          error: () => {
            this.locationMessage = 'Unable to send your location.';
            this.cdr.markForCheck();
          }
        });
      },
      () => {
        this.locationMessage =
          'Location permission was denied or unavailable.';
        this.cdr.markForCheck();
      }
    );
  }

  loadJobs(): void {
    this.isLoading = true;
    this.errorMessage = '';

    const date = [
      this.today.getFullYear(),
      String(this.today.getMonth() + 1).padStart(2, '0'),
      String(this.today.getDate()).padStart(2, '0')
    ].join('-');

    this.jobService.getJobs(date).subscribe({
      next: (jobs) => {
        this.jobs = jobs;
        this.isLoading = false;

        console.log('JOBS RECEIVED:', this.jobs);
        console.log('JOBS COUNT:', this.jobs.length);

        this.cdr.markForCheck();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.title ||
          'Unable to load your jobs. Please try again.';

        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  get assignedCount(): number {
    return this.jobs.filter(
      job => job.status === 'assigned'
    ).length;
  }

  get completedCount(): number {
    return this.jobs.filter(
      job => job.status === 'completed'
    ).length;
  }
}
