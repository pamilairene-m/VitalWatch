using System;

namespace VitalWatch.entity
{
    public class Patient
    {
        // Private backing fields
        private int _patientID;
        private string _firstName=string.Empty;
        private string _lastName=string.Empty;
        private int? _wardID;
        private string _status=string.Empty;

        // Public properties

        public int PatientID
        {
            get { return _patientID; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("PatientID cannot be negative.");
                }

                _patientID = value;
            }
        }

        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("First name cannot be empty.");
                }

                if (value.Length > 50)
                {
                    throw new ArgumentException("First name cannot exceed 50 characters.");
                }

                _firstName = value;
            }
        }

        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Last name cannot be empty.");
                }

                if (value.Length > 50)
                {
                    throw new ArgumentException("Last name cannot exceed 50 characters.");
                }

                _lastName = value;
            }
        }

        public int? WardID
{
    get { return _wardID; }
    set
    {
        if (value.HasValue && value.Value <= 0)
        {
            throw new ArgumentException("WardID must be greater than zero.");
        }

        _wardID = value;
    }
}

        public string Status
        {
            get { return _status; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Patient status cannot be empty.");
                }

                if (value.Length > 20)
                {
                    throw new ArgumentException("Patient status cannot exceed 20 characters.");
                }

                _status = value;
            }
        }

        // Default constructor
        public Patient()
        {
            _patientID = 0;
            _firstName = "Not Assigned";
            _lastName = "Not Assigned";
            _wardID = null;
            _status = "Monitored";
        }

        // Parameterized constructor
        public Patient(int patientID, string firstName, string lastName,
                       int? wardID, string status = "Monitored")
        {
            PatientID = patientID;
            FirstName = firstName;
            LastName = lastName;
            WardID = wardID;
            Status = status;
        }
    }
}