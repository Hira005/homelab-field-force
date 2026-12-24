import { Injectable } from '@angular/core';

export interface Job {
  id: number;
  title: string;
  description: string;
  siteAddress: string;
  contactName: string;
  contactPhone: string;
  date: string;
  windowStart: string;
  windowEnd: string;
  priority: 'low' | 'normal' | 'high';
  status: 'created' | 'assigned' | 'started' | 'completed' | 'failed';
}

@Injectable({
  providedIn: 'root'
})
export class JobService {

  // Temporary demo data. This will later come from GET /api/jobs/mine.
  private jobs: Job[] = [
    {
      id: 1,
      title: 'Blood Sample Collection',
      description: 'Collect the required blood sample from the assigned site.',
      siteAddress: 'Johar Town, Lahore',
      contactName: 'Contact A',
      contactPhone: '03000000001',
      date: '2026-12-24',
      windowStart: '09:00',
      windowEnd: '10:00',
      priority: 'high',
      status: 'assigned'
    },
    {
      id: 2,
      title: 'Sample Pickup',
      description: 'Pick up the prepared sample from the assigned site.',
      siteAddress: 'Model Town, Lahore',
      contactName: 'Contact B',
      contactPhone: '03000000002',
      date: '2026-12-24',
      windowStart: '11:30',
      windowEnd: '12:30',
      priority: 'normal',
      status: 'assigned'
    },
    {
      id: 3,
      title: 'Lab Report Delivery',
      description: 'Deliver the prepared lab report to the assigned contact.',
      siteAddress: 'Garden Town, Lahore',
      contactName: 'Contact C',
      contactPhone: '03000000003',
      date: '2026-12-24',
      windowStart: '14:00',
      windowEnd: '15:00',
      priority: 'low',
      status: 'assigned'
    }
  ];

  getJobs(): Job[] {
    return this.jobs;
  }

  getJobById(id: number): Job | undefined {
    return this.jobs.find(job => job.id === id);
  }
}