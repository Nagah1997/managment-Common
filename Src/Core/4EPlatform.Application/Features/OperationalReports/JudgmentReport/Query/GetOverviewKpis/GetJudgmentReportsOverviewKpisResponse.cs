namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetOverviewKpis
{
    public class GetJudgmentReportsOverviewKpisResponse
    {
        public int CurrentBlogsCount { get; set; }
        public double? AvgJudgmentCompletionDays { get; set; }
        public decimal CompletionRatePercent { get; set; }
        public int TotalJudgmentsCount { get; set; }
        public int ArchivedBlogsCount { get; set; }
        public int PublishedJudgmentsCount { get; set; }
        public int SelectedJudgmentsCount { get; set; }
        public int ExcludedJudgmentsCount { get; set; }
    }
}
