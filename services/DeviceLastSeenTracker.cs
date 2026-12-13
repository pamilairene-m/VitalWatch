
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace VitalWatch.services
{
    public class DeviceLastSeenTracker
    {
        private readonly ConcurrentDictionary<int, DateTime> _lastSeen;

        public DeviceLastSeenTracker()
        {
            _lastSeen = new ConcurrentDictionary<int, DateTime>();
        }

        // Update the latest reading time for a device
        public void UpdateLastSeen(int deviceId, DateTime recordedAt)
        {
            _lastSeen.AddOrUpdate(
                deviceId,
                recordedAt,
                (key, oldValue) =>
                    recordedAt > oldValue ? recordedAt : oldValue
            );
        }

        // Get a snapshot of all device timestamps
        public Dictionary<int, DateTime> GetLastSeenSnapshot()
        {
            return _lastSeen.ToDictionary(
                item => item.Key,
                item => item.Value
            );
        }
    }
}
