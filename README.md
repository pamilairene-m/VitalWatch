
# VitalWatch – Real-Time Patient Monitoring System

## 1. Project Overview

VitalWatch is a real-time patient monitoring application developed using C# and .NET 10. It is designed to simulate the continuous monitoring of patients through medical devices, process incoming vital readings, calculate Early Warning Scores (EWS), and generate clinical alerts when potential patient deterioration is detected.

The application supports patient enrollment, medical device assignment, vital reading collection, alert management, patient discharge, and ward-level monitoring.

VitalWatch uses Microsoft SQL Server for persistent data storage and follows a layered architecture to separate presentation, business logic, and database operations.

The application also demonstrates concurrent processing through a producer-consumer architecture. Simulated medical devices generate readings, which are transferred through a bounded channel and processed by multiple consumer workers.

The project combines concepts from:

- Object-Oriented Programming
- C# and .NET application development
- SQL Server database management
- ADO.NET database connectivity
- Layered software architecture
- Interfaces and dependency injection
- Concurrent and asynchronous programming
- Producer-consumer architecture
- Exception handling
- Unit testing using NUnit and Moq

## 2. Problem Statement

Healthcare professionals need to monitor multiple patients and identify changes in their vital signs promptly.

Manual monitoring can make it difficult to:

- Continuously monitor several patients.
- Identify abnormal vital readings.
- Detect potential patient deterioration.
- Prioritize patients according to clinical risk.
- Manage clinical alerts efficiently.
- Identify medical devices that stop sending readings.
- Maintain patient readings and alert information.

VitalWatch addresses these challenges by simulating continuous medical device monitoring, processing incoming readings, calculating demonstration risk scores, and providing a console-based dashboard.

The application demonstrates how software can support patient monitoring workflows through automated processing and alert management.

## 3. Product Vision

To develop a reliable patient monitoring application that continuously processes patient vital readings, identifies potential clinical risks, and helps healthcare professionals monitor patients and respond to clinical alerts efficiently.

## 4. Project Objectives

The main objectives of VitalWatch are:

1. To maintain patient and ward information.
2. To manage medical devices assigned to patients.
3. To simulate continuous vital reading collection.
4. To process vital readings concurrently.
5. To calculate Early Warning Scores.
6. To identify potential deterioration through reading evaluation.
7. To generate clinical alerts based on risk scores.
8. To support alert acknowledgement and resolution.
9. To monitor devices that stop sending readings.
10. To display ward-wise clinical risk information.
11. To integrate application operations with SQL Server.
12. To validate application behaviour through automated NUnit tests.

## 5. Technology Stack

| Technology / Package | Version | Purpose |
|---|---|---|
| C# | - | Main programming language |
| .NET | 10 | Application framework |
| Microsoft SQL Server | - | Relational database |
| Microsoft.Data.SqlClient | 8.0.0 | SQL Server connectivity |
| Microsoft.Extensions.Configuration | 11.0.1 | Application configuration |
| Microsoft.Extensions.Configuration.Json | 11.0.1 | JSON configuration support |
| NUnit | 4.3.2 | Unit testing framework |
| NUnit3TestAdapter | 5.0.0 | NUnit test discovery and execution |
| Moq | 4.21.0 | Mocking dependencies |
| Microsoft.NET.Test.Sdk | 17.14.0 | .NET test execution |
| NUnit.Analyzers | 4.7.0 | NUnit code analysis |
| coverlet.collector | 6.0.4 | Code coverage collection support |
| Git | - | Version control |
| GitHub | - | Source code repository |
| Visual Studio / VS Code | - | Development environment |

## 6. Main Application Features

### 6.1 Patient Management

The application supports:

- Enrolling new patients.
- Storing patient details.
- Associating patients with wards.
- Retrieving patient information.
- Discharging patients.

### 6.2 Medical Device Management

VitalWatch supports four device types:

1. Heart Rate Monitor
2. Pulse Oximeter
3. Blood Pressure Monitor
4. Temperature Sensor

Each device is associated with a patient and has a monitoring status.

The application supports device assignment and retrieval of active devices.

### 6.3 Vital Reading Processing

The application simulates vital readings from medical devices.

The reading types used by the application include:

- HeartRate
- SpO2
- Temperature
- RespRate

The producer also generates systolic and diastolic blood pressure readings for blood pressure monitors.

Incoming readings are transferred through a channel and processed by consumer workers.

### 6.4 Early Warning Score Calculation

The application calculates a demonstration Early Warning Score using recent patient vital readings.

The score is used to determine clinical alert severity.

### 6.5 Clinical Alert Management

The application supports:

- Clinical alert generation.
- Alert severity classification.
- Alert acknowledgement by an assigned nurse.
- Alert resolution.
- Alert status tracking.

### 6.6 Device Disconnection Monitoring

The application tracks the last-seen timestamp of each device.

The in-memory monitoring component periodically checks for devices that have not sent readings within the configured stale duration.

### 6.7 Live Dashboard

The dashboard displays:

- Ward-wise open alert counts.
- Reading processing throughput.
- Five most recent clinical alerts.
- Alert status.
- Elapsed time for alerts that are still open or awaiting further action.

---

## 7. Project Architecture

VitalWatch follows a layered architecture that separates application responsibilities.

### 7.1 Architecture Overview

```text
                       Program.cs
                           |
                           v
                       MainModule
                           |
                           v
                  IVitalWatchService
                           |
                           v
                VitalWatchServiceImpl
                           |
                           v
                    IVitalWatchDao
                           |
                           v
                   VitalWatchDaoImpl
                           |
                           v
                      DBConnection
                           |
                           v
                       SQL Server
```

### 7.2 Entity Layer

The entity layer contains the domain classes used to represent patients, wards, medical devices, vital readings, and clinical alerts.

These classes define the data and behaviour associated with the application's domain objects.

### 7.3 Service Layer

