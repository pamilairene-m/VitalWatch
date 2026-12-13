
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;
using VitalWatch.entity;
using VitalWatch.util;
using VitalWatch.exception;

namespace VitalWatch.dao
{
    public class VitalWatchDaoImpl : IVitalWatchDao
    {
        // Insert a new patient
        public int AddPatient(Patient patient)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO Patient
                    (FirstName, LastName, WardID, Status)
                OUTPUT INSERTED.PatientID
                VALUES
                    (@FirstName, @LastName, @WardID, @Status)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@FirstName", SqlDbType.NVarChar, 50).Value =
                patient.FirstName;

            command.Parameters.Add(
                "@LastName", SqlDbType.NVarChar, 50).Value =
                patient.LastName;

            command.Parameters.Add("@WardID", SqlDbType.Int).Value =
                (object?)patient.WardID ?? DBNull.Value;

            command.Parameters.Add(
                "@Status", SqlDbType.NVarChar, 20).Value =
                patient.Status;

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Retrieve a patient using PatientID
        public Patient? GetPatientById(int patientId)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT PatientID, FirstName, LastName, WardID, Status
                FROM Patient
                WHERE PatientID = @PatientID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@PatientID", SqlDbType.Int).Value = patientId;

            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            int? wardId = reader.IsDBNull(3)
                ? null
                : reader.GetInt32(3);

            return new Patient(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                wardId,
                reader.GetString(4)
            );
        }

        // Insert a new device
        public int AddDevice(Device device)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO Device
                    (PatientID, DeviceType, Status)
                OUTPUT INSERTED.DeviceID
                VALUES
                    (@PatientID, @DeviceType, @Status)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@PatientID", SqlDbType.Int).Value =
                (object?)device.PatientID ?? DBNull.Value;

            command.Parameters.Add(
                "@DeviceType", SqlDbType.NVarChar, 30).Value =
                device.DeviceType;

            command.Parameters.Add(
                "@Status", SqlDbType.NVarChar, 20).Value =
                device.Status;

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Retrieve a device using DeviceID
        
// Retrieve a device using DeviceID
public Device? GetDeviceById(int deviceId)
{
    using SqlConnection connection = DBConnection.GetConnection();

    string query = @"
        SELECT DeviceID, PatientID, DeviceType, Status
        FROM Device
        WHERE DeviceID = @DeviceID";

    using SqlCommand command = new SqlCommand(query, connection);

    command.Parameters.Add(
        "@DeviceID", SqlDbType.Int).Value = deviceId;

    using SqlDataReader reader = command.ExecuteReader();

    if (!reader.Read())
    {
        return null;
    }

    int id = reader.GetInt32(0);

    int? patientId = reader.IsDBNull(1)
        ? null
        : reader.GetInt32(1);

    string deviceType = reader.GetString(2);
    string status = reader.GetString(3);

    if (deviceType == "Heart Monitor" ||
        deviceType == "HeartRateMonitor")
    {
        return new HeartRateMonitor(
            id, patientId, status: status);
    }

    if (deviceType == "Pulse Oximeter" ||
        deviceType == "PulseOximeter")
    {
        return new PulseOximeter(
            id, patientId, status: status);
    }

    if (deviceType == "Blood Pressure Monitor" ||
        deviceType == "BloodPressureMonitor")
    {
        return new BloodPressureMonitor(
            id, patientId, status: status);
    }

    if (deviceType == "Temperature Sensor" ||
        deviceType == "TemperatureSensor")
    {
        return new TemperatureSensor(
            id, patientId, status: status);
    }

    throw new InvalidOperationException(
        $"Unknown device type: {deviceType}");
}


