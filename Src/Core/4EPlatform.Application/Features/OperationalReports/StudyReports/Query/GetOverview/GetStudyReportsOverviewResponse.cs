using _4EPlatform.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetOverview
{
    public class GetStudyReportsOverviewResponse
    {
        public int TotalStudies { get; set; }
        public decimal QualityIndexPercent { get; set; }
        public double? AvgCompletionDays { get; set; }
        public decimal CompletionRatePercent { get; set; }
        public int ExtendedStudiesCount { get; set; }

        public List<StudyReportsOverdueStudyDto> OverdueStudies { get; set; } = new();
        public List<StudyReportsDueThisWeekStudyDto> DueThisWeekStudies { get; set; } = new();

        public int ApprovedThisWeek { get; set; }
        public int ClassifiedOrArchivedThisWeek { get; set; }
        public int FinalApprovalPendingThisWeek { get; set; }

        public List<StudyReportsWeeklyAchievementStudyDto> ApprovedThisWeekStudies { get; set; } = new();
        public List<StudyReportsWeeklyAchievementStudyDto> ClassifiedOrArchivedThisWeekStudies { get; set; } = new();
        public List<StudyReportsWeeklyAchievementStudyDto> FinalApprovalPendingThisWeekStudies { get; set; } = new();

        public List<StudyReportsMonthlyPerformanceDto> MonthlyPerformance { get; set; } = new();
    }
}
