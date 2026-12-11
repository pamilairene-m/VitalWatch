
using System;
using System.Threading;
using System.Threading.Tasks;

namespace VitalWatch.dao
{
    public class VitalReadingProducer
    {
        private readonly int _deviceId;
        private readonly string _vitalType;
        private readonly VitalReadingChannel _channel;
        private readonly Random _random;

        public VitalReadingProducer(
            int deviceId,
            string vitalType,
            VitalReadingChannel channel)
        {
            _deviceId = deviceId;
            _vitalType = vitalType;
            _channel = channel;
            _random = new Random();
        }

        public async Task StartProducingAsync(
            CancellationToken cancellationToken)
        {
            decimal value = 75;

            while (!cancellationToken.IsCancellationRequested)
            {
                // Generate a normal reading
                value = 70 + _random.Next(0, 21);

                // Occasionally simulate deterioration
                if (_random.Next(1, 6) == 1)
                {
                    value += 20;
                }

                VitalReadingMessage message =
                    new VitalReadingMessage(
                        _deviceId,
                        _vitalType,
                        value,
                        DateTime.Now
                    );

                // Send the reading to the channel
                await _channel.ReadingChannel.Writer.WriteAsync(
                    message,
                    cancellationToken
                );

                Console.WriteLine(
                    $"Device {_deviceId} produced {_vitalType}: {value}"
                );

                // Wait between 2 and 3 seconds
                int delay = _random.Next(2000, 3001);

                await Task.Delay(delay, cancellationToken);
            }
        }
    }
}
