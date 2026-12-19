# Contribution statement: Person 2

**Name:** Nida Tahir (BITF24M540)
**Part:** Jobs and tracking (backend)

## What I built

**Job endpoints** (`/api/jobs`): list with filters, my jobs for a day, get one, create, edit with a version
check, delete, assign with a version check, start, complete, fail, and the status history.

**Reports** (`/api/jobs/{id}/report`): save a visit report with notes, sample id, photos and the customer
signature (type, size and image-header checks, random file names), and read it back.

**Location** (`/api/duty`, `/api/locations`, `/api/locations/current`): duty on and off, pings accepted only
while on duty, the latest position of each on-duty technician, and a background service that deletes old pings.

**Dashboard** (`/api/dashboard`): completed today, in progress, overdue and unassigned, counted in one SQL query.

## Files I wrote

- Controllers: `JobsController`, `ReportsController`, `LocationController`, `DashboardController`
- Services: `JobService`, `ReportService`, `LocationService`, `DashboardService`, `FileStorage`, `PingCleanupService`
- Repositories: `JobRepository`, `ReportRepository`, `LocationRepository`, `DashboardRepository`
- Models and DTOs: `Job`, `JobStatus`, `JobHistoryEntry`, `JobReport`, `LocationCurrent`, `DashboardCounts`,
  `JobDtos`, `ReportDtos`, `LocationDtos`
- Registrations for my classes in `Program.cs`
- Documents: the job status state diagram (`docs/job-status-flow.png`) and my section of the specification

## What I did not build

Login, users, customers and sites (Person 1), the office website (Person 3) and the phone website (Person 4).
I reuse Person 1's `Fail` helper, `AppException`, `ClaimsExtensions` and the database connection factory.