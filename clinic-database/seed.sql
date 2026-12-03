-- Run once after schema.sql on a fresh database. Fictional demo data only.
USE clinic_db;
START TRANSACTION;
-- ASP.NET Core Identity PasswordHasher V3; demo password: Admin@123
INSERT INTO users (username,password_hash,full_name,email) VALUES
('admin','AQAAAAIAAYagAAAAEDxH1DZXQa6wxqQOzvRva6udJCyPFUYybtDYTBVSu02714FTga7qp5+0UT2ykqblMQ==','Demo Administrator','admin@example.com');
INSERT INTO doctors (doctor_code,full_name,gender,specialization,phone) VALUES
('DR0001','Demo Doctor One','Male','General Medicine','000000001'),
('DR0002','Demo Doctor Two','Female','Pediatrics','000000002');
INSERT INTO patients (patient_code,full_name,gender,date_of_birth,phone,address) VALUES
('PT0001','Demo Patient One','Female','2000-05-12','000000003','Phnom Penh'),
('PT0002','Demo Patient Two','Male','2010-08-20','000000004','Phnom Penh');
INSERT INTO appointments (patient_id,doctor_id,appointment_date,appointment_time,status,reason,created_by)
SELECT p.id,d.id,CURRENT_DATE + INTERVAL 1 DAY,'09:00:00','Scheduled','General checkup',u.id
FROM patients p CROSS JOIN doctors d CROSS JOIN users u
WHERE p.patient_code='PT0001' AND d.doctor_code='DR0001' AND u.username='admin';
INSERT INTO appointments (patient_id,doctor_id,appointment_date,appointment_time,status,reason,created_by)
SELECT p.id,d.id,CURRENT_DATE - INTERVAL 1 DAY,'10:00:00','Completed','Follow-up',u.id
FROM patients p CROSS JOIN doctors d CROSS JOIN users u
WHERE p.patient_code='PT0002' AND d.doctor_code='DR0002' AND u.username='admin';
COMMIT;
