
import { Component, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { OfficeApiService } from '../../services/office-api.service';

type Field = {
  key: string;
  label: string;
  type?: string;
  required?: boolean;
  options?: string[];
};

type Row = Record<string, any> & { id: number };

@Component({
  selector: 'app-workspace',
  imports: [FormsModule],
  templateUrl: './workspace.html',
  styleUrl: './workspace.css'
})
export class Workspace {
  page = '';
  title = '';
  description = '';
  fields: Field[] = [];
  rows: Row[] = [];
  filtered: Row[] = [];
  query = '';
  filterValue = 'all';
  showForm = false;
  editingId: number | null = null;
  formData: Record<string, any> = {};
  readOnly = false;
  loading = false;
  errorMessage = '';

  private sites: any[] = [];
  private staff: any[] = [];

  private configs: Record<string, {
    title: string;
    description: string;
    fields: Field[];
    readOnly?: boolean;
  }> = {
    staff: {
      title: 'Staff Management',
      description: 'Manage office users, planners and field technicians.',
      fields: [
        { key: 'fullName', label: 'Full name', required: true },
        { key: 'email', label: 'Email address', type: 'email', required: true },
        { key: 'role', label: 'Role', type: 'select', options: ['admin', 'planner', 'field_staff'], required: true },
        { key: 'isActive', label: 'Status', type: 'select', options: ['Active', 'Inactive'] }
      ]
    },
    patients: {
      title: 'Patient Management',
      description: 'Maintain patient contact information.',
      fields: [
        { key: 'name', label: 'Patient name', required: true },
        { key: 'phone', label: 'Phone number' },
        { key: 'email', label: 'Email address', type: 'email' }
      ]
    },
    sites: {
      title: 'Patient Sites',
      description: 'Manage registered home-visit addresses and contact details.',
      fields: [
        { key: 'customerId', label: 'Patient ID', type: 'number', required: true },
        { key: 'address', label: 'Home address', required: true },
        { key: 'contactName', label: 'Site contact name' },
        { key: 'contactPhone', label: 'Site contact phone' },
        { key: 'latitude', label: 'Latitude', type: 'number' },
        { key: 'longitude', label: 'Longitude', type: 'number' }
      ]
    },
    jobs: {
      title: 'Jobs & Visits',
      description: 'Create visits, manage priorities and assign field staff.',
      fields: [
        { key: 'title', label: 'Visit title', required: true },
        { key: 'description', label: 'Description' },
        { key: 'siteId', label: 'Home site', type: 'select', required: true, options: [] },
        { key: 'date', label: 'Visit date', type: 'date', required: true },
        { key: 'windowStart', label: 'Window start', type: 'time', required: true },
        { key: 'windowEnd', label: 'Window end', type: 'time', required: true },
        { key: 'priority', label: 'Priority', type: 'select', options: ['low', 'normal', 'high'] },
        { key: 'assignedTo', label: 'Assign technician', type: 'select', options: [] }
      ]
    },
    schedule: {
      title: 'Visit Schedule',
      description: 'Review planned visits by date and assigned staff.',
      fields: [],
      readOnly: true
    },
    history: {
      title: 'Job History',
      description: 'Review recorded job status changes.',
      fields: [],
      readOnly: true
    }
  };

  constructor(
    route: ActivatedRoute,
    private api: OfficeApiService,
    private cdr: ChangeDetectorRef
  ) {
    route.data.subscribe(data => this.loadPage(data['page'] ?? 'staff'));
  }

  private loadPage(page: string): void {
    this.page = page;
    const config = this.configs[this.page];
    if (!config) return;

    this.title = config.title;
    this.description = config.description;
    this.fields = config.fields.map(field => ({
      ...field,
      options: [...(field.options ?? [])]
    }));

    this.readOnly = !!config.readOnly;
    this.query = '';
    this.filterValue = 'all';
    this.showForm = false;
    this.errorMessage = '';

    if (['staff', 'patients', 'sites'].includes(page)) {
      this.loadApiData();
    } else if (page === 'jobs' || page === 'schedule') {
      this.loadJobs();
    } else if (page === 'history') {
      this.loadHistory();
    }
  }

  private loadApiData(): void {
    this.loading = true;
    this.errorMessage = '';

    const request =
      this.page === 'staff' ? this.api.getStaff() :
      this.page === 'patients' ? this.api.getCustomers() :
      this.api.getSites();

    request.subscribe({
      next: (data: any[]) => {
        this.rows = (data ?? []).map(item => {
          const row: any = {
            ...item,
            id: item.id ?? item.Id
          };

          if (this.page === 'staff') {
            row.isActive = (item.isActive ?? item.IsActive)
              ? 'Active'
              : 'Inactive';
          }

          return row as Row;
        });

        this.loading = false;
        this.applyFilter();
        this.cdr.detectChanges();
      },
      error: error => {
        this.loading = false;
        this.rows = [];
        this.applyFilter();
        this.showApiError(error);
        this.cdr.detectChanges();
      }
    });
  }

  private loadJobs(): void {
    this.loading = true;
    this.errorMessage = '';

    this.api.getJobs().subscribe({
      next: data => {
        const jobs = data ?? [];

        this.rows = jobs.map((job: any) => ({
          ...job,
          id: job.id ?? job.Id,
          assignedTo: job.assignedTo ?? job.AssignedTo,
          assignedToName: job.assignedToName ?? job.AssignedToName,
          siteAddress: job.siteAddress ?? job.SiteAddress,
          date: job.date ?? job.Date,
          windowStart: job.windowStart ?? job.WindowStart,
          windowEnd: job.windowEnd ?? job.WindowEnd,
          status: job.status ?? job.Status,
          version: job.version ?? job.Version
        }));

        this.loading = false;
        this.applyFilter();
        this.cdr.detectChanges();
      },
      error: error => {
        this.loading = false;
        this.rows = [];
        this.applyFilter();
        this.showApiError(error);
        this.cdr.detectChanges();
      }
    });
  }

  private loadHistory(): void {
    this.loading = true;
    this.errorMessage = '';

    this.api.getJobs().subscribe({
      next: jobs => {
        if (!jobs || jobs.length === 0) {
          this.rows = [];
          this.loading = false;
          this.applyFilter();
          this.cdr.detectChanges();
          return;
        }

        const requests = jobs.map((job: any) =>
          this.api.getJobHistory(job.id ?? job.Id).pipe(
            catchError(error => {
              console.error('History fetch error:', error);
              return of([]);
            })
          )
        );

        forkJoin(requests).subscribe({
          next: histories => {
            const result: Row[] = [];

            histories.forEach((entries, index) => {
              const jobId = jobs[index].id ?? jobs[index].Id;

              entries.forEach((entry: any) => {
                result.push({
                  id: result.length + 1,
                  jobId,
                  oldStatus: entry.oldStatus ?? entry.OldStatus ?? '—',
                  newStatus: entry.newStatus ?? entry.NewStatus,
                  changedBy: entry.changedBy ?? entry.ChangedBy,
                  changedAt: this.formatDate(entry.changedAt ?? entry.ChangedAt),
                  note: entry.note ?? entry.Note ?? ''
                });
              });
            });

            this.rows = result;
            this.loading = false;
            this.applyFilter();
            this.cdr.detectChanges();
          },
          error: error => {
            this.loading = false;
            this.showApiError(error);
            this.cdr.detectChanges();
          }
        });
      },
      error: error => {
        this.loading = false;
        this.rows = [];
        this.applyFilter();
        this.showApiError(error);
        this.cdr.detectChanges();
      }
    });
  }

  private formatDate(value: any): string {
    if (!value) return '';
    const date = new Date(value);
    return Number.isNaN(date.getTime())
      ? String(value)
      : date.toLocaleString();
  }

  private showApiError(error: any): void {
    console.error(`${this.page} API error:`, error);
    this.errorMessage =
      'Could not load records. Check the backend connection and your account permissions.';
  }

  get columns(): string[] {
    if (this.page === 'history') {
      return ['jobId', 'oldStatus', 'newStatus', 'changedBy', 'changedAt', 'note'];
    }

    if (this.page === 'schedule' || this.page === 'jobs') {
      return [
        'title',
        'siteAddress',
        'date',
        'windowStart',
        'windowEnd',
        'assignedToName',
        'status'
      ];
    }

    return this.fields.map(field => field.key);
  }

  label(key: string): string {
    const field = this.fields.find(item => item.key === key);

    const labels: Record<string, string> = {
      jobId: 'Job ID',
      oldStatus: 'Previous status',
      newStatus: 'New status',
      changedBy: 'Changed by',
      changedAt: 'Changed at',
      note: 'Note',
      title: 'Visit title',
      date: 'Date',
      windowStart: 'Start',
      windowEnd: 'End',
      assignedToName: 'Assigned staff',
      siteAddress: 'Home site',
      status: 'Status',
      customerId: 'Patient ID',
      siteId: 'Site ID',
      fullName: 'Full name',
      isActive: 'Status'
    };

    return field?.label ?? labels[key] ?? key;
  }

  optionLabel(key: string, value: string): string {
    if (key === 'siteId') {
      const site = this.sites.find(
        item => String(item.id ?? item.Id) === value
      );
      return site ? `${value} - ${site.address ?? site.Address}` : value;
    }

    if (key === 'assignedTo') {
      const person = this.staff.find(
        item => String(item.id ?? item.Id) === value
      );
      return person ? `${person.fullName ?? person.FullName}` : value;
    }

    return value;
  }

  private loadJobFormOptions(): void {
    forkJoin({
      sites: this.api.getSites(),
      staff: this.api.getStaff()
    }).subscribe({
      next: result => {
        this.sites = result.sites ?? [];
        this.staff = (result.staff ?? []).filter((person: any) =>
          (person.role ?? person.Role) === 'field_staff' &&
          (person.isActive ?? person.IsActive) === true
        );

        this.fields = this.fields.map(field => {
          if (field.key === 'siteId') {
            return {
              ...field,
              options: this.sites.map(site => String(site.id ?? site.Id))
            };
          }

          if (field.key === 'assignedTo') {
            return {
              ...field,
              options: ['', ...this.staff.map(person => String(person.id ?? person.Id))]
            };
          }

          return field;
        });

        this.cdr.detectChanges();
      },
      error: error => {
        console.error('Job form options error:', error);
        this.errorMessage = 'Could not load sites or technicians for the job form.';
        this.cdr.detectChanges();
      }
    });
  }

  applyFilter(): void {
    const q = this.query.trim().toLowerCase();

    this.filtered = this.rows.filter(row => {
      const matches = !q || Object.values(row).some(
        value => String(value).toLowerCase().includes(q)
      );

      const status = this.page === 'staff'
        ? row['isActive']
        : row['status'];

      return matches &&
        (this.filterValue === 'all' ||
          String(status).toLowerCase() === this.filterValue.toLowerCase());
    });

    if (this.page === 'schedule') {
      const today = new Date().toISOString().slice(0, 10);
      this.filtered = this.filtered.filter(row => row['date'] === today);
    }
  }

  openAdd(): void {
    this.editingId = null;
    this.fields = this.configs[this.page].fields.map(field => ({
      ...field,
      options: [...(field.options ?? [])]
    }));

    this.formData = {};

    for (const field of this.fields) {
      if (field.key === 'date') {
        this.formData[field.key] = new Date().toISOString().slice(0, 10);
      } else if (field.key === 'priority') {
        this.formData[field.key] = 'normal';
      } else if (field.key === 'status') {
        this.formData[field.key] = 'created';
      } else if (field.key === 'isActive') {
        this.formData[field.key] = 'Active';
      } else {
        this.formData[field.key] = '';
      }
    }

    if (this.page === 'staff') {
      this.fields = [
        ...this.fields,
        {
          key: 'password',
          label: 'Password (minimum 8 characters)',
          type: 'password',
          required: true
        }
      ];
    }

    if (this.page === 'jobs') {
      this.loadJobFormOptions();
    }

    this.showForm = true;
  }

  openEdit(row: Row): void {
    this.editingId = row.id;
    this.fields = this.configs[this.page].fields.map(field => ({
      ...field,
      options: [...(field.options ?? [])]
    }));

    this.formData = { ...row };

    if (this.page === 'staff') {
      this.formData['isActive'] = row['isActive'];
    }

    if (this.page === 'jobs') {
      this.formData['assignedTo'] = row['assignedTo']
        ? String(row['assignedTo'])
        : '';
      this.loadJobFormOptions();
    }

    this.showForm = true;
  }

  save(): void {
    const data = { ...this.formData };

    for (const field of this.fields) {
      if (field.type === 'number' && data[field.key] !== '') {
        data[field.key] = Number(data[field.key]);
      }
    }

    if (['staff', 'patients', 'sites'].includes(this.page)) {
      this.saveApiRecord(data);
    } else if (this.page === 'jobs') {
      this.saveJob(data);
    }
  }

  private saveApiRecord(data: Record<string, any>): void {
    let request: any;

    if (this.page === 'staff') {
      if (this.editingId !== null) {
        request = this.api.updateStaff(this.editingId, {
          fullName: data['fullName'],
          role: data['role'],
          isActive: data['isActive'] === 'Active'
        });
      } else {
        if (!data['password'] || data['password'].length < 8) {
          alert('Password must contain at least 8 characters.');
          return;
        }

        request = this.api.createStaff({
          fullName: data['fullName'],
          email: data['email'],
          password: data['password'],
          role: data['role']
        });
      }
    } else if (this.page === 'patients') {
      const payload = {
        name: data['name'],
        phone: data['phone'] || null,
        email: data['email'] || null
      };

      request = this.editingId !== null
        ? this.api.updateCustomer(this.editingId, payload)
        : this.api.createCustomer(payload);
    } else if (this.page === 'sites') {
      const payload = {
        customerId: data['customerId'],
        address: data['address'],
        latitude: data['latitude'] === '' ? null : data['latitude'],
        longitude: data['longitude'] === '' ? null : data['longitude'],
        contactName: data['contactName'] || null,
        contactPhone: data['contactPhone'] || null
      };

      request = this.editingId !== null
        ? this.api.updateSite(this.editingId, payload)
        : this.api.createSite(payload);
    }

    if (!request) return;

    this.loading = true;

    request.subscribe({
      next: () => {
        this.loading = false;
        this.showForm = false;
        this.fields = this.configs[this.page].fields;
        this.loadApiData();
        this.cdr.detectChanges();
      },
      error: (error: any) => {
        this.loading = false;
        console.error('Save error:', error);
        alert('Could not save this record. Check your account permissions and API response.');
        this.cdr.detectChanges();
      }
    });
  }

  private saveJob(data: Record<string, any>): void {
    const assignedTo = data['assignedTo']
      ? Number(data['assignedTo'])
      : null;

    const payload: any = {
      title: data['title'],
      description: data['description'] || null,
      siteId: Number(data['siteId']),
      date: data['date'],
      windowStart: data['windowStart'],
      windowEnd: data['windowEnd'],
      priority: data['priority'] || 'normal'
    };

    this.loading = true;

    if (this.editingId === null) {
      this.api.createJob(payload).subscribe({
        next: (created: any) => {
          const jobId = created.id ?? created.Id;
          const version = created.version ?? created.Version;

          if (assignedTo) {
            this.api.assignJob(jobId, assignedTo, version).subscribe({
              next: () => this.finishJobSave(),
              error: error => this.jobSaveError(error)
            });
          } else {
            this.finishJobSave();
          }
        },
        error: error => this.jobSaveError(error)
      });

      return;
    }

    const existing = this.rows.find(row => row.id === this.editingId);

    if (!existing) {
      this.loading = false;
      return;
    }

    payload.version = existing['version'];

    this.api.updateJob(this.editingId, payload).subscribe({
      next: (updated: any) => {
        const updatedVersion = updated.version ?? updated.Version;
        const currentStaffId = updated.assignedTo ?? updated.AssignedTo;

        if (assignedTo && assignedTo !== currentStaffId) {
          this.api.assignJob(this.editingId!, assignedTo, updatedVersion).subscribe({
            next: () => this.finishJobSave(),
            error: error => this.jobSaveError(error)
          });
        } else {
          this.finishJobSave();
        }
      },
      error: error => this.jobSaveError(error)
    });
  }

  private finishJobSave(): void {
    this.loading = false;
    this.showForm = false;
    this.loadJobs();
  }

  private jobSaveError(error: any): void {
    this.loading = false;
    console.error('Job save error:', error);
    alert('Could not save the job. It may have changed, or your account may not have permission.');
  }

  remove(row: Row): void {
    if (!confirm('Delete this record?')) return;

    let request: any;

    if (this.page === 'staff') {
      request = this.api.deleteStaff(row.id);
    } else if (this.page === 'patients') {
      request = this.api.deleteCustomer(row.id);
    } else if (this.page === 'sites') {
      request = this.api.deleteSite(row.id);
    } else if (this.page === 'jobs') {
      request = this.api.deleteJob(row.id);
    } else {
      return;
    }

    this.loading = true;

    request.subscribe({
      next: () => {
        this.loading = false;

        if (this.page === 'jobs') {
          this.loadJobs();
        } else {
          this.loadApiData();
        }

        this.cdr.detectChanges();
      },
      error: (error: any) => {
        this.loading = false;
        console.error('Delete error:', error);
        alert('Could not delete this record. Check whether it is still in use or your account permissions.');
        this.cdr.detectChanges();
      }
    });
  }

  toggleActive(row: Row): void {
    const nextStatus = row['isActive'] !== 'Active';

    this.api.updateStaff(row.id, {
      fullName: row['fullName'],
      role: row['role'],
      isActive: nextStatus
    }).subscribe({
      next: () => this.loadApiData(),
      error: error => {
        console.error('Staff status update error:', error);
        alert('Could not update staff status.');
      }
    });
  }
}
