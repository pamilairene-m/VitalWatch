
using NUnit.Framework;
using Moq;
using VitalWatch.dao;
using VitalWatch.entity;
using VitalWatch.services;
using VitalWatch.exception;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace VitalWatch.Tests
{
    public class VitalWatchServiceTests
    {
        [Test]
        public void EnrollPatient_ValidPatient_AddsPatientThroughDao()
        {
            // Arrange
            Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

            VitalWatchServiceImpl service =
                new VitalWatchServiceImpl(mockDao.Object);

            Patient patient = new Patient(
                101,
                "John",
                "David",
                2
            );

            // Act
            service.EnrollPatient(patient);

            // Assert
            mockDao.Verify(
                dao => dao.AddPatient(
                    It.Is<Patient>(p =>
                        p.PatientID == 101 &&
                        p.FirstName == "John" &&
                        p.LastName == "David"
                    )
                ),
                Times.Once
            );
        }

        [Test]
public void EnrollPatient_NullPatient_ThrowsArgumentNullException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    // Act and Assert
    Assert.Throws<ArgumentNullException>(
        () => service.EnrollPatient(null!)
    );

    // Verify that DAO was not called
    mockDao.Verify(
        dao => dao.AddPatient(It.IsAny<Patient>()),
        Times.Never
    );
}


[Test]
public void AssignDevice_UnknownPatient_ThrowsPatientNotFoundException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 999;

    HeartRateMonitor device = new HeartRateMonitor(1, null);

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns((Patient?)null);

    // Act
    PatientNotFoundException exception =
        Assert.Throws<PatientNotFoundException>(
            () => service.AssignDevice(patientId, device)
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Patient 999 was not found.")
    );

    mockDao.Verify(
        dao => dao.GetPatientById(patientId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.AddDevice(It.IsAny<Device>()),
        Times.Never
    );
}  
[Test]
public void AssignDevice_ValidPatient_AddsDeviceThroughDao()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 101;

    Patient patient = new Patient(
        patientId,
        "John",
        "David",
        2
    );

    HeartRateMonitor device = new HeartRateMonitor(1, null);

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns(patient);

    // Act
    service.AssignDevice(patientId, device);

    // Assert
    Assert.That(device.PatientID, Is.EqualTo(patientId));

    mockDao.Verify(
        dao => dao.AddDevice(
            It.Is<Device>(d => d.PatientID == patientId)
        ),
        Times.Once
    );
}


  [Test]
public void AssignDevice_InactiveDevice_ThrowsInvalidOperationException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 101;

    Patient patient = new Patient(
        patientId,
        "John",
        "David",
        2
    );

    HeartRateMonitor device = new HeartRateMonitor(1, null);
    device.Status = "Inactive";

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns(patient);

    // Act and Assert
    InvalidOperationException exception =
        Assert.Throws<InvalidOperationException>(
            () => service.AssignDevice(patientId, device)
        )!;

    Assert.That(
        exception.Message,
        Is.EqualTo("Only active devices can be assigned.")
    );

    mockDao.Verify(
        dao => dao.AddDevice(It.IsAny<Device>()),
        Times.Never
    );
}
[Test]
public void RecordVitalReading_OfflineDevice_ThrowsDeviceOfflineException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int deviceId = 1;

    HeartRateMonitor device = new HeartRateMonitor(
        deviceId,
        101,
        1.0m,
        "Inactive"
    );

    mockDao.Setup(dao => dao.GetDeviceById(deviceId))
           .Returns(device);

    // Act
    DeviceOfflineException exception =
        Assert.Throws<DeviceOfflineException>(
            () => service.RecordVitalReading(
                deviceId,
                "HeartRate",
                80,
                DateTime.Now
            )
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Device 1 is offline.")
    );

    mockDao.Verify(
        dao => dao.GetDeviceById(deviceId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.AddVitalReadings(
            It.IsAny<IReadOnlyCollection<VitalReading>>()
        ),
        Times.Never
    );
}
  [Test]