        // Retrieve all active supported devices assigned to patients
       
// Retrieve all active supported devices assigned to patients
public List<Device> GetActiveDevices()
{
    List<Device> devices = new List<Device>();

    using SqlConnection connection = DBConnection.GetConnection();

    string query = @"
        SELECT DeviceID, PatientID, DeviceType, Status
        FROM Device
        WHERE Status = 'Active'
          AND PatientID IS NOT NULL
          AND DeviceType IN
          (
              'Heart Monitor',
              'HeartRateMonitor',
              'Pulse Oximeter',
              'PulseOximeter',
              'Blood Pressure Monitor',
              'BloodPressureMonitor',
              'Temperature Sensor',
              'TemperatureSensor'
          )";

    using SqlCommand command = new SqlCommand(query, connection);
    using SqlDataReader reader = command.ExecuteReader();

    while (reader.Read())
    {
        int deviceId = reader.GetInt32(0);
        int patientId = reader.GetInt32(1);
        string deviceType = reader.GetString(2);
        string status = reader.GetString(3);

        if (deviceType == "Heart Monitor" ||
            deviceType == "HeartRateMonitor")
        {
            devices.Add(new HeartRateMonitor(
                deviceId, patientId, status: status));
        }
        else if (deviceType == "Pulse Oximeter" ||
                 deviceType == "PulseOximeter")
        {
            devices.Add(new PulseOximeter(
                deviceId, patientId, status: status));
        }
        else if (deviceType == "Blood Pressure Monitor" ||
                 deviceType == "BloodPressureMonitor")
        {
            devices.Add(new BloodPressureMonitor(
                deviceId, patientId, status: status));
        }
        else if (deviceType == "Temperature Sensor" ||
                 deviceType == "TemperatureSensor")
        {
            devices.Add(new TemperatureSensor(
                deviceId, patientId, status: status));
        }
    }

    return devices;
}


        // Insert multiple vital readings using batch execution
        public void AddVitalReadings(
            IReadOnlyCollection<VitalReading> readings)
        {
            if (readings == null || readings.Count == 0)
            {
                return;
            }

            using SqlConnection connection = DBConnection.GetConnection();

            using SqlTransaction transaction =
                connection.BeginTransaction();

            try
            {
                const int batchSize = 400;

                List<VitalReading> readingList = readings.ToList();

                for (int start = 0;
                     start < readingList.Count;
                     start += batchSize)
                {
                    List<VitalReading> batch =
                        readingList.Skip(start)
                            .Take(batchSize)
                            .ToList();

                    StringBuilder query = new StringBuilder();

                    query.Append(@"
                        INSERT INTO VitalReading
                            (DeviceID, VitalType, ReadingValue, RecordedAt)
                        VALUES ");

                    using SqlCommand command =
                        new SqlCommand("", connection, transaction);

                    for (int i = 0; i < batch.Count; i++)
                    {
                        if (i > 0)
                        {
                            query.Append(", ");
                        }

                        query.Append(
                            $"(@DeviceID{i}, @VitalType{i}, " +
                            $"@ReadingValue{i}, @RecordedAt{i})");

                        command.Parameters.Add(
                            $"@DeviceID{i}", SqlDbType.Int).Value =
                            (object?)batch[i].DeviceID ?? DBNull.Value;

                        command.Parameters.Add(
                            $"@VitalType{i}", SqlDbType.NVarChar, 20).Value =
                            batch[i].VitalType;

                        command.Parameters.Add(
                            $"@ReadingValue{i}", SqlDbType.Decimal).Value =
                            batch[i].ReadingValue;

                        command.Parameters[
                            $"@ReadingValue{i}"].Precision = 6;

                        command.Parameters[
                            $"@ReadingValue{i}"].Scale = 2;

                        command.Parameters.Add(
                            $"@RecordedAt{i}", SqlDbType.DateTime2).Value =
                            (object?)batch[i].RecordedAt ?? DBNull.Value;

                        command.Parameters[
                            $"@RecordedAt{i}"].Scale = 6;
                    }

                    command.CommandText = query.ToString();
                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Retrieve recent heart rate readings for a patient
        public List<VitalReading> GetRecentHeartRateReadings(
            int patientId,
            int count)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT TOP (@Count)
                    vr.ReadingID,
                    vr.DeviceID,
                    vr.VitalType,
                    vr.ReadingValue,
                    vr.RecordedAt
                FROM VitalReading vr
                INNER JOIN Device d
                    ON vr.DeviceID = d.DeviceID
                WHERE d.PatientID = @PatientID
                  AND vr.VitalType = 'HeartRate'
                ORDER BY vr.RecordedAt DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@Count", SqlDbType.Int).Value = count;

            command.Parameters.Add(
                "@PatientID", SqlDbType.Int).Value = patientId;

            List<VitalReading> readings = new List<VitalReading>();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int? deviceId = reader.IsDBNull(1)
                    ? null
                    : reader.GetInt32(1);

                DateTime? recordedAt = reader.IsDBNull(4)
                    ? null
                    : reader.GetDateTime(4);

                readings.Add(new VitalReading(
                    reader.GetInt64(0),
                    deviceId,
                    reader.GetString(2),
                    reader.GetDecimal(3),
                    recordedAt
                ));
            }

            return readings;
        }

        // Insert a new clinical alert
        public int AddAlert(Alert alert)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO Alert
                    (PatientID, Severity, TriggeredAt, Status, AcknowledgedBy)
                OUTPUT INSERTED.AlertID
                VALUES
                    (@PatientID, @Severity, @TriggeredAt,
                     @Status, @AcknowledgedBy)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@PatientID", SqlDbType.Int).Value =
                (object?)alert.PatientID ?? DBNull.Value;

            command.Parameters.Add(
                "@Severity", SqlDbType.NVarChar, 20).Value =
                alert.Severity;

            command.Parameters.Add(
                "@TriggeredAt", SqlDbType.DateTime2).Value =
                (object?)alert.TriggeredAt ?? DBNull.Value;

            command.Parameters.Add(
                "@Status", SqlDbType.NVarChar, 20).Value =
                alert.Status;

            command.Parameters.Add("@AcknowledgedBy", SqlDbType.Int).Value =
                (object?)alert.AcknowledgedBy ?? DBNull.Value;

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Retrieve an alert using AlertID
        public Alert? GetAlertById(int alertId)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT AlertID, PatientID, Severity,
                       TriggeredAt, Status, AcknowledgedBy,
                       AcknowledgedAt
                FROM Alert
                WHERE AlertID = @AlertID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@AlertID", SqlDbType.Int).Value = alertId;

            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            int? patientId = reader.IsDBNull(1)
                ? null
                : reader.GetInt32(1);

            DateTime? triggeredAt = reader.IsDBNull(3)
                ? null
                : reader.GetDateTime(3);

            int? acknowledgedBy = reader.IsDBNull(5)
                ? null
                : reader.GetInt32(5);

            DateTime? acknowledgedAt = reader.IsDBNull(6)
                ? null
                : reader.GetDateTime(6);

            Alert alert = new Alert(
                reader.GetInt32(0),
                patientId,
                reader.GetString(2),
                triggeredAt,
                reader.GetString(4),
                acknowledgedBy
            );

            alert.AcknowledgedAt = acknowledgedAt;

            return alert;
        }

        // Check whether a patient already has an open clinical alert
        public bool HasOpenAlertForPatient(int patientId)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT CASE
                    WHEN EXISTS
                    (
                        SELECT 1
                        FROM Alert
                        WHERE PatientID = @PatientID
                          AND Status = 'Open'
                    )
                    THEN 1
                    ELSE 0
                END";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@PatientID", SqlDbType.Int).Value = patientId;

