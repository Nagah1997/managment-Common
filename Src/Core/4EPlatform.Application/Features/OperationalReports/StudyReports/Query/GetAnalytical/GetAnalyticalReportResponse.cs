using _4EPlatform.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetAnalytical
{
    public class GetAnalyticalReportResponse
    {
        public List<StudyReportsSecretLevelDurationDto> SecretLevelDuration { get; set; } = new();
        public List<StudyReportsStudyTypeDurationDto> StudyTypeDuration { get; set; } = new();
        public List<StudyReportsStatusDistributionDto> StatusDistribution { get; set; } = new();
        public List<StudyReportsTopCategoryUsageDto> TopCategoriesUsage { get; set; } = new();
    }
}
