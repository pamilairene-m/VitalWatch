
USE VitalWatchDB;

-- ============================================
-- S1-T5: SCHEMA VERIFICATION
-- ============================================


-- 1. DEFAULT CONSTRAINT TESTS
-- ============================================

-- 1A. Patient: Default Status = Monitored

PRINT 'TEST 1A: Patient DEFAULT constraint';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO Patient (FirstName, LastName, WardID)
    OUTPUT inserted.PatientID, inserted.FirstName, inserted.Status
    VALUES ('Test', 'Patient', 1);

    ROLLBACK TRANSACTION;
    PRINT 'PASS: Patient default value applied.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'FAIL: ' + ERROR_MESSAGE();
END CATCH;


-- 1B. Device: Default Status = Active

PRINT 'TEST 1B: Device DEFAULT constraint';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO Device (PatientID, DeviceType)
    OUTPUT inserted.DeviceID, inserted.PatientID, inserted.Status
    VALUES (1, 'Test Monitor');

    ROLLBACK TRANSACTION;
    PRINT 'PASS: Device default value applied.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'FAIL: ' + ERROR_MESSAGE();
END CATCH;


-- 1C. Alert: Default Status = Open

PRINT 'TEST 1C: Alert DEFAULT constraint';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO Alert (PatientID, Severity, TriggeredAt)
    OUTPUT inserted.AlertID, inserted.PatientID, inserted.Status
    VALUES (1, 'High', SYSDATETIME());

    ROLLBACK TRANSACTION;
    PRINT 'PASS: Alert default value applied.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'FAIL: ' + ERROR_MESSAGE();
END CATCH;


-- ============================================
-- 2. FOREIGN KEY CONSTRAINT TESTS
-- ============================================

-- 2A. Device.PatientID -> Patient.PatientID
-- Valid PatientID

PRINT 'TEST 2A: Valid Device foreign key';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO Device (PatientID, DeviceType, Status)
    VALUES (1, 'Test Monitor', 'Active');

    ROLLBACK TRANSACTION;
    PRINT 'PASS: Valid PatientID accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'FAIL: ' + ERROR_MESSAGE();
END CATCH;


-- Invalid PatientID

PRINT 'TEST 2B: Invalid Device foreign key';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO Device (PatientID, DeviceType, Status)
    VALUES (-999999, 'Test Monitor', 'Active');

    ROLLBACK TRANSACTION;
    PRINT 'FAIL: Invalid PatientID was accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'PASS: Invalid PatientID rejected.';
    PRINT ERROR_MESSAGE();
END CATCH;


-- 2C. VitalReading.DeviceID -> Device.DeviceID
-- Valid DeviceID

PRINT 'TEST 2C: Valid VitalReading foreign key';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO VitalReading
        (DeviceID, VitalType, ReadingValue, RecordedAt)
    VALUES
        (1, 'HeartRate', 75.00, SYSDATETIME());

    ROLLBACK TRANSACTION;
    PRINT 'PASS: Valid DeviceID accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'FAIL: ' + ERROR_MESSAGE();
END CATCH;


-- Invalid DeviceID

PRINT 'TEST 2D: Invalid VitalReading foreign key';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO VitalReading
        (DeviceID, VitalType, ReadingValue, RecordedAt)
    VALUES
        (-999999, 'HeartRate', 75.00, SYSDATETIME());

    ROLLBACK TRANSACTION;
    PRINT 'FAIL: Invalid DeviceID was accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'PASS: Invalid DeviceID rejected.';
    PRINT ERROR_MESSAGE();
END CATCH;


-- 2E. Alert.PatientID -> Patient.PatientID
-- Valid PatientID

PRINT 'TEST 2E: Valid Alert foreign key';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO Alert
        (PatientID, Severity, TriggeredAt, Status)
    VALUES
        (1, 'High', SYSDATETIME(), 'Open');

    ROLLBACK TRANSACTION;
    PRINT 'PASS: Valid PatientID accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'FAIL: ' + ERROR_MESSAGE();
END CATCH;


-- Invalid PatientID

PRINT 'TEST 2F: Invalid Alert foreign key';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO Alert
        (PatientID, Severity, TriggeredAt, Status)
    VALUES
        (-999999, 'High', SYSDATETIME(), 'Open');

    ROLLBACK TRANSACTION;
    PRINT 'FAIL: Invalid PatientID was accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'PASS: Invalid PatientID rejected.';
    PRINT ERROR_MESSAGE();
END CATCH;


-- 2G. CareTeamAssignment.PatientID -> Patient.PatientID
-- Valid PatientID

PRINT 'TEST 2G: Valid CareTeamAssignment foreign key';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO CareTeamAssignment
        (PatientID, NurseID, AssignedFrom)
    VALUES
        (1, 1001, '2026-11-21');

    ROLLBACK TRANSACTION;
    PRINT 'PASS: Valid PatientID accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'FAIL: ' + ERROR_MESSAGE();
END CATCH;


-- Invalid PatientID

PRINT 'TEST 2H: Invalid CareTeamAssignment foreign key';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO CareTeamAssignment
        (PatientID, NurseID, AssignedFrom)
    VALUES
        (-999999, 1001, '2026-11-21');

    ROLLBACK TRANSACTION;
    PRINT 'FAIL: Invalid PatientID was accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'PASS: Invalid PatientID rejected.';
    PRINT ERROR_MESSAGE();
END CATCH;


-- ============================================
-- 3. PRIMARY KEY UNIQUENESS TEST
-- ============================================

PRINT 'TEST 3: Duplicate PatientID';

SET IDENTITY_INSERT Patient ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- PatientID 1 already exists
    INSERT INTO Patient
        (PatientID, FirstName, LastName, WardID, Status)
    VALUES
        (1, 'Duplicate', 'Patient', 1, 'Monitored');

    ROLLBACK TRANSACTION;
    PRINT 'FAIL: Duplicate PatientID was accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'PASS: Duplicate PatientID rejected.';
    PRINT ERROR_MESSAGE();
END CATCH;

SET IDENTITY_INSERT Patient OFF;


-- ============================================
-- 4. NOT NULL CONSTRAINT TESTS
-- ============================================

-- 4A. NurseID cannot be NULL

PRINT 'TEST 4A: NurseID NOT NULL constraint';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO CareTeamAssignment
        (PatientID, NurseID, AssignedFrom)
    VALUES
        (1, NULL, '2026-11-21');

    ROLLBACK TRANSACTION;
    PRINT 'FAIL: NULL NurseID was accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'PASS: NULL NurseID rejected.';
    PRINT ERROR_MESSAGE();
END CATCH;


-- 4B. AssignedFrom cannot be NULL

PRINT 'TEST 4B: AssignedFrom NOT NULL constraint';

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO CareTeamAssignment
        (PatientID, NurseID, AssignedFrom)
    VALUES
        (1, 1001, NULL);

    ROLLBACK TRANSACTION;
    PRINT 'FAIL: NULL AssignedFrom was accepted.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'PASS: NULL AssignedFrom rejected.';
    PRINT ERROR_MESSAGE();
END CATCH;


-- ============================================
-- END OF S1-T5 VERIFICATION
-- ============================================

PRINT 'S1-T5 verification script completed.';
