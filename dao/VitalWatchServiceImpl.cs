
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using VitalWatch.entity;
using VitalWatch.exception;

namespace VitalWatch.dao
{
    public class VitalWatchServiceImpl : IVitalWatchService
    {
        // Sprint 3: In-memory dependencies
        private readonly VitalWatchDataStore? _dataStore;
        private readonly EwsDemoConfiguration? _ewsConfiguration;

        // Sprint 4: Database dependency
        private readonly IVitalWatchDao? _dao;

        public TimeSpan? LastAlertProcessingLatency { get; private set; }

        // Sprint 3 constructor - keeps the in-memory implementation working
        public VitalWatchServiceImpl(
            VitalWatchDataStore dataStore,
            EwsDemoConfiguration ewsConfiguration)
        {
            _dataStore = dataStore
                ?? throw new ArgumentNullException(nameof(dataStore));

            _ewsConfiguration = ewsConfiguration
                ?? throw new ArgumentNullException(nameof(ewsConfiguration));
        }

        // Sprint 4 constructor - uses the database DAO
        public VitalWatchServiceImpl(IVitalWatchDao dao)
        {
            _dao = dao
                ?? throw new ArgumentNullException(nameof(dao));
        }

        // Enroll a patient for remote monitoring
        public void EnrollPatient(Patient patient)
        {
            if (patient == null)
                throw new ArgumentNullException(nameof(patient));

            // Sprint 4: Database operation
            if (_dao != null)
            {
                _dao.AddPatient(patient);
                return;
            }

            // Sprint 3: In-memory operation
            lock (_dataStore!.SyncRoot)
            {
                bool patientExists = _dataStore.Patients
                    .Any(p => p.PatientID == patient.PatientID);

                if (patientExists)
                    throw new InvalidOperationException(
                        "Patient is already enrolled.");

                _dataStore.Patients.Add(patient);
            }
        }

        // Assign a wearable device to a patient
        public void AssignDevice(int patientId, Device device)
        {
            if (device == null)
                throw new ArgumentNullException(nameof(device));

            // Sprint 4: Database operation
            if (_dao != null)
            {
                Patient? patient = _dao.GetPatientById(patientId);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {patientId} was not found.");

                if (device.Status != "Active")
                    throw new InvalidOperationException(
                        "Only active devices can be assigned.");

                device.PatientID = patientId;

                _dao.AddDevice(device);
                return;
            }

            // Sprint 3: In-memory operation
            lock (_dataStore!.SyncRoot)
            {
                bool patientExists = _dataStore.Patients
                    .Any(p => p.PatientID == patientId);

                if (!patientExists)
                    throw new InvalidOperationException(
                        "Patient does not exist.");

                if (device.Status != "Active")
                    throw new InvalidOperationException(
                        "Only active devices can be assigned.");

                bool deviceExists = _dataStore.Devices
                    .Any(d => d.DeviceID == device.DeviceID);

                if (deviceExists)
                    throw new InvalidOperationException(
                        "Device is already registered.");

                device.PatientID = patientId;

                _dataStore.Devices.Add(device);
            }
        }

        // Record an incoming vital reading
        public void RecordVitalReading(
            int deviceId,
            string vitalType,
            decimal value,
            DateTime recordedAt)
        {
            // Sprint 4: Database operation
            if (_dao != null)
            {
                Device? device = _dao.GetDeviceById(deviceId);

                if (device == null)
                    throw new InvalidOperationException(
                        $"Device {deviceId} was not found.");

                if (device.Status != "Active")
                    throw new DeviceOfflineException(
                        $"Device {deviceId} is offline.");

                if (!device.PatientID.HasValue)
                    throw new PatientNotFoundException(
                        "No patient is assigned to this device.");

                Patient? patient =
                    _dao.GetPatientById(device.PatientID.Value);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {device.PatientID.Value} was not found.");

                VitalReading reading = new VitalReading(
                    0,
                    deviceId,
                    vitalType,
                    value,
                    recordedAt);

                _dao.AddVitalReadings(new List<VitalReading>
                {
                    reading
                });

                return;
            }

            // Sprint 3: In-memory operation
            lock (_dataStore!.SyncRoot)
            {
                Device? device = _dataStore.Devices
                    .FirstOrDefault(d => d.DeviceID == deviceId);

                if (device == null)
                    throw new InvalidOperationException(
                        "Device does not exist.");

                if (device.Status != "Active")
                    throw new DeviceOfflineException(
                        $"Device {deviceId} is offline.");

                if (!device.PatientID.HasValue)
                    throw new PatientNotFoundException(
                        "No patient is assigned to this device.");

                Patient? patient = _dataStore.Patients
                    .FirstOrDefault(
                        p => p.PatientID == device.PatientID.Value);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {device.PatientID.Value} was not found.");

                long nextReadingID = _dataStore.VitalReadings.Count == 0
                    ? 1
                    : _dataStore.VitalReadings.Max(r => r.ReadingID) + 1;

                VitalReading reading = new VitalReading(
                    nextReadingID,
                    deviceId,
                    vitalType,
                    value,
                    recordedAt);

                _dataStore.VitalReadings.Add(reading);
            }
        }

