
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using VitalWatch.dao;
using VitalWatch.entity;
using VitalWatch.exception;

namespace VitalWatch.services
{
    public class VitalWatchServiceImpl : IVitalWatchService
    {
        // Sprint 3: In-memory dependencies
        private readonly VitalWatchDataStore? _dataStore;
        private readonly EwsDemoConfiguration? _ewsConfiguration;

        // Sprint 4: Database dependency
        private readonly IVitalWatchDao? _dao;

        public TimeSpan? LastAlertProcessingLatency { get; private set; }

        // Sprint 3 constructor
        public VitalWatchServiceImpl(
            VitalWatchDataStore dataStore,
            EwsDemoConfiguration ewsConfiguration)
        {
            _dataStore = dataStore
                ?? throw new ArgumentNullException(nameof(dataStore));

            _ewsConfiguration = ewsConfiguration
                ?? throw new ArgumentNullException(nameof(ewsConfiguration));
        }

        // Sprint 4 constructor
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

            if (_dao != null)
            {
                _dao.AddPatient(patient);
                return;
            }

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

        // Validate whether a device supports the requested vital type
      
// Validate whether a device supports the requested vital type
private static void ValidateVitalType(
    Device device,
    string vitalType)
{
    if (string.IsNullOrWhiteSpace(vitalType))
    {
        throw new ArgumentException(
            "Vital type cannot be empty.");
    }

    bool isValid = false;

    if (device is HeartRateMonitor)
    {
        isValid = vitalType.Equals(
            "HeartRate",
            StringComparison.OrdinalIgnoreCase);
    }
    else if (device is PulseOximeter)
    {
        isValid = vitalType.Equals(
            "SpO2",
            StringComparison.OrdinalIgnoreCase);
    }
    else if (device is BloodPressureMonitor)
    {
        isValid =
            vitalType.Equals(
                "SystolicBP",
                StringComparison.OrdinalIgnoreCase)
            ||
            vitalType.Equals(
                "DiastolicBP",
                StringComparison.OrdinalIgnoreCase);
    }
    else if (device is TemperatureSensor)
    {
        isValid = vitalType.Equals(
            "Temperature",
            StringComparison.OrdinalIgnoreCase);
    }

    if (!isValid)
    {
        throw new InvalidOperationException(
            $"Vital type '{vitalType}' is not supported by device '{device.GetType().Name}'.");
    }
}