public void RecordVitalReading_ActiveDevice_SavesReadingThroughDao()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int deviceId = 1;

    HeartRateMonitor device = new HeartRateMonitor(
        deviceId,
        101,
        1.0m,
        "Active"
    );

    DateTime recordedAt = DateTime.Now;

    mockDao.Setup(dao => dao.GetDeviceById(deviceId))
           .Returns(device);

    mockDao.Setup(dao => dao.GetPatientById(101))
           .Returns(new Patient(101, "John", "David", 2));

    // Act
    service.RecordVitalReading(
        deviceId,
        "HeartRate",
        80,
        recordedAt
    );

    // Assert
    mockDao.Verify(
        dao => dao.AddVitalReadings(
            It.Is<IReadOnlyCollection<VitalReading>>(
                readings =>
                    readings.Count == 1 &&
                    readings.First().DeviceID == deviceId &&
                    readings.First().VitalType == "HeartRate" &&
                    readings.First().ReadingValue == 80 &&
                    readings.First().RecordedAt == recordedAt
            )
        ),
        Times.Once
    );
}
[Test]
public void RecordVitalReading_UnknownDevice_ThrowsInvalidOperationException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int deviceId = 999;

    mockDao.Setup(dao => dao.GetDeviceById(deviceId))
           .Returns((Device?)null);

    // Act
    InvalidOperationException exception =
        Assert.Throws<InvalidOperationException>(
            () => service.RecordVitalReading(
                deviceId,
                "HeartRate",
                80,
                DateTime.Now
            )
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Device 999 was not found.")
    );

    mockDao.Verify(
        dao => dao.GetDeviceById(deviceId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.AddVitalReadings(
            It.IsAny<IReadOnlyCollection<VitalReading>>()
        ),
        Times.Never
    );
}
[Test]
public void RecordVitalReading_UnassignedDevice_ThrowsPatientNotFoundException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int deviceId = 1;

    HeartRateMonitor device = new HeartRateMonitor(
        deviceId,
        null,
        1.0m,
        "Active"
    );

    mockDao.Setup(dao => dao.GetDeviceById(deviceId))
           .Returns(device);

    // Act
    PatientNotFoundException exception =
        Assert.Throws<PatientNotFoundException>(
            () => service.RecordVitalReading(
                deviceId,
                "HeartRate",
                80,
                DateTime.Now
            )
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("No patient is assigned to this device.")
    );

    mockDao.Verify(
        dao => dao.GetDeviceById(deviceId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.GetPatientById(It.IsAny<int>()),
        Times.Never
    );

    mockDao.Verify(
        dao => dao.AddVitalReadings(
            It.IsAny<IReadOnlyCollection<VitalReading>>()
        ),
        Times.Never
    );
}

[Test]
public void ComputeEarlyWarningScore_UnknownPatient_ThrowsPatientNotFoundException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 999;

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns((Patient?)null);

    // Act
    PatientNotFoundException exception =
        Assert.Throws<PatientNotFoundException>(
            () => service.ComputeEarlyWarningScore(patientId)
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Patient 999 was not found.")
    );

    mockDao.Verify(
        dao => dao.GetPatientById(patientId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.GetRecentHeartRateReadings(
            It.IsAny<int>(),
            It.IsAny<int>()
        ),
        Times.Never
    );
}
[Test]
public void ComputeEarlyWarningScore_NoReadings_ReturnsZero()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 101;

    Patient patient = new Patient(
        patientId,
        "John",
        "David",
        2
    );

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns(patient);

    mockDao.Setup(dao => dao.GetRecentHeartRateReadings(patientId, 5))
           .Returns(new List<VitalReading>());

    // Act
    decimal score = service.ComputeEarlyWarningScore(patientId);

    // Assert
    Assert.That(score, Is.EqualTo(0));

    mockDao.Verify(
        dao => dao.GetPatientById(patientId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.GetRecentHeartRateReadings(patientId, 5),
        Times.Once
    );
}

[Test]
public void ComputeEarlyWarningScore_WithReadings_ReturnsCorrectScore()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 101;

    Patient patient = new Patient(
        patientId,
        "John",
        "David",
        2
    );

    List<VitalReading> readings = new List<VitalReading>
    {
        new VitalReading(1, 1, "HeartRate", 100, DateTime.Now),
        new VitalReading(2, 1, "HeartRate", 110, DateTime.Now)
    };

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns(patient);

    mockDao.Setup(dao => dao.GetRecentHeartRateReadings(patientId, 5))
           .Returns(readings);

    // Act
    decimal score = service.ComputeEarlyWarningScore(patientId);

    // Assert
    Assert.That(score, Is.EqualTo(6));

    mockDao.Verify(
        dao => dao.GetRecentHeartRateReadings(patientId, 5),
        Times.Once
    );
}

