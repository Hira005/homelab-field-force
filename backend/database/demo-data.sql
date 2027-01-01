-- HomeLab: extra demo data for the next 7 days.
-- Run this AFTER schema.sql and seed.sql. It adds jobs dated today and the next 6 days,
-- so the dashboard and the technician's "today's jobs" are never empty on a demo day.
-- Safe to run again: it first removes the jobs it added before (they start with "Demo:").
--
--   mysql -u root < backend/database/demo-data.sql
--
-- Needs the seed users (planner id 2, technicians Ali id 3 and Sara id 4) and sites 1 to 4.

USE homelab;

-- 1. Remove demo rows added by an earlier run (reports first, then history, then jobs).
DELETE p FROM job_report_photos p
  JOIN job_reports r ON r.id = p.report_id
  JOIN jobs j ON j.id = r.job_id
  WHERE j.description LIKE 'Demo:%';
DELETE r FROM job_reports r
  JOIN jobs j ON j.id = r.job_id
  WHERE j.description LIKE 'Demo:%';
DELETE h FROM job_status_history h
  JOIN jobs j ON j.id = h.job_id
  WHERE j.description LIKE 'Demo:%';
DELETE FROM jobs WHERE description LIKE 'Demo:%';

-- 2. Four jobs for each of the next 7 days (today + 6): two for Ali, one for Sara, one not assigned yet.
INSERT INTO jobs (title, description, site_id, scheduled_date, window_start, window_end,
                  priority, assigned_to, status, created_by)
SELECT 'Blood sample collection', CONCAT('Demo: ', t.note), t.site_id,
       CURDATE() + INTERVAL d.n DAY, t.ws, t.we, t.priority, t.assigned_to, t.status, 2
FROM (SELECT 0 AS n UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3
      UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6) d
CROSS JOIN (
  SELECT 1 AS site_id, '08:00' AS ws, '09:00' AS we, 'high' AS priority,
         3 AS assigned_to, 'assigned' AS status, 'fasting sample, call before arriving' AS note
  UNION ALL SELECT 2, '10:00', '11:00', 'normal', 3,    'assigned', 'routine sample'
  UNION ALL SELECT 3, '12:00', '13:00', 'normal', 4,    'assigned', 'routine sample'
  UNION ALL SELECT 4, '14:00', '15:00', 'normal', NULL, 'created',  'fasting sample, not assigned yet'
) t;

-- 3. The history trail for those jobs (created, and assigned where a technician was given).
INSERT INTO job_status_history (job_id, old_status, new_status, changed_by, note)
SELECT id, NULL, 'created', 2, 'Job created'
FROM jobs WHERE description LIKE 'Demo:%';

INSERT INTO job_status_history (job_id, old_status, new_status, changed_by, note)
SELECT j.id, 'created', 'assigned', 2, CONCAT('Assigned to ', u.full_name)
FROM jobs j JOIN users u ON u.id = j.assigned_to
WHERE j.description LIKE 'Demo:%';

-- 4. One failed visit from yesterday, so the job history page has a finished example.
INSERT INTO jobs (title, description, site_id, scheduled_date, window_start, window_end,
                  priority, assigned_to, status, failure_reason, created_by)
VALUES ('Blood sample collection', 'Demo: patient was not at home', 3, CURDATE() - INTERVAL 1 DAY,
        '09:00', '10:00', 'normal', 4, 'failed', 'Patient was not at home', 2);
SET @failed_id = LAST_INSERT_ID();

INSERT INTO job_status_history (job_id, old_status, new_status, changed_by, note) VALUES
 (@failed_id, NULL,       'created',  2, 'Job created'),
 (@failed_id, 'created',  'assigned', 2, 'Assigned to Technician Sara'),
 (@failed_id, 'assigned', 'started',  4, 'Started on site'),
 (@failed_id, 'started',  'failed',   4, 'Patient was not at home');
