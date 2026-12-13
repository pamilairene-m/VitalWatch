
using System;
using System.Threading;
using System.Collections.Generic;
using System.Threading.Tasks;

using VitalWatch.entity;
using VitalWatch.services;

namespace VitalWatch.main
{
    public class MainModule
    {
        private readonly IVitalWatchService service;

        private CancellationTokenSource? pipelineCancellation;
        private VitalReadingConsumer? consumer;
        private Task? consumerTask;

        private readonly List<Task> producerTasks =
            new List<Task>();

        // Constructor
        public MainModule(IVitalWatchService service)
        {
            this.service = service ??
                throw new ArgumentNullException(nameof(service));
        }

        // Main menu
        public void Run()
        {
            StartPipeline();

            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("          VITALWATCH SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Enroll Patient");
                Console.WriteLine("2. Assign Device");
                Console.WriteLine("3. Record Vital Reading");
                Console.WriteLine("4. Compute Early Warning Score");
                Console.WriteLine("5. Raise Clinical Alert");
                Console.WriteLine("6. Acknowledge Clinical Alert");
                Console.WriteLine("7. Resolve Clinical Alert");
                Console.WriteLine("8. Discharge Patient");
                Console.WriteLine("9. View Live Dashboard");
                Console.WriteLine("0. Exit");
                Console.WriteLine("========================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            EnrollPatient();
                            break;

                        case "2":
                            AssignDevice();
                            break;

                        case "3":
                            RecordVitalReading();
                            break;

                        case "4":
                            ComputeEarlyWarningScore();
                            break;

                        case "5":
                            RaiseClinicalAlert();
                            break;

                        case "6":
                            AcknowledgeClinicalAlert();
                            break;

                        case "7":
                            ResolveClinicalAlert();
                            break;

                        case "8":
                            DischargePatient();
                            break;

                        case "9":
                            DisplayLiveDashboard();
                            break;

                        case "0":
                            running = false;
                            Console.WriteLine("Exiting VitalWatch...");
                            break;

                        default:
                            Console.WriteLine("Invalid menu choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"\nOperation failed: {ex.Message}");
                }

                if (running)
                {
                    Console.WriteLine(
                        "\nPress Enter to return to the menu...");

                    Console.ReadLine();
                }
            }

            StopPipeline();
        }

        // OPTION 1: ENROLL PATIENT

        private void EnrollPatient()
        {
            Console.WriteLine("\n--- ENROLL PATIENT ---");

            Console.Write("Enter first name: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Enter last name: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write(
                "Enter Ward ID (leave blank if unassigned): ");

            string wardInput = Console.ReadLine() ?? "";

            int? wardId = null;

            if (!string.IsNullOrWhiteSpace(wardInput))
            {
                if (!int.TryParse(
                    wardInput, out int parsedWardId))
                {
                    Console.WriteLine("Invalid Ward ID.");
                    return;
                }

                wardId = parsedWardId;
            }

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName))
            {
                Console.WriteLine(
                    "Patient names cannot be empty.");

                return;
            }

            Patient patient = new Patient
            {
                FirstName = firstName,
                LastName = lastName,
                WardID = wardId,
                Status = "Monitored"
            };

            service.EnrollPatient(patient);