[TestCase(80, 0)]
[TestCase(90, 0)]
[TestCase(100, 4)]
[TestCase(115, 10)]
[TestCase(120, 10)]
public void ComputeEarlyWarningScore_BoundaryValues_ReturnsExpectedScore(
    decimal heartRate,
    decimal expectedScore)
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 101;

    Patient patient = new Patient(
        patientId,
        "John",
        "David",
        2
    );

    List<VitalReading> readings = new List<VitalReading>
    {
        new VitalReading(1, 1, "HeartRate", heartRate, DateTime.Now),
        new VitalReading(2, 1, "HeartRate", heartRate, DateTime.Now)
    };

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns(patient);

    mockDao.Setup(dao => dao.GetRecentHeartRateReadings(patientId, 5))
           .Returns(readings);

    // Act
    decimal actualScore = service.ComputeEarlyWarningScore(patientId);

    // Assert
    Assert.That(actualScore, Is.EqualTo(expectedScore));
}
  
[Test]
public void RaiseClinicalAlert_ValidPatient_CreatesAlertThroughDao()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 101;
    int generatedAlertId = 501;
    decimal score = 9;

    Patient patient = new Patient(
        patientId,
        "John",
        "David",
        2
    );

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns(patient);

    mockDao.Setup(dao => dao.AddAlert(It.IsAny<Alert>()))
           .Returns(generatedAlertId);

    // Act
    Alert alert = service.RaiseClinicalAlert(patientId, score);

    // Assert
    Assert.That(alert.AlertID, Is.EqualTo(generatedAlertId));
    Assert.That(alert.PatientID, Is.EqualTo(patientId));
    Assert.That(alert.Severity, Is.EqualTo("Critical"));
    Assert.That(alert.Status, Is.EqualTo("Open"));
    Assert.That(alert.TriggeredAt, Is.Not.Null);
    Assert.That(alert.AcknowledgedBy, Is.Null);

    mockDao.Verify(
        dao => dao.AddAlert(
            It.Is<Alert>(a =>
                a.PatientID == patientId &&
                a.Severity == "Critical" &&
                a.Status == "Open"
            )
        ),
        Times.Once
    );
}
[Test]
public void RaiseClinicalAlert_UnknownPatient_ThrowsPatientNotFoundException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 999;
    decimal score = 9;

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns((Patient?)null);

    // Act
    PatientNotFoundException exception =
        Assert.Throws<PatientNotFoundException>(
            () => service.RaiseClinicalAlert(patientId, score)
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Patient 999 was not found.")
    );

    mockDao.Verify(
        dao => dao.AddAlert(It.IsAny<Alert>()),
        Times.Never
    );
}
[Test]
public void AcknowledgeAlert_ValidNurse_UpdatesAlertThroughDao()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int alertId = 501;
    int patientId = 101;
    int nurseId = 501;

    DateTime acknowledgedAt = new DateTime(2026, 12, 12, 10, 30, 0);

    Alert alert = new Alert(
        alertId,
        patientId,
        "Critical",
        DateTime.Now,
        "Open",
        null
    );

    mockDao.Setup(dao => dao.GetAlertById(alertId))
           .Returns(alert);

    mockDao.Setup(dao =>
        dao.IsNurseAssignedToPatient(patientId, nurseId))
        .Returns(true);

    // Act
    service.AcknowledgeAlert(
        alertId,
        nurseId,
        acknowledgedAt
    );

    // Assert
    mockDao.Verify(
        dao => dao.GetAlertById(alertId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.IsNurseAssignedToPatient(patientId, nurseId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.AcknowledgeAlert(
            alertId,
            nurseId,
            acknowledgedAt
        ),
        Times.Once
    );
}

[Test]
public void AcknowledgeAlert_UnassignedNurse_ThrowsInvalidOperationException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int alertId = 501;
    int patientId = 101;
    int nurseId = 502;

    DateTime acknowledgedAt = new DateTime(2026, 12, 12, 10, 30, 0);

    Alert alert = new Alert(
        alertId,
        patientId,
        "Critical",
        DateTime.Now,
        "Open",
        null
    );

    mockDao.Setup(dao => dao.GetAlertById(alertId))
           .Returns(alert);

    mockDao.Setup(dao =>
        dao.IsNurseAssignedToPatient(patientId, nurseId))
        .Returns(false);

    // Act
    InvalidOperationException exception =
        Assert.Throws<InvalidOperationException>(
            () => service.AcknowledgeAlert(
                alertId,
                nurseId,
                acknowledgedAt
            )
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("This nurse is not assigned to the patient.")
    );

    mockDao.Verify(
        dao => dao.AcknowledgeAlert(
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<DateTime>()
        ),
        Times.Never
    );
}

