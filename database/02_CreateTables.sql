--1.Ward Table
CREATE TABLE Ward
(
    WardID INT IDENTITY(1,1) PRIMARY KEY,
    WardName NVARCHAR(100)
);
SELECT * FROM Ward;
-- 2. Patient Table
CREATE TABLE Patient
(
    PatientID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    WardID INT,
    Status NVARCHAR(20) DEFAULT 'Monitored'
);

select * from Patient

-- 3. Device Table
CREATE TABLE Device
(
    DeviceID INT IDENTITY(1,1) PRIMARY KEY,
    PatientID INT,
    DeviceType NVARCHAR(30),
    Status NVARCHAR(20) DEFAULT 'Active',

    FOREIGN KEY (PatientID) REFERENCES Patient(PatientID)
);

select * from Device

-- 4. VitalReading Table
CREATE TABLE VitalReading
(
    ReadingID BIGINT IDENTITY(1,1) PRIMARY KEY,
    DeviceID INT,
    VitalType NVARCHAR(20),
    ReadingValue DECIMAL(6,2),
    RecordedAt DATETIME2(6),

    FOREIGN KEY (DeviceID) REFERENCES Device(DeviceID)
);

select * from VitalReading

-- 5. Alert Table
CREATE TABLE Alert
(
    AlertID INT IDENTITY(1,1) PRIMARY KEY,
    PatientID INT,
    Severity NVARCHAR(20),
    TriggeredAt DATETIME2(6),
    Status NVARCHAR(20) DEFAULT 'Open',
    AcknowledgedBy INT,

    FOREIGN KEY (PatientID) REFERENCES Patient(PatientID)
);
select * from alert

-- 6. CareTeamAssignment Table
CREATE TABLE CareTeamAssignment
(
    AssignmentID INT IDENTITY(1,1) PRIMARY KEY,
    PatientID INT,
    NurseID INT NOT NULL,
    AssignedFrom DATE NOT NULL,

    FOREIGN KEY (PatientID) REFERENCES Patient(PatientID)
);
select * from careteamassignment

-- Index for VitalReading
CREATE INDEX IX_VitalReading_DeviceID_RecordedAt
ON VitalReading(DeviceID, RecordedAt);

--verifying six tables
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

ALTER TABLE Alert
ADD AcknowledgedAt DATETIME2(6) NULL;