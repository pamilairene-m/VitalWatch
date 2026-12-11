
namespace VitalWatch.entity
{
    public class VitalReading
    {
        // Private backing fields
        private long _readingID;
        private int? _deviceID;
        private string _vitalType="Not Assigned";
        private decimal _readingValue;
        private DateTime? _recordedAt;

        // Default constructor
        public VitalReading()
        {
            _readingID = 0;
            _deviceID = null;
            _vitalType = "Not Assigned";
            _readingValue = 0;
            _recordedAt = null;
        }

        // Parameterized constructor
        public VitalReading(long readingID, int? deviceID,
                            string vitalType, decimal readingValue,
                            DateTime? recordedAt)
        {
            ReadingID = readingID;
            DeviceID = deviceID;
            VitalType = vitalType;
            ReadingValue = readingValue;
            RecordedAt = recordedAt;
        }

        // Properties
        public long ReadingID
        {
            get { return _readingID; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Reading ID cannot be negative.");

                _readingID = value;
            }
        }

        public int? DeviceID
        {
            get { return _deviceID; }
            set
            {
                if (value.HasValue && value.Value <= 0)
                    throw new ArgumentException("Device ID must be positive.");

                _deviceID = value;
            }
        }

        public string VitalType
        {
            get { return _vitalType; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Vital type cannot be empty.");

                if (value.Length > 20)
                    throw new ArgumentException("Vital type cannot exceed 20 characters.");

                _vitalType = value;
            }
        }

        
public decimal ReadingValue
{
    get { return _readingValue; }
    set
    {
        if (value < 0)
            throw new ArgumentException("Reading value cannot be negative.");

        _readingValue = value;
    }
}

        public DateTime? RecordedAt
        {
            get { return _recordedAt; }
            set
            {
                _recordedAt = value;
            }
        }
    }
}
