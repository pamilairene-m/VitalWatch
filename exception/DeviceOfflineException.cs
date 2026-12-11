using System;

namespace VitalWatch.exception
{
    public class DeviceOfflineException : Exception
    {
        public DeviceOfflineException()
            : base("Device is offline.")
        {
        }

        public DeviceOfflineException(string message)
            : base(message)
        {
        }

        public DeviceOfflineException(
            string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}