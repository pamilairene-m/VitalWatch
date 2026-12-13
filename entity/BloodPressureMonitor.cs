
using System;

namespace VitalWatch.entity
{
    public class BloodPressureMonitor : Device
    {
        // Default constructor
        public BloodPressureMonitor() : base()
        {
            DeviceType = "BloodPressureMonitor";
        }

        // Parameterized constructor
        public BloodPressureMonitor(
            int deviceID,
            int? patientID,
            decimal weight = 1.0m,
            string status = "Active"
        ) : base(deviceID, patientID, "BloodPressureMonitor", status, weight)
        {
        }

        // Calculate weighted contribution
        public override decimal CalculateWeightedContribution(
            decimal readingValue,
            decimal weight
        )
        {
            return readingValue * weight;
        }

        // Calculate contribution using configured device weight
        public decimal CalculateContribution(decimal readingValue)
        {
            return CalculateWeightedContribution(readingValue, Weight);
        }
    }
}