            return Convert.ToInt32(command.ExecuteScalar()) == 1;
        }

        // Check whether a nurse is assigned to a patient
        public bool IsNurseAssignedToPatient(
            int patientId,
            int nurseId)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT CASE
                    WHEN EXISTS
                    (
                        SELECT 1
                        FROM CareTeamAssignment
                        WHERE PatientID = @PatientID
                          AND NurseID = @NurseID
                    )
                    THEN 1
                    ELSE 0
                END";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@PatientID", SqlDbType.Int).Value = patientId;

            command.Parameters.Add(
                "@NurseID", SqlDbType.Int).Value = nurseId;

            return Convert.ToInt32(command.ExecuteScalar()) == 1;
        }

        // Acknowledge a clinical alert
        public void AcknowledgeAlert(
            int alertId,
            int nurseId,
            DateTime acknowledgedAt)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                UPDATE Alert
                SET Status = 'Acknowledged',
                    AcknowledgedBy = @NurseID,
                    AcknowledgedAt = @AcknowledgedAt
                WHERE AlertID = @AlertID
                  AND Status = 'Open'
                  AND EXISTS
                  (
                      SELECT 1
                      FROM CareTeamAssignment c
                      WHERE c.PatientID = Alert.PatientID
                        AND c.NurseID = @NurseID
                  )";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@NurseID", SqlDbType.Int).Value = nurseId;

            command.Parameters.Add(
                "@AcknowledgedAt", SqlDbType.DateTime2).Value =
                acknowledgedAt;

            command.Parameters.Add(
                "@AlertID", SqlDbType.Int).Value = alertId;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                throw new InvalidOperationException(
                    "Alert was not found, is not open, or the nurse is not assigned to the patient.");
            }
        }

        // Resolve a clinical alert
        public void ResolveAlert(int alertId)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                UPDATE Alert
                SET Status = 'Resolved'
                WHERE AlertID = @AlertID
                  AND Status <> 'Resolved'";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@AlertID", SqlDbType.Int).Value = alertId;

            if (command.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException(
                    $"Alert {alertId} was not found or is already resolved.");
            }
        }

        // Discharge a patient and deactivate their devices
        public void DischargePatient(int patientId)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            using SqlTransaction transaction =
                connection.BeginTransaction();

            try
            {
                string patientQuery = @"
                    UPDATE Patient
                    SET Status = 'Discharged'
                    WHERE PatientID = @PatientID";

                using SqlCommand patientCommand =
                    new SqlCommand(patientQuery, connection, transaction);

                patientCommand.Parameters.Add(
                    "@PatientID", SqlDbType.Int).Value = patientId;

                int rowsAffected = patientCommand.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    throw new PatientNotFoundException(
                        $"Patient {patientId} was not found.");
                }

                string deviceQuery = @"
                    UPDATE Device
                    SET Status = 'Inactive'
                    WHERE PatientID = @PatientID";

                using SqlCommand deviceCommand =
                    new SqlCommand(deviceQuery, connection, transaction);

                deviceCommand.Parameters.Add(
                    "@PatientID", SqlDbType.Int).Value = patientId;

                deviceCommand.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Retrieve ward risk summary
     
        // Retrieve ward risk summary
        public List<WardRiskSummary> GetWardRiskSummary()
        {
            List<WardRiskSummary> summaries =
                new List<WardRiskSummary>();

            using SqlConnection connection =
                DBConnection.GetConnection();

            string query = @"
                SELECT
                    w.WardID,
                    w.WardName,
                    COUNT(a.AlertID) AS OpenAlertCount
                FROM Ward w
                LEFT JOIN Patient p
                    ON p.WardID = w.WardID
                LEFT JOIN Alert a
                    ON a.PatientID = p.PatientID
                    AND a.Status = 'Open'
                GROUP BY w.WardID, w.WardName
                ORDER BY OpenAlertCount DESC";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                summaries.Add(new WardRiskSummary(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetInt32(2)
                ));
            }

            return summaries;
        }

        // Retrieve the number of readings recorded since a given time
        public int GetReadingCountSince(DateTime since)
        {
            using SqlConnection connection =
                DBConnection.GetConnection();

            string query = @"
                SELECT COUNT(*)
                FROM VitalReading
                WHERE RecordedAt >= @Since";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@Since", SqlDbType.DateTime2).Value = since;

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Retrieve the most recent clinical alerts
        public List<Alert> GetRecentAlerts(int count)
        {
            List<Alert> alerts = new List<Alert>();

            using SqlConnection connection =
                DBConnection.GetConnection();

            string query = @"
                SELECT TOP (@Count)
                    AlertID,
                    PatientID,
                    Severity,
                    TriggeredAt,
                    Status,
                    AcknowledgedBy,
                    AcknowledgedAt
                FROM Alert
                ORDER BY TriggeredAt DESC";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@Count", SqlDbType.Int).Value = count;

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int? patientId = reader.IsDBNull(1)
                    ? null
                    : reader.GetInt32(1);

                DateTime? triggeredAt = reader.IsDBNull(3)
                    ? null
                    : reader.GetDateTime(3);

                int? acknowledgedBy = reader.IsDBNull(5)
                    ? null
                    : reader.GetInt32(5);

                DateTime? acknowledgedAt = reader.IsDBNull(6)
                    ? null
                    : reader.GetDateTime(6);

                Alert alert = new Alert(
                    reader.GetInt32(0),
                    patientId,
                    reader.GetString(2),
                    triggeredAt,
                    reader.GetString(4),
                    acknowledgedBy
                );

                alert.AcknowledgedAt = acknowledgedAt;

                alerts.Add(alert);
            }

            return alerts;
        }


    }
}
