namespace _4EPlatform.Domain.View
{
    public class SharesKpiViewEntity
    {
        public int Scope { get; set; }
        public int TotalShares { get; set; }
        public double? TotalShares_ChangePercent { get; set; }
        public double OnTimeReplyRate { get; set; }
        public double? OnTimeReplyRate_ChangePercent { get; set; }
        public double AverageReplyTime { get; set; }
        public double? AverageReplyTime_ChangePercent { get; set; }
        public int OverdueRepliesCount { get; set; }
        public double? OverdueRepliesCount_ChangePercent { get; set; }
    }
}
