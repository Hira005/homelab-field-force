-- HomeLab Field Force: MySQL schema
-- Run this file once to create the database and all 7 tables.
-- Works with MySQL 8.

CREATE DATABASE IF NOT EXISTS homelab
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE homelab;

-- 1. User: office staff and field staff. Role decides what the API allows.
CREATE TABLE users (
  id            INT AUTO_INCREMENT PRIMARY KEY,
  full_name     VARCHAR(100) NOT NULL,
  email         VARCHAR(150) NOT NULL UNIQUE,
  password_hash VARCHAR(100) NOT NULL,
  role          ENUM('planner', 'field_staff', 'admin') NOT NULL,
  is_active     TINYINT(1) NOT NULL DEFAULT 1,
  on_duty       TINYINT(1) NOT NULL DEFAULT 0,   -- location is accepted only when 1
  created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 2. Customer: the patient or family
CREATE TABLE customers (
  id         INT AUTO_INCREMENT PRIMARY KEY,
  name       VARCHAR(100) NOT NULL,
  phone      VARCHAR(30),
  email      VARCHAR(150),
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 3. Site: a home address that belongs to a customer
CREATE TABLE sites (
  id            INT AUTO_INCREMENT PRIMARY KEY,
  customer_id   INT NOT NULL,
  address       VARCHAR(255) NOT NULL,
  latitude      DECIMAL(9,6) NOT NULL,
  longitude     DECIMAL(9,6) NOT NULL,
  contact_name  VARCHAR(100),
  contact_phone VARCHAR(30),
  FOREIGN KEY (customer_id) REFERENCES customers(id)
);

-- 4. Job: one home visit, one technician, one date.
-- version is for "two planners, one job": an update must send the version
-- it read, and the API refuses the save if the number has changed.
CREATE TABLE jobs (
  id             INT AUTO_INCREMENT PRIMARY KEY,
  title          VARCHAR(150) NOT NULL,
  description    TEXT,
  site_id        INT NOT NULL,
  scheduled_date DATE NOT NULL,
  window_start   TIME NOT NULL,
  window_end     TIME NOT NULL,
  priority       ENUM('low', 'normal', 'high') NOT NULL DEFAULT 'normal',
  assigned_to    INT NULL,
  status         ENUM('created', 'assigned', 'started', 'completed', 'failed')
                 NOT NULL DEFAULT 'created',
  failure_reason VARCHAR(255) NULL,
  version        INT NOT NULL DEFAULT 1,
  created_by     INT NOT NULL,
  created_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  FOREIGN KEY (site_id)     REFERENCES sites(id),
  FOREIGN KEY (assigned_to) REFERENCES users(id),
  FOREIGN KEY (created_by)  REFERENCES users(id),
  INDEX idx_jobs_staff_date (assigned_to, scheduled_date),
  INDEX idx_jobs_date_status (scheduled_date, status)
);

-- 5. JobStatusHistory: every status change, never overwritten
CREATE TABLE job_status_history (
  id         INT AUTO_INCREMENT PRIMARY KEY,
  job_id     INT NOT NULL,
  old_status ENUM('created', 'assigned', 'started', 'completed', 'failed') NULL,
  new_status ENUM('created', 'assigned', 'started', 'completed', 'failed') NOT NULL,
  changed_by INT NOT NULL,
  changed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  note       VARCHAR(255),
  FOREIGN KEY (job_id)     REFERENCES jobs(id),
  FOREIGN KEY (changed_by) REFERENCES users(id),
  INDEX idx_history_job (job_id, changed_at)
);

-- 6. JobReport: notes and signature. Photos are in job_report_photos
-- because a report can have more than one photo.
CREATE TABLE job_reports (
  id             INT AUTO_INCREMENT PRIMARY KEY,
  job_id         INT NOT NULL UNIQUE,
  notes          TEXT,
  sample_id      VARCHAR(50),
  signature_path VARCHAR(255) NOT NULL,
  created_by     INT NOT NULL,
  created_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (job_id)     REFERENCES jobs(id),
  FOREIGN KEY (created_by) REFERENCES users(id)
);

CREATE TABLE job_report_photos (
  id         INT AUTO_INCREMENT PRIMARY KEY,
  report_id  INT NOT NULL,
  file_path  VARCHAR(255) NOT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (report_id) REFERENCES job_reports(id)
);

-- 7. LocationPing: saved only while the staff member is on duty
CREATE TABLE location_pings (
  id          BIGINT AUTO_INCREMENT PRIMARY KEY,
  user_id     INT NOT NULL,
  latitude    DECIMAL(9,6) NOT NULL,
  longitude   DECIMAL(9,6) NOT NULL,
  accuracy_m  FLOAT NULL,
  recorded_at DATETIME NOT NULL,
  FOREIGN KEY (user_id) REFERENCES users(id),
  INDEX idx_pings_user_time (user_id, recorded_at)
);
