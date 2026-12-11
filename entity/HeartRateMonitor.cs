
using System;

namespace VitalWatch.entity
{
    public class HeartRateMonitor : Device
    {
        // Default constructor
        public HeartRateMonitor() : base()
        {
            DeviceType = "HeartRateMonitor";
        }

        // Parameterized constructor
        public HeartRateMonitor(
            int deviceID,
            int? patientID,
            decimal weight = 1.0m,
            string status = "Active"
        ) : base(deviceID, patientID, "HeartRateMonitor", status, weight)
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