            Console.WriteLine(
                "Patient enrolled successfully.");
        }

        // OPTION 2: ASSIGN DEVICE

        private void AssignDevice()
        {
            Console.WriteLine("\n--- ASSIGN DEVICE ---");

            Console.Write("Enter Patient ID: ");

            if (!int.TryParse(
                Console.ReadLine(), out int patientId))
            {
                Console.WriteLine("Invalid Patient ID.");
                return;
            }

            Console.WriteLine("\nSelect Device Type:");
            Console.WriteLine("1. Heart Rate Monitor");
            Console.WriteLine("2. Pulse Oximeter");
            Console.WriteLine("3. Blood Pressure Monitor");
            Console.WriteLine("4. Temperature Sensor");

            Console.Write("Enter choice: ");

            string? deviceChoice = Console.ReadLine();

            Device device;

            switch (deviceChoice)
            {
                case "1":
                    device = new HeartRateMonitor();
                    break;

                case "2":
                    device = new PulseOximeter();
                    break;

                case "3":
                    device = new BloodPressureMonitor();
                    break;

                case "4":
                    device = new TemperatureSensor();
                    break;

                default:
                    Console.WriteLine(
                        "Invalid device choice.");

                    return;
            }

            service.AssignDevice(patientId, device);

            Console.WriteLine(
                "Device assigned successfully.");
        }

        // OPTION 3: RECORD VITAL READING

        private void RecordVitalReading()
        {
            Console.WriteLine(
                "\n--- RECORD VITAL READING ---");

            Console.Write("Enter Device ID: ");

            if (!int.TryParse(
                Console.ReadLine(), out int deviceId))
            {
                Console.WriteLine("Invalid Device ID.");
                return;
            }

            Device? device =
                service.GetDeviceById(deviceId);

            if (device == null)
            {
                Console.WriteLine("Device not found.");
                return;
            }

            if (device.Status != "Active")
            {
                Console.WriteLine("Device is inactive.");
                return;
            }

            Console.WriteLine("\nSelect Vital Type:");

            List<string> vitalTypes =
                new List<string>();

            if (device is HeartRateMonitor)
            {
                vitalTypes.Add("HeartRate");
            }
            else if (device is PulseOximeter)
            {
                vitalTypes.Add("SpO2");
            }
            else if (device is BloodPressureMonitor)
            {
                vitalTypes.Add("SystolicBP");
                vitalTypes.Add("DiastolicBP");
            }
            else if (device is TemperatureSensor)
            {
                vitalTypes.Add("Temperature");
            }
            else
            {
                Console.WriteLine(
                    "Unsupported device type.");

                return;
            }

            for (int i = 0; i < vitalTypes.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {vitalTypes[i]}");
            }

            Console.Write("Enter choice: ");

            if (!int.TryParse(
                Console.ReadLine(), out int vitalChoice) ||
                vitalChoice < 1 ||
                vitalChoice > vitalTypes.Count)
            {
                Console.WriteLine("Invalid vital type.");
                return;
            }

            string vitalType =
                vitalTypes[vitalChoice - 1];

            Console.Write("Enter reading value: ");

            if (!decimal.TryParse(
                Console.ReadLine(), out decimal readingValue))
            {
                Console.WriteLine(
                    "Invalid reading value.");

                return;
            }

            service.RecordVitalReading(
                deviceId,
                vitalType,
                readingValue,
                DateTime.Now);

            Console.WriteLine(
                "Vital reading recorded successfully.");
        }

        // OPTION 4: COMPUTE EWS

        private void ComputeEarlyWarningScore()
        {
            Console.WriteLine(
                "\n--- COMPUTE EARLY WARNING SCORE ---");

            Console.Write("Enter Patient ID: ");

            if (!int.TryParse(
                Console.ReadLine(), out int patientId))
            {
                Console.WriteLine("Invalid Patient ID.");
                return;
            }

            decimal score =
                service.ComputeEarlyWarningScore(patientId);

            Console.WriteLine($"Patient ID: {patientId}");
            Console.WriteLine(
                $"Early Warning Score: {score}");
        }

        // OPTION 5: RAISE CLINICAL ALERT

        private void RaiseClinicalAlert()
        {
            Console.WriteLine(
                "\n--- RAISE CLINICAL ALERT ---");

            Console.Write("Enter Patient ID: ");

            if (!int.TryParse(
                Console.ReadLine(), out int patientId))
            {
                Console.WriteLine("Invalid Patient ID.");
                return;
            }

            Console.Write("Enter Early Warning Score: ");

            if (!decimal.TryParse(
                Console.ReadLine(), out decimal score))
            {
                Console.WriteLine("Invalid score.");
                return;
            }

            Alert alert =
                service.RaiseClinicalAlert(patientId, score);

            Console.WriteLine(
                "Clinical alert raised successfully.");

            Console.WriteLine(
                $"Alert ID: {alert.AlertID}");

            Console.WriteLine(
                $"Severity: {alert.Severity}");
        }

        // OPTION 6: ACKNOWLEDGE ALERT

        private void AcknowledgeClinicalAlert()
        {
            Console.WriteLine(
                "\n--- ACKNOWLEDGE CLINICAL ALERT ---");

            Console.Write("Enter Alert ID: ");

            if (!int.TryParse(
                Console.ReadLine(), out int alertId))
            {
                Console.WriteLine("Invalid Alert ID.");
                return;
            }

            Console.Write("Enter Nurse ID: ");

            if (!int.TryParse(
                Console.ReadLine(), out int nurseId))
            {
                Console.WriteLine("Invalid Nurse ID.");
                return;
            }

            service.AcknowledgeAlert(
                alertId,
                nurseId,
                DateTime.Now);

            Console.WriteLine(
                "Alert acknowledged successfully.");
        }

        // OPTION 7: RESOLVE ALERT

        private void ResolveClinicalAlert()
        {
            Console.WriteLine(
                "\n--- RESOLVE CLINICAL ALERT ---");

            Console.Write("Enter Alert ID: ");

            if (!int.TryParse(
                Console.ReadLine(), out int alertId))
            {
                Console.WriteLine("Invalid Alert ID.");
                return;
            }

            service.ResolveAlert(alertId);

            Console.WriteLine(
                "Alert resolved successfully.");
        }

        // OPTION 8: DISCHARGE PATIENT

        private void DischargePatient()
        {
            Console.WriteLine(
                "\n--- DISCHARGE PATIENT ---");

            Console.Write("Enter Patient ID: ");

            if (!int.TryParse(
                Console.ReadLine(), out int patientId))
            {
                Console.WriteLine("Invalid Patient ID.");
                return;
            }

            service.DischargePatient(patientId);

            Console.WriteLine(
                $"Patient {patientId} discharged successfully.");
        }

        // OPTION 9: LIVE DASHBOARD

        private void DisplayLiveDashboard()
        {
            Console.WriteLine(
                "\n--- VITALWATCH LIVE DASHBOARD ---");

            Console.WriteLine(
                "Press Q to return to the main menu.");

            while (true)
            {
                Console.Clear();

                Console.WriteLine(
                    "========================================");

                Console.WriteLine(
                    "       VITALWATCH LIVE DASHBOARD");

                Console.WriteLine(
                    "========================================");

                try
                {
                    DisplayWardRiskSummary();
                    DisplayReadingThroughput();
                    DisplayRecentAlerts();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Dashboard error: {ex.Message}");
                }

                Console.WriteLine(
                    "\nPress Q to return to menu.");

                for (int i = 0; i < 30; i++)
                {
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo key =
                            Console.ReadKey(true);

                        if (key.Key == ConsoleKey.Q)
                        {
                            return;
                        }
                    }

                    Thread.Sleep(100);
                }
            }
        }

        // Display ward risk summary

        private void DisplayWardRiskSummary()
        {
            Console.WriteLine(
                "\n--- WARD RISK SUMMARY ---");

            List<WardRiskSummary> summaries =
                service.GetWardRiskSummary();

            foreach (WardRiskSummary summary in summaries)
            {
                Console.WriteLine(
                    $"Ward: {summary.WardName} | " +
                    $"Open Alerts: {summary.OpenAlertCount}");
            }
        }

        // Display reading throughput

        private void DisplayReadingThroughput()
        {
            Console.WriteLine(
                "\n--- READING THROUGHPUT ---");

            DateTime threeSecondsAgo =
                DateTime.Now.AddSeconds(-3);

            int recentReadings =
                service.GetReadingCountSince(threeSecondsAgo);

            decimal throughput =
                recentReadings / 3.0m;

            Console.WriteLine(
                $"Readings in last 3 seconds: {recentReadings}");

            Console.WriteLine(
                $"Approximate throughput: {throughput:F2} readings/second");
        }

        // Display recent clinical alerts

        private void DisplayRecentAlerts()
        {
            Console.WriteLine(
                "\n--- FIVE MOST RECENT ALERTS ---");

            List<Alert> alerts =
                service.GetRecentAlerts(5);

            foreach (Alert alert in alerts)
            {
                string elapsed;

                if (!alert.AcknowledgedAt.HasValue &&
                    alert.Status != "Resolved" &&
                    alert.TriggeredAt.HasValue)
                {
                    elapsed =
                        (DateTime.Now - alert.TriggeredAt.Value)
                        .ToString(@"hh\:mm\:ss");
                }
                else
                {
                    elapsed = "Acknowledged / Resolved";
                }

                Console.WriteLine(
                    $"Alert ID: {alert.AlertID} | " +
                    $"Patient ID: {alert.PatientID} | " +
                    $"Severity: {alert.Severity} | " +
                    $"Status: {alert.Status} | " +
                    $"Elapsed: {elapsed}");
            }
        }

        // Start the simulated wearable device pipeline

        private void StartPipeline()
        {
            Console.WriteLine(
                "Starting VitalWatch reading pipeline...");

            VitalReadingChannel channel =
                new VitalReadingChannel(1000);

            DeviceLastSeenTracker lastSeenTracker =
                new DeviceLastSeenTracker();

            consumer = new VitalReadingConsumer(
                channel,
                service,
                lastSeenTracker);

            pipelineCancellation =
                new CancellationTokenSource();

            CancellationToken token =
                pipelineCancellation.Token;

            consumerTask = Task.Run(
                () => consumer.StartConsumingAsync(token));

            List<Device> activeDevices =
                service.GetActiveDevices();

            if (activeDevices.Count == 0)
            {
                Console.WriteLine(
                    "No active devices assigned to patients were found.");

                return;
            }

            foreach (Device device in activeDevices)
            {
                List<string> vitalTypes =
                    new List<string>();

                if (device is HeartRateMonitor)
                {
                    vitalTypes.Add("HeartRate");
                }
                else if (device is PulseOximeter)
                {
                    vitalTypes.Add("SpO2");
                }
                else if (device is BloodPressureMonitor)
                {
                    vitalTypes.Add("SystolicBP");
                    vitalTypes.Add("DiastolicBP");
                }
                else if (device is TemperatureSensor)
                {
                    vitalTypes.Add("Temperature");
                }
                else
                {
                    continue;
                }

                VitalReadingProducer producer =
                    new VitalReadingProducer(
                        device.DeviceID,
                        vitalTypes,
                        channel);

                producerTasks.Add(
                    Task.Run(
                        () => producer.StartProducingAsync(token),
                        token));
            }

            Console.WriteLine(
                $"Pipeline started with {activeDevices.Count} active devices.");
        }

        // Stop the pipeline safely

        
private void StopPipeline()
{
    if (pipelineCancellation == null)
    {
        return;
    }

    Console.WriteLine(
        "Stopping VitalWatch pipeline...");

    CancellationTokenSource cancellation =
        pipelineCancellation;

    try
    {
        // Request cancellation of producers and consumer.
        cancellation.Cancel();

        // Collect all running tasks.
        List<Task> tasksToStop =
            new List<Task>(producerTasks);

        if (consumerTask != null)
        {
            tasksToStop.Add(consumerTask);
        }

        // Wait until all pipeline tasks finish.
        Task.WhenAll(tasksToStop)
            .GetAwaiter()
            .GetResult();
    }
    catch (OperationCanceledException)
    {
        // Expected when the pipeline is stopped.
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Pipeline shutdown error: {ex.Message}");
    }
    finally
    {
        // Always release resources.
        cancellation.Dispose();

        pipelineCancellation = null;
        consumer = null;
        consumerTask = null;

        producerTasks.Clear();
    }

    Console.WriteLine(
        "VitalWatch pipeline stopped.");
}

    }
}