[Test]
public void ResolveAlert_ExistingAlert_UpdatesAlertThroughDao()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int alertId = 501;

    Alert alert = new Alert(
        alertId,
        101,
        "Critical",
        DateTime.Now,
        "Open",
        null
    );

    mockDao.Setup(dao => dao.GetAlertById(alertId))
           .Returns(alert);

    // Act
    service.ResolveAlert(alertId);

    // Assert
    mockDao.Verify(
        dao => dao.GetAlertById(alertId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.ResolveAlert(alertId),
        Times.Once
    );
}

[Test]
public void ResolveAlert_AlreadyResolved_ThrowsInvalidOperationException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int alertId = 501;

    Alert alert = new Alert(
        alertId,
        101,
        "Critical",
        DateTime.Now,
        "Resolved",
        null
    );

    mockDao.Setup(dao => dao.GetAlertById(alertId))
           .Returns(alert);

    // Act
    InvalidOperationException exception =
        Assert.Throws<InvalidOperationException>(
            () => service.ResolveAlert(alertId)
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Alert is already resolved.")
    );

    mockDao.Verify(
        dao => dao.ResolveAlert(alertId),
        Times.Never
    );
}

[Test]
public void DischargePatient_ExistingPatient_UpdatesPatientThroughDao()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 101;

    Patient patient = new Patient(
        patientId,
        "John",
        "David",
        2
    );

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns(patient);

    // Act
    service.DischargePatient(patientId);

    // Assert
    mockDao.Verify(
        dao => dao.GetPatientById(patientId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.DischargePatient(patientId),
        Times.Once
    );
}
[Test]
public void DischargePatient_UnknownPatient_ThrowsPatientNotFoundException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 999;

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns((Patient?)null);

    // Act
    PatientNotFoundException exception =
        Assert.Throws<PatientNotFoundException>(
            () => service.DischargePatient(patientId)
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Patient 999 was not found.")
    );

    mockDao.Verify(
        dao => dao.DischargePatient(patientId),
        Times.Never
    );
}
[Test]
public void ResolveAlert_UnknownAlert_ThrowsInvalidOperationException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int alertId = 999;

    mockDao.Setup(dao => dao.GetAlertById(alertId))
           .Returns((Alert?)null);

    // Act
    InvalidOperationException exception =
        Assert.Throws<InvalidOperationException>(
            () => service.ResolveAlert(alertId)
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Alert 999 was not found.")
    );

    mockDao.Verify(
        dao => dao.ResolveAlert(alertId),
        Times.Never
    );
}
[Test]
public void AcknowledgeAlert_UnknownAlert_ThrowsInvalidOperationException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int alertId = 999;
    int nurseId = 501;
    DateTime acknowledgedAt = DateTime.Now;

    mockDao.Setup(dao => dao.GetAlertById(alertId))
           .Returns((Alert?)null);

    // Act
    InvalidOperationException exception =
        Assert.Throws<InvalidOperationException>(
            () => service.AcknowledgeAlert(
                alertId,
                nurseId,
                acknowledgedAt
            )
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Alert 999 was not found.")
    );

    mockDao.Verify(
        dao => dao.AcknowledgeAlert(
            alertId,
            nurseId,
            It.IsAny<DateTime>()
        ),
        Times.Never
    );
}
 
[Test]
public void AcknowledgeAlert_AlreadyAcknowledged_ThrowsInvalidOperationException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int alertId = 501;
    int nurseId = 501;
    int patientId = 101;

    DateTime acknowledgedAt = DateTime.Now;

    Alert alert = new Alert(
        alertId,
        patientId,
        "Critical",
        DateTime.Now,
        "Acknowledged",
        nurseId
    );

    mockDao.Setup(dao => dao.GetAlertById(alertId))
           .Returns(alert);

    // Act
    InvalidOperationException exception =
        Assert.Throws<InvalidOperationException>(
            () => service.AcknowledgeAlert(
                alertId,
                nurseId,
                acknowledgedAt
            )
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Only open alerts can be acknowledged.")
    );

    mockDao.Verify(
        dao => dao.IsNurseAssignedToPatient(
            It.IsAny<int>(),
            It.IsAny<int>()
        ),
        Times.Never
    );

    mockDao.Verify(
        dao => dao.AcknowledgeAlert(
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<DateTime>()
        ),
        Times.Never
    );
}

