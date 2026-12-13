
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using VitalWatch.entity;

namespace VitalWatch.services
{
    public class VitalReadingConsumer
    {
        private const int WorkerCount = 4;

        private readonly VitalReadingChannel _channel;
        private readonly IVitalWatchService _service;
        private readonly DeviceLastSeenTracker _lastSeenTracker;

        private long _processedReadingCount;

        public long ProcessedReadingCount =>
            Interlocked.Read(ref _processedReadingCount);

        public VitalReadingConsumer(
            VitalReadingChannel channel,
            IVitalWatchService service,
            DeviceLastSeenTracker lastSeenTracker)
        {
            _channel = channel;
            _service = service;
            _lastSeenTracker = lastSeenTracker;
        }

        public async Task StartConsumingAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine(
                $"Starting {WorkerCount} vital reading workers.");

            Task[] workers = new Task[WorkerCount];

            for (int i = 0; i < WorkerCount; i++)
            {
                int workerId = i + 1;

                workers[i] = ConsumeWorkerAsync(
                    workerId,
                    cancellationToken);
            }

            try
            {
                await Task.WhenAll(workers);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine(
                    "Vital reading workers stopped.");
            }
        }

        private async Task ConsumeWorkerAsync(
            int workerId,
            CancellationToken cancellationToken)
        {
            try
            {
                await foreach (
                    VitalReadingMessage message in
                    _channel.ReadingChannel.Reader.ReadAllAsync(
                        cancellationToken))
                {
                    try
                    {
                        Stopwatch stopwatch = Stopwatch.StartNew();

                        bool alertCreated =
                            _service.ProcessReadingAndEvaluateAlert(
                                message.DeviceID,
                                message.VitalType,
                                message.Value,
                                message.RecordedAt);

                        stopwatch.Stop();

                        _lastSeenTracker.UpdateLastSeen(
                            message.DeviceID,
                            message.RecordedAt);

                        Interlocked.Increment(
                            ref _processedReadingCount);

                        if (alertCreated)
                        {
                            Console.WriteLine(
                                $"Worker {workerId}: Clinical alert generated for Device {message.DeviceID}");

                            Console.WriteLine(
                                $"Alert-processing execution time: {stopwatch.Elapsed.TotalMilliseconds:F2} ms");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(
                            $"Worker {workerId}: Reading processing failed for Device {message.DeviceID}: {ex.Message}");
                    }
                }
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine(
                    $"Worker {workerId} stopped.");
            }
        }
    }
}
