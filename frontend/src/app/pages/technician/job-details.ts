
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { JobService, Job } from './job.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-job-details',
  standalone: true,
  imports: [RouterLink, FormsModule],
  templateUrl: './job-details.html',
  styleUrl: './job-details.css'
})
export class JobDetails {
  job: Job | undefined;

  isLoading = false;
  isSaving = false;

  errorMessage = '';
  successMessage = '';

  failReason = '';
  sampleId = '';
  notes = '';

  selectedPhotos: File[] = [];
  selectedSignature: File | null = null;

  reportSubmitted = false;

  private jobId: number;

  constructor(
    private route: ActivatedRoute,
    private jobService: JobService
  ) {
    this.jobId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadJob();
  }

  loadJob(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.jobService.getJobById(this.jobId).subscribe({
      next: (job) => {
        this.job = job;
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage =
          error.error?.title || 'Unable to load job details.';
        this.isLoading = false;
      }
    });
  }

  startJob(): void {
    this.performAction(
      () => this.jobService.startJob(this.jobId)
    );
  }

  failJob(): void {
    if (!this.failReason.trim()) {
      this.errorMessage = 'Please provide a reason for failing this job.';
      return;
    }

    this.performAction(
      () => this.jobService.failJob(
        this.jobId,
        this.failReason.trim()
      )
    );
  }

  onPhotosSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedPhotos = Array.from(input.files || []);
  }

  onSignatureSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedSignature = input.files?.[0] || null;
  }

  submitReport(event: Event): void {
    event.preventDefault();

    if (!this.sampleId.trim() || !this.notes.trim()) {
      this.errorMessage = 'Please enter the sample ID and notes.';
      return;
    }

    if (this.selectedPhotos.length === 0) {
      this.errorMessage = 'Please select at least one job photo.';
      return;
    }

    if (!this.selectedSignature) {
      this.errorMessage = 'Please select a signature image.';
      return;
    }

    const report = new FormData();

    report.append('sampleId', this.sampleId.trim());
    report.append('notes', this.notes.trim());

    this.selectedPhotos.forEach(photo => {
      report.append('photos', photo);
    });

    report.append('signature', this.selectedSignature);

    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.jobService.submitReport(this.jobId, report).subscribe({
      next: () => {
        this.isSaving = false;
        this.reportSubmitted = true;
        this.successMessage = 'Job report submitted successfully.';
      },
      error: (error) => {
        this.isSaving = false;
        this.errorMessage =
          error.error?.title || 'Unable to submit the job report.';
      }
    });
  }

  completeJob(): void {
    if (!this.reportSubmitted) {
      this.errorMessage = 'Please submit the job report first.';
      return;
    }

    this.performAction(
      () => this.jobService.completeJob(this.jobId)
    );
  }

  private performAction(action: () => Observable<void>): void {
    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    action().subscribe({
      next: () => {
        this.isSaving = false;
        this.successMessage = 'Job status updated successfully.';
        this.failReason = '';
        this.loadJob();
      },
      error: (error) => {
        this.isSaving = false;
        this.errorMessage =
          error.error?.title || 'Unable to update job status.';
      }
    });
  }
}
