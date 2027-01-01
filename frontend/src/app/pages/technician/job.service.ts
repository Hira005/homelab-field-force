
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Job {
  id: number;
  title: string;
  description: string;
  siteId: number;
  siteAddress: string;
  latitude: number;
  longitude: number;
  contactName: string;
  contactPhone: string;
  date: string;
  windowStart: string;
  windowEnd: string;
  priority: 'low' | 'normal' | 'high';
  assignedTo: number;
  assignedToName: string;
  status: 'created' | 'assigned' | 'started' | 'completed' | 'failed';
  failureReason?: string;
  version: number;
}

@Injectable({
  providedIn: 'root'
})
export class JobService {

  private readonly apiBaseUrl =
    `${window.location.protocol}//${window.location.hostname}:5000/api`;

  private readonly apiUrl = `${this.apiBaseUrl}/jobs`;

  constructor(private http: HttpClient) {}

  getJobs(date: string): Observable<Job[]> {
    return this.http.get<Job[]>(`${this.apiUrl}/mine`, {
      params: { date }
    });
  }

  getJobById(id: number): Observable<Job> {
    return this.http.get<Job>(`${this.apiUrl}/${id}`);
  }

  startJob(id: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/start`, {});
  }

  completeJob(id: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/complete`, {});
  }

  failJob(id: number, reason: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/fail`, {
      reason
    });
  }

  submitReport(id: number, report: FormData): Observable<void> {
    return this.http.post<void>(
      `${this.apiUrl}/${id}/report`,
      report
    );
  }

  updateDuty(onDuty: boolean): Observable<{ onDuty: boolean }> {
    return this.http.post<{ onDuty: boolean }>(
      `${this.apiBaseUrl}/duty`,
      { onDuty }
    );
  }

  sendLocation(
    latitude: number,
    longitude: number,
    accuracy: number
  ): Observable<void> {
    return this.http.post<void>(
      `${this.apiBaseUrl}/locations`,
      {
        latitude,
        longitude,
        accuracy,
        recordedAt: new Date().toISOString()
      }
    );
  }
}
