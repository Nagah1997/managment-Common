namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetAnalytical
{
    public class GetAnalyticalReportRequest
    {
        public AnalyticalPeriodType? PeriodType { get; set; } 
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }  
    }
}