[Test]
public void AcknowledgeAlert_AlertWithoutPatient_ThrowsPatientNotFoundException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int alertId = 501;
    int nurseId = 501;

    Alert alert = new Alert(
        alertId,
        null,
        "Critical",
        DateTime.Now,
        "Open",
        null
    );

    mockDao.Setup(dao => dao.GetAlertById(alertId))
           .Returns(alert);

    // Act
    PatientNotFoundException exception =
        Assert.Throws<PatientNotFoundException>(
            () => service.AcknowledgeAlert(
                alertId,
                nurseId,
                DateTime.Now
            )
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("The alert is not associated with a patient.")
    );

    mockDao.Verify(
        dao => dao.IsNurseAssignedToPatient(
            It.IsAny<int>(),
            It.IsAny<int>()
        ),
        Times.Never
    );

    mockDao.Verify(
        dao => dao.AcknowledgeAlert(
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<DateTime>()
        ),
        Times.Never
    );
}
[Test]
public void AssignDevice_NullDevice_ThrowsArgumentNullException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    // Act
    Assert.Throws<ArgumentNullException>(
        () => service.AssignDevice(101, null!)
    );

    // Assert
    mockDao.Verify(
        dao => dao.GetPatientById(It.IsAny<int>()),
        Times.Never
    );

    mockDao.Verify(
        dao => dao.AddDevice(It.IsAny<Device>()),
        Times.Never
    );
}



[TestCase(1, "Low")]
[TestCase(2, "Medium")]
[TestCase(5, "High")]
[TestCase(7.99, "High")]
[TestCase(8, "Critical")]
[TestCase(8.01, "Critical")]
[Test]
public void RaiseClinicalAlert_SeverityBoundaries_ReturnsExpectedSeverity(
    decimal score,
    string expectedSeverity)
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int patientId = 101;

    Patient patient = new Patient(
        patientId,
        "John",
        "David",
        2
    );

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns(patient);

    mockDao.Setup(dao => dao.AddAlert(It.IsAny<Alert>()))
           .Returns(501);

    // Act
    Alert alert = service.RaiseClinicalAlert(patientId, score);

    // Assert
    Assert.That(
        alert.Severity,
        Is.EqualTo(expectedSeverity)
    );

    mockDao.Verify(
        dao => dao.AddAlert(
            It.Is<Alert>(a => a.Severity == expectedSeverity)
        ),
        Times.Once
    );
}


