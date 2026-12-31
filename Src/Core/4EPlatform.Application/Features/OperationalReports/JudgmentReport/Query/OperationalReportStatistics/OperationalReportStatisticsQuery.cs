namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.OperationalReportStatistics
{
    public class OperationalReportStatisticsQuery : IRequest<Result<OperationalReportStatisticsResponse>>
    {
        public JudgmentBlogType? BlogType { get; set; }
        public List<Guid>? BlogIds { get; set; }
        public JudgmentStageType? StageType { get; set; }
    }
}
