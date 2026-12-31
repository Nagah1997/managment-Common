namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetAnalytical
{
    public class GetAnalyticalReportResponse
    {
        public decimal ReworkRatePercent { get; set; }
        public decimal ClassificationAccuracyPercent { get; set; }
        public int? AvgSelectionDurationDays { get; set; }

        public PerformanceBreakdownDto HumanPerformance { get; set; } = new();
        public PerformanceBreakdownDto AiPerformance { get; set; } = new();

        public List<StageDurationItemDto> StageDurations { get; set; } = new();
        public List<ExclusionCriterionItemDto> ExclusionCriteria { get; set; } = new();
    }
}
