
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { DashboardService } from '../../services/dashboard.service';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {
  private api = inject(DashboardService);
  private cdr = inject(ChangeDetectorRef);

  today = new Date().toLocaleDateString('en', {
    weekday: 'long',
    month: 'long',
    day: 'numeric'
  });

  metrics: any[] = [
    { label: 'Total Patients', value: '0', note: 'Registered customers', icon: '♡' },
    { label: 'Active Staff', value: '0', note: 'Office and field team', icon: '♙' },
    { label: "Today's Visits", value: '0', note: 'Scheduled home visits', icon: '¤' },
    { label: 'Unassigned Visits', value: '0', note: 'Require staff assignment', icon: '◷' }
  ];

  visits: any[] = [];
  loading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadDashboard();
  }

  private loadDashboard(): void {
    const now = new Date();
    const date = [
      now.getFullYear(),
      String(now.getMonth() + 1).padStart(2, '0'),
      String(now.getDate()).padStart(2, '0')
    ].join('-');

    forkJoin({
      dashboard: this.api.getDashboard(date),
      jobs: this.api.getJobs(date),
      customers: this.api.getCustomers(),
      staff: this.api.getStaff()
    }).subscribe({
      next: (data) => {
        const jobs = data.jobs || [];
        const customers = data.customers || [];
        const staff = data.staff || [];

        this.metrics = [
          {
            label: 'Total Patients',
            value: String(customers.length),
            note: 'Registered customers',
            icon: '♡'
          },
          {
            label: 'Active Staff',
            value: String(staff.filter((person: any) => person.isActive === true).length),
            note: 'Office and field team',
            icon: '♙'
          },
          {
            label: "Today's Visits",
            value: String(jobs.length),
            note: `${data.dashboard.completedToday ?? 0} completed today`,
            icon: '¤'
          },
          {
            label: 'Unassigned Visits',
            value: String(data.dashboard.unassigned ?? 0),
            note: 'Require staff assignment',
            icon: '◷'
          }
        ];

        this.visits = jobs.map((job: any) => ({
          patient: job.title,
          address: job.siteAddress,
          time: `${job.windowStart} – ${job.windowEnd}`,
          staff: job.assignedToName || 'Unassigned',
          status: job.status
        }));

        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage = 'Could not load dashboard data. Please check the API connection.';
        this.loading = false;
        this.cdr.detectChanges();
        console.error('Dashboard API error:', error);
      }
    });
  }
}
