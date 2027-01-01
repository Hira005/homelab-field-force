
import { Component, ChangeDetectorRef } from '@angular/core';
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
  isLoading = true;
  isSaving = false;
  errorMessage = '';
  successMessage = '';
  failReason = '';
  sampleId = '';
  notes = '';
  selectedPhotos: File[] = [];
  reportSubmitted = false;

  private jobId: number;
  private isDrawing = false;
  isSignatureEmpty = true;

  constructor(
    private route: ActivatedRoute,
    private jobService: JobService,
    private cdr: ChangeDetectorRef
  ) {
    this.jobId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadJob();
  }

  loadJob(): void {
    this.isLoading = true;
    this.errorMessage = '';

    if (!Number.isFinite(this.jobId) || this.jobId <= 0) {
      this.isLoading = false;
      this.errorMessage = 'Invalid job ID.';
      return;
    }

    this.jobService.getJobById(this.jobId).subscribe({
      next: (response) => {
        console.log('JOB DETAILS RECEIVED:', response);
        this.job = response;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('JOB DETAILS ERROR:', error);
        this.errorMessage =
          error.error?.title || 'Unable to load job details.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  startJob(): void {
    this.performAction(() => this.jobService.startJob(this.jobId));
  }

  failJob(): void {
    if (!this.failReason.trim()) {
      this.errorMessage = 'Please provide a reason for failing this job.';
      return;
    }

    this.performAction(() =>
      this.jobService.failJob(this.jobId, this.failReason.trim())
    );
  }

  onPhotosSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedPhotos = Array.from(input.files || []);
  }

  startDrawing(event: PointerEvent): void {
    const canvas = event.currentTarget as HTMLCanvasElement;
    const context = canvas.getContext('2d');

    if (!context) return;

    this.isDrawing = true;
    canvas.setPointerCapture(event.pointerId);

    const rect = canvas.getBoundingClientRect();
    const scaleX = canvas.width / rect.width;
    const scaleY = canvas.height / rect.height;

    context.beginPath();
    context.moveTo(
      (event.clientX - rect.left) * scaleX,
      (event.clientY - rect.top) * scaleY
    );
  }

  drawSignature(event: PointerEvent): void {
    if (!this.isDrawing) return;

    const canvas = event.currentTarget as HTMLCanvasElement;
    const context = canvas.getContext('2d');

    if (!context) return;

    const rect = canvas.getBoundingClientRect();
    const scaleX = canvas.width / rect.width;
    const scaleY = canvas.height / rect.height;

    context.lineWidth = 2.5;
    context.lineCap = 'round';
    context.lineJoin = 'round';
    context.strokeStyle = '#172b4d';

    context.lineTo(
      (event.clientX - rect.left) * scaleX,
      (event.clientY - rect.top) * scaleY
    );

    context.stroke();

    this.isSignatureEmpty = false;
  }

  stopDrawing(): void {
    this.isDrawing = false;
  }

  clearSignature(canvas: HTMLCanvasElement): void {
    const context = canvas.getContext('2d');

    if (!context) return;

    context.clearRect(0, 0, canvas.width, canvas.height);
    this.isSignatureEmpty = true;
  }

  submitReport(event: Event, canvas: HTMLCanvasElement): void {
    event.preventDefault();

    if (!this.sampleId.trim() || !this.notes.trim()) {
      this.errorMessage = 'Please enter the sample ID and notes.';
      return;
    }

    if (this.selectedPhotos.length === 0) {
      this.errorMessage = 'Please select at least one job photo.';
      return;
    }

    if (this.isSignatureEmpty) {
      this.errorMessage = 'Please obtain the customer signature.';
      return;
    }

    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    canvas.toBlob((blob) => {
      if (!blob) {
        this.isSaving = false;
        this.errorMessage = 'Unable to process the signature.';
        this.cdr.detectChanges();
        return;
      }

      const signatureFile = new File(
        [blob],
        'customer-signature.png',
        { type: 'image/png' }
      );

      const report = new FormData();

      report.append('sampleId', this.sampleId.trim());
      report.append('notes', this.notes.trim());

      this.selectedPhotos.forEach(photo => {
        report.append('photos', photo);
      });

      report.append('signature', signatureFile);

      this.jobService.submitReport(this.jobId, report).subscribe({
        next: () => {
          this.isSaving = false;
          this.reportSubmitted = true;
          this.successMessage = 'Job report submitted successfully.';
          this.cdr.detectChanges();
        },
        error: (error) => {
          this.isSaving = false;
          this.errorMessage =
            error.error?.title || 'Unable to submit the job report.';
          this.cdr.detectChanges();
        }
      });
    }, 'image/png');
  }

  completeJob(): void {
    if (!this.reportSubmitted) {
      this.errorMessage = 'Please submit the job report first.';
      return;
    }

    this.performAction(() => this.jobService.completeJob(this.jobId));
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
        this.cdr.detectChanges();
      }
    });
  }
}
