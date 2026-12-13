
using System;

namespace VitalWatch.entity
{
    public abstract class Device
    {            
        // Private backing fields
        private int _deviceID;
        private int? _patientID;
        private string _deviceType = string.Empty;
        private string _status = string.Empty;
        private decimal _weight = 1.0m;

        // Public properties

        public int DeviceID
        {
            get { return _deviceID; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("DeviceID cannot be negative.");
                }

                _deviceID = value;
            }
        }

        public int? PatientID
        {
            get { return _patientID; }
            set
            {
                if (value.HasValue && value.Value <= 0)
                {
                    throw new ArgumentException("PatientID must be greater than zero.");
                }

                _patientID = value;
            }
        }

        public string DeviceType
        {
            get { return _deviceType; }
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("DeviceType cannot be empty.");
                }

                if (value.Length > 30)
                {
                    throw new ArgumentException("DeviceType cannot exceed 30 characters.");
                }

                _deviceType = value;
            }
        }

        public string Status
        {
            get { return _status; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Device status cannot be empty.");
                }

                if (value.Length > 20)
                {
                    throw new ArgumentException("Device status cannot exceed 20 characters.");
                }

                _status = value;
            }
        }

        // Configurable device weight
        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Device weight must be greater than zero.");
                }

                _weight = value;
            }
        }

        // Default constructor
        protected Device()
        {
            _deviceID = 0;
            _patientID = null;
            _status = "Active";
        }

        // Parameterized constructor
        protected Device(int deviceID, int? patientID, string deviceType,
                         string status = "Active", decimal weight = 1.0m)
        {
            DeviceID = deviceID;
            PatientID = patientID;
            DeviceType = deviceType;
            Status = status;
            Weight = weight;
        }

        // Abstract method for polymorphic behaviour
        public abstract decimal CalculateWeightedContribution(
            decimal readingValue,
            decimal weight
        );
    }
}
