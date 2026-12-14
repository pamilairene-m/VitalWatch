
/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using VitalWatch.entity;
using VitalWatch.services;
using VitalWatch.exception;
using VitalWatch.util;
using VitalWatch.dao;
using VitalWatch.main;


// Start application



// ==========================================
// 1. PATIENT ENTITY TESTS
// ==========================================

Console.WriteLine("\n========== PATIENT ENTITY TESTS ==========");

Patient patient = new Patient(101, "John", "David", 2);

Console.WriteLine("\nPATIENT DETAILS");
Console.WriteLine("----------------");
Console.WriteLine($"Patient ID: {patient.PatientID}");
Console.WriteLine($"First Name: {patient.FirstName}");
Console.WriteLine($"Last Name: {patient.LastName}");
Console.WriteLine($"Ward ID: {patient.WardID}");
Console.WriteLine($"Status: {patient.Status}");

Patient patient2 = new Patient();

Console.WriteLine("\nDEFAULT PATIENT TEST");
Console.WriteLine("----------------");
Console.WriteLine($"Patient ID: {patient2.PatientID}");
Console.WriteLine($"First Name: {patient2.FirstName}");
Console.WriteLine($"Status: {patient2.Status}");

Console.WriteLine("\nPATIENT ID VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    patient.PatientID = -5;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}

Patient patient3 = new Patient(102, "Mary", "John", null);

Console.WriteLine("\nUNASSIGNED WARD TEST");
Console.WriteLine("----------------");
Console.WriteLine($"Patient ID: {patient3.PatientID}");
Console.WriteLine($"Ward ID: {patient3.WardID?.ToString() ?? "Not Assigned"}");

Console.WriteLine("\nWARD ID VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    patient.WardID = 0;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}


// ==========================================
// 2. WARD ENTITY TESTS
// ==========================================

Console.WriteLine("\n========== WARD ENTITY TESTS ==========");

Ward ward1 = new Ward(1, "General Ward");

Console.WriteLine("\nWARD DETAILS");
Console.WriteLine("----------------");
Console.WriteLine($"Ward ID: {ward1.WardID}");
Console.WriteLine($"Ward Name: {ward1.WardName}");

Ward ward2 = new Ward();

Console.WriteLine("\nDEFAULT WARD TEST");
Console.WriteLine("----------------");
Console.WriteLine($"Ward ID: {ward2.WardID}");
Console.WriteLine($"Ward Name: {ward2.WardName}");

Console.WriteLine("\nWARD NAME VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    ward1.WardName = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}

Console.WriteLine("\nWARD ID VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    ward1.WardID = -1;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}


// ==========================================
// 3. DEVICE ENTITY TESTS
// ==========================================

Console.WriteLine("\n========== DEVICE ENTITY TESTS ==========");

HeartRateMonitor heartMonitor =
    new HeartRateMonitor(1, 101, 0.6m);

PulseOximeter pulseOximeter =
    new PulseOximeter(2, 102, 0.4m);

Console.WriteLine("\nHEART RATE MONITOR DETAILS");
Console.WriteLine("----------------");
Console.WriteLine($"Device ID: {heartMonitor.DeviceID}");
Console.WriteLine($"Patient ID: {heartMonitor.PatientID}");
Console.WriteLine($"Device Type: {heartMonitor.DeviceType}");
Console.WriteLine($"Status: {heartMonitor.Status}");
Console.WriteLine($"Weight: {heartMonitor.Weight}");

Console.WriteLine("\nPULSE OXIMETER DETAILS");
Console.WriteLine("----------------");
Console.WriteLine($"Device ID: {pulseOximeter.DeviceID}");
Console.WriteLine($"Patient ID: {pulseOximeter.PatientID}");
Console.WriteLine($"Device Type: {pulseOximeter.DeviceType}");
Console.WriteLine($"Status: {pulseOximeter.Status}");
Console.WriteLine($"Weight: {pulseOximeter.Weight}");

Console.WriteLine("\nDEVICE WEIGHT VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    heartMonitor.Weight = 0;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}


// ==========================================
// 4. DEVICE POLYMORPHISM TEST
// ==========================================

Console.WriteLine("\n========== DEVICE POLYMORPHISM TEST ==========");

List<Device> devices = new List<Device>();

devices.Add(heartMonitor);
devices.Add(pulseOximeter);

foreach (Device device in devices)
{
    decimal readingValue = 80;

    decimal result =
        device.CalculateWeightedContribution(
            readingValue,
            device.Weight
        );

    Console.WriteLine($"\nDevice Type: {device.DeviceType}");
    Console.WriteLine($"Device ID: {device.DeviceID}");
    Console.WriteLine($"Patient ID: {device.PatientID}");
    Console.WriteLine($"Reading Value: {readingValue}");
    Console.WriteLine($"Configured Weight: {device.Weight}");
    Console.WriteLine($"Weighted Contribution: {result}");
}


// ==========================================
// 5. VITAL READING ENTITY TESTS
// ==========================================

Console.WriteLine("\n========== VITAL READING ENTITY TESTS ==========");

VitalReading reading = new VitalReading(
    1001,
    1,
    "HeartRate",
    80,
    DateTime.Now
);

Console.WriteLine("\nVITAL READING DETAILS");
Console.WriteLine("----------------");
Console.WriteLine($"Reading ID: {reading.ReadingID}");
Console.WriteLine($"Device ID: {reading.DeviceID}");
Console.WriteLine($"Vital Type: {reading.VitalType}");
Console.WriteLine($"Reading Value: {reading.ReadingValue}");
Console.WriteLine($"Recorded At: {reading.RecordedAt}");

VitalReading reading2 = new VitalReading();

Console.WriteLine("\nDEFAULT VITAL READING TEST");
Console.WriteLine("----------------");
Console.WriteLine($"Reading ID: {reading2.ReadingID}");
Console.WriteLine($"Vital Type: {reading2.VitalType}");
Console.WriteLine($"Device ID: {reading2.DeviceID?.ToString() ?? "Not Assigned"}");

Console.WriteLine("\nREADING VALUE VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    reading.ReadingValue = -10;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}

Console.WriteLine("\nVITAL TYPE VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    reading.VitalType = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}


// ==========================================
// 6. ALERT ENTITY TESTS
// ==========================================

Console.WriteLine("\n========== ALERT ENTITY TESTS ==========");

Alert alert = new Alert(
    1,
    101,
    "High",
    DateTime.Now,
    "Open",
    null
);

Console.WriteLine("\nALERT DETAILS");
Console.WriteLine("----------------");
Console.WriteLine($"Alert ID: {alert.AlertID}");
Console.WriteLine($"Patient ID: {alert.PatientID}");
Console.WriteLine($"Severity: {alert.Severity}");
Console.WriteLine($"Triggered At: {alert.TriggeredAt}");
Console.WriteLine($"Status: {alert.Status}");
Console.WriteLine($"Acknowledged By: {alert.AcknowledgedBy?.ToString() ?? "Not Acknowledged"}");

Alert alert2 = new Alert();

Console.WriteLine("\nDEFAULT ALERT TEST");
Console.WriteLine("----------------");
Console.WriteLine($"Alert ID: {alert2.AlertID}");
Console.WriteLine($"Severity: {alert2.Severity}");
Console.WriteLine($"Status: {alert2.Status}");

Console.WriteLine("\nALERT SEVERITY VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    alert.Severity = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}

Console.WriteLine("\nALERT ACKNOWLEDGEMENT VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    alert.AcknowledgedBy = 0;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}


// ==========================================
// 7. CARE TEAM ASSIGNMENT ENTITY TESTS
// ==========================================

Console.WriteLine("\n========== CARE TEAM ASSIGNMENT TESTS ==========");

CareTeamAssignment assignment = new CareTeamAssignment(
    1,
    101,
    501,
    DateTime.Today
);

Console.WriteLine("\nCARE TEAM ASSIGNMENT DETAILS");
Console.WriteLine("----------------");
Console.WriteLine($"Assignment ID: {assignment.AssignmentID}");
Console.WriteLine($"Patient ID: {assignment.PatientID}");
Console.WriteLine($"Nurse ID: {assignment.NurseID}");
Console.WriteLine($"Assigned From: {assignment.AssignedFrom}");

CareTeamAssignment assignment2 = new CareTeamAssignment();

Console.WriteLine("\nDEFAULT CARE TEAM ASSIGNMENT TEST");
Console.WriteLine("----------------");
Console.WriteLine($"Assignment ID: {assignment2.AssignmentID}");
Console.WriteLine($"Patient ID: {assignment2.PatientID?.ToString() ?? "Not Assigned"}");
Console.WriteLine($"Nurse ID: {assignment2.NurseID}");
Console.WriteLine($"Assigned From: {assignment2.AssignedFrom}");

Console.WriteLine("\nNURSE ID VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    assignment.NurseID = 0;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}

Console.WriteLine("\nASSIGNED DATE VALIDATION TEST");
Console.WriteLine("----------------");

try
{
    assignment.AssignedFrom = DateTime.MinValue;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}


// ==========================================
// END OF SPRINT 2 CONSOLE DEMONSTRATION
// ==========================================

Console.WriteLine("\n==========================================");
Console.WriteLine("VITALWATCH SPRINT 2 DEMONSTRATION COMPLETED");
Console.WriteLine("==========================================");


// ==========================================
// 8. SPRINT 3 SERVICE LAYER TESTS
// ==========================================

Console.WriteLine("\n========== SPRINT 3 SERVICE LAYER TESTS ==========");

VitalWatchDataStore dataStore = new VitalWatchDataStore();

EwsDemoConfiguration ewsConfiguration =
    new EwsDemoConfiguration();

VitalWatchServiceImpl service =
    new VitalWatchServiceImpl(dataStore, ewsConfiguration);


// PATIENT ENROLLMENT

Console.WriteLine("\nPATIENT ENROLLMENT TEST");
Console.WriteLine("----------------");

service.EnrollPatient(patient);
service.EnrollPatient(patient3);

Console.WriteLine("Patients enrolled successfully.");
Console.WriteLine($"Total Patients: {dataStore.Patients.Count}");


// DEVICE ASSIGNMENT

Console.WriteLine("\nDEVICE ASSIGNMENT TEST");
Console.WriteLine("----------------");

service.AssignDevice(101, heartMonitor);
service.AssignDevice(102, pulseOximeter);

Console.WriteLine("Devices assigned successfully.");
Console.WriteLine($"Total Devices: {dataStore.Devices.Count}");


// VITAL READING

Console.WriteLine("\nVITAL READING TEST");
Console.WriteLine("----------------");

service.RecordVitalReading(
    1,
    "HeartRate",
    80,
    DateTime.Now
);

Console.WriteLine("Vital reading recorded successfully.");
Console.WriteLine($"Total Readings: {dataStore.VitalReadings.Count}");


// EARLY WARNING SCORE

Console.WriteLine("\nEARLY WARNING SCORE TEST");
Console.WriteLine("----------------");

decimal score = service.ComputeEarlyWarningScore(101);

Console.WriteLine($"Demonstration Score: {score}");


// CLINICAL ALERT

Console.WriteLine("\nCLINICAL ALERT TEST");
Console.WriteLine("----------------");

Alert newAlert = service.RaiseClinicalAlert(101, score);

Console.WriteLine($"Alert ID: {newAlert.AlertID}");
Console.WriteLine($"Patient ID: {newAlert.PatientID}");
Console.WriteLine($"Severity: {newAlert.Severity}");
Console.WriteLine($"Status: {newAlert.Status}");


// CLINICAL ALERT FAN-OUT

ClinicalAlertNotifier alertNotifier =
    new ClinicalAlertNotifier();

await alertNotifier.NotifyClinicalAlertAsync(
    newAlert,
    501,
    601
);


// ALERT ACKNOWLEDGEMENT

Console.WriteLine("\nALERT ACKNOWLEDGEMENT TEST");
Console.WriteLine("----------------");

dataStore.CareTeamAssignments.Add(assignment);

service.AcknowledgeAlert(
    newAlert.AlertID,
    501,
    DateTime.Now
);

Console.WriteLine($"Acknowledged By: {newAlert.AcknowledgedBy}");
Console.WriteLine($"Acknowledged At: {newAlert.AcknowledgedAt}");
Console.WriteLine($"Alert Status: {newAlert.Status}");


// ALERT RESOLUTION

Console.WriteLine("\nALERT RESOLUTION TEST");
Console.WriteLine("----------------");

service.ResolveAlert(newAlert.AlertID);

Console.WriteLine($"Alert Status: {newAlert.Status}");


// PATIENT DISCHARGE

Console.WriteLine("\nPATIENT DISCHARGE TEST");
Console.WriteLine("----------------");

service.DischargePatient(102);

Console.WriteLine($"Patient Status: {patient3.Status}");
Console.WriteLine($"Device Status: {pulseOximeter.Status}");


// DEVICE OFFLINE EXCEPTION

Console.WriteLine("\nDEVICE OFFLINE EXCEPTION TEST");
Console.WriteLine("----------------");

try
{
    service.RecordVitalReading(
        2,
        "OxygenLevel",
        98,
        DateTime.Now
    );
}
catch (DeviceOfflineException ex)
{
    Console.WriteLine($"Expected Exception: {ex.Message}");
}


// PATIENT NOT FOUND EXCEPTION

Console.WriteLine("\nPATIENT NOT FOUND EXCEPTION TEST");
Console.WriteLine("----------------");

try
{
    service.ComputeEarlyWarningScore(999);
}
catch (PatientNotFoundException ex)
{
    Console.WriteLine($"Expected Exception: {ex.Message}");
}

Console.WriteLine("\n==========================================");
Console.WriteLine("VITALWATCH SPRINT 3 SERVICE TESTS COMPLETED");
Console.WriteLine("==========================================");


// ==========================================
// 9. IN-MEMORY ANALYTICS TESTS
// ==========================================

Console.WriteLine("\n========== IN-MEMORY ANALYTICS TESTS ==========");

VitalWatchAnalytics analytics = new VitalWatchAnalytics();

List<Patient> monitoredPatients =
    analytics.GetPatientsByStatus(
        dataStore.Patients,
        "Monitored"
    );

Console.WriteLine("\nPATIENTS WITH MONITORED STATUS");
Console.WriteLine("----------------");

foreach (Patient p in monitoredPatients)
{
    Console.WriteLine(
        $"Patient ID: {p.PatientID}, Name: {p.FirstName} {p.LastName}, Status: {p.Status}"
    );
}

Console.WriteLine($"Total Monitored Patients: {monitoredPatients.Count}");

List<Patient> dischargedPatients =
    analytics.GetPatientsByStatus(
        dataStore.Patients,
        "Discharged"
    );

Console.WriteLine("\nPATIENTS WITH DISCHARGED STATUS");
Console.WriteLine("----------------");

Console.WriteLine($"Total Discharged Patients: {dischargedPatients.Count}");


// OPEN ALERT COUNT BY SEVERITY

Console.WriteLine("\nOPEN ALERT COUNT BY SEVERITY TEST");
Console.WriteLine("----------------");

dataStore.Alerts.Add(new Alert(
    2, 101, "High", DateTime.Now, "Open", null
));

dataStore.Alerts.Add(new Alert(
    3, 102, "High", DateTime.Now, "Open", null
));

dataStore.Alerts.Add(new Alert(
    4, 101, "Medium", DateTime.Now, "Open", null
));

Dictionary<string, int> alertCounts =
    analytics.GetOpenAlertCountBySeverity(dataStore.Alerts);

foreach (var item in alertCounts)
{
    Console.WriteLine(
        $"Severity: {item.Key}, Count: {item.Value}"
    );
}


// DISCONNECTED DEVICE TEST

Console.WriteLine("\nDISCONNECTED DEVICE TEST");
Console.WriteLine("----------------");

Dictionary<int, DateTime> lastSeen =
    new Dictionary<int, DateTime>();

lastSeen.Add(1, DateTime.Now.AddMinutes(-2));
lastSeen.Add(2, DateTime.Now.AddMinutes(-10));

List<Device> disconnectedDevices =
    analytics.GetDisconnectedDevices(
        dataStore.Devices,
        lastSeen,
        TimeSpan.FromMinutes(5)
    );

foreach (Device device in disconnectedDevices)
{
    Console.WriteLine(
        $"Device ID: {device.DeviceID}, Device Type: {device.DeviceType}"
    );
}

Console.WriteLine($"Total Disconnected Devices: {disconnectedDevices.Count}");


// HIGHEST RISK WARDS

Console.WriteLine("\nHIGHEST RISK WARDS TEST");
Console.WriteLine("----------------");

Ward riskWard2 = new Ward(2, "ICU");
Ward riskWard3 = new Ward(3, "General Ward");

dataStore.Wards.Add(riskWard2);
dataStore.Wards.Add(riskWard3);

List<WardRiskSummary> highestRiskWards =
    analytics.GetHighestRiskWards(
        dataStore.Wards,
        dataStore.Alerts,
        dataStore.Patients,
        3
    );

foreach (WardRiskSummary summary in highestRiskWards)
{
    Console.WriteLine(
        $"Ward ID: {summary.WardID}, Ward Name: {summary.WardName}, Open Alerts: {summary.OpenAlertCount}"
    );
}

Console.WriteLine($"Total High Risk Wards: {highestRiskWards.Count}");


// CONCURRENT WARD RISK AGGREGATION

// ==========================================
// CONCURRENT WARD RISK AGGREGATION
// ==========================================

Console.WriteLine("\nCONCURRENT WARD RISK AGGREGATION TEST");
Console.WriteLine("----------------");

// Create consistent snapshots of shared data.
List<Ward> wardSnapshot;
List<Alert> alertSnapshot;
List<Patient> patientSnapshot;

lock (dataStore.SyncRoot)
{
    wardSnapshot = new List<Ward>(dataStore.Wards);
    alertSnapshot = new List<Alert>(dataStore.Alerts);
    patientSnapshot = new List<Patient>(dataStore.Patients);
}

// Create concurrent ward aggregation tasks.
List<Task<List<WardRiskSummary>>> wardRiskTasks =
    new List<Task<List<WardRiskSummary>>>();

foreach (Ward currentWard in wardSnapshot)
{
    Task<List<WardRiskSummary>> wardTask =
        Task.Run(() =>
            analytics.GetHighestRiskWards(
                new List<Ward> { currentWard },
                alertSnapshot,
                patientSnapshot,
                1
            )
        );

    wardRiskTasks.Add(wardTask);
}

// Wait for all aggregation tasks.
List<WardRiskSummary>[] wardResults =
    await Task.WhenAll(wardRiskTasks);

// Combine the results.
List<WardRiskSummary> concurrentWardResults =
    new List<WardRiskSummary>();

foreach (List<WardRiskSummary> result in wardResults)
{
    concurrentWardResults.AddRange(result);
}

// Display the results.
foreach (WardRiskSummary summary in concurrentWardResults)
{
    Console.WriteLine(
        $"Ward ID: {summary.WardID}, Ward Name: {summary.WardName}, Open Alerts: {summary.OpenAlertCount}"
    );
}

Console.WriteLine(
    $"Total Wards Processed Concurrently: {wardSnapshot.Count}"
);

Console.WriteLine(
    "PASS: Concurrent ward risk aggregation completed."
);

// ==========================================
// REAL-TIME VITAL READING SIMULATION
// ==========================================

Console.WriteLine("\n========== REAL-TIME PROCESSING TESTS ==========");

VitalReadingChannel simulationChannel =
    new VitalReadingChannel(1000);

VitalReadingProducer simulationProducer =
    new VitalReadingProducer(
        1,
        "HeartRate",
        simulationChannel
    );

DeviceLastSeenTracker lastSeenTracker =
    new DeviceLastSeenTracker();

VitalReadingConsumer simulationConsumer =
    new VitalReadingConsumer(
        simulationChannel,
        service,
        lastSeenTracker
    );

VitalWatchAnalytics simulationAnalytics =
    new VitalWatchAnalytics();

ClinicalAlertNotifier disconnectNotifier =
    new ClinicalAlertNotifier();

DeviceDisconnectMonitor disconnectMonitor =
    new DeviceDisconnectMonitor(
        dataStore,
        lastSeenTracker,
        simulationAnalytics,
        disconnectNotifier);

using CancellationTokenSource simulationCancellation =
    new CancellationTokenSource();

Task consumerTask =
    simulationConsumer.StartConsumingAsync(
        simulationCancellation.Token
    );

Task disconnectMonitorTask =
    disconnectMonitor.StartMonitoringAsync(
        simulationCancellation.Token
    );

Task producerTask =
    simulationProducer.StartProducingAsync(
        simulationCancellation.Token
    );

Console.WriteLine("\nReal-time simulation started...");
Console.WriteLine("Running for 35 seconds...\n");

await Task.Delay(TimeSpan.FromSeconds(35));

simulationCancellation.Cancel();

try
{
    await Task.WhenAll(
        producerTask,
        consumerTask,
        disconnectMonitorTask
    );
}
catch (OperationCanceledException)
{
    Console.WriteLine("\nSimulation stopped successfully.");
}

Console.WriteLine(
    $"Total Readings Processed: {dataStore.VitalReadings.Count}"
);

Dictionary<int, DateTime> lastSeenSnapshot =
    lastSeenTracker.GetLastSeenSnapshot();

Console.WriteLine("\nDevice Last-Seen Timestamps:");

foreach (KeyValuePair<int, DateTime> item in lastSeenSnapshot)
{
    Console.WriteLine(
        $"Device ID: {item.Key}, Last Seen: {item.Value}"
    );
}

Console.WriteLine(
    "\n========== REAL-TIME PROCESSING TEST COMPLETED =========="
);


// ==========================================
// FIVE-MINUTE DEVICE TIMEOUT TEST
// ==========================================

Console.WriteLine("\n========== FIVE-MINUTE TIMEOUT TEST ==========");

DeviceLastSeenTracker timeoutTracker =
    new DeviceLastSeenTracker();

timeoutTracker.UpdateLastSeen(
    1,
    DateTime.Now.AddMinutes(-6)
);

timeoutTracker.UpdateLastSeen(
    2,
    DateTime.Now.AddMinutes(-1)
);

List<Device> timeoutDisconnectedDevices =
    simulationAnalytics.GetDisconnectedDevices(
        dataStore.Devices,
        timeoutTracker.GetLastSeenSnapshot(),
        TimeSpan.FromMinutes(5)
    );

foreach (Device device in timeoutDisconnectedDevices)
{
    Console.WriteLine(
        $"Disconnected Device: {device.DeviceID}, Type: {device.DeviceType}"
    );
}

Console.WriteLine(
    $"Total Disconnected Devices: {timeoutDisconnectedDevices.Count}"
);

Console.WriteLine(
    "\n========== FIVE-MINUTE TIMEOUT TEST COMPLETED =========="
);


// ==========================================
// ALERT PROCESSING LATENCY TEST
// ==========================================

Console.WriteLine("\n========== ALERT PROCESSING LATENCY TEST ==========");

DateTime latencyRecordedAt = DateTime.Now;

service.RecordVitalReading(
    1,
    "HeartRate",
    110,
    latencyRecordedAt
);

decimal latencyScore =
    service.ComputeEarlyWarningScore(101);

Alert latencyAlert =
    service.RaiseClinicalAlert(101, latencyScore);

TimeSpan processingLatency =
    latencyAlert.TriggeredAt.HasValue
        ? latencyAlert.TriggeredAt.Value - latencyRecordedAt
        : TimeSpan.Zero;

Console.WriteLine(
    $"Reading Recorded At: {latencyRecordedAt:HH:mm:ss.fff}"
);

Console.WriteLine(
    $"Alert Triggered At: {latencyAlert.TriggeredAt:HH:mm:ss.fff}"
);

Console.WriteLine(
    $"Processing Latency: {processingLatency.TotalMilliseconds:F2} ms"
);

if (processingLatency.TotalSeconds < 5)
{
    Console.WriteLine("PASS: Alert triggered within 5 seconds.");
}
else
{
    Console.WriteLine("FAIL: Alert exceeded the 5-second target.");
}

Console.WriteLine(
    "\n========== ALERT PROCESSING LATENCY TEST COMPLETED =========="
);


// ==========================================
// 300-PATIENT LOAD TEST DATA SETUP
// ==========================================

Console.WriteLine("\n========== 300-PATIENT LOAD TEST SETUP ==========");

List<Patient> loadTestPatients = new List<Patient>();

List<Device> loadTestDevices = new List<Device>();

for (int i = 1; i <= 300; i++)
{
    int loadPatientId = 1000 + i;
    int loadDeviceId = 1000 + i;

    Patient loadPatient = new Patient(
        loadPatientId,
        "LoadTest",
        $"Patient{i}",
        null
    );

    service.EnrollPatient(loadPatient);

    loadTestPatients.Add(loadPatient);

    HeartRateMonitor loadDevice = new HeartRateMonitor(
        loadDeviceId,
        loadPatientId,
        0.6m
    );

    service.AssignDevice(
        loadPatientId,
        loadDevice
    );

    loadTestDevices.Add(loadDevice);
}

Console.WriteLine($"Patients Created: {loadTestPatients.Count}");
Console.WriteLine($"Devices Created: {loadTestDevices.Count}");
Console.WriteLine($"Total Patients in Data Store: {dataStore.Patients.Count}");
Console.WriteLine($"Total Devices in Data Store: {dataStore.Devices.Count}");

Console.WriteLine(
    "\n========== LOAD TEST DATA SETUP COMPLETED =========="
);


// ==========================================
// ANALYTICS EDGE CASE TESTS
// ==========================================

// EMPTY PATIENT LIST

Console.WriteLine("\nEMPTY PATIENT LIST TEST");
Console.WriteLine("----------------");

List<Patient> emptyPatients =
    analytics.GetPatientsByStatus(
        new List<Patient>(),
        "Monitored"
    );

Console.WriteLine($"Patients Found: {emptyPatients.Count}");


// NO MATCHING PATIENT STATUS

Console.WriteLine("\nNO MATCHING PATIENT STATUS TEST");
Console.WriteLine("----------------");

List<Patient> unmatchedPatients =
    analytics.GetPatientsByStatus(
        dataStore.Patients,
        "Unknown"
    );

Console.WriteLine($"Patients Found: {unmatchedPatients.Count}");


// EMPTY ALERT LIST

Console.WriteLine("\nEMPTY ALERT LIST TEST");
Console.WriteLine("----------------");

Dictionary<string, int> emptyAlertCounts =
    analytics.GetOpenAlertCountBySeverity(
        new List<Alert>()
    );

Console.WriteLine($"Open Alert Severity Groups: {emptyAlertCounts.Count}");


// NO OPEN ALERTS

Console.WriteLine("\nNO OPEN ALERTS TEST");
Console.WriteLine("----------------");

List<Alert> closedAlerts = new List<Alert>();

closedAlerts.Add(new Alert(
    5, 101, "High", DateTime.Now, "Resolved", null
));

closedAlerts.Add(new Alert(
    6, 102, "Medium", DateTime.Now, "Acknowledged", null
));

Dictionary<string, int> noOpenAlertCounts =
    analytics.GetOpenAlertCountBySeverity(closedAlerts);

Console.WriteLine($"Open Alert Severity Groups: {noOpenAlertCounts.Count}");


// DISCONNECTED DEVICE EDGE CASES

Console.WriteLine("\n========== DISCONNECTED DEVICE EDGE CASE TESTS ==========");

List<Device> emptyDevices = new List<Device>();

List<Device> emptyDisconnectedDevices =
    analytics.GetDisconnectedDevices(
        emptyDevices,
        new Dictionary<int, DateTime>(),
        TimeSpan.FromMinutes(5)
    );

Console.WriteLine("\nEMPTY DEVICE LIST TEST");
Console.WriteLine($"Disconnected Devices: {emptyDisconnectedDevices.Count}");

List<Device> devicesWithoutLastSeen = new List<Device>();

devicesWithoutLastSeen.Add(heartMonitor);
devicesWithoutLastSeen.Add(pulseOximeter);

List<Device> devicesWithoutTimestamps =
    analytics.GetDisconnectedDevices(
        devicesWithoutLastSeen,
        new Dictionary<int, DateTime>(),
        TimeSpan.FromMinutes(5)
    );

Console.WriteLine("\nNO LAST-SEEN TIMESTAMPS TEST");
Console.WriteLine($"Disconnected Devices: {devicesWithoutTimestamps.Count}");

Dictionary<int, DateTime> recentLastSeen =
    new Dictionary<int, DateTime>();

recentLastSeen[1] = DateTime.Now.AddMinutes(-1);
recentLastSeen[2] = DateTime.Now.AddMinutes(-2);

List<Device> recentlyActiveDevices =
    analytics.GetDisconnectedDevices(
        devicesWithoutLastSeen,
        recentLastSeen,
        TimeSpan.FromMinutes(5)
    );

Console.WriteLine("\nALL DEVICES RECENTLY ACTIVE TEST");
Console.WriteLine($"Disconnected Devices: {recentlyActiveDevices.Count}");

Console.WriteLine(
    "\n========== DISCONNECTED DEVICE EDGE CASE TESTS COMPLETED =========="
);


// HIGHEST RISK WARDS EDGE CASES

Console.WriteLine("\n========== HIGHEST RISK WARDS EDGE CASE TESTS ==========");

List<WardRiskSummary> emptyWardResults =
    analytics.GetHighestRiskWards(
        new List<Ward>(),
        dataStore.Alerts,
        dataStore.Patients,
        3
    );

Console.WriteLine("\nEMPTY WARD LIST TEST");
Console.WriteLine($"High Risk Wards Found: {emptyWardResults.Count}");

List<Alert> resolvedAlerts = new List<Alert>();

resolvedAlerts.Add(new Alert(
    10, 101, "High", DateTime.Now, "Resolved", null
));

resolvedAlerts.Add(new Alert(
    11, 102, "Medium", DateTime.Now, "Acknowledged", null
));

List<WardRiskSummary> noOpenAlertResults =
    analytics.GetHighestRiskWards(
        dataStore.Wards,
        resolvedAlerts,
        dataStore.Patients,
        3
    );

Console.WriteLine("\nNO OPEN ALERTS TEST");
Console.WriteLine($"High Risk Wards Found: {noOpenAlertResults.Count}");

List<Patient> patientsWithoutWard = new List<Patient>();

patientsWithoutWard.Add(
    new Patient(201, "Test", "Patient", null)
);

List<Alert> alertsForUnassignedPatient = new List<Alert>();

alertsForUnassignedPatient.Add(new Alert(
    12, 201, "High", DateTime.Now, "Open", null
));

List<WardRiskSummary> noMatchingWardResults =
    analytics.GetHighestRiskWards(
        dataStore.Wards,
        alertsForUnassignedPatient,
        patientsWithoutWard,
        3
    );

Console.WriteLine("\nNO MATCHING PATIENT WARD TEST");
Console.WriteLine($"High Risk Wards Found: {noMatchingWardResults.Count}");

List<WardRiskSummary> topNResults =
    analytics.GetHighestRiskWards(
        dataStore.Wards,
        dataStore.Alerts,
        dataStore.Patients,
        10
    );

Console.WriteLine("\nTOP N GREATER THAN AVAILABLE WARDS TEST");
Console.WriteLine($"Available Wards: {dataStore.Wards.Count}");
Console.WriteLine($"High Risk Wards Returned: {topNResults.Count}");

Console.WriteLine("\nINVALID TOP N TEST");

try
{
    analytics.GetHighestRiskWards(
        dataStore.Wards,
        dataStore.Alerts,
        dataStore.Patients,
        0
    );

    Console.WriteLine("FAIL: Expected an exception for topN = 0.");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Expected Exception: {ex.Message}");
}

List<WardRiskSummary> emptyPatientResults =
    analytics.GetHighestRiskWards(
        dataStore.Wards,
        dataStore.Alerts,
        new List<Patient>(),
        3
    );

Console.WriteLine("\nEMPTY PATIENT LIST TEST");
Console.WriteLine($"High Risk Wards Found: {emptyPatientResults.Count}");

Console.WriteLine(
    "\n========== HIGHEST RISK WARDS EDGE CASE TESTS COMPLETED =========="
);


// ============================================
// SPRINT 3 - 300 PATIENT REAL-TIME LOAD TEST
// ============================================

Console.WriteLine();
Console.WriteLine("====================================");
Console.WriteLine("300 PATIENT REAL-TIME LOAD TEST");
Console.WriteLine("====================================");

VitalReadingChannel loadChannel =
    new VitalReadingChannel(10000);

DeviceLastSeenTracker loadLastSeenTracker =
    new DeviceLastSeenTracker();

VitalReadingConsumer loadConsumer =
    new VitalReadingConsumer(
        loadChannel,
        service,
        loadLastSeenTracker
    );

using CancellationTokenSource loadCancellation =
    new CancellationTokenSource();

List<Task> loadTasks = new List<Task>();

// Start the single consumer
Task loadConsumerTask =
    loadConsumer.StartConsumingAsync(
        loadCancellation.Token
    );

loadTasks.Add(loadConsumerTask);

// Start one producer for every load-test device
foreach (Device device in loadTestDevices)
{
    VitalReadingProducer loadProducer =
        new VitalReadingProducer(
            device.DeviceID,
            "HeartRate",
            loadChannel
        );

    // Different variable name avoids conflict with producerTask above
    Task loadProducerTask =
        loadProducer.StartProducingAsync(
            loadCancellation.Token
        );

    loadTasks.Add(loadProducerTask);
}

Console.WriteLine(
    $"Started {loadTestDevices.Count} reading producers."
);

Console.WriteLine("Simulation duration: 35 seconds.");

DateTime loadStartTime = DateTime.Now;

await Task.Delay(TimeSpan.FromSeconds(35));

loadCancellation.Cancel();

try
{
    await Task.WhenAll(loadTasks);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Load simulation cancelled successfully.");
}

DateTime loadEndTime = DateTime.Now;

Console.WriteLine();
Console.WriteLine("========== LOAD TEST RESULTS ==========");

Console.WriteLine($"Patients simulated: {loadTestPatients.Count}");
Console.WriteLine($"Devices simulated: {loadTestDevices.Count}");

Console.WriteLine(
    $"Simulation duration: {(loadEndTime - loadStartTime).TotalSeconds:F2} seconds"
);

Console.WriteLine(
    $"Total readings recorded: {dataStore.VitalReadings.Count}"
);

Console.WriteLine(
    $"Total alerts generated: {dataStore.Alerts.Count}"
);

if (service.LastAlertProcessingLatency.HasValue)
{
    Console.WriteLine(
        $"Last alert processing latency: {service.LastAlertProcessingLatency.Value.TotalMilliseconds:F2} ms"
    );
}
else
{
    Console.WriteLine(
        "No clinical alert was generated during the load test."
    );
}

Console.WriteLine("=======================================");

Console.WriteLine("\n====================================");
Console.WriteLine("DEVICE DISCONNECTION NOTIFICATION TEST");
Console.WriteLine("====================================");

VitalWatchDataStore offlineTestStore =
    new VitalWatchDataStore();

DeviceLastSeenTracker offlineTracker =
    new DeviceLastSeenTracker();

VitalWatchAnalytics offlineAnalytics =
    new VitalWatchAnalytics();

ClinicalAlertNotifier offlineNotifier =
    new ClinicalAlertNotifier();

Patient offlinePatient =
    new Patient(9001, "Test", "Patient", null);

HeartRateMonitor offlineDevice =
    new HeartRateMonitor(9001, 9001, 0.6m);

offlineTestStore.Patients.Add(offlinePatient);
offlineTestStore.Devices.Add(offlineDevice);

// Simulate a device that stopped sending readings six minutes ago.
offlineTracker.UpdateLastSeen(
    9001,
    DateTime.Now.AddMinutes(-6));

var offlineDevices = offlineAnalytics.GetDisconnectedDevices(
    offlineTestStore.Devices,
    offlineTracker.GetLastSeenSnapshot(),
    TimeSpan.FromMinutes(5));

Console.WriteLine(
    $"Disconnected devices detected: {offlineDevices.Count}");

if (offlineDevices.Any(d => d.DeviceID == 9001))
{
    Console.WriteLine("PASS: Five-minute offline detection.");

    await offlineNotifier.NotifyDeviceDisconnectionAsync(
        9001,
        9001,
        501,
        601);
}
else
{
    Console.WriteLine("FAIL: Offline device was not detected.");
}

Console.WriteLine("\n====================================");
Console.WriteLine("CONCURRENT CLINICAL ALERT FAN-OUT TEST");
Console.WriteLine("====================================");

ClinicalAlertNotifier fanOutNotifier =
    new ClinicalAlertNotifier();

Alert fanOutAlert = new Alert(
    9901,
    101,
    "Critical",
    DateTime.Now,
    "Open",
    null
);

DateTime fanOutStart = DateTime.Now;

await fanOutNotifier.NotifyClinicalAlertAsync(
    fanOutAlert,
    501,
    601);

TimeSpan fanOutDuration =
    DateTime.Now - fanOutStart;

Console.WriteLine(
    $"Notification fan-out duration: {fanOutDuration.TotalMilliseconds:F2} ms");

Console.WriteLine(
    fanOutDuration.TotalMilliseconds < 900
        ? "PASS: Notifications executed concurrently."
        : "CHECK: Notification execution took longer than expected.");

Console.WriteLine("\n====================================");
Console.WriteLine("ALERT PROCESSING LATENCY VERIFICATION");
Console.WriteLine("====================================");

VitalWatchDataStore latencyTestStore =
    new VitalWatchDataStore();

EwsDemoConfiguration latencyConfiguration =
    new EwsDemoConfiguration();

VitalWatchServiceImpl latencyService =
    new VitalWatchServiceImpl(
        latencyTestStore,
        latencyConfiguration);

Patient latencyPatient =
    new Patient(9501, "Latency", "Test", null);

HeartRateMonitor latencyDevice =
    new HeartRateMonitor(9501, 9501, 0.6m);

latencyService.EnrollPatient(latencyPatient);

latencyService.AssignDevice(
    9501,
    latencyDevice);

// Add four high readings so the next reading triggers an alert.
for (int i = 0; i < 4; i++)
{
    latencyService.RecordVitalReading(
        9501,
        "HeartRate",
        110,
        DateTime.Now.AddSeconds(-4 + i));
}

bool latencyAlertCreated =
    latencyService.ProcessReadingAndEvaluateAlert(
        9501,
        "HeartRate",
        110,
        DateTime.Now);

Console.WriteLine(
    $"Alert generated: {latencyAlertCreated}");

if (latencyService.LastAlertProcessingLatency.HasValue)
{
    double latency =
        latencyService.LastAlertProcessingLatency.Value.TotalMilliseconds;

    Console.WriteLine(
        $"Actual processing execution time: {latency:F4} ms");

    Console.WriteLine(
        latency < 5000
            ? "PASS: Alert processing completed within 5 seconds."
            : "FAIL: Alert processing exceeded 5 seconds.");
}
else
{
    Console.WriteLine(
        "FAIL: Alert processing latency was not recorded.");
}

Console.WriteLine("\n====================================");
Console.WriteLine("REAL-TIME ALERT PIPELINE INTEGRATION TEST");
Console.WriteLine("====================================");

VitalWatchDataStore pipelineStore =
    new VitalWatchDataStore();

EwsDemoConfiguration pipelineConfiguration =
    new EwsDemoConfiguration();

VitalWatchServiceImpl pipelineService =
    new VitalWatchServiceImpl(
        pipelineStore,
        pipelineConfiguration);

VitalReadingChannel pipelineChannel =
    new VitalReadingChannel(100);

DeviceLastSeenTracker pipelineTracker =
    new DeviceLastSeenTracker();

VitalReadingConsumer pipelineConsumer =
    new VitalReadingConsumer(
        pipelineChannel,
        pipelineService,
        pipelineTracker);

// Create a test patient and device
Patient pipelinePatient =
    new Patient(9601, "Pipeline", "Test", null);

HeartRateMonitor pipelineDevice =
    new HeartRateMonitor(9601, 9601, 0.6m);

pipelineService.EnrollPatient(pipelinePatient);

pipelineService.AssignDevice(
    9601,
    pipelineDevice);

// Start the consumer
CancellationTokenSource pipelineCancellation =
    new CancellationTokenSource();

Task pipelineConsumerTask =
    pipelineConsumer.StartConsumingAsync(
        pipelineCancellation.Token);

// Send a deterministic high reading through the channel
VitalReadingMessage pipelineMessage =
    new VitalReadingMessage(
        9601,
        "HeartRate",
        110,
        DateTime.Now);

await pipelineChannel.ReadingChannel.Writer.WriteAsync(
    pipelineMessage);

// Complete the channel so the consumer finishes naturally
pipelineChannel.ReadingChannel.Writer.Complete();

await pipelineConsumerTask;

int pipelineAlertCount = pipelineStore.Alerts.Count;

Console.WriteLine(
    $"Readings processed: {pipelineStore.VitalReadings.Count}");

Console.WriteLine(
    $"Alerts generated: {pipelineAlertCount}");

Console.WriteLine(
    pipelineAlertCount > 0
        ? "PASS: Real-time consumer generated a clinical alert."
        : "FAIL: Real-time clinical alert was not generated.");

Console.WriteLine(
    pipelineTracker.GetLastSeenSnapshot().ContainsKey(9601)
        ? "PASS: Device last-seen timestamp updated."
        : "FAIL: Device last-seen timestamp not updated.");

pipelineCancellation.Dispose();


Console.WriteLine("\n========== DATABASE CONNECTION TEST ==========");

try
{
    SqlConnection connection = DBConnection.GetConnection();

    Console.WriteLine("Database connection established successfully!");
    Console.WriteLine($"Server: {connection.DataSource}");
    Console.WriteLine($"Database: {connection.Database}");
    Console.WriteLine($"Connection State: {connection.State}");

    connection.Close();

    Console.WriteLine("Database connection closed successfully.");
}
catch (SqlException ex)
{
    Console.WriteLine($"Database Connection Error: {ex.Message}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Configuration Error: {ex.Message}");
}

Console.WriteLine("===============================================");

// ==========================================
// START SPRINT 4 MAIN MODULE
// ==========================================


// ==========================================
// START SPRINT 4 MAIN MODULE
// ==========================================

Console.WriteLine(
    "\n========== STARTING VITALWATCH SPRINT 4 ==========");

// Create DAO object for SQL Server
IVitalWatchDao databaseDao =
    new VitalWatchDaoImpl();

// Create database-backed service
IVitalWatchService databaseService =
    new VitalWatchServiceImpl(databaseDao);

// Inject service into MainModule
MainModule sprint4MainModule =
    new MainModule(databaseService);

// Start Sprint 4 application
sprint4MainModule.Run();
*/


using System;

using VitalWatch.dao;
using VitalWatch.services;
using VitalWatch.main;

// ==========================================
// START VITALWATCH APPLICATION
// ==========================================

Console.WriteLine("\n==========================================");
Console.WriteLine("              VITALWATCH");
Console.WriteLine("       Patient Vital Monitoring System");
Console.WriteLine("==========================================");

try
{
    // Step 1: Create DAO object for SQL Server
    IVitalWatchDao databaseDao =
        new VitalWatchDaoImpl();

    // Step 2: Create database-backed service
    IVitalWatchService databaseService =
        new VitalWatchServiceImpl(databaseDao);

    // Step 3: Inject service into MainModule
    MainModule mainModule =
        new MainModule(databaseService);

    // Step 4: Start the application
    mainModule.Run();
}
catch (Exception ex)
{
    Console.WriteLine("\nUnable to start VitalWatch.");
    Console.WriteLine($"Error: {ex.Message}");
}
