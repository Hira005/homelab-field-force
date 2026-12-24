import { Component } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { JobService, Job } from './job.service';

@Component({
  selector: 'app-technician',
  standalone: true,
  imports: [DatePipe, RouterLink],
  templateUrl: './technician.html',
  styleUrl: './technician.css'
})
export class Technician {
  technicianName = 'Technician';
  today = new Date();

  jobs: Job[];

  constructor(private jobService: JobService) {
    this.jobs = this.jobService.getJobs();
  }

  get assignedCount(): number {
    return this.jobs.filter(job => job.status === 'assigned').length;
  }

  get completedCount(): number {
    return this.jobs.filter(job => job.status === 'completed').length;
  }
}