
using System;
using System.Collections.Generic;
using System.Linq;
using VitalWatch.entity;

namespace VitalWatch.services
{
    public class VitalWatchAnalytics
    {
        // Get patients based on their monitoring status
        public List<Patient> GetPatientsByStatus(
            List<Patient> patients,
            string status)
        {
            if (patients == null)
                throw new ArgumentNullException(nameof(patients));

            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException(
                    "Status cannot be empty.");

            return patients
                .Where(p => p != null &&
                    string.Equals(
                        p.Status,
                        status,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Get the count of open alerts grouped by severity
        public Dictionary<string, int> GetOpenAlertCountBySeverity(
            List<Alert> alerts)
        {
            if (alerts == null)
                throw new ArgumentNullException(nameof(alerts));

            return alerts
                .Where(a => a != null &&
                    string.Equals(
                        a.Status,
                        "Open",
                        StringComparison.OrdinalIgnoreCase))
                .GroupBy(
                    a => a.Severity,
                    StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    group => group.Key,
                    group => group.Count(),
                    StringComparer.OrdinalIgnoreCase);
        }

        // Get devices that have not sent readings within the allowed duration
        public List<Device> GetDisconnectedDevices(
            List<Device> devices,
            Dictionary<int, DateTime> lastSeen,
            TimeSpan staleAfter)
        {
            if (devices == null)
                throw new ArgumentNullException(nameof(devices));

            if (lastSeen == null)
                throw new ArgumentNullException(nameof(lastSeen));

            if (staleAfter < TimeSpan.Zero)
                throw new ArgumentException(
                    "Stale duration cannot be negative.");

            DateTime currentTime = DateTime.Now;

            return devices
                .Where(device =>
                    device != null &&
                    (!lastSeen.ContainsKey(device.DeviceID) ||
                    currentTime - lastSeen[device.DeviceID] > staleAfter))
                .ToList();
        }

        // Get wards with the highest number of open clinical alerts
        public List<WardRiskSummary> GetHighestRiskWards(
            List<Ward> wards,
            List<Alert> alerts,
            List<Patient> patients,
            int topN)
        {
            if (wards == null)
                throw new ArgumentNullException(nameof(wards));

            if (alerts == null)
                throw new ArgumentNullException(nameof(alerts));

            if (patients == null)
                throw new ArgumentNullException(nameof(patients));

            if (topN <= 0)
                throw new ArgumentException(
                    "TopN must be greater than zero.");

            return alerts
                .Where(a => a != null &&
                    string.Equals(
                        a.Status,
                        "Open",
                        StringComparison.OrdinalIgnoreCase))
                .Join(
                    patients,
                    alert => alert.PatientID,
                    patient => patient.PatientID,
                    (alert, patient) => new { alert, patient })
                .Where(item => item.patient.WardID.HasValue)
                .Join(
                    wards,
                    item => item.patient.WardID.GetValueOrDefault(),
                    ward => ward.WardID,
                    (item, ward) => new
                    {
                        ward.WardID,
                        ward.WardName
                    })
                .GroupBy(item => new
                {
                    item.WardID,
                    item.WardName
                })
                .Select(group => new WardRiskSummary(
                    group.Key.WardID,
                    group.Key.WardName,
                    group.Count()))
                .OrderByDescending(
                    summary => summary.OpenAlertCount)
                .Take(topN)
                .ToList();
        }
    }
}
