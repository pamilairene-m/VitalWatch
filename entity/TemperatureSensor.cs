
using System;

namespace VitalWatch.entity
{
    public class TemperatureSensor : Device
    {
        // Default constructor
        public TemperatureSensor() : base()
        {
            DeviceType = "TemperatureSensor";
        }

        // Parameterized constructor
        public TemperatureSensor(
            int deviceID,
            int? patientID,
            decimal weight = 1.0m,
            string status = "Active"
        ) : base(deviceID, patientID, "TemperatureSensor", status, weight)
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
