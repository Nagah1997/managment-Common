namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetAnalytical
{
    public class GetAnalyticalReportRequest
    {
        public JudgmentBlogType? BlogType { get; set; } 
        public List<Guid>? BlogIds { get; set; }      
    }
}
