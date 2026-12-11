
namespace VitalWatch.entity
{
    public class CareTeamAssignment
    {
        // Private backing fields
        private int _assignmentID;
        private int? _patientID;
        private int _nurseID;
        private DateTime _assignedFrom;

        // Default constructor
        public CareTeamAssignment()
        {
            _assignmentID = 0;
            _patientID = null;
            _nurseID = 0;
            _assignedFrom = DateTime.Today;
        }

        // Parameterized constructor
        public CareTeamAssignment(int assignmentID, int? patientID,
                                 int nurseID, DateTime assignedFrom)
        {
            AssignmentID = assignmentID;
            PatientID = patientID;
            NurseID = nurseID;
            AssignedFrom = assignedFrom;
        }

        // Properties
        public int AssignmentID
        {
            get { return _assignmentID; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Assignment ID cannot be negative.");

                _assignmentID = value;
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

        public int NurseID
        {
            get { return _nurseID; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Nurse ID must be positive.");

                _nurseID = value;
            }
        }

        public DateTime AssignedFrom
        {
            get { return _assignedFrom; }
            set
            {
                if (value == DateTime.MinValue)
                    throw new ArgumentException("Assigned date is required.");

                _assignedFrom = value;
            }
        }
    }
}
