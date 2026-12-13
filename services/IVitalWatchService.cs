
using System;
using System.Collections.Generic;
using VitalWatch.entity;

namespace VitalWatch.services
{
    public interface IVitalWatchService
    {
        List<WardRiskSummary> GetWardRiskSummary();

        int GetReadingCountSince(DateTime since);

        Device? GetDeviceById(int deviceId);

        List<Device> GetActiveDevices();

        List<Alert> GetRecentAlerts(int count);

        void EnrollPatient(Patient patient);

        void AssignDevice(int patientId, Device device);

        void RecordVitalReading(
            int deviceId,
            string vitalType,
            decimal value,
            DateTime recordedAt
        );

        decimal ComputeEarlyWarningScore(int patientId);

        Alert RaiseClinicalAlert(int patientId, decimal score);

        void AcknowledgeAlert(
            int alertId,
            int nurseId,
            DateTime acknowledgedAt
        );

        void ResolveAlert(int alertId);

        void DischargePatient(int patientId);

        bool ProcessReadingAndEvaluateAlert(
            int deviceId,
            string vitalType,
            decimal value,
            DateTime recordedAt
        );
    }
}
