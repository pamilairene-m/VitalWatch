
namespace VitalWatch.services
{
    public class EwsDemoConfiguration
    {
        // Demonstration thresholds only.
        // These are not clinically validated.

        public decimal LowScore { get; set; } = 2;

        public decimal MediumScore { get; set; } = 5;

        public decimal HighScore { get; set; } = 8;
    }
}
