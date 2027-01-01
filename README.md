# HomeLab Field Force

A field-force scheduling and tracking system for a lab that collects blood samples at patients' homes (DI-322 Semester Project 3).

- **Office website** (planner and admin, laptop): manage staff, patients and addresses, create and assign visits, see the day and week, watch technicians on a live map, and see dashboard numbers.
- **Phone website** (technician): see today's visits, start, complete or fail them, and send a report with notes, photos and the patient's signature. Location is sent only while the technician is on duty.
- All patients in the demo data are fake.

![Architecture](docs/architecture.png)

## Tech stack

| Part | Technology |
|---|---|
| Frontend | Angular, Angular Material, Leaflet (map), signature_pad |
| Backend | .NET 8 Web API, Dapper, MySqlConnector, JWT login, BCrypt.Net |
| Database | MySQL 8 |
| API docs | Swagger, served by the API itself |

## Folder structure

```
homelab-field-force/
  backend/
    database/        schema.sql and seed.sql
    HomeLab.Api/     the .NET API (Controllers, Services, Repositories, Middleware)
  frontend/          the Angular app
  docs/              spec, architecture diagram, api-list.md
```

The full list of API calls is in [docs/api-list.md](docs/api-list.md).

## Run it on a clean machine

### 1. Install

- Git
- .NET 8 SDK
- MySQL 8 server
- Node.js (LTS) and the Angular CLI: `npm install -g @angular/cli`

### 2. Get the code

```
git clone https://github.com/Hira005/homelab-field-force.git
cd homelab-field-force
```

### 3. Create the database

1. Create a MySQL user for the project. On Ubuntu, log in with `sudo mysql` and run:
   ```sql
   CREATE USER 'homelab'@'localhost' IDENTIFIED BY 'Homelab@2026!';
   GRANT ALL PRIVILEGES ON *.* TO 'homelab'@'localhost';
   FLUSH PRIVILEGES;
   ```
   Use any password that passes MySQL's password policy (capital letter, small letter, number, symbol, 8+ characters).
2. Create the tables and the fake data. From the repo folder:
   ```
   mysql -u homelab -p < backend/database/schema.sql
   mysql -u homelab -p < backend/database/seed.sql
   mysql -u homelab -p < backend/database/demo-data.sql
   ```
   You can also open both files in MySQL Workbench and run them, `schema.sql` first.

Running `schema.sql` creates the database `homelab` with 8 tables: users, customers, sites, jobs, job_status_history, job_reports, job_report_photos and location_pings.

### 4. Run the API

```
cd backend/HomeLab.Api
cp appsettings.example.json appsettings.json
```

Open `appsettings.json` and change two things:

- `ConnectionStrings:Default`: put your MySQL password after `Password=`.
- `Jwt:Key`: any random text of 32 characters or more.

`appsettings.json` is in `.gitignore`, so your secrets are never committed.

Then start the API:

```
dotnet run
```

It listens on `http://localhost:5000`. Open **http://localhost:5000/swagger** to see and try every endpoint.

### 5. Run the Angular app

> frontend/package.json are npm install, then npm start (or ng serve), then http://localhost:4200.

The Angular app runs on `http://localhost:4200`. The API already allows calls from that address.

## Demo logins

All demo users have the password `Password123!`.

| Role | Email |
|---|---|
| Admin | admin@homelab.test |
| Planner | planner@homelab.test |
| Field staff | ali@homelab.test |
| Field staff | sara@homelab.test |

To try the API in Swagger: call `POST /api/auth/login`, copy the token, click **Authorize**, paste the token, and call any other endpoint.

## Roles

| Role | Can do |
|---|---|
| admin | everything, including creating and switching off users |
| planner | manage customers, sites and jobs; see the map and dashboard |
| field_staff | see their own jobs, change job status, send reports and location |

## Team and contributions

See [docs/contributions.md](docs/contributions.md).

## Troubleshooting

| Problem | Fix |
|---|---|
| `ConnectionStrings:Default is missing` | You haven't copied `appsettings.example.json` to `appsettings.json`. |
| `Jwt:Key is missing or shorter than 32 characters` | Make the key in `appsettings.json` longer. |
| `Access denied for user` | The MySQL user or password in `appsettings.json` is wrong. |
| Unknown database `homelab` | Run `schema.sql` first. |
