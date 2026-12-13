
using System.Collections.Generic;
using VitalWatch.entity;

namespace VitalWatch.services
{
    public class VitalWatchDataStore
    {
        // Shared lock for protecting the data collections
        public object SyncRoot { get; } = new object();

        public List<Patient> Patients { get; }
        public List<Device> Devices { get; }
        public List<VitalReading> VitalReadings { get; }
        public List<Alert> Alerts { get; }
        public List<CareTeamAssignment> CareTeamAssignments { get; }
        public List<Ward> Wards { get; }

        public VitalWatchDataStore()
        {
            Patients = new List<Patient>();
            Devices = new List<Device>();
            VitalReadings = new List<VitalReading>();
            Alerts = new List<Alert>();
            CareTeamAssignments = new List<CareTeamAssignment>();
            Wards = new List<Ward>();
        }
    }
}