The service layer contains the application's business logic.

Responsibilities include:

- Patient enrollment.
- Device assignment.
- Vital reading processing.
- Early Warning Score calculation.
- Clinical alert generation.
- Alert acknowledgement.
- Alert resolution.
- Patient discharge.
- Dashboard data retrieval.

The service layer communicates with the DAO layer through the `IVitalWatchDao` interface when database persistence is required.

### 7.4 DAO Layer

The Data Access Object layer handles database operations.

It contains parameterized SQL operations for inserting, retrieving, and updating application data.

The service layer communicates with the DAO through an interface rather than directly executing SQL commands.

### 7.5 Main Layer

The main layer contains `MainModule.cs`.

It is responsible for:

- Displaying the console menu.
- Accepting user input.
- Invoking service operations.
- Displaying operation results.
- Coordinating the real-time reading pipeline.
- Displaying the live dashboard.

### 7.6 Utility Layer

The utility layer contains:

- `PropertyUtil.cs`
- `DBConnection.cs`

These classes handle application configuration and SQL Server connection creation.

### 7.7 Exception Layer

The exception layer contains custom exceptions used to represent application-specific error conditions.

### 7.8 Test Layer

The test layer contains the NUnit test project.

It verifies service operations, business rules, analytics, exception handling, and performance-related behaviour.

---

## 8. Actual Project Folder Structure

The following structure reflects the source files present in the uploaded VitalWatch project.

```text
VitalWatch/
│
├── dao/
│   ├── IVitalWatchDao.cs
│   └── VitalWatchDaoImpl.cs
│
├── database/
│   ├── 01_CreateDatabase.sql
│   ├── 02_CreateTables.sql
│   ├── 03_InsertSampleData.sql
│   └── 04_SchemaVerification.sql
│
├── entity/
│   ├── Alert.cs
│   ├── BloodPressureMonitor.cs
│   ├── CareTeamAssignment.cs
│   ├── Device.cs
│   ├── HeartRateMonitor.cs
│   ├── Patient.cs
│   ├── PulseOximeter.cs
│   ├── TemperatureSensor.cs
│   ├── VitalReading.cs
│   ├── VitalReadingMessage.cs
│   ├── Ward.cs
│   └── WardRiskSummary.cs
│
├── exception/
│   ├── DeviceOfflineException.cs
│   └── PatientNotFoundException.cs
│
├── main/
│   └── MainModule.cs
│
├── services/
│   ├── ClinicalAlertNotifier.cs
│   ├── DeviceDisconnectMonitor.cs
│   ├── DeviceLastSeenTracker.cs
│   ├── EwsDemoConfiguration.cs
│   ├── IVitalWatchService.cs
│   ├── VitalReadingChannel.cs
│   ├── VitalReadingConsumer.cs
│   ├── VitalReadingProducer.cs
│   ├── VitalWatchAnalytics.cs
│   ├── VitalWatchDataStore.cs
│   └── VitalWatchServiceImpl.cs
│
├── tests/
│   └── VitalWatch.Tests/
│       ├── UnitTest1.cs
│       ├── VitalWatch.Tests.csproj
│       └── VitalWatchServiceTests.cs
│
├── util/
│   ├── DBConnection.cs
│   └── PropertyUtil.cs
│
├── .gitignore
├── appsettings.json
├── erdiagram.png
├── Program.cs
├── README.md
└── VitalWatch.csproj
```

### 8.1 Important Files and Responsibilities

| File | Responsibility |
|---|---|
| Program.cs | Runs Sprint 2 and Sprint 3 demonstrations, performs the database connection check, constructs the database-backed objects, and starts the Sprint 4 application |
| MainModule.cs | Provides the console menu, handles user interaction, and coordinates the real-time pipeline |
| IVitalWatchService.cs | Defines the application service operations |
| VitalWatchServiceImpl.cs | Implements application business logic and supports in-memory and DAO-backed operations |
| IVitalWatchDao.cs | Defines database access operations |
| VitalWatchDaoImpl.cs | Implements SQL Server database operations |
| VitalWatchDataStore.cs | Maintains in-memory collections used by the Sprint 3 implementation |
| VitalWatchAnalytics.cs | Performs in-memory analytics |
| VitalReadingProducer.cs | Generates simulated device readings |
| VitalReadingChannel.cs | Transfers reading messages between producers and consumers |
| VitalReadingConsumer.cs | Processes incoming reading messages using multiple workers |
| DeviceLastSeenTracker.cs | Tracks the most recent reading timestamp for each device |
| DeviceDisconnectMonitor.cs | Periodically checks for disconnected devices in the in-memory monitoring implementation |
| ClinicalAlertNotifier.cs | Handles simulated clinical alert and device notification behaviour |
| EwsDemoConfiguration.cs | Provides configurable EWS demonstration thresholds |
| PropertyUtil.cs | Reads the SQL Server connection string from configuration |
| DBConnection.cs | Creates and opens SQL Server connections |
| VitalWatchServiceTests.cs | Contains the main NUnit service and analytics tests |
| UnitTest1.cs | Contains the default NUnit template test |

---

## 9. Database Design

VitalWatch uses Microsoft SQL Server with a database named:

`VitalWatchDB`

The database contains six main tables:

1. Ward
2. Patient
3. Device
4. VitalReading
5. Alert
6. CareTeamAssignment

### 9.1 Ward Table

Stores hospital ward information.

| Column | Description |
|---|---|
| WardID | Primary key and identity column |
| WardName | Name of the ward |

### 9.2 Patient Table

Stores patient information.

| Column | Description |
|---|---|
| PatientID | Primary key and identity column |
| FirstName | Patient's first name |
| LastName | Patient's last name |
| WardID | Associated ward identifier; nullable |
| Status | Patient monitoring status; defaults to Monitored |

### 9.3 Device Table

Stores medical device information.

