
using System;
using System.Threading.Tasks;
using VitalWatch.entity;

namespace VitalWatch.services
{
    public class ClinicalAlertNotifier
    {
        public async Task NotifyClinicalAlertAsync(
            Alert alert,
            int nurseId,
            int physicianId)
        {
            if (alert == null)
                throw new ArgumentNullException(nameof(alert));

            if (nurseId <= 0 || physicianId <= 0)
            {
                throw new ArgumentException(
                    "Nurse ID and Physician ID must be positive.");
            }

            Console.WriteLine(
                "\nCLINICAL ALERT FAN-OUT STARTED");

            Task nurseTask = NotifyNurseAsync(
                alert.AlertID,
                nurseId);

            Task physicianTask = NotifyPhysicianAsync(
                alert.AlertID,
                physicianId);

            await Task.WhenAll(nurseTask, physicianTask);

            Console.WriteLine(
                "Clinical alert notifications completed.");
        }

        public async Task NotifyDeviceDisconnectionAsync(
            int deviceId,
            int patientId,
            int nurseId,
            int physicianId)
        {
            if (deviceId <= 0 || patientId <= 0 ||
                nurseId <= 0 || physicianId <= 0)
            {
                throw new ArgumentException(
                    "Device, Patient, Nurse and Physician IDs must be positive.");
            }

            Console.WriteLine(
                "\nDEVICE DISCONNECTION NOTIFICATION");

            Task nurseTask = NotifyDeviceOfflineToNurseAsync(
                deviceId,
                patientId,
                nurseId);

            Task physicianTask = NotifyDeviceOfflineToPhysicianAsync(
                deviceId,
                patientId,
                physicianId);

            await Task.WhenAll(nurseTask, physicianTask);

            Console.WriteLine(
                $"Device {deviceId} disconnection notifications completed.");
        }

        private async Task NotifyNurseAsync(
            int alertId,
            int nurseId)
        {
            await Task.Delay(500);

            Console.WriteLine(
                $"Alert {alertId} sent to assigned Nurse {nurseId}.");
        }

        private async Task NotifyPhysicianAsync(
            int alertId,
            int physicianId)
        {
            await Task.Delay(500);

            Console.WriteLine(
                $"Alert {alertId} sent to on-call Physician {physicianId}.");
        }

        private async Task NotifyDeviceOfflineToNurseAsync(
            int deviceId,
            int patientId,
            int nurseId)
        {
            await Task.Delay(500);

            Console.WriteLine(
                $"Device {deviceId} offline notification sent to Nurse {nurseId} for Patient {patientId}.");
        }

        private async Task NotifyDeviceOfflineToPhysicianAsync(
            int deviceId,
            int patientId,
            int physicianId)
        {
            await Task.Delay(500);

            Console.WriteLine(
                $"Device {deviceId} offline notification sent to Physician {physicianId} for Patient {patientId}.");
        }
    }
}
