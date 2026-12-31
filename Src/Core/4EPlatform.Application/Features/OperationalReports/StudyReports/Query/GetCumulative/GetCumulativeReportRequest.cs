namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetCumulative
{
    public class GetCumulativeReportRequest
    {
        public DateTime? Period1Start { get; set; }
        public DateTime? Period1End { get; set; }
        public DateTime? Period2Start { get; set; }
        public DateTime? Period2End { get; set; }
    }
}