| Column | Description |
|---|---|
| DeviceID | Primary key and identity column |
| PatientID | Foreign key referencing Patient |
| DeviceType | Type of medical device |
| Status | Device status; defaults to Active |

### 9.4 VitalReading Table

Stores vital readings generated by medical devices.

| Column | Description |
|---|---|
| ReadingID | Primary key and identity column |
| DeviceID | Foreign key referencing Device |
| VitalType | Type of vital reading |
| ReadingValue | Recorded vital value |
| RecordedAt | Timestamp of the reading |

An index is created on `DeviceID` and `RecordedAt` to support reading retrieval operations.

### 9.5 Alert Table

Stores clinical alerts generated for patients.

| Column | Description |
|---|---|
| AlertID | Primary key and identity column |
| PatientID | Foreign key referencing Patient |
| Severity | Alert severity |
| TriggeredAt | Alert creation timestamp |
| Status | Alert status; defaults to Open |
| AcknowledgedBy | Identifier of the nurse who acknowledged the alert |
| AcknowledgedAt | Nullable acknowledgement timestamp |

### 9.6 CareTeamAssignment Table

Stores nurse assignment information for patients.

| Column | Description |
|---|---|
| AssignmentID | Primary key and identity column |
| PatientID | Foreign key referencing Patient |
| NurseID | Assigned nurse identifier |
| AssignedFrom | Assignment start date |

### 9.7 Database Relationships

The implemented foreign-key relationships are:

1. `Device.PatientID` references `Patient.PatientID`.
2. `VitalReading.DeviceID` references `Device.DeviceID`.
3. `Alert.PatientID` references `Patient.PatientID`.
4. `CareTeamAssignment.PatientID` references `Patient.PatientID`.

Important schema details:

- `Patient.WardID` is nullable.
- The supplied SQL script does not define a foreign key from `Patient.WardID` to `Ward.WardID`.
- `NurseID` is stored in CareTeamAssignment without a separate Nurse master table or nurse foreign key.
- `AcknowledgedAt` is added to Alert through an `ALTER TABLE` statement in the table creation script.

### 9.8 Entity Relationship Diagram

The database entity relationship diagram is available in:

`erdiagram.png`

It provides a visual representation of the database tables and their relationships.

---

## 10. SQL Database Scripts

The `database` folder contains four SQL scripts.

| Script | Purpose |
|---|---|
| 01_CreateDatabase.sql | Creates the VitalWatchDB database |
| 02_CreateTables.sql | Creates the six database tables, foreign-key constraints, and vital reading index |
| 03_InsertSampleData.sql | Inserts sample records into the database tables |
| 04_SchemaVerification.sql | Verifies the database schema and its objects |

### 10.1 Sample Data

The supplied sample data script inserts:

| Table | Sample Records |
|---|---:|
| Ward | 10 |
| Patient | 10 |
| Device | 10 |
| VitalReading | 200 |
| Alert | 10 |
| CareTeamAssignment | 10 |

The 200 vital readings are generated using a SQL query that creates 20 readings for each of the 10 sample devices.

The script also contains queries to verify the inserted record counts.

---

## 11. Object-Oriented Programming Concepts

VitalWatch applies the main principles of Object-Oriented Programming.

### 11.1 Encapsulation

Encapsulation protects the internal state of entity objects.

The entity classes use private backing fields and controlled property access.

Validation is performed when values are assigned or objects are constructed.

For example, the Device class validates:

- Device identifiers.
- Patient identifiers.
- Device type.
- Device status.
- Device weight.

### 11.2 Inheritance

The `Device` class is an abstract base class.

The specialized device classes inherit from it:

```text
                    Device
                       |
       --------------------------------
       |              |               |
       v              v               v
 HeartRateMonitor  PulseOximeter  BloodPressureMonitor
                       |
                       |
                       v
                TemperatureSensor
```

Each specialized class represents a different medical monitoring device.

### 11.3 Abstraction

The abstract `Device` class defines common device properties and declares the abstract method:

`CalculateWeightedContribution()`

Specialized device classes implement this method according to their device-specific behaviour.

### 11.4 Polymorphism

Polymorphism allows different device objects to be handled through the common `Device` type.

Each specialized device provides its own implementation of the weighted contribution calculation.

### 11.5 Interfaces

The project uses interfaces to define contracts between application layers.

Important interfaces:

- `IVitalWatchService`
- `IVitalWatchDao`

The service and DAO implementations can be changed without requiring the calling layer to depend directly on concrete classes.

---

## 12. Entity Classes

The `entity` folder contains the following domain classes.

| Class | Responsibility |
|---|---|
| Patient | Represents a patient and patient-related information |
| Ward | Represents a hospital ward |
| Device | Abstract base class for medical devices |
| HeartRateMonitor | Represents a heart rate monitoring device |
| PulseOximeter | Represents a pulse oximeter |
| BloodPressureMonitor | Represents a blood pressure monitoring device |
| TemperatureSensor | Represents a temperature monitoring device |
| VitalReading | Represents a recorded vital reading |
| VitalReadingMessage | Represents a reading message transferred through the processing channel |
| Alert | Represents a clinical alert |
| CareTeamAssignment | Represents a nurse assignment to a patient |
| WardRiskSummary | Represents ward-wise open alert information |

The entity layer focuses on domain representation and validation rather than directly accessing the database.

---

## 13. DAO Layer – Database Access

The DAO layer separates SQL Server operations from application business logic.

### 13.1 IVitalWatchDao

`IVitalWatchDao` defines the database operations required by the service layer.

It provides contracts for:

- Patient operations.
- Device operations.
- Vital reading operations.
- Alert operations.
- Nurse assignment checks.
- Patient discharge.
- Dashboard data retrieval.

### 13.2 VitalWatchDaoImpl

`VitalWatchDaoImpl` implements the DAO interface using ADO.NET and `Microsoft.Data.SqlClient`.