        // Record an incoming vital reading
        public void RecordVitalReading(
            int deviceId,
            string vitalType,
            decimal value,
            DateTime recordedAt)
        {
            if (_dao != null)
            {
                Device? device = _dao.GetDeviceById(deviceId);

                if (device == null)
                    throw new InvalidOperationException(
                        $"Device {deviceId} was not found.");

                if (device.Status != "Active")
                    throw new DeviceOfflineException(
                        $"Device {deviceId} is offline.");

                // Validate device and vital type
                ValidateVitalType(device, vitalType);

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

                // Validate device and vital type
                ValidateVitalType(device, vitalType);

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

        // Calculate demonstration EWS
        // Database: HeartRate average
        // In-memory: HeartRate and SpO2 trend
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

                // Demonstration formula only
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

                // Latest five HeartRate readings
                List<VitalReading> heartRateReadings =
                    _dataStore.VitalReadings
                        .Where(r =>
                            r.DeviceID.HasValue &&
                            deviceIds.Contains(r.DeviceID.Value) &&
                            r.VitalType.Equals(
                                "HeartRate",
                                StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(r => r.RecordedAt)
                        .Take(5)
                        .OrderBy(r => r.RecordedAt)
                        .ToList();

                // Latest five SpO2 readings
                List<VitalReading> oxygenReadings =
                    _dataStore.VitalReadings
                        .Where(r =>
                            r.DeviceID.HasValue &&
                            deviceIds.Contains(r.DeviceID.Value) &&
                            r.VitalType.Equals(
                                "SpO2",
                                StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(r => r.RecordedAt)
                        .Take(5)
                        .OrderBy(r => r.RecordedAt)
                        .ToList();

                if (heartRateReadings.Count == 0)
                    return 0;

                // Existing demonstration HeartRate score
                decimal averageHeartRate = heartRateReadings
                    .Average(r => r.ReadingValue);

                decimal heartRateScore =
                    Math.Clamp((averageHeartRate - 90) / 2.5m, 0, 10);

                // Demonstration-only HeartRate trend
                decimal heartRateTrendScore = 0;

                if (heartRateReadings.Count >= 2)
                {
                    decimal heartRateIncrease =
                        heartRateReadings.Last().ReadingValue -
                        heartRateReadings.First().ReadingValue;

                    heartRateTrendScore =
                        Math.Clamp(heartRateIncrease / 5m, 0, 5);
                }

                // Demonstration-only SpO2 trend
                decimal oxygenTrendScore = 0;

                if (oxygenReadings.Count >= 2)
                {
                    decimal oxygenDrop =
                        oxygenReadings.First().ReadingValue -
                        oxygenReadings.Last().ReadingValue;

                    oxygenTrendScore =
                        Math.Clamp(oxygenDrop / 2m, 0, 5);
                }

                // Combined trend score
                decimal combinedTrendScore =
                    heartRateTrendScore + oxygenTrendScore;

                return Math.Max(
                    heartRateScore,
                    combinedTrendScore);
            }
        }

        // Raise a clinical alert
        public Alert RaiseClinicalAlert(int patientId, decimal score)
        {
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

        // Process a reading and automatically evaluate alerts
        public bool ProcessReadingAndEvaluateAlert(
            int deviceId,
            string vitalType,
            decimal value,
            DateTime recordedAt)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                int patientId;

                if (_dao != null)
                {
                    // Sprint 4: Database-backed processing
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

                    patientId = device.PatientID.Value;

                    // Persist the incoming reading
                    RecordVitalReading(
                        deviceId, vitalType, value, recordedAt);

                    // Evaluate only HeartRate readings
                    if (!vitalType.Equals(
                        "HeartRate",
                        StringComparison.OrdinalIgnoreCase))
                        return false;

                    decimal score = ComputeEarlyWarningScore(patientId);

                    // Database constructor uses the default LowScore threshold of 2
                    if (score < 2)
                        return false;

                    if (_dao.HasOpenAlertForPatient(patientId))
                        return false;

                    RaiseClinicalAlert(patientId, score);

                    return true;
                }

                // Sprint 3: In-memory processing
                lock (_dataStore!.SyncRoot)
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
                    deviceId, vitalType, value, recordedAt);

                if (!vitalType.Equals(
                    "HeartRate",
                    StringComparison.OrdinalIgnoreCase))
                    return false;

                decimal inMemoryScore = ComputeEarlyWarningScore(patientId);

                if (inMemoryScore < _ewsConfiguration!.LowScore)
                    return false;

                lock (_dataStore!.SyncRoot)
                {
                    bool hasOpenAlert = _dataStore.Alerts.Any(a =>
                        a.PatientID == patientId &&
                        a.Status.Equals(
                            "Open",
                            StringComparison.OrdinalIgnoreCase));

                    if (hasOpenAlert)
                        return false;

                    RaiseClinicalAlert(patientId, inMemoryScore);

                    return true;
                }
            }
            finally
            {
                stopwatch.Stop();
                LastAlertProcessingLatency = stopwatch.Elapsed;
            }
        }

        // Acknowledge an alert by a nurse
        public void AcknowledgeAlert(
            int alertId,
            int nurseId,
            DateTime acknowledgedAt)
        {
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
            if (_dao != null)
            {
                Patient? patient = _dao.GetPatientById(patientId);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {patientId} was not found.");

                _dao.DischargePatient(patientId);
                return;
            }

            lock (_dataStore!.SyncRoot)
            {
                Patient? patient = _dataStore.Patients
                    .FirstOrDefault(p => p.PatientID == patientId);

                if (patient == null)
                    throw new PatientNotFoundException(
                        $"Patient {patientId} was not found.");

                patient.Status = "Discharged";

                List<Device> assignedDevices = _dataStore.Devices
                    .Where(d => d.PatientID == patientId)
                    .ToList();

                foreach (Device device in assignedDevices)
                {
                    device.Status = "Inactive";
                }
            }
        }



public List<WardRiskSummary> GetWardRiskSummary()
{
    if (_dao == null)
    {
        throw new InvalidOperationException(
            "Database access is not configured.");
    }

    return _dao.GetWardRiskSummary();
}
// Retrieve the number of readings recorded since a given time
public int GetReadingCountSince(DateTime since)
{
    if (_dao != null)
    {
        return _dao.GetReadingCountSince(since);
    }

    lock (_dataStore!.SyncRoot)
    {
        return _dataStore.VitalReadings
            .Count(r => r.RecordedAt >= since);
    }
}

// Retrieve the most recent alerts
public List<Alert> GetRecentAlerts(int count)
{
    if (_dao != null)
    {
        return _dao.GetRecentAlerts(count);
    }

    lock (_dataStore!.SyncRoot)
    {
        return _dataStore.Alerts
            .OrderByDescending(a => a.TriggeredAt)
            .Take(count)
            .ToList();
    }
}

// Retrieve a device by its ID
public Device? GetDeviceById(int deviceId)
{
    if (_dao != null)
    {
        return _dao.GetDeviceById(deviceId);
    }

    lock (_dataStore!.SyncRoot)
    {
        return _dataStore.Devices
            .FirstOrDefault(d => d.DeviceID == deviceId);
    }
}

// Retrieve all active devices
public List<Device> GetActiveDevices()
{
    if (_dao != null)
    {
        return _dao.GetActiveDevices();
    }

    lock (_dataStore!.SyncRoot)
    {
        return _dataStore.Devices
            .Where(d =>
                d.Status.Equals(
                    "Active",
                    StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
       
    }
}
