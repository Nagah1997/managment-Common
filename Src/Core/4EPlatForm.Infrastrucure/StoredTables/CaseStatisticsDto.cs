namespace _4EPlatForm.Infrastrucure.StoredTables
{
    public class CaseStatisticsDto
    {
        public int? TotalCases { get; set; }
        public decimal? NewCasesChangePercent { get; set; }
        public decimal? CompletionRate { get; set; }
        public decimal? CompletionRateChangePercent { get; set; }
        public decimal? AvgLitigationDays { get; set; }
        public decimal? AvgLitigationDaysChangePercent { get; set; }
    }
}