Its responsibilities include:

- Adding patients.
- Retrieving patients by ID.
- Adding devices.
- Retrieving devices.
- Retrieving active devices.
- Saving vital readings.
- Retrieving recent heart rate readings.
- Creating clinical alerts.
- Retrieving alerts.
- Checking whether an open alert exists.
- Checking nurse assignment.
- Acknowledging alerts.
- Resolving alerts.
- Discharging patients.
- Retrieving ward risk summaries.
- Retrieving reading counts.
- Retrieving recent alerts.

Parameterized SQL commands are used for database operations.

This separates database access from the service and presentation layers.

---

## 14. Service Layer – Business Logic

The service layer contains the main application logic.

### 14.1 IVitalWatchService

`IVitalWatchService` defines the operations available to the application.

These include:

- Dashboard information retrieval.
- Patient enrollment.
- Device assignment.
- Vital reading recording.
- Early Warning Score calculation.
- Clinical alert generation.
- Alert acknowledgement.
- Alert resolution.
- Patient discharge.
- Reading processing and alert evaluation.

### 14.2 VitalWatchServiceImpl

`VitalWatchServiceImpl` implements the service interface.

It supports two execution paths.

**Sprint 3 – In-memory implementation**

The service uses `VitalWatchDataStore` to maintain patients, devices, readings, alerts, assignments, and wards in memory.

This supports demonstrations of business logic, analytics, concurrent processing, and alert behaviour without requiring SQL Server for each operation.

**Sprint 4 – Database-backed implementation**

The service receives an `IVitalWatchDao` dependency.

When the DAO is available, database-backed operations are performed through the DAO layer.

This supports persistent patient, device, reading, and alert operations.

The service therefore acts as the business logic layer for both the in-memory demonstrations and the SQL Server-backed application.

---

## 15. Early Warning Score (EWS)

The Early Warning Score is used to represent a patient's potential clinical risk.

The project contains different demonstration calculations for its in-memory and database-backed implementations.

### 15.1 Database-backed EWS Calculation

The database-backed implementation:

1. Retrieves the patient.
2. Retrieves the latest five heart rate readings.
3. Calculates their average.
4. Applies the demonstration formula.
5. Restricts the score to the range 0–10.

The formula is:

```text
EWS = (Average Heart Rate - 90) / 2.5
```

The result is clamped between 0 and 10.

If no recent heart rate readings are available, the method returns zero.

### 15.2 In-memory EWS Calculation

The in-memory implementation considers:

- The average of recent heart rate readings.
- The increase in heart rate over time.
- The decrease in SpO2 over time.

It calculates:

```text
Heart Rate Score =
(Average Heart Rate - 90) / 2.5
```

The heart rate trend score is based on the increase between the first and last selected readings.

The SpO2 trend score is based on the decrease between the first and last selected readings.

The combined trend score is calculated by adding the heart rate trend score and SpO2 trend score.

The final in-memory score is the higher of:

- Heart rate score.
- Combined trend score.

The scores are restricted to their configured ranges in the implementation.

**Important:** These formulas are demonstration logic for software development and testing. They are not clinically validated Early Warning Score rules and must not be used for actual medical diagnosis or treatment decisions.

---

## 16. Clinical Alert Management

Clinical alerts are generated when a patient's readings indicate a potential risk.

### 16.1 Alert Severity Classification

The service classifies alert severity using configurable thresholds.

The default thresholds in the service implementation are:

| EWS Score | Severity |
|---|---|
| Below 2 | Low |
| 2 to below 5 | Medium |
| 5 to below 8 | High |
| 8 and above | Critical |

### 16.2 Alert Lifecycle

The application supports the following alert lifecycle:

```text
       Alert Generated
              |
              v
             Open
              |
              v
         Acknowledged
              |
              v
           Resolved
```

### 16.3 Alert Acknowledgement

An alert can be acknowledged by a nurse assigned to the associated patient.

Before acknowledgement, the service checks whether the nurse is assigned to that patient.

The acknowledgement operation records:

- Alert identifier.
- Nurse identifier.
- Acknowledgement timestamp.
- Updated alert status.

### 16.4 Alert Resolution

The application allows an existing alert to be resolved.

The service validates the operation and requests the database update through the DAO when operating in database-backed mode.

### 16.5 Duplicate and Invalid Operations

The service validates alert status and prevents invalid operations, including:

- Acknowledging an already acknowledged alert.
- Resolving an already resolved alert.
- Acknowledging an alert that does not exist.
- Resolving an alert that does not exist.
- Acknowledging an alert using a nurse who is not assigned to the patient.

---

## 17. Real-Time Producer-Consumer Architecture

VitalWatch uses a producer-consumer architecture to simulate continuous vital reading collection and processing.

### 17.1 VitalReadingProducer

`VitalReadingProducer` simulates medical devices generating vital readings.

It:

1. Generates simulated readings.
2. Creates `VitalReadingMessage` objects.
3. Writes messages to the reading channel.
4. Waits for a random interval between two and three seconds.
5. Continues producing readings until cancellation is requested.

The producer supports the different device types used in the application.

### 17.2 VitalReadingChannel

`VitalReadingChannel` transfers messages from producers to consumers.

It uses a bounded channel with the following settings:

| Setting | Value |
|---|---|
| Channel type | Bounded channel |
| Capacity in MainModule | 1000 |
| Full mode | Wait |
| Single reader | False |
| Single writer | False |

The wait mode provides backpressure. When the channel is full, producers wait for available capacity instead of silently dropping messages.

### 17.3 VitalReadingConsumer

`VitalReadingConsumer` processes incoming messages.

The implementation uses four consumer workers.

Each worker:

1. Reads a message from the channel.
2. Calls `ProcessReadingAndEvaluateAlert()`.
3. Updates the device's last-seen timestamp.
4. Increments the processed reading counter.
5. Reports when a clinical alert is generated.

