# HomeLab API list (agreed by all 4 people)

This file is the contract between backend and frontend. If you need to change an endpoint name or a JSON field, tell the whole group first, then update this file.

## Rules for every call
- Base path: `/api`. Data is JSON, field names in camelCase, dates as `2026-12-18`, times as `08:00`, timestamps as ISO `2026-12-18T08:30:00Z`.
- Login returns a token. Send it on every other call: `Authorization: Bearer <token>`.
- Roles: **A** = admin, **P** = planner, **F** = field staff. The server checks the role on every call.
- Errors always look like this, so the Angular forms can show each message under the right field:
  ```json
  { "status": 400, "title": "Validation failed", "errors": { "email": ["Email is required"] } }
  ```
  Codes: `400` bad input, `401` not logged in, `403` wrong role, `404` not found, `409` conflict (wrong status move, a duplicate, something that is still in use, or the job was changed by someone else).
- Job status values: `created`, `assigned`, `started`, `completed`, `failed`. Priority values: `low`, `normal`, `high`.

## Hira Riasat: login, users, customers, sites

| Method and path | Who | Body or query | Returns |
|---|---|---|---|
| `POST /api/auth/login` | anyone | `{ "email", "password" }` | `{ "token", "user": { "id", "fullName", "role" } }` |
| `GET /api/auth/me` | any | none | `{ "id", "fullName", "role", "onDuty" }` |
| `GET /api/users?role=field_staff` | A, P | optional `role` | list of `{ id, fullName, email, role, isActive }` |
| `GET /api/users/{id}` | A, P | none | one user |
| `POST /api/users` | A | `{ fullName, email, password, role }` | created user; `409` if the email already exists |
| `PUT /api/users/{id}` | A | `{ fullName, role, isActive }` | updated user |
| `DELETE /api/users/{id}` | A | none | `204`; the user is set to inactive, not removed; an admin cannot deactivate themselves |
| `GET /api/customers` | A, P | optional `search` | list of `{ id, name, phone, email }` |
| `POST /api/customers` | A, P | `{ name, phone, email }` | created customer |
| `PUT /api/customers/{id}` | A, P | same as create | updated customer |
| `DELETE /api/customers/{id}` | A, P | none | `204`; `409` if the customer still has sites or jobs |
| `GET /api/sites?customerId=` | A, P | optional `customerId` | list of `{ id, customerId, address, latitude, longitude, contactName, contactPhone }` |
| `POST /api/sites` | A, P | `{ customerId, address, latitude, longitude, contactName, contactPhone }` | created site |
| `PUT /api/sites/{id}` | A, P | same as create | updated site |
| `DELETE /api/sites/{id}` | A, P | none | `204`; `409` if the site still has jobs |

## Nida Tahir: jobs, status, reports, location, dashboard

A job in every response looks like this:
```json
{
  "id": 1, "title": "Blood sample collection", "description": "Fasting sample",
  "siteId": 1, "siteAddress": "House 1, Street 1, Gulberg, Lahore",
  "latitude": 31.5204, "longitude": 74.3587,
  "contactName": "Patient A", "contactPhone": "0300-0000001",
  "date": "2026-12-18", "windowStart": "08:00", "windowEnd": "09:00",
  "priority": "high", "assignedTo": 3, "assignedToName": "Technician Ali",
  "status": "assigned", "failureReason": null, "version": 1
}
```

| Method and path | Who | Body or query | Returns |
|---|---|---|---|
| `GET /api/jobs?from=&to=&status=&staffId=` | A, P | all optional; `from` and `to` are dates | list of jobs (day and week views) |
| `GET /api/jobs/mine?date=` | F | `date`, default today | my jobs for that day, ordered by `windowStart` |
| `GET /api/jobs/{id}` | A, P; F if it is theirs | none | one job |
| `POST /api/jobs` | A, P | `{ title, description, siteId, date, windowStart, windowEnd, priority, assignedTo? }` | created job; status is `assigned` if `assignedTo` is given, else `created` |
| `PUT /api/jobs/{id}` | A, P | job fields plus `version` | updated job, or `409` if the version is old; only while the status is `created` or `assigned` |
| `DELETE /api/jobs/{id}` | A, P | none | `204`; only while the status is `created` or `assigned` |
| `POST /api/jobs/{id}/assign` | A, P | `{ staffId, version }` | updated job; works from `created` and also from `assigned` (give the job to another technician); `409` if someone else changed it first |
| `POST /api/jobs/{id}/start` | F (own job) | none | job with status `started`; only from `assigned` |
| `POST /api/jobs/{id}/complete` | F (own job) | none | job with status `completed`; only from `started`, and a report must exist |
| `POST /api/jobs/{id}/fail` | F (own job) | `{ reason }` | job with status `failed`; only from `started`, reason required |
| `GET /api/jobs/{id}/history` | A, P | none | list of `{ oldStatus, newStatus, changedBy, changedAt, note }` |
| `POST /api/jobs/{id}/report` | F (own job) | multipart form: `notes`, `sampleId`, `photos` (1 to 5 images, jpg or png, up to 5 MB each), `signature` (image) | `{ id, notes, sampleId, photoUrls: [], signatureUrl }`; only while the job is `started`, and only once (a second try returns `409`); errors come back per field (`photos`, `signature`, `notes`) |
| `GET /api/jobs/{id}/report` | A, P, F (own job) | none | the report, same shape |
| `POST /api/duty` | F | `{ "onDuty": true }` | `{ "onDuty": true }` |
| `POST /api/locations` | F | `{ latitude, longitude, accuracy, recordedAt }` | `204`; `409` if the user is not on duty, and nothing is saved; `recordedAt` is the time the phone took the reading, so late pings keep their real time |
| `GET /api/locations/current` | A, P | none | list of `{ userId, fullName, latitude, longitude, recordedAt, currentJobId, currentJobTitle }`; only technicians who are on duty and were seen in the last 15 minutes |
| `GET /api/dashboard?date=` | A, P | `date`, default today | `{ completedToday, inProgress, overdue, unassigned }` |

Notes for the backend:
- Any wrong status move returns `409` with a clear message, for example "A completed job cannot be started."
- A version clash returns `409` with the message "Someone else changed this job. Reload it and try again." The office website shows this message as it is.
- Every status change also writes a row to `job_status_history`.
- Overdue means the job is not completed or failed and its window has already ended.
- Location pings are deleted after 7 days (setting `Location:RetentionDays`).

## Who uses what
- **Fatima Ahad (office website):** auth, users, customers, sites, jobs, assign, history, dashboard.
- **Amina Batool (phone website and map):** auth, `jobs/mine`, start, complete, fail, report, duty, locations, `locations/current`, dashboard.
