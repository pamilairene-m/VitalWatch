using System;

namespace VitalWatch.exception
{
    public class PatientNotFoundException : Exception
    {
        public PatientNotFoundException()
            : base("Patient was not found.")
        {
        }

        public PatientNotFoundException(string message)
            : base(message)
        {
        }

        public PatientNotFoundException(
            string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}