The processed reading counter uses `Interlocked` operations to support concurrent updates.

### 17.4 Processing Flow

```text
              Simulated Devices
                      |
                      v
             VitalReadingProducer
                      |
                      v
             VitalReadingChannel
                      |
              -----------------
              |       |       |
              v       v       v
           Worker 1 Worker 2 Worker 3
                      |
                      v
                   Worker 4
                      |
                      v
              IVitalWatchService
                      |
                      v
       ProcessReadingAndEvaluateAlert()
                      |
              -----------------
              |               |
              v               v
        Save Reading     Evaluate Risk
                              |
                              v
                        Generate Alert
```

### 17.5 Automatic Alert Evaluation

The service processes incoming readings and evaluates whether an alert should be generated.

In the database-backed processing path:

- The device is retrieved.
- The device must be active.
- The device must have an assigned patient.
- The incoming reading is recorded.
- Automatic alert evaluation is performed for heart rate readings.
- The EWS is calculated.
- An alert is generated when the score reaches the configured automatic alert condition and no open alert already exists for that patient.

The in-memory implementation also evaluates readings using the in-memory service logic.

---

## 18. Device Disconnection Monitoring

VitalWatch includes device last-seen tracking and periodic disconnection monitoring.

### 18.1 DeviceLastSeenTracker

`DeviceLastSeenTracker` maintains the last-seen timestamp of devices using a concurrent dictionary.

Whenever a reading is successfully processed, the corresponding device timestamp is updated.

It also provides a snapshot of the last-seen information for monitoring operations.

### 18.2 DeviceDisconnectMonitor

`DeviceDisconnectMonitor` performs periodic device disconnection checks for the in-memory monitoring implementation.

It uses `PeriodicTimer` to perform a sweep every 30 seconds.

The monitoring logic identifies devices that:

- Do not have a recorded last-seen timestamp.
- Have not sent readings within the configured five-minute stale duration.

Disconnected devices are reported through the notification component.

### 18.3 ClinicalAlertNotifier

`ClinicalAlertNotifier` handles simulated notification behaviour associated with clinical alerts and device disconnections.

This demonstrates how notification logic can be coordinated with monitoring and alert processing.

---

## 19. Analytics

The `VitalWatchAnalytics` class provides in-memory analytics operations.

### 19.1 GetPatientsByStatus

Retrieves patients matching a specified monitoring status.

The comparison is case-insensitive.

### 19.2 GetOpenAlertCountBySeverity

Groups open clinical alerts by severity and returns the corresponding counts.

Only alerts with an Open status are included.

### 19.3 GetDisconnectedDevices

Identifies devices that have not sent readings within the configured stale duration.

Devices without a last-seen entry are also treated as disconnected.

### 19.4 GetHighestRiskWards

Calculates ward risk using open clinical alerts associated with patients.

The method:

1. Filters open alerts.
2. Associates alerts with patients.
3. Associates patients with wards.
4. Groups the results by ward.
5. Counts open alerts for each ward.
6. Orders wards by descending open alert count.
7. Returns the requested number of wards.

The analytics methods also validate their inputs.

---

## 20. Live Dashboard

The live dashboard is available through the Sprint 4 console menu.

It displays three main sections.

### 20.1 Ward Risk Summary

Displays the number of open clinical alerts associated with each ward.

This helps identify wards with a higher number of open alerts.

### 20.2 Reading Throughput

Displays the number of readings processed during the recent three-second interval and calculates approximate throughput.

The consumer's processed reading counter is used for the processing throughput information.

### 20.3 Recent Clinical Alerts

Displays the five most recent alerts, including:

- Alert ID.
- Patient ID.
- Severity.
- Alert status.
- Elapsed time for alerts that are still open.

The dashboard refreshes periodically and allows the user to return to the main menu.

---

## 21. Exception Handling

VitalWatch uses custom exceptions to represent application-specific error conditions.

### 21.1 PatientNotFoundException

Thrown when the requested patient cannot be found.

Example scenarios include:

- Assigning a device to a non-existent patient.
- Computing an EWS for a non-existent patient.
- Raising an alert for a non-existent patient.
- Discharging a non-existent patient.

### 21.2 DeviceOfflineException

Thrown when an operation attempts to record a vital reading from an offline device.

### 21.3 Standard .NET Exceptions

The application also uses standard .NET exceptions, including:

- `ArgumentNullException`
- `ArgumentException`
- `InvalidOperationException`

These exceptions help prevent invalid operations and provide meaningful error messages.

---

# 22. NUnit Unit Testing

VitalWatch uses **NUnit** as its unit testing framework.

NUnit is a testing framework for .NET applications. It allows developers to write automated tests that verify whether individual methods and application components behave as expected.

The project uses NUnit to test service operations, business rules, exception handling, analytics, and real-time processing behaviour.

## 22.1 Test Project Structure

The test project is located at:

```text
tests/
└── VitalWatch.Tests/
    ├── UnitTest1.cs
    ├── VitalWatch.Tests.csproj
    └── VitalWatchServiceTests.cs
```

### VitalWatch.Tests.csproj

This file defines the test project and its dependencies.

The test project uses the following packages:

| Package | Version | Purpose |
|---|---:|---|
| NUnit | 4.3.2 | Provides the testing framework |
| NUnit3TestAdapter | 5.0.0 | Allows the .NET test runner to discover and execute NUnit tests |
| Microsoft.NET.Test.Sdk | 17.14.0 | Provides test execution infrastructure |
| Moq | 4.21.0 | Creates mock dependencies |
| NUnit.Analyzers | 4.7.0 | Provides NUnit-specific code analysis |
| coverlet.collector | 6.0.4 | Supports code coverage collection |

The test project references the main VitalWatch project.

This allows the tests to access the application's entity classes, service implementations, DAO interfaces, analytics, and custom exceptions.

