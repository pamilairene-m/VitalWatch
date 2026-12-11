
namespace VitalWatch.entity
{
    public class Alert
    {
        // Private backing fields
        private int _alertID;
        private int? _patientID;
        private string _severity = "Not Assigned";
        private DateTime? _triggeredAt;
        private string _status = "Open";
        private int? _acknowledgedBy;
        private DateTime? _acknowledgedAt;

        // Default constructor
        public Alert()
        {
            _alertID = 0;
            _patientID = null;
            _severity = "Not Assigned";
            _triggeredAt = null;
            _status = "Open";
            _acknowledgedBy = null;
            _acknowledgedAt = null;
        }

        // Parameterized constructor
        public Alert(int alertID, int? patientID, string severity,
                     DateTime? triggeredAt, string status,
                     int? acknowledgedBy)
        {
            AlertID = alertID;
            PatientID = patientID;
            Severity = severity;
            TriggeredAt = triggeredAt;
            Status = status;
            AcknowledgedBy = acknowledgedBy;
        }

        // Properties
        public int AlertID
        {
            get { return _alertID; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Alert ID cannot be negative.");

                _alertID = value;
            }
        }

        public int? PatientID
        {
            get { return _patientID; }
            set
            {
                if (value.HasValue && value.Value <= 0)
                    throw new ArgumentException("Patient ID must be positive.");

                _patientID = value;
            }
        }

        public string Severity
        {
            get { return _severity; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Severity cannot be empty.");

                if (value.Length > 20)
                    throw new ArgumentException("Severity cannot exceed 20 characters.");

                _severity = value;
            }
        }

        public DateTime? TriggeredAt
        {
            get { return _triggeredAt; }
            set
            {
                _triggeredAt = value;
            }
        }

        public string Status
        {
            get { return _status; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Status cannot be empty.");

                if (value.Length > 20)
                    throw new ArgumentException("Status cannot exceed 20 characters.");

                _status = value;
            }
        }

        public int? AcknowledgedBy
        {
            get { return _acknowledgedBy; }
            set
            {
                if (value.HasValue && value.Value <= 0)
                    throw new ArgumentException("AcknowledgedBy must be positive.");

                _acknowledgedBy = value;
            }
        }

        public DateTime? AcknowledgedAt
{
    get { return _acknowledgedAt; }
    set
    {
        _acknowledgedAt = value;
    }
}
    }
}
