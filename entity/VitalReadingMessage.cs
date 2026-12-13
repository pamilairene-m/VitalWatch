
using System;

namespace VitalWatch.entity
{
    public class VitalReadingMessage
    {
        public int DeviceID { get; set; }

        public string VitalType { get; set; }

        public decimal Value { get; set; }

        public DateTime RecordedAt { get; set; }

        public VitalReadingMessage(
            int deviceId,
            string vitalType,
            decimal value,
            DateTime recordedAt)
        {
            DeviceID = deviceId;
            VitalType = vitalType;
            Value = value;
            RecordedAt = recordedAt;
        }
    }
}
