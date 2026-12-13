
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VitalWatch.entity;

namespace VitalWatch.services
{
    public class VitalReadingProducer
    {
        private readonly int _deviceId;
        private readonly List<string> _vitalTypes;
        private readonly VitalReadingChannel _channel;
        private readonly Random _random;

        // Constructor for one vital type
        public VitalReadingProducer(
            int deviceId,
            string vitalType,
            VitalReadingChannel channel)
            : this(deviceId, new List<string> { vitalType }, channel)
        {
        }

        // Constructor for multiple vital types
        public VitalReadingProducer(
            int deviceId,
            List<string> vitalTypes,
            VitalReadingChannel channel)
        {
            _deviceId = deviceId;
            _vitalTypes = vitalTypes;
            _channel = channel;
            _random = new Random();
        }

        public async Task StartProducingAsync(
            CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                // Generate readings for all supported vital types
                foreach (string vitalType in _vitalTypes)
                {
                    decimal value = GenerateReadingValue(vitalType);

                    VitalReadingMessage message =
                        new VitalReadingMessage(
                            _deviceId,
                            vitalType,
                            value,
                            DateTime.Now
                        );

                    // Send the reading to the channel
                    await _channel.ReadingChannel.Writer.WriteAsync(
                        message,
                        cancellationToken
                    );

                    /* Console.WriteLine(
                        $"Device {_deviceId} produced {vitalType}: {value}"
                    ); */
                }

                // Wait between 2 and 3 seconds
                int delay = _random.Next(2000, 3001);

                await Task.Delay(delay, cancellationToken);
            }
        }

        // Generate a reading based on the vital type
        private decimal GenerateReadingValue(string vitalType)
        {
            decimal value;

            switch (vitalType)
            {
                case "HeartRate":
                    value = 70 + _random.Next(0, 21);

                    if (_random.Next(1, 6) == 1)
                    {
                        value += 20;
                    }
                    break;

                case "SpO2":
                    value = 95 + _random.Next(0, 5);

                    if (_random.Next(1, 6) == 1)
                    {
                        value -= 5;
                    }
                    break;

                case "SystolicBP":
                    value = 110 + _random.Next(0, 21);

                    if (_random.Next(1, 6) == 1)
                    {
                        value += 20;
                    }
                    break;

                case "DiastolicBP":
                    value = 70 + _random.Next(0, 16);

                    if (_random.Next(1, 6) == 1)
                    {
                        value += 10;
                    }
                    break;

                case "Temperature":
                    value = 36.1m +
                        (decimal)_random.NextDouble() * 1.2m;

                    if (_random.Next(1, 6) == 1)
                    {
                        value += 1.5m;
                    }
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unsupported vital type: {vitalType}");
            }

            return Math.Round(value, 2);
        }
    }
}