        // Calculate demonstration EWS using the last five HeartRate readings
        public decimal ComputeEarlyWarningScore(int patientId)
        {
            // Sprint 4: Database operation
            if (_dao != null)
            {
                Patient? patient = _dao.GetPatientById(patientId);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {patientId} was not found.");

                List<VitalReading> recentReadings =
                    _dao.GetRecentHeartRateReadings(patientId, 5);

                if (recentReadings.Count == 0)
                    return 0;

                decimal averageHeartRate = recentReadings
                    .Average(r => r.ReadingValue);

                // Demonstration formula only; not clinically validated
                decimal score = (averageHeartRate - 90) / 2.5m;

                return Math.Clamp(score, 0, 10);
            }

            // Sprint 3: In-memory operation
            lock (_dataStore!.SyncRoot)
            {
                Patient? patient = _dataStore.Patients
                    .FirstOrDefault(p => p.PatientID == patientId);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {patientId} was not found.");

                List<int> deviceIds = _dataStore.Devices
                    .Where(d => d.PatientID == patientId)
                    .Select(d => d.DeviceID)
                    .ToList();

                List<VitalReading> recentReadings =
                    _dataStore.VitalReadings
                        .Where(r =>
                            r.DeviceID.HasValue &&
                            deviceIds.Contains(r.DeviceID.Value) &&
                            r.VitalType.Equals(
                                "HeartRate",
                                StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(r => r.RecordedAt)
                        .Take(5)
                        .ToList();

                if (recentReadings.Count == 0)
                    return 0;

                decimal averageHeartRate = recentReadings
                    .Average(r => r.ReadingValue);

                decimal score = (averageHeartRate - 90) / 2.5m;

                return Math.Clamp(score, 0, 10);
            }
        }

        // Raise a clinical alert using demonstration severity boundaries
        public Alert RaiseClinicalAlert(int patientId, decimal score)
        {
            // Sprint 4: Database operation
            if (_dao != null)
            {
                Patient? patient = _dao.GetPatientById(patientId);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {patientId} was not found.");

                string severity = GetSeverity(score);

                DateTime triggeredAt = DateTime.Now;

                Alert newAlert = new Alert(
                    0,
                    patientId,
                    severity,
                    triggeredAt,
                    "Open",
                    null);

                int generatedAlertId = _dao.AddAlert(newAlert);

                return new Alert(
                    generatedAlertId,
                    patientId,
                    severity,
                    triggeredAt,
                    "Open",
                    null);
            }

            // Sprint 3: In-memory operation
            lock (_dataStore!.SyncRoot)
            {
                Patient? patient = _dataStore.Patients
                    .FirstOrDefault(p => p.PatientID == patientId);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {patientId} was not found.");

                string severity = GetSeverity(
                    score,
                    _ewsConfiguration!);

                int nextAlertID = _dataStore.Alerts.Count == 0
                    ? 1
                    : _dataStore.Alerts.Max(a => a.AlertID) + 1;

                Alert alert = new Alert(
                    nextAlertID,
                    patientId,
                    severity,
                    DateTime.Now,
                    "Open",
                    null);

                _dataStore.Alerts.Add(alert);

                return alert;
            }
        }

        // Determine alert severity
        private static string GetSeverity(
            decimal score,
            EwsDemoConfiguration? configuration = null)
        {
            decimal highScore = configuration?.HighScore ?? 8;
            decimal mediumScore = configuration?.MediumScore ?? 5;
            decimal lowScore = configuration?.LowScore ?? 2;

            if (score >= highScore)
                return "Critical";

            if (score >= mediumScore)
                return "High";

            if (score >= lowScore)
                return "Medium";

            return "Low";
        }

        // Process a reading and automatically evaluate clinical alerts
        // This method is used by the Sprint 3 in-memory pipeline.
        public bool ProcessReadingAndEvaluateAlert(
            int deviceId,
            string vitalType,
            decimal value,
            DateTime recordedAt)
        {
            if (_dataStore == null || _ewsConfiguration == null)
                throw new InvalidOperationException(
                    "The reading pipeline requires the in-memory service constructor.");

            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                int patientId;

                lock (_dataStore.SyncRoot)
                {
                    Device? device = _dataStore.Devices
                        .FirstOrDefault(d => d.DeviceID == deviceId);

                    if (device == null)
                        throw new InvalidOperationException(
                            $"Device {deviceId} was not found.");

                    if (!device.PatientID.HasValue)
                        throw new PatientNotFoundException(
                            "No patient is assigned to this device.");

                    patientId = device.PatientID.Value;
                }

                RecordVitalReading(
                    deviceId,
                    vitalType,
                    value,
                    recordedAt);

                if (!vitalType.Equals(
                    "HeartRate",
                    StringComparison.OrdinalIgnoreCase))
                    return false;

                decimal score = ComputeEarlyWarningScore(patientId);

                if (score < _ewsConfiguration.LowScore)
                    return false;

                lock (_dataStore.SyncRoot)
                {
                    bool hasOpenAlert = _dataStore.Alerts.Any(a =>
                        a.PatientID == patientId &&
                        a.Status.Equals(
                            "Open",
                            StringComparison.OrdinalIgnoreCase));

                    if (hasOpenAlert)
                        return false;

                    RaiseClinicalAlert(patientId, score);

                    return true;
                }
            }
            finally
            {
                stopwatch.Stop();

                lock (_dataStore.SyncRoot)
                {
                    LastAlertProcessingLatency = stopwatch.Elapsed;
                }
            }
        }

        // Acknowledge an alert by a nurse
        public void AcknowledgeAlert(
            int alertId,
            int nurseId,
            DateTime acknowledgedAt)
        {
            // Sprint 4: Database operation
            if (_dao != null)
            {
                Alert? alert = _dao.GetAlertById(alertId);

                if (alert == null)
                    throw new InvalidOperationException(
                        $"Alert {alertId} was not found.");

                if (!alert.PatientID.HasValue)
                    throw new PatientNotFoundException(
                        "The alert is not associated with a patient.");

                if (!alert.Status.Equals(
                    "Open",
                    StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        "Only open alerts can be acknowledged.");

                bool nurseAssigned = _dao.IsNurseAssignedToPatient(
                    alert.PatientID.Value,
                    nurseId);

                if (!nurseAssigned)
                    throw new InvalidOperationException(
                        "This nurse is not assigned to the patient.");

                _dao.AcknowledgeAlert(
                    alertId,
                    nurseId,
                    acknowledgedAt);

                return;
            }

            // Sprint 3: In-memory operation
            lock (_dataStore!.SyncRoot)
            {
                Alert? alert = _dataStore.Alerts
                    .FirstOrDefault(a => a.AlertID == alertId);

                if (alert == null)
                    throw new InvalidOperationException(
                        $"Alert {alertId} was not found.");

                bool nurseAssigned = _dataStore.CareTeamAssignments
                    .Any(a =>
                        a.PatientID == alert.PatientID &&
                        a.NurseID == nurseId);

                if (!nurseAssigned)
                    throw new InvalidOperationException(
                        "This nurse is not assigned to the patient.");

                if (alert.Status != "Open")
                    throw new InvalidOperationException(
                        "Only open alerts can be acknowledged.");

                alert.AcknowledgedBy = nurseId;
                alert.AcknowledgedAt = acknowledgedAt;
                alert.Status = "Acknowledged";
            }
        }

        // Resolve an existing alert
        public void ResolveAlert(int alertId)
        {
            // Sprint 4: Database operation
            if (_dao != null)
            {
                Alert? alert = _dao.GetAlertById(alertId);

                if (alert == null)
                    throw new InvalidOperationException(
                        $"Alert {alertId} was not found.");

                if (alert.Status.Equals(
                    "Resolved",
                    StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        "Alert is already resolved.");

                _dao.ResolveAlert(alertId);
                return;
            }

            // Sprint 3: In-memory operation
            lock (_dataStore!.SyncRoot)
            {
                Alert? alert = _dataStore.Alerts
                    .FirstOrDefault(a => a.AlertID == alertId);

                if (alert == null)
                    throw new InvalidOperationException(
                        $"Alert {alertId} was not found.");

                if (alert.Status == "Resolved")
                    throw new InvalidOperationException(
                        "Alert is already resolved.");

                alert.Status = "Resolved";
            }
        }

        // Discharge a patient from remote monitoring
        public void DischargePatient(int patientId)
        {
            // Sprint 4: Database operation
            if (_dao != null)
            {
                Patient? patient = _dao.GetPatientById(patientId);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {patientId} was not found.");

                _dao.DischargePatient(patientId);
                return;
            }

            // Sprint 3: In-memory operation
            lock (_dataStore!.SyncRoot)
            {
                Patient? patient = _dataStore.Patients
                    .FirstOrDefault(p => p.PatientID == patientId);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {patientId} was not found.");

                patient.Status = "Discharged";

                var assignedDevices = _dataStore.Devices
                    .Where(d => d.PatientID == patientId)
                    .ToList();

                foreach (Device device in assignedDevices)
                {
                    device.Status = "Inactive";
                }
            }
        }
    }
}