[Test]
public void RecordVitalReading_UnknownPatient_ThrowsPatientNotFoundException()
{
    // Arrange
    Mock<IVitalWatchDao> mockDao = new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    int deviceId = 1;
    int patientId = 999;

    HeartRateMonitor device = new HeartRateMonitor(
        deviceId,
        patientId,
        1.0m,
        "Active"
    );

    mockDao.Setup(dao => dao.GetDeviceById(deviceId))
           .Returns(device);

    mockDao.Setup(dao => dao.GetPatientById(patientId))
           .Returns((Patient?)null);

    // Act
    PatientNotFoundException exception =
        Assert.Throws<PatientNotFoundException>(
            () => service.RecordVitalReading(
                deviceId,
                "HeartRate",
                80,
                DateTime.Now
            )
        )!;

    // Assert
    Assert.That(
        exception.Message,
        Is.EqualTo("Patient 999 was not found.")
    );

    mockDao.Verify(
        dao => dao.GetDeviceById(deviceId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.GetPatientById(patientId),
        Times.Once
    );

    mockDao.Verify(
        dao => dao.AddVitalReadings(
            It.IsAny<IReadOnlyCollection<VitalReading>>()
        ),
        Times.Never
    );
}

        // TC03: Detect devices with stale or missing readings
        [Test]
        public void GetDisconnectedDevices_StaleAndMissingReadings_ReturnsDisconnectedDevices()
        {
            // Arrange
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            List<Device> devices = new List<Device>
            {
                new HeartRateMonitor(1, 101),
                new PulseOximeter(2, 102),
                new HeartRateMonitor(3, 103)
            };

            Dictionary<int, DateTime> lastSeen =
                new Dictionary<int, DateTime>
                {
                    { 1, DateTime.Now },
                    { 2, DateTime.Now.AddMinutes(-6) }
                };

            // Act
            List<Device> result = analytics.GetDisconnectedDevices(
                devices,
                lastSeen,
                TimeSpan.FromMinutes(5));

            // Assert
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.Any(d => d.DeviceID == 2), Is.True);
            Assert.That(result.Any(d => d.DeviceID == 3), Is.True);
            Assert.That(result.Any(d => d.DeviceID == 1), Is.False);
        }

        // TC06: Test polymorphic weighted contribution
        [Test]
        public void CalculateWeightedContribution_MixedDevices_ReturnsCorrectContributions()
        {
            // Arrange
            Device[] devices =
            {
                new HeartRateMonitor(1, 101, 0.6m),
                new PulseOximeter(2, 101, 0.4m)
            };

            decimal totalContribution = 0;

            // Act
            foreach (Device device in devices)
            {
                decimal contribution =
                    device.CalculateWeightedContribution(
                        80,
                        device.Weight);

                totalContribution += contribution;
            }

            // Assert
            Assert.That(
                devices[0].CalculateWeightedContribution(
                    80, devices[0].Weight),
                Is.EqualTo(48.0m));

            Assert.That(
                devices[1].CalculateWeightedContribution(
                    80, devices[1].Weight),
                Is.EqualTo(32.0m));

            Assert.That(totalContribution, Is.EqualTo(80.0m));
        }

        // TC07: Get patients by monitoring status
        [Test]
        public void GetPatientsByStatus_ExistingStatus_ReturnsMatchingPatients()
        {
            // Arrange
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            List<Patient> patients = new List<Patient>
            {
                new Patient(101, "John", "David", 1, "Monitored"),
                new Patient(102, "Mary", "John", 2, "Discharged"),
                new Patient(103, "Sam", "Peter", 1, "Monitored")
            };

            // Act
            List<Patient> result =
                analytics.GetPatientsByStatus(patients, "Monitored");

            // Assert
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.All(p => p.Status == "Monitored"), Is.True);
        }

        [Test]
        public void GetPatientsByStatus_EmptyList_ReturnsEmptyList()
        {
            // Arrange
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            // Act
            List<Patient> result =
                analytics.GetPatientsByStatus(
                    new List<Patient>(), "Monitored");

            // Assert
            Assert.That(result, Is.Empty);
        }

        // TC07: Count open alerts by severity
        [Test]
        public void GetOpenAlertCountBySeverity_MixedAlerts_CountsOnlyOpenAlerts()
        {
            // Arrange
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            List<Alert> alerts = new List<Alert>
            {
                new Alert(1, 101, "Critical", DateTime.Now, "Open", null),
                new Alert(2, 102, "High", DateTime.Now, "Open", null),
                new Alert(3, 103, "Critical", DateTime.Now, "Open", null),
                new Alert(4, 104, "Critical", DateTime.Now, "Resolved", null)
            };

            // Act
            Dictionary<string, int> result =
                analytics.GetOpenAlertCountBySeverity(alerts);

            // Assert
            Assert.That(result["Critical"], Is.EqualTo(2));
            Assert.That(result["High"], Is.EqualTo(1));
            Assert.That(result.ContainsKey("Medium"), Is.False);
        }

        [Test]
        public void GetOpenAlertCountBySeverity_EmptyList_ReturnsEmptyDictionary()
        {
            // Arrange
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            // Act
            Dictionary<string, int> result =
                analytics.GetOpenAlertCountBySeverity(
                    new List<Alert>());

            // Assert
            Assert.That(result, Is.Empty);
        }

        // TC07: Get highest-risk wards
        [Test]
        public void GetHighestRiskWards_MultipleWards_ReturnsWardsInDescendingRiskOrder()
        {
            // Arrange
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            List<Ward> wards = new List<Ward>
            {
                new Ward(1, "General"),
                new Ward(2, "Emergency"),
                new Ward(3, "ICU")
            };

            List<Patient> patients = new List<Patient>
            {
                new Patient(101, "John", "David", 1),
                new Patient(102, "Mary", "John", 2),
                new Patient(103, "Sam", "Peter", 2),
                new Patient(104, "Alex", "Paul", 3)
            };

            List<Alert> alerts = new List<Alert>
            {
                new Alert(1, 101, "High", DateTime.Now, "Open", null),
                new Alert(2, 102, "Critical", DateTime.Now, "Open", null),
                new Alert(3, 103, "High", DateTime.Now, "Open", null),
                new Alert(4, 104, "Medium", DateTime.Now, "Resolved", null)
            };

            // Act
            List<WardRiskSummary> result =
                analytics.GetHighestRiskWards(
                    wards, alerts, patients, 3);

            // Assert
            Assert.That(result.Count, Is.EqualTo(2));

            Assert.That(result[0].WardID, Is.EqualTo(2));
            Assert.That(result[0].OpenAlertCount, Is.EqualTo(2));

            Assert.That(result[1].WardID, Is.EqualTo(1));
            Assert.That(result[1].OpenAlertCount, Is.EqualTo(1));
        }

        [Test]
        public void GetHighestRiskWards_NoOpenAlerts_ReturnsEmptyList()
        {
            // Arrange
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            List<Ward> wards = new List<Ward>
            {
                new Ward(1, "General")
            };

            List<Patient> patients = new List<Patient>
            {
                new Patient(101, "John", "David", 1)
            };

            List<Alert> alerts = new List<Alert>
            {
                new Alert(1, 101, "Critical", DateTime.Now, "Resolved", null)
            };

            // Act
            List<WardRiskSummary> result =
                analytics.GetHighestRiskWards(
                    wards, alerts, patients, 3);

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public void GetHighestRiskWards_TopN_ReturnsOnlyRequestedNumberOfWards()
        {
            // Arrange
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            List<Ward> wards = new List<Ward>
            {
                new Ward(1, "General"),
                new Ward(2, "Emergency"),
                new Ward(3, "ICU")
            };

            List<Patient> patients = new List<Patient>
            {
                new Patient(101, "John", "David", 1),
                new Patient(102, "Mary", "John", 2),
                new Patient(103, "Sam", "Peter", 3)
            };

            List<Alert> alerts = new List<Alert>
            {
                new Alert(1, 101, "High", DateTime.Now, "Open", null),
                new Alert(2, 102, "High", DateTime.Now, "Open", null),
                new Alert(3, 103, "High", DateTime.Now, "Open", null)
            };

            // Act
            List<WardRiskSummary> result =
                analytics.GetHighestRiskWards(
                    wards, alerts, patients, 2);

            // Assert
            Assert.That(result.Count, Is.EqualTo(2));
        }

        // Analytics validation tests
        [Test]
        public void GetPatientsByStatus_NullPatients_ThrowsArgumentNullException()
        {
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            Assert.Throws<ArgumentNullException>(
                () => analytics.GetPatientsByStatus(null!, "Monitored"));
        }

        [Test]
        public void GetOpenAlertCountBySeverity_NullAlerts_ThrowsArgumentNullException()
        {
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            Assert.Throws<ArgumentNullException>(
                () => analytics.GetOpenAlertCountBySeverity(null!));
        }

        [Test]
        public void GetDisconnectedDevices_NegativeStaleDuration_ThrowsArgumentException()
        {
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            Assert.Throws<ArgumentException>(
                () => analytics.GetDisconnectedDevices(
                    new List<Device>(),
                    new Dictionary<int, DateTime>(),
                    TimeSpan.FromMinutes(-1)));
        }

        [Test]
        public void GetHighestRiskWards_InvalidTopN_ThrowsArgumentException()
        {
            VitalWatchAnalytics analytics = new VitalWatchAnalytics();

            Assert.Throws<ArgumentException>(
                () => analytics.GetHighestRiskWards(
                    new List<Ward>(),
                    new List<Alert>(),
                    new List<Patient>(),
                    0));
        }


        [Test]
        public async Task TC10_ThreeHundredPatients_AllAlertsProcessedWithinFiveSeconds()
        {
            // Arrange
            VitalWatchDataStore dataStore = new VitalWatchDataStore();

            EwsDemoConfiguration configuration =
                new EwsDemoConfiguration();

            VitalWatchServiceImpl service =
                new VitalWatchServiceImpl(dataStore, configuration);

            VitalReadingChannel channel =
                new VitalReadingChannel(500);

            DeviceLastSeenTracker lastSeenTracker =
                new DeviceLastSeenTracker();

            VitalReadingConsumer consumer =
                new VitalReadingConsumer(
                    channel,
                    service,
                    lastSeenTracker);

            const int patientCount = 300;

            // Create 300 patients and assign one device to each patient
            for (int i = 1; i <= patientCount; i++)
            {
                int patientId = 1000 + i;
                int deviceId = 2000 + i;

                Patient patient = new Patient(
                    patientId,
                    $"Patient{i}",
                    "Test",
                    1);

                HeartRateMonitor device =
                    new HeartRateMonitor(deviceId, patientId);

                dataStore.Patients.Add(patient);
                dataStore.Devices.Add(device);
            }

            // Start the consumers
            Task consumerTask =
                consumer.StartConsumingAsync(
                    CancellationToken.None);

            Stopwatch stopwatch = Stopwatch.StartNew();

            // Act: Send one reading for each patient
            for (int i = 1; i <= patientCount; i++)
            {
                int deviceId = 2000 + i;

                VitalReadingMessage message =
                    new VitalReadingMessage(
                        deviceId,
                        "HeartRate",
                        120,
                        DateTime.Now);

                await channel.ReadingChannel.Writer.WriteAsync(message);
            }

            // Signal that no more readings will arrive
            channel.ReadingChannel.Writer.Complete();

            // Wait for all workers to finish
            await consumerTask;

            stopwatch.Stop();

            // Assert
            Assert.That(
                dataStore.Alerts.Count,
                Is.EqualTo(patientCount),
                "All 300 patients should have generated clinical alerts.");

            Assert.That(
                stopwatch.Elapsed,
                Is.LessThanOrEqualTo(TimeSpan.FromSeconds(5)),
                "All alerts should be processed within five seconds.");
        }




[Test]
public void TC01_StableVitalTrend_DoesNotGenerateAlert()
{
    VitalWatchDataStore dataStore = new VitalWatchDataStore();
    EwsDemoConfiguration configuration = new EwsDemoConfiguration();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(dataStore, configuration);

    int patientId = 9001;

    dataStore.Patients.Add(
        new Patient(patientId, "Stable", "Patient", 1));

    dataStore.Devices.Add(
        new HeartRateMonitor(9001, patientId));

    dataStore.Devices.Add(
        new PulseOximeter(9002, patientId));

    decimal[] heartRates = { 80, 81, 82, 83, 84 };
    decimal[] oxygenLevels = { 98, 98, 97, 97, 97 };

    DateTime start = DateTime.Now;

    for (int i = 0; i < 4; i++)
    {
        service.ProcessReadingAndEvaluateAlert(
            9001,
            "HeartRate",
            heartRates[i],
            start.AddSeconds(i));

        service.ProcessReadingAndEvaluateAlert(
            9002,
            "SpO2",
            oxygenLevels[i],
            start.AddSeconds(i));
    }

    service.ProcessReadingAndEvaluateAlert(
        9002,
        "SpO2",
        oxygenLevels[4],
        start.AddSeconds(4));

    service.ProcessReadingAndEvaluateAlert(
        9001,
        "HeartRate",
        heartRates[4],
        start.AddSeconds(5));

    Assert.That(dataStore.Alerts, Is.Empty);
}

  
[Test]
public void TC02_DeterioratingVitalTrend_GeneratesCriticalAlert()
{
    VitalWatchDataStore dataStore = new VitalWatchDataStore();
    EwsDemoConfiguration configuration = new EwsDemoConfiguration();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(dataStore, configuration);

    int patientId = 9002;

    dataStore.Patients.Add(
        new Patient(patientId, "Critical", "Patient", 1));

    dataStore.Devices.Add(
        new HeartRateMonitor(9011, patientId));

    dataStore.Devices.Add(
        new PulseOximeter(9012, patientId));
     
     decimal[] heartRates = { 85, 86, 87, 88, 145 };
decimal[] oxygenLevels = { 98, 94, 90, 86, 80 };

    DateTime start = DateTime.Now;

    // Add the first four heart-rate readings.
    for (int i = 0; i < 4; i++)
    {
        service.ProcessReadingAndEvaluateAlert(
            9011,
            "HeartRate",
            heartRates[i],
            start.AddSeconds(i));
    }

    // Add all five oxygen readings.
    for (int i = 0; i < 5; i++)
    {
        service.ProcessReadingAndEvaluateAlert(
            9012,
            "SpO2",
            oxygenLevels[i],
            start.AddSeconds(i + 5));
    }

    // Final heart-rate reading triggers trend evaluation.
    service.ProcessReadingAndEvaluateAlert(
        9011,
        "HeartRate",
        heartRates[4],
        start.AddSeconds(10));

    Assert.That(dataStore.Alerts.Count, Is.EqualTo(1));
    Assert.That(dataStore.Alerts[0].Severity, Is.EqualTo("Critical"));
    Assert.That(dataStore.Alerts[0].PatientID, Is.EqualTo(patientId));
}
 


    }
}
