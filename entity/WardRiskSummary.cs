
namespace VitalWatch.entity
{
    // Immutable summary of a ward's alert risk
    public sealed class WardRiskSummary
    {
        public int WardID { get; }
        public string WardName { get; }
        public int OpenAlertCount { get; }

        public WardRiskSummary(
            int wardID,
            string wardName,
            int openAlertCount)
        {
            WardID = wardID;
            WardName = wardName;
            OpenAlertCount = openAlertCount;
        }
    }
}
