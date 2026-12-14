using System;
using System.Collections.Generic;
using VitalWatch.entity;

namespace VitalWatch.dao
{
    public interface IVitalWatchDao
    {
        // Patient operations

        List<WardRiskSummary> GetWardRiskSummary();

int GetReadingCountSince(DateTime since);

List<Alert> GetRecentAlerts(int count);
        int AddPatient(Patient patient);
                                                     
        Patient? GetPatientById(int patientId);

        // Device operations
        int AddDevice(Device device);

        Device? GetDeviceById(int deviceId);

        // Vital reading operations
        void AddVitalReadings(
            IReadOnlyCollection<VitalReading> readings);

        List<VitalReading> GetRecentHeartRateReadings(
            int patientId,
            int count);

        // Alert operations
        int AddAlert(Alert alert);

        Alert? GetAlertById(int alertId);


        List<Device> GetActiveDevices();

          bool HasOpenAlertForPatient(int patientId);
        bool IsNurseAssignedToPatient(
            int patientId,
            int nurseId);

        void AcknowledgeAlert(
            int alertId,
            int nurseId,
            DateTime acknowledgedAt);

        void ResolveAlert(int alertId);

        // Patient discharge
        void DischargePatient(int patientId);
    }
}
