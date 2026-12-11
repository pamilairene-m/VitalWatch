
using System.Threading.Channels;

namespace VitalWatch.dao
{
    public class VitalReadingChannel
    {
        public Channel<VitalReadingMessage> ReadingChannel { get; }

        public VitalReadingChannel(int capacity)
        {
            BoundedChannelOptions options =
                new BoundedChannelOptions(capacity)
                {
                    FullMode = BoundedChannelFullMode.Wait,
                    SingleReader = false,
                    SingleWriter = false
                };

            ReadingChannel = Channel.CreateBounded<VitalReadingMessage>(
                options
            );
        }
    }
}
