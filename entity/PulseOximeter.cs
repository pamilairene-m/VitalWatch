
using System;

namespace VitalWatch.entity
{
    public class PulseOximeter : Device
    {
        // Default constructor
        public PulseOximeter() : base()
        {
            DeviceType = "PulseOximeter";
        }

        // Parameterized constructor
        public PulseOximeter(
            int deviceID,
            int? patientID,
            decimal weight = 1.0m,
            string status = "Active"
        ) : base(deviceID, patientID, "PulseOximeter", status, weight)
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
