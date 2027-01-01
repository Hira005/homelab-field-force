
import {
  Component,
  AfterViewInit,
  OnDestroy,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import * as L from 'leaflet';
import { interval, Subscription } from 'rxjs';
import { OfficeApiService } from '../../services/office-api.service';

interface TechnicianLocation {
  userId: number;
  fullName: string;
  latitude: number;
  longitude: number;
  recordedAt: string;
  currentJobId: number | null;
  currentJobTitle: string | null;
}

@Component({
  selector: 'app-live-map',
  imports: [],
  templateUrl: './live-map.html',
  styleUrl: './live-map.css'
})
export class LiveMap implements AfterViewInit, OnDestroy {

  private api = inject(OfficeApiService);
  private cdr = inject(ChangeDetectorRef);

  private map!: L.Map;
  private markers!: L.LayerGroup;
  private refreshSubscription?: Subscription;

  technicians: TechnicianLocation[] = [];
  loading = true;
  errorMessage = '';

  ngAfterViewInit(): void {
    this.map = L.map('live-map-container').setView(
      [31.5204, 74.3587],
      11
    );

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap contributors',
      maxZoom: 19
    }).addTo(this.map);

    this.markers = L.layerGroup().addTo(this.map);

    this.loadLocations();

    this.refreshSubscription = interval(15000).subscribe(() => {
      this.loadLocations();
    });

    setTimeout(() => this.map.invalidateSize(), 300);
  }

  loadLocations(): void {
    this.api.getCurrentLocations().subscribe({
      next: (data: TechnicianLocation[]) => {
        this.technicians = Array.isArray(data) ? data : [];
        this.loading = false;
        this.errorMessage = '';

        this.updateMarkers();
        this.cdr.detectChanges();
      },

      error: (error) => {
        this.loading = false;

        this.errorMessage =
          error.status === 401 || error.status === 403
            ? 'You are not authorized to view technician locations.'
            : 'Unable to load technician locations. Check that the backend is running.';

        this.cdr.detectChanges();
      }
    });
  }

  private updateMarkers(): void {
    this.markers.clearLayers();

    const validLocations = this.technicians.filter(
      technician =>
        Number.isFinite(Number(technician.latitude)) &&
        Number.isFinite(Number(technician.longitude)) &&
        Number(technician.latitude) >= -90 &&
        Number(technician.latitude) <= 90 &&
        Number(technician.longitude) >= -180 &&
        Number(technician.longitude) <= 180
    );

    validLocations.forEach(technician => {
      const marker = L.circleMarker(
        [
          Number(technician.latitude),
          Number(technician.longitude)
        ],
        {
          radius: 9,
          color: '#ffffff',
          weight: 2,
          fillColor: '#2563eb',
          fillOpacity: 1
        }
      );

      const name = this.escapeHtml(technician.fullName);
      const job = this.escapeHtml(
        technician.currentJobTitle || 'No active job'
      );

      marker.bindPopup(
        `<strong>${name}</strong><br>${job}`
      );

      marker.addTo(this.markers);
    });

    if (validLocations.length > 0) {
      const bounds = L.latLngBounds(
        validLocations.map(technician => [
          Number(technician.latitude),
          Number(technician.longitude)
        ] as L.LatLngTuple)
      );

      this.map.fitBounds(bounds, {
        padding: [40, 40],
        maxZoom: 15
      });
    }
  }

  private escapeHtml(value: string): string {
    return value.replace(/[&<>"']/g, character => {
      const entities: Record<string, string> = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#39;'
      };

      return entities[character];
    });
  }

  formatTime(value: string): string {
    return new Date(value).toLocaleString();
  }

  ngOnDestroy(): void {
    this.refreshSubscription?.unsubscribe();

    if (this.map) {
      this.map.remove();
    }
  }
}