## 22.2 Main Test Class

The main test class is:

`VitalWatchServiceTests.cs`

It contains tests for the service implementation and analytics functionality.

The test cases cover:

- Patient enrollment.
- Device assignment.
- Vital reading processing.
- Early Warning Score calculation.
- Clinical alert generation.
- Alert acknowledgement.
- Alert resolution.
- Patient discharge.
- Device disconnection analytics.
- Weighted device contributions.
- Patient status filtering.
- Open alert counts by severity.
- Highest-risk ward calculation.
- Input validation.
- Stable and deteriorating vital trends.
- Concurrent processing performance.

The test class uses mocked DAO dependencies for service testing and in-memory data structures for analytics and pipeline scenarios.

## 22.3 NUnit Attributes

NUnit provides attributes that identify and organize test methods.

### [Test]

The `[Test]` attribute identifies a method as a test case.

Example:

```csharp
[Test]
public void EnrollPatient_NullPatient_ThrowsArgumentNullException()
{
    Mock<IVitalWatchDao> mockDao =
        new Mock<IVitalWatchDao>();

    VitalWatchServiceImpl service =
        new VitalWatchServiceImpl(mockDao.Object);

    Assert.Throws<ArgumentNullException>(
        () => service.EnrollPatient(null!)
    );
}
```

This test verifies that attempting to enroll a null patient throws an `ArgumentNullException`.

### [TestCase]

The `[TestCase]` attribute allows the same test method to execute with different input values.

It is useful for checking boundary conditions without writing separate test methods for every input.

For example, the EWS test uses these inputs:

```csharp
[TestCase(80, 0)]
[TestCase(90, 0)]
[TestCase(100, 4)]
[TestCase(115, 10)]
[TestCase(120, 10)]
```

The same test method is executed using each supplied heart rate and expected score.

The alert severity test also uses parameterized test cases to verify different severity boundaries.

### [SetUp]

The `[SetUp]` attribute identifies a method that NUnit executes before each test in its fixture.

The default template file `UnitTest1.cs` contains a setup method.

### Assertions

Assertions verify whether the actual result matches the expected result.

The project uses assertions such as:

| Assertion | Purpose |
|---|---|
| Assert.That() | Checks whether a value satisfies an expected condition |
| Assert.Throws() | Verifies that a particular exception is thrown |
| Assert.Pass() | Explicitly marks a test as successful |

Example:

```csharp
Assert.That(
    dataStore.Alerts.Count,
    Is.EqualTo(300)
);
```

This verifies that 300 alerts were generated.

Another example:

```csharp
Assert.Throws<DeviceOfflineException>(
    () => service.RecordVitalReading(
        deviceId,
        "HeartRate",
        80,
        DateTime.Now
    )
);
```

This verifies that the expected custom exception is thrown when an offline device attempts to record a reading.

## 22.4 Arrange – Act – Assert Pattern

The service tests use the Arrange-Act-Assert (AAA) testing pattern.

### Arrange

Prepare the required objects, dependencies, mock configurations, and input values.

### Act

Execute the method being tested.

### Assert

Verify the expected result, exception, or dependency interaction.

Example:

```csharp
// Arrange
Mock<IVitalWatchDao> mockDao =
    new Mock<IVitalWatchDao>();

VitalWatchServiceImpl service =
    new VitalWatchServiceImpl(mockDao.Object);

// Act
service.EnrollPatient(patient);

// Assert
mockDao.Verify(
    dao => dao.AddPatient(
        It.Is<Patient>(p =>
            p.PatientID == 101
        )
    ),
    Times.Once
);
```

This verifies that the DAO's `AddPatient()` method is called exactly once with the expected patient.

The AAA pattern makes test cases easier to understand and maintain.

## 22.5 Mocking with Moq

Moq is used to create mock implementations of dependencies.

The service tests use:

`Mock<IVitalWatchDao>`

This allows the service to be tested without requiring a live SQL Server connection for each service test.

For example:

```csharp
Mock<IVitalWatchDao> mockDao =
    new Mock<IVitalWatchDao>();

mockDao.Setup(
    dao => dao.GetPatientById(999)
).Returns((Patient?)null);
```

This configures the mock DAO to return null when patient 999 is requested.

The service can then be tested to verify that it throws `PatientNotFoundException`.

### Moq Setup

`Setup()` configures the behaviour of a mock dependency.

It defines what the mock should return or do when a particular method is called.

### Moq Verify

`Verify()` checks whether a dependency method was called.

Example:

```csharp
mockDao.Verify(
    dao => dao.AddPatient(
        It.IsAny<Patient>()
    ),
    Times.Once
);
```

This verifies that `AddPatient()` was called exactly once.

Another example:

```csharp
mockDao.Verify(
    dao => dao.AddDevice(
        It.IsAny<Device>()
    ),
    Times.Never
);
```

This verifies that `AddDevice()` was not called.

Mocking helps isolate the service layer and verify its behaviour independently of SQL Server.

## 22.6 Service Testing

The main service test class contains tests for the following operations.

| Test Area | What Is Verified |
|---|---|
| Patient enrollment | Successful enrollment and null patient validation |
| Device assignment | Valid assignment, unknown patient, inactive device, and null device |
| Vital reading | Active device, offline device, unknown device, and missing patient association |
| EWS calculation | Unknown patient, no readings, expected score, and boundary values |
| Alert generation | Valid alert creation, unknown patient, and severity boundaries |
| Alert acknowledgement | Assigned nurse, unassigned nurse, unknown alert, and already acknowledged alert |
| Alert resolution | Successful resolution, unknown alert, and already resolved alert |
| Patient discharge | Successful discharge and unknown patient handling |
| Analytics | Patient filtering, alert counts, disconnected devices, and ward risk |
| Validation | Null collections, negative stale duration, and invalid top-N values |

