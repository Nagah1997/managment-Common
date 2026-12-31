using _4EPlatform.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetCumulative
{
    public class GetCumulativeReportResponse
    {
        public List<StudyReportsMetricComparisonDto> MetricsComparison { get; set; } = new();
        public List<StudyReportsStudyTypeComparisonDto> StudyTypeComparison { get; set; } = new();
    }
}
