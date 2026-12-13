
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using VitalWatch.entity;

namespace VitalWatch.services
{
    public class DeviceDisconnectMonitor
    {
        private readonly VitalWatchDataStore _dataStore;
        private readonly DeviceLastSeenTracker _lastSeenTracker;
        private readonly VitalWatchAnalytics _analytics;
        private readonly ClinicalAlertNotifier _notifier;

        public DeviceDisconnectMonitor(
            VitalWatchDataStore dataStore,
            DeviceLastSeenTracker lastSeenTracker,
            VitalWatchAnalytics analytics,
            ClinicalAlertNotifier notifier)
        {
            _dataStore = dataStore;
            _lastSeenTracker = lastSeenTracker;
            _analytics = analytics;
            _notifier = notifier;
        }

        public async Task StartMonitoringAsync(
            CancellationToken cancellationToken)
        {
            using PeriodicTimer timer =
                new PeriodicTimer(TimeSpan.FromSeconds(30));

            Console.WriteLine(
                "\nDevice disconnection monitoring started.");

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    bool hasNextTick =
                        await timer.WaitForNextTickAsync(
                            cancellationToken);

                    if (!hasNextTick)
                        break;

                    // Store only the information needed for notifications.
                    // This prevents holding the shared lock during async calls.
                    List<(int DeviceID, string DeviceType, int? PatientID)>
                        notificationTargets = new();

                    lock (_dataStore.SyncRoot)
                    {
                        var disconnectedDevices =
                            _analytics.GetDisconnectedDevices(
                                _dataStore.Devices,
                                _lastSeenTracker.GetLastSeenSnapshot(),
                                TimeSpan.FromMinutes(5));

                        foreach (var device in disconnectedDevices)
                        {
                            int? patientId = null;

                            if (device.PatientID.HasValue)
                            {
                                var patient = _dataStore.Patients
                                    .FirstOrDefault(p =>
                                        p.PatientID == device.PatientID.Value);

                                if (patient != null)
                                    patientId = patient.PatientID;
                            }

                            notificationTargets.Add((
                                device.DeviceID,
                                device.DeviceType,
                                patientId));
                        }
                    }

                    Console.WriteLine(
                        "\n========== DEVICE DISCONNECTION SWEEP ==========");

                    if (notificationTargets.Count == 0)
                    {
                        Console.WriteLine(
                            "All devices are sending readings.");
                    }
                    else
                    {
                        foreach (var target in notificationTargets)
                        {
                            Console.WriteLine(
                                $"Disconnected Device: {target.DeviceID}, Type: {target.DeviceType}");

                            if (!target.PatientID.HasValue)
                            {
                                Console.WriteLine(
                                    $"No patient found for Device {target.DeviceID}.");

                                continue;
                            }

                            Console.WriteLine(
                                $"Offline device notification required for Patient {target.PatientID.Value}.");

                            await _notifier.NotifyDeviceDisconnectionAsync(
                                target.DeviceID,
                                target.PatientID.Value,
                                501,
                                601);
                        }
                    }
                }
                catch (OperationCanceledException)
                    when (cancellationToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Disconnection monitoring error: {ex.Message}");
                }
            }

            Console.WriteLine(
                "Device disconnection monitoring stopped.");
        }
    }
}