## 22.7 Important Service Test Examples

### Patient Enrollment

`EnrollPatient_ValidPatient_AddsPatientThroughDao`

Verifies that a valid patient is passed to the DAO for insertion.

The test checks that the DAO method is called with the expected patient.

### Invalid Patient Enrollment

`EnrollPatient_NullPatient_ThrowsArgumentNullException`

Verifies that null patient input is rejected.

The test also verifies that the DAO is not called when the input is invalid.

### Offline Device

`RecordVitalReading_OfflineDevice_ThrowsDeviceOfflineException`

Verifies that an offline device cannot record a new vital reading.

The test checks that the expected exception is thrown and that the reading is not saved through the DAO.

### Alert Acknowledgement

`AcknowledgeAlert_ValidNurse_UpdatesAlertThroughDao`

Verifies that an alert can be acknowledged by a nurse assigned to the patient.

The negative acknowledgement test verifies that an unassigned nurse cannot acknowledge the alert.

### Alert Resolution

`ResolveAlert_ExistingAlert_UpdatesAlertThroughDao`

Verifies that an existing alert can be resolved.

Additional tests verify that invalid resolution operations are rejected.

### EWS Boundary Values

`ComputeEarlyWarningScore_BoundaryValues_ReturnsExpectedScore`

Uses multiple test cases to verify the score calculation at different heart rate values.

This verifies that the calculated score is restricted to the expected range.

### Alert Severity Boundaries

`RaiseClinicalAlert_SeverityBoundaries_ReturnsExpectedSeverity`

Uses parameterized test cases to verify the severity classification at different EWS values.

The test checks the Low, Medium, High, and Critical severity categories.

## 22.8 Analytics Testing

The analytics tests verify the correctness of the `VitalWatchAnalytics` class.

They include:

- Filtering patients by monitoring status.
- Returning an empty result when no patients match.
- Counting only open alerts.
- Grouping alerts by severity.
- Detecting devices with missing readings.
- Detecting devices with stale readings.
- Calculating weighted device contributions.
- Ordering wards by open alert count.
- Returning only the requested number of wards.
- Handling null input collections.
- Rejecting negative stale durations.
- Rejecting invalid top-N values.

These tests verify both normal operation and invalid input handling.

## 22.9 Real-Time Vital Trend Tests

The project includes two important real-time vital trend test cases.

### TC01 – Stable Vital Trend

Test method:

`TC01_StableVitalTrend_DoesNotGenerateAlert`

This test simulates a patient with stable heart rate and oxygen saturation readings.

It verifies that the application does not generate a clinical alert when the readings remain stable.

Expected behaviour:

```text
Stable vital readings
        |
        v
No deterioration detected
        |
        v
No clinical alert generated
```

### TC02 – Deteriorating Vital Trend

Test method:

`TC02_DeterioratingVitalTrend_GeneratesCriticalAlert`

This test simulates a patient whose heart rate increases significantly while oxygen saturation decreases.

It verifies that the service identifies the deteriorating trend and generates a critical clinical alert.

Expected behaviour:

```text
Increasing Heart Rate
          +
Decreasing SpO2
          |
          v
Deteriorating Trend
          |
          v
Critical Clinical Alert
```

These tests validate the in-memory trend-based alert evaluation logic.

## 22.10 Performance Test – 300 Patients

The project contains the following performance-oriented test:

`TC10_ThreeHundredPatients_AllAlertsProcessedWithinFiveSeconds`

This test verifies the ability of the in-memory real-time processing pipeline to process readings for 300 patients.

### Test Procedure

1. Create an in-memory data store.
2. Initialize the service.
3. Create a bounded reading channel.
4. Initialize the device last-seen tracker.
5. Create the reading consumer.
6. Create 300 patients.
7. Assign one heart rate monitor to each patient.
8. Start the consumer workers.
9. Send one high heart rate reading for each patient.
10. Complete the channel.
11. Wait for the consumers to finish.
12. Verify the number of generated alerts.
13. Verify the processing time.

### Expected Result

```text
Patients: 300
Expected Alerts: 300
Processing Time: 5 seconds or less
```

The test verifies that all 300 patients generate clinical alerts and that processing completes within the five-second limit.

This is a performance assertion for the in-memory processing pipeline. It is not a benchmark of SQL Server database throughput.

## 22.11 Test Count and Execution

The test source includes:

- 43 `[Test]` attributes in `VitalWatchServiceTests.cs`.
- 11 `[TestCase]` attributes in `VitalWatchServiceTests.cs`.
- One default `[Test]` method in `UnitTest1.cs`.

The `[Test]` attribute on the severity-boundary method is used together with its parameterized test cases. It should not be counted as an additional independent test case when interpreting the NUnit results.

The project previously completed a test run with:

```text
54 Passed
0 Failed
0 Skipped
```

This result was confirmed during development. Run the test command on the final project copy to verify the current result.

### Run NUnit Tests

Open a terminal in the project root directory and execute:

```bash
dotnet test .\tests\VitalWatch.Tests\VitalWatch.Tests.csproj
```

To display more detailed test output:

```bash
dotnet test .\tests\VitalWatch.Tests\VitalWatch.Tests.csproj --logger "console;verbosity=normal"
```

The .NET test runner builds the test project, discovers the NUnit test cases, executes them, and displays the test summary.

---

## 23. Configuration and Database Connectivity

VitalWatch stores its database connection configuration in:

`appsettings.json`

### 23.1 PropertyUtil

`PropertyUtil` uses `Microsoft.Extensions.Configuration` to load the JSON configuration file.

Its responsibilities include:

- Loading `appsettings.json`.
- Reading the `DefaultConnection` connection string.
- Returning the configured connection string.
- Throwing an `InvalidOperationException` if the connection string is missing.

### 23.2 DBConnection

`DBConnection` creates and opens a SQL Server connection using the connection string provided by `PropertyUtil`.

