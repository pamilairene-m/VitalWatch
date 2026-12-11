using VitalWatch.entity;

namespace VitalWatch.dao
{
    public interface IVitalWatchService
    {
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
    }
}