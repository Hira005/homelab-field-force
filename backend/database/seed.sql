-- HomeLab Field Force: fake data for development and the demo.
-- Run after schema.sql. All people here are made up.
-- Every user has the password: Password123!   (BCrypt hash below)

USE homelab;

INSERT INTO users (full_name, email, password_hash, role, is_active) VALUES
 ('Admin User',     'admin@homelab.test',   '$2b$11$9B.lOGwGxqz.waBYOFrebuxdgzJtPwwL2l7/qM9aFAq.iRiQC.auu', 'admin',       1),
 ('Planner One',    'planner@homelab.test', '$2b$11$9B.lOGwGxqz.waBYOFrebuxdgzJtPwwL2l7/qM9aFAq.iRiQC.auu', 'planner',     1),
 ('Technician Ali', 'ali@homelab.test',     '$2b$11$9B.lOGwGxqz.waBYOFrebuxdgzJtPwwL2l7/qM9aFAq.iRiQC.auu', 'field_staff',  1),
 ('Technician Sara','sara@homelab.test',    '$2b$11$9B.lOGwGxqz.waBYOFrebuxdgzJtPwwL2l7/qM9aFAq.iRiQC.auu', 'field_staff',  1);

INSERT INTO customers (name, phone, email) VALUES
 ('Patient A', '0300-0000001', NULL),
 ('Patient B', '0300-0000002', NULL),
 ('Patient C', '0300-0000003', NULL),
 ('Patient D', '0300-0000004', NULL);

INSERT INTO sites (customer_id, address, latitude, longitude, contact_name, contact_phone) VALUES
 (1, 'House 1, Street 1, Gulberg, Lahore',    31.520400, 74.358700, 'Patient A', '0300-0000001'),
 (2, 'House 2, Street 5, Model Town, Lahore', 31.484000, 74.325000, 'Patient B', '0300-0000002'),
 (3, 'House 3, Street 9, Johar Town, Lahore', 31.469000, 74.272000, 'Patient C', '0300-0000003'),
 (4, 'House 4, Street 2, DHA Phase 5, Lahore',31.472000, 74.400000, 'Patient D', '0300-0000004');

-- Jobs for today. Patient D's job has nobody assigned yet.
INSERT INTO jobs (title, description, site_id, scheduled_date, window_start, window_end,
                  priority, assigned_to, status, created_by) VALUES
 ('Blood sample collection', 'Fasting sample, call before arriving', 1, CURDATE(), '08:00', '09:00', 'high',   3, 'assigned', 2),
 ('Blood sample collection', 'Routine sample',                       2, CURDATE(), '10:00', '11:00', 'normal', 3, 'assigned', 2),
 ('Blood sample collection', 'Routine sample',                       3, CURDATE(), '12:00', '13:00', 'normal', 4, 'assigned', 2),
 ('Blood sample collection', 'Fasting sample',                       4, CURDATE(), '14:00', '15:00', 'normal', NULL, 'created', 2);

INSERT INTO job_status_history (job_id, old_status, new_status, changed_by, note) VALUES
 (1, NULL,      'created',  2, 'Job created'),
 (1, 'created', 'assigned', 2, 'Assigned to Technician Ali'),
 (2, NULL,      'created',  2, 'Job created'),
 (2, 'created', 'assigned', 2, 'Assigned to Technician Ali'),
 (3, NULL,      'created',  2, 'Job created'),
 (3, 'created', 'assigned', 2, 'Assigned to Technician Sara'),
 (4, NULL,      'created',  2, 'Job created');