The DAO layer uses this utility when database operations are required.

### 23.3 Example Configuration

Update the server name according to the SQL Server instance installed on your machine.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=VitalWatchDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name.

Do not commit passwords or other sensitive connection information to a public repository.

---

## 24. Installation and Setup

### 24.1 Prerequisites

Install the following software:

- .NET 10 SDK.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).
- Visual Studio or Visual Studio Code.
- Git, if cloning the repository.

### 24.2 Clone the Repository

```bash
git clone https://github.com/pamilairene-m/VitalWatch.git
```

Navigate to the project directory:

```bash
cd VitalWatch
```

### 24.3 Create the Database

Open SQL Server Management Studio and connect to your SQL Server instance.

Execute the SQL scripts in the following order.

**Step 1 – Create the database**

```text
database/01_CreateDatabase.sql
```

**Step 2 – Create the tables**

```text
database/02_CreateTables.sql
```

**Step 3 – Insert sample data**

```text
database/03_InsertSampleData.sql
```

**Step 4 – Verify the schema**

```text
database/04_SchemaVerification.sql
```

Verify that the six tables and sample records have been created successfully.

### 24.4 Configure the Connection String

Open `appsettings.json` and update the `DefaultConnection` value with your SQL Server instance name.

### 24.5 Restore Dependencies

Run:

```bash
dotnet restore
```

### 24.6 Build the Application

Run:

```bash
dotnet build
```

A successful build confirms that the application compiles.

---

## 25. Running the Application

From the root directory, execute:

```bash
dotnet run
```

The application first runs the Sprint 2 and Sprint 3 demonstrations and verification scenarios contained in `Program.cs`.

It then performs the SQL Server connection check, constructs the database-backed DAO and service objects, and starts the Sprint 4 console application.

The database-backed dependency construction flow is:

```text
VitalWatchDaoImpl
       |
       v
VitalWatchServiceImpl
       |
       v
MainModule
       |
       v
Console Application
```

The `MainModule` receives the service through its constructor and uses the service interface for application operations.

---

## 26. Console Menu

The Sprint 4 application provides the following menu:

| Option | Operation | Description |
|---|---|---|
| 1 | Enroll Patient | Registers a new patient |
| 2 | Assign Device | Assigns a medical device to a patient |
| 3 | Record Vital Reading | Records a vital reading |
| 4 | Compute Early Warning Score | Calculates the patient's EWS |
| 5 | Raise Clinical Alert | Creates a clinical alert |
| 6 | Acknowledge Clinical Alert | Acknowledges an alert using a nurse ID |
| 7 | Resolve Clinical Alert | Resolves an existing alert |
| 8 | Discharge Patient | Discharges a patient and deactivates associated devices |
| 9 | View Live Dashboard | Displays live monitoring information |
| 0 | Exit | Stops the application and its processing pipeline |

---

## 27. Verification and Testing

VitalWatch has been verified through automated tests and manual console operations during development.

### 27.1 Automated Verification

The NUnit suite covers:

- Patient and device operations.
- Vital reading processing.
- EWS calculations.
- Clinical alert generation and lifecycle.
- Exception handling.
- Analytics.
- Vital trend evaluation.
- Concurrent processing performance.

### 27.2 Manual Sprint 4 Verification

The following console operations were manually tested during development:

| Operation | Verification |
|---|---|
| Patient enrollment | Successfully enrolled a patient |
| Device assignment | Successfully assigned a device |
| Vital reading | Successfully recorded a reading |
| EWS calculation | Successfully calculated an EWS |
| Alert generation | Successfully created a clinical alert |
| Alert acknowledgement | Successfully acknowledged an assigned patient's alert |
| Alert resolution | Successfully resolved an acknowledged alert |
| Patient discharge | Successfully discharged a patient |
| Live dashboard | Successfully displayed ward risk, throughput, and recent alerts |

Database verification also confirmed that a discharged patient had a `Discharged` status and associated devices had an `Inactive` status.

The alert lifecycle was manually verified through:

```text
Open
  |
  v
Acknowledged
  |
  v
Resolved
```

---

## 28. Limitations

The current project is a software demonstration and has the following limitations:

- Vital readings are simulated rather than received from real medical devices.
- The Early Warning Score formulas are demonstration logic and are not clinically validated.
- The application uses a console-based interface.
- Nurse identifiers are stored in care team assignments without a separate Nurse master table.
- Notification behaviour is simulated.
- The in-memory device disconnection monitor is demonstrated separately from the database-backed Sprint 4 menu pipeline.
- The system is not intended for use as a production clinical decision-support system.

---

## 29. Future Enhancements

Possible future improvements include:

1. Integration with real medical monitoring devices.
2. Development of a web-based healthcare dashboard.
3. Role-based authentication for doctors and nurses.
4. A dedicated Nurse management module.
5. Automated notifications through email or SMS.
6. Advanced patient risk analytics.
7. Clinical validation of scoring algorithms.
8. Detailed patient history and reporting.
9. Improved application logging and monitoring.
10. Deployment to a cloud environment.

---

## 30. Conclusion

VitalWatch demonstrates the development of a real-time patient monitoring application using C#, .NET 10, and Microsoft SQL Server.

The project combines object-oriented programming, layered architecture, database integration, concurrent processing, analytics, exception handling, and automated testing.

Through simulated medical devices, vital reading processing, Early Warning Score calculation, and clinical alert management, the application demonstrates how software can support patient monitoring workflows.

The project also demonstrates the importance of maintainable architecture and automated testing through its separation of entity, service, DAO, utility, main, exception, and test responsibilities.

---

## 31. Author and Repository

**Project:** VitalWatch – Real-Time Patient Monitoring System

**Technology:** C#, .NET 10, Microsoft SQL Server, NUnit, Moq

**GitHub Repository:**

https://github.com/pamilairene-m/VitalWatch
