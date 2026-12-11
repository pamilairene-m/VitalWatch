
using System;

namespace VitalWatch.entity
{
    public class Ward
    {
        // Private backing fields
        private int _wardID;
        private string _wardName = string.Empty;

        // Public properties

        public int WardID
        {
            get { return _wardID; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("WardID cannot be negative.");
                }

                _wardID = value;
            }
        }

        public string WardName
        {
            get { return _wardName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ward name cannot be empty.");
                }

                if (value.Length > 100)
                {
                    throw new ArgumentException("Ward name cannot exceed 100 characters.");
                }

                _wardName = value;
            }
        }

        // Default constructor
        public Ward()
        {
            _wardID = 0;
            _wardName = "Not Assigned";
        }

        // Parameterized constructor
        public Ward(int wardID, string wardName)
        {
            WardID = wardID;
            WardName = wardName;
        }
    }
}
