using _4EPlatform.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetPerformance
{
    public class GetPerformanceReportResponse : ResponsePagination
    {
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

        public List<StudyReportsEmployeePerformanceAggregatedDto> PerformanceAggregated { get; set; } = new();
        public int PerformanceAggregatedTotalCount { get; set; }

        public List<StudyReportsEmployeePerformanceByRoleDto> PerformanceByRole { get; set; } = new();
        public int PerformanceByRoleTotalCount { get; set; }
    }
}
