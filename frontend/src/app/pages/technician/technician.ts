
import { Component, ChangeDetectorRef, OnDestroy } from '@angular/core';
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
export class Technician implements OnDestroy {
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

  private locationTimer: ReturnType<typeof setInterval> | null = null;
  private isLocationRequesting = false;

  constructor(
    private jobService: JobService,
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {
    this.loadJobs();
  }

  ngOnDestroy(): void {
    this.stopAutomaticLocationSharing();
  }

  logout(): void {
    this.stopAutomaticLocationSharing();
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

        if (this.onDuty) {
          this.startAutomaticLocationSharing();
        } else {
          this.stopAutomaticLocationSharing();
          this.locationMessage = 'Location sharing stopped.';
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

  startAutomaticLocationSharing(): void {
    this.stopAutomaticLocationSharing();

    this.shareLocation();

    this.locationTimer = setInterval(() => {
      if (this.onDuty) {
        this.shareLocation();
      }
    }, 30000);
  }

  stopAutomaticLocationSharing(): void {
    if (this.locationTimer !== null) {
      clearInterval(this.locationTimer);
      this.locationTimer = null;
    }
  }

  shareLocation(): void {
    if (!navigator.geolocation) {
      this.locationMessage =
        'Location sharing is not supported by your browser.';
      this.cdr.markForCheck();
      return;
    }

    if (!this.onDuty || this.isLocationRequesting) {
      return;
    }

    this.isLocationRequesting = true;
    this.locationMessage = 'Getting your current location...';

    navigator.geolocation.getCurrentPosition(
      (position) => {
        if (!this.onDuty) {
          this.isLocationRequesting = false;
          return;
        }

        const { latitude, longitude, accuracy } = position.coords;

        this.jobService.sendLocation(
          latitude,
          longitude,
          accuracy
        ).subscribe({
          next: () => {
            this.locationMessage = 'Location shared successfully.';
            this.isLocationRequesting = false;
            this.cdr.markForCheck();
          },
          error: () => {
            this.locationMessage = 'Unable to send your location.';
            this.isLocationRequesting = false;
            this.cdr.markForCheck();
          }
        });
      },
      () => {
        this.isLocationRequesting = false;
        this.locationMessage =
          'Location permission denied or unavailable.';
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
