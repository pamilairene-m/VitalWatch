
-- =========================================
-- 1. WARD TABLE - 10 RECORDS
-- =========================================

INSERT INTO Ward (WardName)
VALUES
('General Ward'),
('ICU'),
('Cardiology'),
('Neurology'),
('Orthopaedics'),
('Paediatrics'),
('Emergency'),
('Maternity'),
('Surgical Ward'),
('Recovery Ward');


-- =========================================
-- 2. PATIENT TABLE - 10 RECORDS
-- =========================================

INSERT INTO Patient (FirstName, LastName, WardID, Status)
VALUES
('Arun', 'Kumar', 1, 'Monitored'),
('Priya', 'Sharma', 2, 'Monitored'),
('Rahul', 'Raj', 3, 'Monitored'),
('Ananya', 'Devi', 4, 'Monitored'),
('Vikram', 'Singh', 5, 'Monitored'),
('Meera', 'Joseph', 6, 'Monitored'),
('Karthik', 'Rajan', 7, 'Monitored'),
('Divya', 'Mohan', 8, 'Monitored'),
('Sanjay', 'Kumar', 9, 'Monitored'),
('Nisha', 'Thomas', 10, 'Monitored');


-- =========================================
-- 3. DEVICE TABLE - 10 RECORDS
-- =========================================

INSERT INTO Device (PatientID, DeviceType, Status)
VALUES
(1, 'Heart Monitor', 'Active'),
(2, 'Pulse Oximeter', 'Active'),
(3, 'Blood Pressure Monitor', 'Active'),
(4, 'Temperature Sensor', 'Active'),
(5, 'Heart Monitor', 'Active'),
(6, 'Pulse Oximeter', 'Active'),
(7, 'Blood Pressure Monitor', 'Active'),
(8, 'Temperature Sensor', 'Active'),
(9, 'Heart Monitor', 'Active'),
(10, 'Pulse Oximeter', 'Active');


-- =========================================
-- 4. VITALREADING TABLE - 200 RECORDS
-- 20 readings for each of 10 devices
-- =========================================

INSERT INTO VitalReading
    (DeviceID, VitalType, ReadingValue, RecordedAt)
SELECT
    D.DeviceID,
    CASE N.Num % 4
        WHEN 1 THEN 'HeartRate'
        WHEN 2 THEN 'SpO2'
        WHEN 3 THEN 'Temperature'
        WHEN 0 THEN 'RespRate'
    END,
    CASE N.Num % 4
        WHEN 1 THEN 70 + N.Num % 20
        WHEN 2 THEN 95 + N.Num % 5
        WHEN 3 THEN 36.5 + (N.Num % 5) * 0.1
        WHEN 0 THEN 14 + N.Num % 7
    END,
    DATEADD(MINUTE, -N.Num, SYSDATETIME())
FROM Device D
CROSS JOIN
(
    VALUES
    (1),(2),(3),(4),(5),
    (6),(7),(8),(9),(10),
    (11),(12),(13),(14),(15),
    (16),(17),(18),(19),(20)
) AS N(Num);


-- =========================================
-- 5. ALERT TABLE - 10 RECORDS
-- =========================================

INSERT INTO Alert
    (PatientID, Severity, TriggeredAt, Status, AcknowledgedBy)
VALUES
(1, 'High', DATEADD(HOUR, -1, SYSDATETIME()), 'Open', NULL),
(2, 'Medium', DATEADD(HOUR, -2, SYSDATETIME()), 'Acknowledged', 1001),
(3, 'Low', DATEADD(HOUR, -3, SYSDATETIME()), 'Closed', 1002),
(4, 'High', DATEADD(HOUR, -4, SYSDATETIME()), 'Open', NULL),
(5, 'Medium', DATEADD(HOUR, -5, SYSDATETIME()), 'Acknowledged', 1003),
(6, 'Low', DATEADD(HOUR, -6, SYSDATETIME()), 'Closed', 1004),
(7, 'High', DATEADD(HOUR, -7, SYSDATETIME()), 'Open', NULL),
(8, 'Medium', DATEADD(HOUR, -8, SYSDATETIME()), 'Acknowledged', 1005),
(9, 'Low', DATEADD(HOUR, -9, SYSDATETIME()), 'Closed', 1006),
(10, 'High', DATEADD(HOUR, -10, SYSDATETIME()), 'Open', NULL);


-- =========================================
-- 6. CARETEAMASSIGNMENT TABLE - 10 RECORDS
-- =========================================

INSERT INTO CareTeamAssignment
    (PatientID, NurseID, AssignedFrom)
VALUES
(1, 1001, '2026-11-01'),
(2, 1002, '2026-11-02'),
(3, 1003, '2026-11-03'),
(4, 1004, '2026-11-04'),
(5, 1005, '2026-11-05'),
(6, 1006, '2026-11-06'),
(7, 1007, '2026-11-07'),
(8, 1008, '2026-11-08'),
(9, 1009, '2026-11-09'),
(10, 1010, '2026-11-10');


--verification of inserted data
SELECT 'Ward' AS TableName, COUNT(*) AS TotalRows FROM Ward
UNION ALL
SELECT 'Patient', COUNT(*) FROM Patient
UNION ALL
SELECT 'Device', COUNT(*) FROM Device
UNION ALL
SELECT 'VitalReading', COUNT(*) FROM VitalReading
UNION ALL
SELECT 'Alert', COUNT(*) FROM Alert
UNION ALL
SELECT 'CareTeamAssignment', COUNT(*) FROM CareTeamAssignment;