import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface DashboardCounts {
  completedToday: number;
  inProgress: number;
  overdue: number;
  unassigned: number;
}

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5000/api';

  getDashboard(date?: string): Observable<DashboardCounts> {
    let params = new HttpParams();

    if (date) {
      params = params.set('date', date);
    }

    return this.http.get<DashboardCounts>(
      `${this.baseUrl}/dashboard`,
      { params }
    );
  }

  getJobs(date: string): Observable<any[]> {
    const params = new HttpParams()
      .set('from', date)
      .set('to', date);

    return this.http.get<any[]>(`${this.baseUrl}/jobs`, { params });
  }

  getCustomers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/customers`);
  }

  getStaff(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/users`);
  }
}
