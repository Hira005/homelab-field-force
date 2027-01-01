
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class OfficeApiService {
  private http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5000/api';

  // STAFF
  getStaff(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/users`);
  }

  createStaff(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/users`, data);
  }

  updateStaff(id: number, data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/users/${id}`, data);
  }

  deleteStaff(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/users/${id}`);
  }

  // PATIENTS / CUSTOMERS
  getCustomers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/customers`);
  }

  createCustomer(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/customers`, data);
  }

  updateCustomer(id: number, data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/customers/${id}`, data);
  }

  deleteCustomer(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/customers/${id}`);
  }

  // SITES
  getSites(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/sites`);
  }

  createSite(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/sites`, data);
  }

  updateSite(id: number, data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/sites/${id}`, data);
  }

  deleteSite(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/sites/${id}`);
  }

  // JOBS / VISITS
  getJobs(filters?: {
    from?: string;
    to?: string;
    status?: string;
    staffId?: number;
  }): Observable<any[]> {
    let params = new HttpParams();

    if (filters?.from) params = params.set('from', filters.from);
    if (filters?.to) params = params.set('to', filters.to);
    if (filters?.status) params = params.set('status', filters.status);
    if (filters?.staffId) params = params.set('staffId', filters.staffId);

    return this.http.get<any[]>(`${this.baseUrl}/jobs`, { params });
  }

  createJob(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/jobs`, data);
  }

  updateJob(id: number, data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/jobs/${id}`, data);
  }

  deleteJob(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/jobs/${id}`);
  }

  assignJob(id: number, staffId: number, version: number): Observable<any> {
    return this.http.post(`${this.baseUrl}/jobs/${id}/assign`, {
      staffId,
      version
    });
  }

  // JOB HISTORY
  getJobHistory(jobId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/jobs/${jobId}/history`);
  }

  // LIVE MAP
  getCurrentLocations(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/locations/current`);
  }
}
